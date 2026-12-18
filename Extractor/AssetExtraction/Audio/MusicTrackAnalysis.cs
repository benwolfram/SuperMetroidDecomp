using System.Runtime.InteropServices;
using SuperMetroid.Core.Compatibility;
using SuperMetroid.Core.Audio;
using SuperMetroid.AssetExtraction.Audio.Synthesis;

namespace SuperMetroid.AssetExtraction.Audio;

/// <summary>
/// One music track's structure, measured by running the translated driver offline (#1305):
/// whether it loops or ends, where its loop is, and its tempo timeline. Sample positions count
/// native stereo frames from the frame that loaded the banks; the track is selected on the
/// following frame.
/// </summary>
/// <param name="Bank">Music bank the track belongs to.</param>
/// <param name="Track">Track number written to the music port.</param>
/// <param name="Period">Whether the track loops, with its loop, ends, with its end, or showed no repeat within the search bound.</param>
/// <param name="StartSample">The driver tick that started the track (the music port took the track number).</param>
/// <param name="TempoChanges">The tempo's whole byte after the start tick and after every tick that changed it, by tick sample.</param>
internal sealed partial record MusicTrackAnalysis(
    AudioBank Bank,
    int Track,
    MusicTrackPeriod Period,
    long StartSample,
    IReadOnlyList<TempoChange> TempoChanges)
{
    /// <summary>
    /// Passes over one top-level record without any repeated phrase state after which a track is
    /// reported as having no finite period: one full wrap of any eight-bit field changed once per
    /// pass. It bounds the search, not elapsed time, and its result goes to the owner (#1305 gate).
    /// </summary>
    internal const int NonRepeatingPassLimit = 256;

    /// <summary>The clip's end: E2 for a looping track, the end tick for an ending one.</summary>
    /// <exception cref="InvalidOperationException">The track showed no period, so it has no clip.</exception>
    internal long ClipEndSample => Period switch
    {
        MusicTrackPeriod.Loop loop => loop.SecondArrival,
        MusicTrackPeriod.Ending ending => ending.EndSample,
        _ => throw new InvalidOperationException($"{Bank} track {Track} has no period."),
    };

    /// <summary>
    /// Queues the common and <paramref name="bank"/> uploads for a renderer's first frame. Every
    /// analysis advances that frame, then selects the track on the second, so positions agree.
    /// </summary>
    internal static void QueueBanks(SpcAudioClipRenderer renderer, AudioBank bank)
    {
        foreach (AudioBank loaded in BanksFor(bank))
            renderer.LoadBank(loaded);
    }

    /// <summary>
    /// A driver as <see cref="QueueBanks"/> leaves it once its loads are done, before its first tick: the state every
    /// analysis and render of a track of <paramref name="bank"/> begins from.
    /// </summary>
    internal static ManagedSpcPlayer Loaded(ExtractedAudioAssetCatalog catalog, AudioBank bank)
    {
        var backend = new ManagedSpcAudioBackend(catalog);
        foreach (AudioBank loaded in BanksFor(bank))
            backend.Install(AudioAssetCatalogDefinitions.Get(loaded).DataSet);
        return backend.Player;
    }

    /// <summary>The banks loaded for a track of <paramref name="bank"/>, in order: the common upload, then the bank.</summary>
    private static AudioBank[] BanksFor(AudioBank bank) => [AudioAssetCatalogDefinitions.Common.AudioSet, bank];

    /// <summary>
    /// Runs the track's sequencer alone until its first repeated phrase state has arrived twice,
    /// or it ends, or <see cref="NonRepeatingPassLimit"/> passes over one top-level record show no
    /// repeat. The DSP is not clocked: the driver never reads it back.
    /// </summary>
    /// <param name="catalog">The audio the driver plays.</param>
    /// <param name="bank">The music bank the track is in.</param>
    /// <param name="track">The track number written to the music port.</param>
    /// <param name="loopPoint">Where a looping track is taken to loop.</param>
    /// <exception cref="InvalidDataException">The track never starts.</exception>
    internal static MusicTrackAnalysis Analyze(ExtractedAudioAssetCatalog catalog, AudioBank bank, int track,
        MusicLoopPoint loopPoint = MusicLoopPoint.RepeatedState)
    {
        var renderer = new SpcAudioClipRenderer(catalog, ClipRate.Native);
        var observer = new LoopObserver(renderer, loopPoint);
        renderer.Observe(observer);
        QueueBanks(renderer, bank);
        renderer.AdvanceSequencerFrame();
        renderer.PlayTrack(MusicTrackNumbers.Decode(bank, track));
        // A period is found only among the started track's phrases, so the track has started by the time one is.
        while (true)
        {
            if (observer.Outcome is { } period && observer.StartSample is long start)
                return new MusicTrackAnalysis(bank, track, period, start, observer.TempoChanges);
            renderer.AdvanceSequencerFrame();
        }
    }

    /// <summary>The native sample position of <paramref name="tick"/> in the renderer's current frame.</summary>
    internal static long NativeSample(SpcAudioClipRenderer renderer, SoundClockStep<SoundEffectLibrary, byte> tick) =>
        (renderer.Frame - 1) * ManagedSnesDsp.NativeStereoFramesPerVideoFrame + tick.SampleOffset;

    /// <summary>Records phrase-start states, the track's start and end, and its tempo timeline.</summary>
    /// <param name="renderer">The renderer whose frame count positions each tick.</param>
    /// <param name="loopPoint">What coming round again at a phrase's start is taken as the loop: the driver's whole state, or the song's place in its records.</param>
    private sealed partial class LoopObserver(SpcAudioClipRenderer renderer, MusicLoopPoint loopPoint) : ISpcDriverObserver
    {
        /// <summary>First arrival of each phrase state (tempo phase excluded), or of each place in the song's records, by key.</summary>
        private readonly Dictionary<string, long> arrivals = [];
        /// <summary>Phrase starts per top-level record address, bounding a non-repeating search.</summary>
        private readonly Dictionary<int, int> passes = [];
        /// <summary>Reusable snapshot buffer.</summary>
        private readonly List<byte> state = [];
        /// <summary>Native sample position of the tick being serviced.</summary>
        private long tickSample;

        /// <summary>The track's period once known: its loop, its end, or none within the search bound.</summary>
        internal MusicTrackPeriod? Outcome { get; private set; }
        /// <summary>The tick that started the track, once it has.</summary>
        internal long? StartSample { get; private set; }
        /// <summary>The tempo after the start tick and after each tick that changed it.</summary>
        internal List<TempoChange> TempoChanges { get; } = [];

        /// <inheritdoc />
        public void TickStarting(SoundClockStep<SoundEffectLibrary, byte> tick) =>
            tickSample = NativeSample(renderer, tick);

        /// <inheritdoc />
        public void PhraseStarting()
        {
            if (Outcome is not null || loopPoint != MusicLoopPoint.RepeatedState)
                return;
            state.Clear();
            renderer.Player.WriteSequencerState(state, includeTempoPhase: false);
            Arrived(Convert.ToBase64String(CollectionsMarshal.AsSpan(state)));
        }

        /// <inheritdoc />
        public void PhraseRecordRead()
        {
            if (Outcome is not null || loopPoint != MusicLoopPoint.RepeatedRecord)
                return;
            // The record's place: the entry after the one it was read from, which no other entry shares, and the count
            // left of the section it repeats. A pass that comes in by the song's jump reads the same entry as the first.
            (int nextRecord, int repeatsLeft) = renderer.Player.ReadMusicPosition();
            Arrived($"{nextRecord}:{repeatsLeft}");
        }

        /// <summary>
        /// Takes a phrase's arrival at <paramref name="key"/>: the track's loop once a key comes round again, or no
        /// period once one record has started too many times without one.
        /// </summary>
        private void Arrived(string key)
        {
            ManagedSpcPlayer player = renderer.Player;
            if (arrivals.TryGetValue(key, out long first))
            {
                Outcome = new MusicTrackPeriod.Loop(first, tickSample);
                return;
            }
            arrivals[key] = tickSample;
            int pointer = player.ReadMusicTopLevelPointer();
            int count = passes.GetValueOrDefault(pointer) + 1;
            passes[pointer] = count;
            if (count > NonRepeatingPassLimit)
                Outcome = new MusicTrackPeriod.NoneFound();
        }

        /// <inheritdoc />
        public void KeysPublished(int keyOn, int keyOff)
        {
            ManagedSpcPlayer player = renderer.Player;
            if (player.Music.musicPortToSnes != 0)
            {
                int tempo = player.ReadTempo();
                StartSample ??= tickSample;
                if (TempoChanges.Count == 0 || TempoChanges[^1].Tempo != tempo)
                    TempoChanges.Add(new TempoChange(tickSample, tempo));
            }
            else if (StartSample is not null && Outcome is null)
            {
                Outcome = new MusicTrackPeriod.Ending(tickSample);
            }
        }
    }
}
