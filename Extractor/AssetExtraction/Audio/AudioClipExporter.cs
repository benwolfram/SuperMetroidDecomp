using System.Collections.Concurrent;
using System.Runtime.InteropServices;
using SuperMetroid.Core;
using SuperMetroid.Core.Audio;
using SuperMetroid.AssetExtraction.Audio.Synthesis;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Audio;

/// <summary>
/// Renders the audio's cartridge data, the extracted catalog, into extracted clips (#1305, #1693): every music track in every
/// bank, and every sound effect the game requests once, from the shared sounds' samples alone (#2057) or, for a sound that
/// plays an instrument only a music data set defines, with the data set its room loads (#2603), written as
/// content-addressed 16-bit stereo WAV files at the native S-DSP rate with an <see cref="AudioClipManifest"/>. Tracks and
/// effects render in parallel. Identical PCM is written once.
/// </summary>
internal static partial class AudioClipExporter
{
    /// <summary>Directory of every clip file beneath the audio root, which holds it beside the clip index alone.</summary>
    internal const string ClipDirectory = "clips";

    /// <summary>Directory of music clip files beneath the audio root.</summary>
    internal const string MusicDirectory = ClipDirectory + "/music";

    /// <summary>Directory of sound-effect clip files beneath the audio root.</summary>
    internal const string SoundEffectDirectory = ClipDirectory + "/sfx";

    /// <summary>One music track to export.</summary>
    /// <param name="Bank">The track's bank.</param>
    /// <param name="Track">The track number.</param>
    /// <param name="DataSet">The music data set the bank holds.</param>
    internal sealed partial record MusicKey(AudioBank Bank, MusicDataSet DataSet, int Track);

    /// <summary>One sound effect to export, rendered once in its <see cref="RenderContext"/>.</summary>
    /// <param name="Library">The effect's library.</param>
    /// <param name="Command">The effect's request byte.</param>
    internal sealed partial record SoundEffectKey(SoundEffectLibrary Library, int Command)
    {
        /// <summary>The effect's request byte, 0 through 255.</summary>
        public int Command { get; init; } = Ensure.BetweenInclusive(0, byte.MaxValue, Command);
    }

    /// <summary>Every nonzero track-table entry of every music bank.</summary>
    internal static IReadOnlyList<MusicKey> AllTracks(ExtractedAudioAssetCatalog catalog)
    {
        var keys = new List<MusicKey>();
        foreach (AudioUploadAssetDefinition bank in AudioAssetCatalogDefinitions.Music)
        {
            IReadOnlyList<ushort> pointers = catalog.GetMusicBank(bank.AudioSet).TrackPointers;
            MusicDataSet dataSet = Enum.GetValues<MusicDataSet>().Single(set => AudioAssetCatalogDefinitions.Get(set) == bank);
            for (int track = 1; track < pointers.Count; track++)
            {
                if (pointers[track] != 0)
                    keys.Add(new MusicKey(bank.AudioSet, dataSet, track));
            }
        }
        return keys;
    }

    /// <summary>
    /// Every effect a sound of the game requests, of every library, once. A library's other effects, which no sound of the
    /// game requests (#1686), stay in the catalog and get no clip.
    /// </summary>
    internal static IReadOnlyList<SoundEffectKey> AllSoundEffects(ExtractedAudioAssetCatalog catalog) =>
        [.. from library in catalog.SoundLibraries
            let sounds = SoundLibraryNumbers.Decode(library.Library)
            from effect in library.Effects
            where SoundEffectCommands.Names(sounds, effect.Command)
            select new SoundEffectKey(sounds, effect.Command)];

    /// <summary>
    /// Renders the given tracks and effects at <paramref name="rate"/>, every frame count and position at that rate, and
    /// returns their index. Each distinct clip is handed to <paramref name="keep"/> once, with the path the index names it
    /// at, on the thread that rendered it, before any listing names it. Each listing of a track, and each effect, is told
    /// to <paramref name="musicRendered"/> or <paramref name="effectRendered"/> as it is rendered, on the thread that
    /// rendered it. <paramref name="step"/> is told <paramref name="steps"/> times as the songs and effects are done, by
    /// how long each takes to render (<see cref="EffectWeight"/>), the last as the last is done.
    /// </summary>
    internal static AudioClipManifest Render(
        ExtractedAudioAssetCatalog catalog,
        Action<string, short[]> keep,
        IReadOnlyList<MusicKey> tracks,
        IReadOnlyList<SoundEffectKey> effects,
        ClipRate rate,
        MusicLoopPoint loopPoint,
        Action<MusicClipEntry>? musicRendered = null,
        Action<SoundEffectClip>? effectRendered = null,
        int steps = 0,
        Action? step = null)
    {
        Ensure.NotNull(catalog);
        Ensure.NotNull(keep);
        Ensure.NotNull(rate);
        var files = new ConcurrentDictionary<string, Lazy<AudioClipFile>>();
        Dictionary<string, SoundEffectProgramScan> scans = catalog.SoundPrograms.ToDictionary(program => program.Id, SoundEffectProgramScan.Scan);

        // Every data set lists the shared songs, and a few songs are listed by two sets: each song is one piece of work,
        // which renders it once for each loaded state that plays it differently (ExportSong).
        int[][] songs = [.. Enumerable.Range(0, tracks.Count)
            .GroupBy(index => MusicTrackNumbers.Decode(tracks[index].DataSet, tracks[index].Track))
            .Select(listings => listings.ToArray())];

        // Each song's first listing is analysed first, which is quick, so the songs are rendered the longest first: the
        // longest are begun at once rather than whenever their turn comes, and no core is left rendering one at the end.
        var firstAnalyses = new MusicTrackAnalysis[songs.Length];
        ExtractionWork.For(0, songs.Length, song =>
        {
            MusicKey first = tracks[songs[song][0]];
            firstAnalyses[song] = MusicTrackAnalysis.Analyze(catalog, first.Bank, first.Track, loopPoint);
        });
        int[] longestFirst = [.. Enumerable.Range(0, songs.Length)
            .OrderByDescending(song => firstAnalyses[song].ClipEndSample - firstAnalyses[song].StartSample)];

        // Songs and sounds in one pool, so no core waits on the longest song before the sounds begin. The never-ending
        // effects come first: each renders its channels again, one set after another, for every set that plays them
        // differently, and begun last they would be the last thing rendered. Then the songs, longest first, then the
        // rest of the effects. A piece of work is a song (its index, from 0) or an effect (its index, from the songs' count).
        var music = new MusicClipEntry[tracks.Count];
        var soundEffects = new SoundEffectClip[effects.Count];
        ILookup<bool, int> effectsLooping = Enumerable.Range(0, effects.Count).ToLookup(effect => Loops(scans, EffectOf(catalog, effects[effect])));
        int[] work = [.. effectsLooping[true].Select(effect => songs.Length + effect), .. longestFirst, .. effectsLooping[false].Select(effect => songs.Length + effect)];
        HashSet<int> looping = [.. effectsLooping[true]];
        long Weight(int piece) => piece < songs.Length
            ? firstAnalyses[piece].ClipEndSample - firstAnalyses[piece].StartSample
            : looping.Contains(piece - songs.Length) ? LoopingEffectWeight : EffectWeight;
        ExtractionSteps? told = step is null ? null : new ExtractionSteps(work.Sum(Weight), steps, step);
        ExtractionWork.For(0, work.Length, index =>
        {
            int piece = work[index];
            if (piece < songs.Length)
            {
                ExportSong(catalog, keep, files, tracks, songs[piece], firstAnalyses[piece], music, rate, loopPoint, musicRendered);
            }
            else
            {
                SoundEffectClip effect = ExportSoundEffect(catalog, keep, files, scans, effects[piece - songs.Length], rate);
                soundEffects[piece - songs.Length] = effect;
                effectRendered?.Invoke(effect);
            }
            told?.Done(Weight(piece));
        });

        return new AudioClipManifest(
            AudioClipManifest.CurrentFormatVersion,
            rate.SampleRate,
            // Every song was rendered from a driver started at its initial tempo, as the game starts the music.
            rate.Beat(DriverTempoBeats.LengthAt(SpcDriverDefinitions.Music.InitialTempo)),
            music,
            soundEffects);
    }

    /// <summary>
    /// What an effect is weighed as among the songs, which are weighed by their samples, for the steps told as they are
    /// rendered: measured, a song renders in about 0.8 s for each million of its samples, an effect that goes on and on
    /// in about 0.4 s and any other in about 0.1 s. A song's length is known before it is rendered; an effect's is not.
    /// </summary>
    private const long EffectWeight = 120_000, LoopingEffectWeight = 500_000;

    /// <summary>
    /// Exports every listing of one song, <paramref name="listings"/> of <paramref name="tracks"/>, into
    /// <paramref name="music"/>: rendered from the first set that lists it, and from another only when the state its loads
    /// leave differs in something a render already made read (<see cref="RenderFootprint"/>), or it selects the song by
    /// another number. A set that holds all of a render's footprint plays the song sample for sample as that render does,
    /// so its listing takes that render's clip, loop and tempo timeline.
    /// </summary>
    private static void ExportSong(
        ExtractedAudioAssetCatalog catalog,
        Action<string, short[]> keep,
        ConcurrentDictionary<string, Lazy<AudioClipFile>> files,
        IReadOnlyList<MusicKey> tracks,
        int[] listings,
        MusicTrackAnalysis firstAnalysis,
        MusicClipEntry[] music,
        ClipRate rate,
        MusicLoopPoint loopPoint,
        Action<MusicClipEntry>? musicRendered)
    {
        var rendered = new List<(RenderFootprint Footprint, int Number, MusicClipEntry Entry)>();
        foreach (int listing in listings)
        {
            MusicKey key = tracks[listing];
            MusicClipEntry? same = null;
            if (rendered.Count != 0)
            {
                ManagedSpcPlayer loaded = MusicTrackAnalysis.Loaded(catalog, key.Bank);
                foreach ((RenderFootprint footprint, int number, MusicClipEntry entry) in rendered)
                {
                    if (number == key.Track && footprint.Holds(loaded))
                    {
                        same = entry with { AudioSet = key.DataSet };
                        break;
                    }
                }
            }

            if (same is null)
            {
                var footprint = new RenderFootprint();
                MusicTrackAnalysis track = listing == listings[0]
                    ? firstAnalysis
                    : MusicTrackAnalysis.Analyze(catalog, key.Bank, key.Track, loopPoint);
                same = ExportTrack(catalog, keep, files, key, track, rate, footprint);
                rendered.Add((footprint, key.Track, same));
            }
            music[listing] = same;
            musicRendered?.Invoke(same);
        }
    }

    /// <summary>
    /// Renders one track, analysed as <paramref name="track"/>, and records its loop and tempo timeline, keeping what the
    /// render read in <paramref name="footprint"/>.
    /// </summary>
    private static MusicClipEntry ExportTrack(
        ExtractedAudioAssetCatalog catalog,
        Action<string, short[]> keep,
        ConcurrentDictionary<string, Lazy<AudioClipFile>> files,
        MusicKey key,
        MusicTrackAnalysis track,
        ClipRate rate,
        RenderFootprint footprint)
    {
        short[] pcm = MusicTrackRendering.RenderClip(catalog, track, rate, footprint);
        long start = track.StartSample;
        long clipSamples = track.ClipEndSample - start;
        var segments = new List<SongTempo>();
        foreach ((long sample, int tempo) in track.TempoChanges)
        {
            if (sample - start < clipSamples)
                segments.Add(new SongTempo(rate.Frame(sample) - rate.Frame(start), rate.Beat(DriverTempoBeats.LengthAt(tempo))));
        }
        MusicDataSet dataSet = key.DataSet;
        return new MusicClipEntry(
            dataSet,
            // The data set and its track number decode into the song (#1748).
            MusicTrackNumbers.Decode(dataSet, key.Track),
            Write(keep, MusicDirectory, files, pcm),
            track.Period is MusicTrackPeriod.Loop loop ? rate.Frame(loop.FirstArrival) - rate.Frame(start) : null,
            segments);
    }

    /// <summary>
    /// The music bank loaded when the game plays <paramref name="sound"/>, which its clip renders with: the data set of the
    /// room state <see cref="SoundEffectRoomStateDefinitions"/> names for a sound that plays an instrument only a music data
    /// set defines (#2603), or null for every other sound, which renders from the shared sounds alone (#2057).
    /// </summary>
    /// <exception cref="InvalidDataException">The sound's room state keeps the data set loaded before it.</exception>
    internal static AudioBank? RenderContext(SoundEffectId sound) =>
        SoundEffectRoomStateDefinitions.PlayedIn.TryGetValue(sound, out RoomStateSettings? room)
            ? AudioAssetCatalogDefinitions.BankOf(room.Music.DataSet
                ?? throw new InvalidDataException($"{sound} plays in {room.Name}, which loads no music data set of its own."))
            : null;

    /// <summary>
    /// The instruments <paramref name="effect"/>'s programs key that <paramref name="context"/>, or the shared sounds for
    /// none, cannot play (<see cref="SoundEffectProgramScan.UnplayableInstruments"/>).
    /// </summary>
    internal static string[] UnplayableInstruments(
        ExtractedAudioAssetCatalog catalog,
        IReadOnlyDictionary<string, SoundEffectProgramScan> scans,
        AudioSoundEffectMetadata effect,
        AudioBank? context)
    {
        Ensure.NotNull(catalog);
        Ensure.NotNull(effect);
        AudioBank bank = context ?? AudioAssetCatalogDefinitions.Common.AudioSet;
        return [.. effect.ChannelPrograms
            .SelectMany(program => scans[program].UnplayableInstruments(catalog.GetInstrumentBank(bank), catalog.GetSampleBank(bank)))
            .Distinct()];
    }

    /// <summary>
    /// Renders one effect once, in its <see cref="RenderContext"/>: the shared sounds alone (#2057), or the music data set
    /// the one room state that plays it loads (#2603).
    /// </summary>
    /// <exception cref="InvalidDataException">The effect plays an instrument its render context cannot play.</exception>
    private static SoundEffectClip ExportSoundEffect(
        ExtractedAudioAssetCatalog catalog,
        Action<string, short[]> keep,
        ConcurrentDictionary<string, Lazy<AudioClipFile>> files,
        Dictionary<string, SoundEffectProgramScan> scans,
        SoundEffectKey key,
        ClipRate rate)
    {
        AudioSoundEffectMetadata effect = EffectOf(catalog, key);
        SoundEffectId sound = SoundEffectCommands.Decode(key.Library, key.Command);
        AudioBank? context = RenderContext(sound);
        string[] unplayable = UnplayableInstruments(catalog, scans, effect, context);
        if (unplayable.Length != 0)
        {
            throw new InvalidDataException(
                $"{sound} plays what {context?.ToString() ?? "the shared sounds"} cannot play: {string.Join("; ", unplayable)}.");
        }

        SoundEffectClipPolicy policy = Policy(key.Library, key.Command, effect.Policy);
        if (Loops(scans, effect))
        {
            IReadOnlyList<ChannelLoop> channels =
                SoundEffectRendering.FindChannelLoops(catalog, context, key.Library, key.Command, effect.ChannelPrograms.Count);
            LayerRender[] layers = [.. channels.Select(loop => RenderLayer(catalog, keep, files, key, context, loop, rate))];
            var looping = new LoopingSoundEffect([.. layers.Select(layer => layer.Layer)]);
            return new SoundEffectClip(sound, policy, looping)
            {
                ByDataSet = DataSetShapes(catalog, scans, effect, context, looping, LayersInSet(catalog, keep, files, effect, key, layers, rate)),
            };
        }

        OneShotRender shot = RenderOneShot(catalog, keep, files, key, context, rate);
        return new SoundEffectClip(sound, policy, shot.Shape)
        {
            ByDataSet = DataSetShapes(catalog, scans, effect, context, shot.Shape, OneShotInSet(catalog, keep, files, key, shot, rate)),
        };
    }

    /// <summary>The effect <paramref name="key"/> names, in its library.</summary>
    private static AudioSoundEffectMetadata EffectOf(ExtractedAudioAssetCatalog catalog, SoundEffectKey key) =>
        catalog.SoundLibraries
            .Single(library => library.Library == SoundLibraryNumbers.Number(key.Library))
            .Effects.Single(candidate => candidate.Command == key.Command);

    /// <summary>Whether <paramref name="effect"/> never ends: one of its channels' programs repeats forever.</summary>
    private static bool Loops(Dictionary<string, SoundEffectProgramScan> scans, AudioSoundEffectMetadata effect) =>
        effect.ChannelPrograms.Any(program => scans[program].RepeatsForever);

    /// <summary>A render of one channel of a never-ending effect: its voice, what it read of the state its loads left, and the layer.</summary>
    private sealed partial record LayerRender(int Voice, RenderFootprint Footprint, LoopingSoundEffectLayer Layer);

    /// <summary>A render of a one-shot effect: what it read of the state its loads left, and the effect as rendered.</summary>
    private sealed partial record OneShotRender(RenderFootprint Footprint, OneShotSoundEffect Shape);

    /// <summary>Renders one channel of a never-ending effect, <paramref name="loop"/>, with <paramref name="context"/>'s bank loaded after the shared sounds, or with them alone.</summary>
    private static LayerRender RenderLayer(
        ExtractedAudioAssetCatalog catalog,
        Action<string, short[]> keep,
        ConcurrentDictionary<string, Lazy<AudioClipFile>> files,
        SoundEffectKey key,
        AudioBank? context,
        ChannelLoop loop,
        ClipRate rate)
    {
        var footprint = new RenderFootprint();
        SoundEffectRendering.LoopingLayer layer = SoundEffectRendering.RenderLayer(catalog, context, key.Library, key.Command, loop, rate, footprint);
        return new LayerRender(loop.Voice, footprint,
            new LoopingSoundEffectLayer(Write(keep, SoundEffectDirectory, files, layer.Clip), layer.LoopStart));
    }

    /// <summary>Renders a one-shot effect with <paramref name="context"/>'s bank loaded after the shared sounds, or with them alone.</summary>
    private static OneShotRender RenderOneShot(
        ExtractedAudioAssetCatalog catalog,
        Action<string, short[]> keep,
        ConcurrentDictionary<string, Lazy<AudioClipFile>> files,
        SoundEffectKey key,
        AudioBank? context,
        ClipRate rate)
    {
        var footprint = new RenderFootprint();
        SoundEffectRendering.OneShot shot = SoundEffectRendering.RenderOneShot(catalog, context, key.Library, key.Command, rate, footprint);
        // A silent effect still occupies its library until its logical end, so it keeps an entry without layers.
        return new OneShotRender(footprint, new OneShotSoundEffect(shot.ActiveFrames,
            shot.Clip.Length == 0 ? null : Write(keep, SoundEffectDirectory, files, shot.Clip)));
    }

    /// <summary>
    /// How a never-ending effect plays with a set loaded, given that set's bank and the driver as its loads leave it: each
    /// channel as an earlier render of it played it, where the set holds all that render read (<see cref="RenderFootprint"/>),
    /// and rendered again with the set's bank loaded where no render's footprint holds. A channel the sets play alike is
    /// rendered once however many sets there are.
    /// </summary>
    private static Func<AudioBank, ManagedSpcPlayer, SoundEffectShape> LayersInSet(
        ExtractedAudioAssetCatalog catalog,
        Action<string, short[]> keep,
        ConcurrentDictionary<string, Lazy<AudioClipFile>> files,
        AudioSoundEffectMetadata effect,
        SoundEffectKey key,
        IReadOnlyList<LayerRender> home,
        ClipRate rate)
    {
        var renders = new List<LayerRender>(home);
        return (bank, loaded) =>
        {
            IReadOnlyList<ChannelLoop>? channels = null;
            var layers = new List<LoopingSoundEffectLayer>(home.Count);
            foreach (LayerRender channel in home)
            {
                LayerRender? same = renders.FirstOrDefault(render => render.Voice == channel.Voice && render.Footprint.Holds(loaded));
                if (same is null)
                {
                    channels ??= SoundEffectRendering.FindChannelLoops(catalog, bank, key.Library, key.Command, effect.ChannelPrograms.Count);
                    ChannelLoop[] loop = [.. channels.Where(each => each.Voice == channel.Voice)];
                    if (loop.Length != 1)
                        throw new InvalidDataException($"{key.Library} ${key.Command:X2} loops no channel on voices {channel.Voice} with {bank} loaded, as it does in its own set.");
                    same = RenderLayer(catalog, keep, files, key, bank, loop[0], rate);
                    renders.Add(same);
                }

                layers.Add(same.Layer);
            }

            if (channels is not null && channels.Count != home.Count)
                throw new InvalidDataException($"{key.Library} ${key.Command:X2} loops {channels.Count} channels with {bank} loaded, and {home.Count} in its own set.");
            return new LoopingSoundEffect(layers);
        };
    }

    /// <summary>
    /// How a one-shot effect plays with a set loaded, given that set's bank and the driver as its loads leave it: as an
    /// earlier render played it, where the set holds all that render read (<see cref="RenderFootprint"/>), and rendered
    /// again with the set's bank loaded where no render's footprint holds.
    /// </summary>
    private static Func<AudioBank, ManagedSpcPlayer, SoundEffectShape> OneShotInSet(
        ExtractedAudioAssetCatalog catalog,
        Action<string, short[]> keep,
        ConcurrentDictionary<string, Lazy<AudioClipFile>> files,
        SoundEffectKey key,
        OneShotRender home,
        ClipRate rate)
    {
        var renders = new List<OneShotRender> { home };
        return (bank, loaded) =>
        {
            OneShotRender? same = renders.FirstOrDefault(render => render.Footprint.Holds(loaded));
            if (same is null)
            {
                same = RenderOneShot(catalog, keep, files, key, bank, rate);
                renders.Add(same);
            }

            return same.Shape;
        };
    }

    /// <summary>
    /// The effect's shape in each music data set that plays it differently from <paramref name="shape"/>, its render in
    /// <paramref name="context"/> (#2645, #2648, #2650, #2652): each data set redefines instruments past the shared sounds',
    /// and the game plays a sound with the instruments the loaded set holds, so a set that changes an instrument record the
    /// effect keys, or the sample it plays, may play the effect with its own. <paramref name="inSet"/> gives how a set
    /// plays it; a set whose shape differs keeps it. The sets are taken in order, so a set reuses what an earlier one
    /// rendered wherever it plays the same.
    /// </summary>
    private static List<SoundEffectSetShape> DataSetShapes(
        ExtractedAudioAssetCatalog catalog,
        Dictionary<string, SoundEffectProgramScan> scans,
        AudioSoundEffectMetadata effect,
        AudioBank? context,
        SoundEffectShape shape,
        Func<AudioBank, ManagedSpcPlayer, SoundEffectShape> inSet)
    {
        AudioBank home = context ?? AudioAssetCatalogDefinitions.Common.AudioSet;
        int[] records = [.. effect.ChannelPrograms.SelectMany(program => scans[program].Records()).Distinct()];
        AudioBank[] differing = [.. Enum.GetValues<MusicDataSet>().Select(set => AudioAssetCatalogDefinitions.BankOf(set)).Distinct()
            .Where(bank => bank != home && InstrumentsDiffer(catalog, records, home, bank) && PlaysAll(catalog, scans, effect, bank))];
        var byBank = new Dictionary<AudioBank, SoundEffectShape>();
        foreach (AudioBank bank in differing)
        {
            SoundEffectShape played = inSet(bank, MusicTrackAnalysis.Loaded(catalog, bank));
            if (!SameShape(played, shape))
                byBank[bank] = played;
        }

        return [.. Enum.GetValues<MusicDataSet>()
            .Select(set => (Set: set, Shape: byBank.GetValueOrDefault(AudioAssetCatalogDefinitions.BankOf(set))))
            .Where(each => each.Shape is not null)
            .Select(each => new SoundEffectSetShape(each.Set, each.Shape!))];
    }

    /// <summary>
    /// Whether <paramref name="bank"/> can play every instrument the effect keys. A set that leaves one empty, past its table
    /// or on a sample it does not load is one the game never plays the effect in: the credits' and the last Metroid's sets,
    /// which load no enemy's sounds' instruments, and no sound of theirs reaches them. The effect keeps its own clip there.
    /// </summary>
    private static bool PlaysAll(ExtractedAudioAssetCatalog catalog, Dictionary<string, SoundEffectProgramScan> scans,
        AudioSoundEffectMetadata effect, AudioBank bank) =>
        UnplayableInstruments(catalog, scans, effect, bank).Length == 0;

    /// <summary>
    /// Whether <paramref name="bank"/> holds a different instrument record than <paramref name="home"/> for any of
    /// <paramref name="records"/>, or a different sample for one: either changes how the effect sounds.
    /// </summary>
    private static bool InstrumentsDiffer(ExtractedAudioAssetCatalog catalog, IReadOnlyList<int> records, AudioBank home, AudioBank bank)
    {
        IReadOnlyList<AudioInstrumentMetadata> homeTable = catalog.GetInstrumentBank(home), table = catalog.GetInstrumentBank(bank);
        ManagedPcmSampleBank homeSamples = catalog.GetSampleBank(home), samples = catalog.GetSampleBank(bank);
        foreach (int record in records)
        {
            AudioInstrumentMetadata? before = record < homeTable.Count ? homeTable[record] : null;
            AudioInstrumentMetadata? after = record < table.Count ? table[record] : null;
            if (before != after)
                return true;
            if (after is null || after.UsesNoise)
                continue;
            homeSamples.Samples.TryGetValue(after.SourceOrNoiseRate, out ManagedPcmSample? homeSample);
            samples.Samples.TryGetValue(after.SourceOrNoiseRate, out ManagedPcmSample? sample);
            if (!SameSample(homeSample, sample))
                return true;
        }
        return false;
    }

    /// <summary>Whether two samples play the same: both absent, or the same rate, loop and PCM.</summary>
    private static bool SameSample(ManagedPcmSample? a, ManagedPcmSample? b) =>
        a is null || b is null ? a is null && b is null : a.PlaysAs(b);

    /// <summary>Whether two shapes play the same clips the same way.</summary>
    private static bool SameShape(SoundEffectShape a, SoundEffectShape b) => (a, b) switch
    {
        (OneShotSoundEffect one, OneShotSoundEffect other) => one == other,
        (LoopingSoundEffect one, LoopingSoundEffect other) => one.Layers.SequenceEqual(other.Layers),
        _ => false,
    };

    /// <summary>
    /// The request's acceptance and start policy, read from the driver's own rules: applying its
    /// configuration from each possible priority and low-health mode shows whether it sets them or
    /// keeps them, and the rejection rule shows which states it ignores.
    /// </summary>
    internal static SoundEffectClipPolicy Policy(SoundEffectLibrary soundLibrary, int command, string policyKey)
    {
        ManagedSpcSoundLibrary Configure(int priority, SoundLibraryMode mode)
        {
            var library = new ManagedSpcSoundLibrary { Priority = priority, Mode = mode };
            SpcSoundLibraries.ConfigureSoundLibrary(soundLibrary, library, policyKey);
            return library;
        }

        ManagedSpcSoundLibrary fromLow = Configure(0, SoundLibraryMode.Normal);
        ManagedSpcSoundLibrary fromHigh = Configure(1, SoundLibraryMode.LowHealth);
        SoundEffectPriorityEffect priority = new LowHealthPriorityPair(fromLow.Priority, fromHigh.Priority) switch
        {
            (0, 0) => SoundEffectPriorityEffect.Low,
            (1, 1) => SoundEffectPriorityEffect.High,
            (0, 1) => SoundEffectPriorityEffect.Unchanged,
            _ => throw new InvalidDataException($"Policy {policyKey} sets priority {fromLow.Priority}/{fromHigh.Priority}."),
        };
        LowHealthModeEffect mode =
            fromLow.Mode == SoundLibraryMode.Normal && fromHigh.Mode == SoundLibraryMode.LowHealth ? LowHealthModeEffect.Unchanged
            : fromLow.Mode == SoundLibraryMode.Normal && fromHigh.Mode == SoundLibraryMode.Normal ? LowHealthModeEffect.Clear
            : fromLow.Mode == SoundLibraryMode.LowHealth && fromHigh.Mode == SoundLibraryMode.LowHealth ? LowHealthModeEffect.Enter
            : throw new InvalidDataException($"Policy {policyKey} sets low-health mode {fromLow.Mode}/{fromHigh.Mode}.");
        // The voices the configuration sets up stay the driver's: the render plays them, and the clips carry the result
        // (#1749).
        return new SoundEffectClipPolicy(
            priority,
            mode,
            IgnoresPriority: !SpcSoundLibraries.RejectsRequest(soundLibrary, command, priority: 1, SoundLibraryMode.Normal),
            IgnoresLowHealthMode: SpcSoundEffectTables.HasLowHealthMode(soundLibrary) && !SpcSoundLibraries.RejectsRequest(soundLibrary, command, priority: 0, SoundLibraryMode.LowHealth));
    }

    /// <summary>
    /// Keeps <paramref name="pcm"/> once, named by its samples' SHA-256 so identical PCM shares one clip, and returns its
    /// index record.
    /// </summary>
    private static AudioClipFile Write(Action<string, short[]> keep, string directory, ConcurrentDictionary<string, Lazy<AudioClipFile>> files, short[] pcm)
    {
        string pcmHash = Convert.ToHexString(Sha256Hash.HashData(MemoryMarshal.AsBytes(pcm.AsSpan())));
        string relative = $"{directory}/{pcmHash}.wav";
        return files.GetOrAdd(relative, _ => new Lazy<AudioClipFile>(() =>
        {
            keep(relative, pcm);
            return new AudioClipFile(relative, pcm.Length / 2);
        })).Value;
    }

}
