using SuperMetroid.AssetExtraction.Audio;
using SuperMetroid.AssetExtraction.Audio.Synthesis;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core.Audio;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The game's sounds and music. The Godot game plays one file for each name it asks for: a sound's is the old
/// sound's name after the library it is in, and a piece of music's the old track's name. A sound that goes on and on
/// is the old game's channels, each looping on its own: its first channel's file is the sound's, and each other one's
/// lies beside it with its number before the ending (<c>name.1.ogg</c>), which the game plays together with it. A
/// set's version of a sound that plays some layer as another version already does is a list of its layers' files
/// instead (<c>name.layers.json</c>), so each layer is written once however many versions play it. A
/// request that only stops sounds has a name too, and its file is of nothing: played where its library sounds, it ends
/// what was sounding.
/// </summary>
internal sealed partial class EngineAudio
{
    /// <summary>The tree the sounds and the music are written into.</summary>
    private readonly EngineAssetTree _tree;

    private EngineAudio(EngineAssetTree tree) => _tree = tree;

    /// <summary>The folders of the asset tree the Godot game's definition names for its sounds and its music.</summary>
    private const string SoundFolder = "sounds", MusicFolder = "music";

    /// <summary>
    /// The file that says, for each sound some set of music plays differently, which sets those are: each has the
    /// sound's file again in a folder of the sounds named for the set.
    /// </summary>
    private const string SoundVersionsFile = "audio/sound_versions.json";

    /// <summary>The data file of the tracks a set of music keeps differently: for each, the sets that have a file of it of their own.</summary>
    private const string MusicVersionsFile = "audio/music_versions.json";

    /// <summary>
    /// The data file of the songs written as their music and, apart, the sound effects the cartridge plays in them
    /// (<see cref="SoundEffectSources"/>): its "songs", each a song's name, which is also the name of the sound of its
    /// sound effects.
    /// </summary>
    private const string MusicSoundEffectsFile = "audio/music_sound_effects.json";

    /// <summary>
    /// The data file of whether each piece of music loops, as the cartridge plays it (#4781): its "pieces", a piece's
    /// name to true where it goes on and on and false where it is played once. The game goes by it, not by the music's
    /// files, which players put their own in place of.
    /// </summary>
    private const string MusicLoopsFile = "audio/music_loops.json";

    /// <summary>
    /// The songs the cartridge plays sound effects in, with the sample sources those sound effects play (#4743). Each is
    /// written as its music, the song rendered without those sources, and as a sound of the song's name, the song
    /// rendered with them alone; the game plays the two together, the sound effects at the sound effects' volume. Both
    /// renders run the whole song, so the two keep step sample for sample, and each keeps its own echo. The Ceres set's
    /// explosion is the station's explosions, every channel of its first phrase, then the music they run into, with one
    /// more great blast on a channel of its own; the explosion with Samus aboard is the explosions alone. Their
    /// explosions are the shared sounds' explosion sample (source 8) and the Ceres set's great blast (source 25).
    /// </summary>
    private static readonly Dictionary<MusicTrack, int[]> SoundEffectSources = new()
    {
        [MusicTrack.CeresExplosion] = [8, 25],
        [MusicTrack.CeresExplosionWithSamusAboard] = [8, 25],
    };

    /// <summary>Where a looping song is taken to loop (<see cref="LoopMusicAfterOnePass"/>).</summary>
    private static MusicLoopPoint LoopPoint => LoopMusicAfterOnePass ? MusicLoopPoint.RepeatedRecord : MusicLoopPoint.RepeatedState;

    /// <summary>A song the cartridge plays sound effects in, rendered as its music and as its sound effects, and where both loop.</summary>
    private sealed partial record SongParts(MusicTrack Track, short[] Music, short[] SoundEffects, long? LoopStart);

    /// <summary>The rate the Godot game's clips are rendered at: 800 frames an update, 48,000 a second.</summary>
    private static ClipRate Rate { get; } = new(800);

    /// <summary>
    /// The data file of what each library of the old game's sound program lets be heard over what it plays: the sounds
    /// that hold their library, and for how many updates after they start, or while they sound for one that goes on
    /// and on; those heard over a hold; and the sounds that put their library in low-health mode, those that clear it,
    /// and those heard through it.
    /// </summary>
    private const string SoundHearingFile = "audio/sound_hearing.json";

    /// <summary>
    /// Whether a looping piece of music loops after one pass of its song (<see cref="MusicLoopPoint.RepeatedRecord"/>):
    /// about half the music to render, encode and keep, for the moments after each turn of the loop being the first
    /// pass's opening rather than the cartridge's later passes'. Turned off, every turn plays as the cartridge plays it.
    /// </summary>
    private const bool LoopMusicAfterOnePass = true;

    /// <summary>
    /// How many steps the rendering of the sounds and the music is told in (<see cref="Write(EngineAssetTree, string, Action?)"/>):
    /// no file of them is written until all are rendered, and on two cores that was two fifths of the whole writing
    /// with nothing a watcher sees changing (#4898).
    /// </summary>
    internal const int Steps = 24;

    /// <summary>
    /// Writes every sound, every stop of sounds, and every piece of music, from clips rendered for the Godot game at its
    /// own rate (<see cref="Rate"/>), not the S-DSP's: the Godot game plays its files through a mixer tied to no clock. The clips are rendered
    /// from the audio data of the ROM, decoded again for them, which reads nothing else.
    /// </summary>
    /// <param name="tree">The tree they are written into.</param>
    /// <param name="romFile">The ROM file.</param>
    /// <param name="step">Told <see cref="Steps"/> times as the clips are rendered, by how long each takes; null for a writing nobody watches.</param>
    internal static void Write(EngineAssetTree tree, string romFile, Action? step = null)
    {
        // The title's own sounds are made from code, not read from the cartridge.
        TitleSounds.Write(tree);
        byte[] rom;
        using (Stream source = File.OpenRead(romFile))
            rom = SupportedCartridge.Read(source);
        ExtractedAudioAssetCatalog catalog = ExtractedAudioAssetCatalog.Compile(SpcAudioAssetExtractor.Decode(new CartridgeAddressSpace(rom)));
        // Each clip is encoded as soon as its render is made, before the next render is begun where it was made.
        var encodings = new EngineSoundEncodings(Rate.SampleRate, TaskScheduler.Current);
        try
        {
            // A song written as its music and its sound effects is not written whole, so its whole render is not encoded.
            AudioClipManifest manifest = AudioClipExporter.Render(
                catalog, encodings.Keep, AudioClipExporter.AllTracks(catalog), AudioClipExporter.AllSoundEffects(catalog), Rate, LoopPoint,
                music =>
                {
                    if (!SoundEffectSources.ContainsKey(music.Track))
                        encodings.Encode(music.Clip);
                },
                effect => EncodeLayers(encodings, effect),
                Steps,
                step);
            SongParts[] parts = [.. SoundEffectSources.Select(song => Split(catalog, song.Key, song.Value))];
            new EngineAudio(tree).Write(manifest, encodings, parts);
        }
        catch (Exception failure)
        {
            // The encodings begun end before the writing does, and any that failed is told too.
            try
            {
                encodings.Finish();
            }
            catch (AggregateException alsoFailed)
            {
                throw new AggregateException([failure, .. alsoFailed.InnerExceptions]);
            }

            throw;
        }

        encodings.Finish();
    }

    /// <summary>
    /// <paramref name="song"/> rendered as its music, without <paramref name="sources"/>, and as its sound effects, those
    /// sources alone (<see cref="SoundEffectSources"/>).
    /// </summary>
    /// <exception cref="InvalidDataException">The song is listed by other than one set of music.</exception>
    private static SongParts Split(ExtractedAudioAssetCatalog catalog, MusicTrack song, int[] sources)
    {
        AudioClipExporter.MusicKey[] listings = [.. AudioClipExporter.AllTracks(catalog).Where(key => MusicTrackNumbers.Decode(key.DataSet, key.Track) == song)];
        if (listings.Length != 1)
            throw new InvalidDataException($"The song {song}, written as its music and its sound effects, is listed by {listings.Length} sets of music, where one was looked for.");
        AudioClipExporter.MusicKey key = listings[0];
        MusicTrackAnalysis analysis = MusicTrackAnalysis.Analyze(catalog, key.Bank, key.Track, LoopPoint);
        short[] music = MusicTrackRendering.RenderClip(catalog, analysis, Rate, heardSources: source => !sources.Contains(source));
        short[] soundEffects = MusicTrackRendering.RenderClip(catalog, analysis, Rate, heardSources: source => sources.Contains(source));
        long? loopStart = analysis.Period is MusicTrackPeriod.Loop loop ? Rate.Frame(loop.FirstArrival) - Rate.Frame(analysis.StartSample) : null;
        return new SongParts(song, music, soundEffects, loopStart);
    }

    /// <summary>
    /// The layers a shape plays, each the clip and where it loops: a one-shot is one layer, of nothing where the old game
    /// plays it with nothing to hear; a never-ending sound is a layer for each channel, each looping on its own, as the
    /// old game plays it, never mixed into one run through every channel's loop at once, which lasts minutes. The
    /// extraction names a clip by what is in it, so equal layers are equal sounds.
    /// </summary>
    private static SoundLayer[] LayersOf(SoundEffectId sound, SoundEffectShape shape) => shape switch
    {
        OneShotSoundEffect { Clip: { } clip } => [new SoundLayer(clip, null)],
        OneShotSoundEffect => [new SoundLayer(null, null)],
        LoopingSoundEffect looping => [.. looping.Layers.Select(layer => new SoundLayer(layer.Clip, layer.LoopStart))],
        _ => throw new InvalidDataException($"The sound {sound} is of a shape this does not know."),
    };

    /// <summary>Encodes every layer of every version of <paramref name="effect"/> that is written (<see cref="Write(AudioClipManifest, EngineSoundEncodings, IReadOnlyList{SongParts})"/>).</summary>
    private static void EncodeLayers(EngineSoundEncodings encodings, SoundEffectClip effect)
    {
        // A request that only stops sounds has its own file of nothing.
        if (EngineNames.Sound(effect.Sound) is null)
            return;
        foreach (SoundEffectShape shape in effect.ByDataSet.Select(set => set.Shape).Prepend(effect.Shape))
        {
            foreach (SoundLayer layer in LayersOf(effect.Sound, shape))
            {
                if (layer.Clip is { } clip)
                    encodings.Encode(clip);
            }
        }
    }

    /// <summary>
    /// Writes every sound, every stop of sounds, and every piece of music from the clips <paramref name="manifest"/>
    /// indexes, each file from its clip's encoding in <paramref name="encodings"/>, made as the clip was rendered.
    /// </summary>
    private void Write(AudioClipManifest manifest, EngineSoundEncodings encodings, IReadOnlyList<SongParts> parts)
    {
        void WriteSound(string file, AudioClipFile clip, long? loopStart) => _tree.WriteSound(file, encodings.Of(clip, loopStart));

        // A file of one silent frame: a sound the old game plays with nothing to hear, or a request that only stops sounds.
        void WriteSilence(string file) => _tree.WriteSound(file, encodings.Silence);

        void WriteLayer(string file, SoundLayer layer)
        {
            if (layer.Clip is { } clip)
                WriteSound(file, clip, layer.LoopStart);
            else
                WriteSilence(file);
        }

        // Writes a sound's layers as the sound at file: its first layer there, and each other numbered beside it.
        void WriteLayers(string file, SoundLayer[] layers, Dictionary<SoundLayer, string> placed)
        {
            for (int layer = 0; layer < layers.Length; layer++)
            {
                string layerFile = layer == 0 ? file : $"{file[..^4]}.{layer}.ogg";
                WriteLayer(layerFile, layers[layer]);
                placed.TryAdd(layers[layer], layerFile);
            }
        }

        // One file for each sound, as the old game plays it where the set of music loaded changes nothing of it; and,
        // for a sound some set plays differently because it redefines an instrument the sound plays, one more for
        // each such set, in a folder named for the set. The game is told which sounds have a file for which sets.
        var written = new HashSet<string>(StringComparer.Ordinal);
        var versions = new SoundVersionsData();
        foreach (SoundEffectClip entry in manifest.SoundEffects)
        {
            // A request that only stops sounds has its own file of nothing, below.
            if (EngineNames.Sound(entry.Sound) is not { } name)
                continue;
            if (!written.Add(name))
                throw new InvalidDataException($"The installation keeps the sound {entry.Sound} twice.");
            // Where each layer written of this sound is, so another version that plays it names that file.
            var placed = new Dictionary<SoundLayer, string>();
            SoundLayer[] own = LayersOf(entry.Sound, entry.Shape);
            WriteLayers($"{SoundFolder}/{name}.ogg", own, placed);
            var sets = new List<string>();
            foreach (SoundEffectSetShape set in entry.ByDataSet)
            {
                SoundLayer[] layers = LayersOf(entry.Sound, set.Shape);
                if (layers.SequenceEqual(own))
                    continue;
                string folder = $"{SoundFolder}/{EngineAssetWriter.MusicSetName(set.DataSet)}";
                if (!layers.Any(placed.ContainsKey))
                {
                    WriteLayers($"{folder}/{name}.ogg", layers, placed);
                }
                else
                {
                    // Some layer another version already plays: the set's version is the list of its layers' files,
                    // each layer no version has yet written in the set's folder, numbered as it lies in the sound.
                    var files = new List<string>();
                    for (int layer = 0; layer < layers.Length; layer++)
                    {
                        if (!placed.TryGetValue(layers[layer], out string? file))
                        {
                            file = $"{folder}/{name}.{layer}.ogg";
                            WriteLayer(file, layers[layer]);
                            placed.Add(layers[layer], file);
                        }

                        files.Add(file);
                    }

                    _tree.WriteData($"{folder}/{name}.layers.json", new SoundLayersData { Layers = files }.Serialize());
                }

                sets.Add(EngineAssetWriter.MusicSetName(set.DataSet));
            }

            if (sets.Count > 0)
                versions.Sounds[name] = sets;
        }

        _tree.WriteData(SoundVersionsFile, versions.Serialize());
        WriteSoundHearing(manifest);

        // Every sound the old game can ask for has its file.
        foreach (SoundEffectId sound in EverySound())
        {
            if (!written.Contains(EngineNames.Sound(sound)!))
                throw new InvalidDataException($"The installation keeps no clip for the sound {sound}.");
        }

        foreach (SoundEffectId stop in EveryStop())
            WriteSilence($"{SoundFolder}/{EngineNames.Stop(stop)}.ogg");

        // One file for each track, as the first set listed with it keeps it; and, where another set keeps the same
        // track differently, one more for that set, in a folder named for the set. The game is told which tracks have
        // a file for which sets.
        // A song the cartridge plays sound effects in is written as its music and, apart, a sound of its sound effects.
        var musicVersions = new MusicVersionsData();
        var withSoundEffects = new MusicSoundEffectsData();
        var loops = new MusicLoopsData();
        foreach (MusicTrack track in Enum.GetValues<MusicTrack>())
        {
            MusicClipEntry[] kept = [.. manifest.Music.Where(listed => listed.Track == track)];
            if (kept.Length == 0)
                throw new InvalidDataException($"The installation keeps no clip for the music {track}.");
            MusicClipEntry entry = kept[0];
            // A piece loops or not alike in every set that keeps it, or the game could not go by its name alone.
            if (kept.Any(other => (other.LoopStart is null) != (entry.LoopStart is null)))
                throw new InvalidDataException($"The music {track} loops in some sets of music and is played once in others.");
            loops.Pieces[EngineAssetWriter.MusicName(track)] = entry.LoopStart is not null;
            if (parts.FirstOrDefault(part => part.Track == track) is { } split)
            {
                string name = EngineAssetWriter.MusicName(track);
                if ((split.LoopStart is null) != (entry.LoopStart is null))
                    throw new InvalidDataException($"The music of {name} loops otherwise than its clip.");
                _tree.WriteSound($"{MusicFolder}/{name}.ogg", EngineAssetTree.EncodeSound($"the music of {name}", Rate.SampleRate, split.Music).File(split.LoopStart));
                _tree.WriteSound($"{SoundFolder}/{name}.ogg", EngineAssetTree.EncodeSound($"the sound effects of {name}", Rate.SampleRate, split.SoundEffects).File(split.LoopStart));
                withSoundEffects.Songs.Add(name);
                continue;
            }

            WriteSound($"{MusicFolder}/{EngineAssetWriter.MusicName(track)}.ogg", entry.Clip, entry.LoopStart);
            var sets = new List<string>();
            foreach (MusicClipEntry other in kept.Skip(1))
            {
                if (other.Clip.Path == entry.Clip.Path && other.LoopStart == entry.LoopStart)
                    continue;
                WriteSound($"{MusicFolder}/{EngineAssetWriter.MusicSetName(other.AudioSet)}/{EngineAssetWriter.MusicName(track)}.ogg", other.Clip, other.LoopStart);
                sets.Add(EngineAssetWriter.MusicSetName(other.AudioSet));
            }

            if (sets.Count > 0)
                musicVersions.Tracks[EngineAssetWriter.MusicName(track)] = sets;
        }

        _tree.WriteData(MusicVersionsFile, musicVersions.Serialize());
        _tree.WriteData(MusicSoundEffectsFile, withSoundEffects.Serialize());
        _tree.WriteData(MusicLoopsFile, loops.Serialize());
    }

    /// <summary>One layer of a sound: its clip, or none for a moment of nothing, and the frame it loops from, or none for a layer played once.</summary>
    private readonly partial record struct SoundLayer(AudioClipFile? Clip, long? LoopStart);

    /// <summary>Every sound of the old game's three libraries.</summary>
    /// <summary>
    /// Writes what each library lets be heard over what it plays (<see cref="SoundHearingFile"/>), from each request's
    /// policy as the old game's driver keeps it: a sound that takes the library's priority holds it until its logical
    /// end, which turns away every request that does not ignore the priority; the library's low-health mode turns away
    /// every request that does not ignore the mode. A request a hold turns away the update its logical end falls in is
    /// turned away: the hold is the whole updates its logical end is after its start.
    /// </summary>
    private void WriteSoundHearing(AudioClipManifest manifest)
    {
        if (manifest.SampleRate % 60 != 0)
            throw new InvalidDataException($"The clips are at {manifest.SampleRate} frames a second, which is no whole number of frames an update.");
        long perUpdate = manifest.SampleRate / 60;
        var hearing = new SoundHearingData();
        foreach (SoundEffectClip entry in manifest.SoundEffects)
        {
            string name = EngineNames.SoundOrStop(entry.Sound);
            SoundEffectClipPolicy policy = entry.Policy;
            if (policy.Priority == SoundEffectPriorityEffect.High)
            {
                switch (entry.Shape)
                {
                    case OneShotSoundEffect one:
                        hearing.Holding[name] = checked((int)(one.ActiveFrames / perUpdate));
                        break;
                    case LoopingSoundEffect:
                        hearing.HoldingWhileSounding.Add(name);
                        break;
                    default:
                        throw new InvalidDataException($"The sound {entry.Sound} is of a shape this does not know.");
                }
            }

            if (policy.IgnoresPriority)
                hearing.HeardOverHolds.Add(name);
            if (policy.LowHealthMode == LowHealthModeEffect.Enter)
                hearing.EnteringLowHealth.Add(name);
            else if (policy.LowHealthMode == LowHealthModeEffect.Clear)
                hearing.ClearingLowHealth.Add(name);
            if (policy.IgnoresLowHealthMode)
                hearing.HeardThroughLowHealth.Add(name);
        }

        _tree.WriteData(SoundHearingFile, hearing.Serialize());
    }

    private static IEnumerable<SoundEffectId> EverySound()
    {
        foreach (SamusSound sound in Enum.GetValues<SamusSound>())
            yield return sound;
        foreach (EnemySound sound in Enum.GetValues<EnemySound>())
            yield return sound;
        foreach (RoomSound sound in Enum.GetValues<RoomSound>())
            yield return sound;
    }

    /// <summary>Every request of the old game's three libraries that only stops sounds.</summary>
    private static IEnumerable<SoundEffectId> EveryStop()
    {
        foreach (SamusSoundStop stop in Enum.GetValues<SamusSoundStop>())
            yield return stop;
        foreach (EnemySoundStop stop in Enum.GetValues<EnemySoundStop>())
            yield return stop;
        foreach (RoomSoundStop stop in Enum.GetValues<RoomSoundStop>())
            yield return stop;
    }
}
