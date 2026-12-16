using SuperMetroid.Core;
using SuperMetroid.Core.Audio;
using SuperMetroid.Core.Compatibility;
using SuperMetroid.AssetExtraction.Audio.Synthesis;

namespace SuperMetroid.AssetExtraction.Audio;

/// <summary>
/// Offline renderer for pre-mixed audio clips (#1305). It drives the same
/// <see cref="AudioEventSource"/> and <see cref="ManagedSpcAudioBackend"/> the game
/// session uses, so a clip is by construction what runtime synthesis produced, and it returns the
/// S-DSP's native 32.04-kHz output before the host resample. Requests queued before a frame apply
/// at that frame's start, exactly as one game update's audio requests do.
/// </summary>
internal sealed partial class SpcAudioClipRenderer
{
    /// <summary>Interleaved left/right samples in one native 60-Hz frame (534 stereo frames).</summary>
    internal const int NativeSamplesPerFrame = ManagedSnesDsp.NativeStereoFramesPerVideoFrame * 2;

    /// <summary>The renderer's own sound acceptance clock, serving the libraries in queue order with library one reporting a music load, that turns the queued requests into each frame's events.</summary>
    private readonly AudioEventSource eventSource = new(new SoundAcceptanceClock<SoundEffectLibrary, SoundEffectId>(SoundEffectLibraries.InQueueOrder, SoundEffectLibrary.Samus));
    /// <summary>The emulated driver and DSP the events drive.</summary>
    private readonly ManagedSpcAudioBackend backend;
    /// <summary>Requests applied at the next frame's start, in order.</summary>
    private readonly List<AudioRequest> pending = [];

    /// <summary>How every extracted clip's voices read their samples (see the constructor).</summary>
    internal const VoiceInterpolation ClipInterpolation = VoiceInterpolation.BandLimited;

    /// <summary>The render at another rate, when the clips are not at the DSP's own.</summary>
    private readonly RateVoiceRender? atRate;

    /// <summary>Creates a renderer over <paramref name="catalog"/> from the driver's power-on state, rendering at <paramref name="rate"/>.</summary>
    /// <param name="catalog">Extracted uploads, definitions and samples loaded by bank loads.</param>
    /// <param name="rate">The rate the clips are cut at (<see cref="Cut"/>).</param>
    /// <remarks>
    /// Clips read the cartridge's samples band-limited (<see cref="VoiceInterpolation.BandLimited"/>) rather than through
    /// the hardware's Gaussian filter: the extracted sound is the cartridge's without that filter's dulling, with every
    /// note, envelope, echo and sample position as the hardware has them. At a rate other than the DSP's own, every frame
    /// is synthesized and the sample voices are rendered at the rate as well (<see cref="RateVoiceRender"/>).
    /// </remarks>
    internal SpcAudioClipRenderer(ExtractedAudioAssetCatalog catalog, ClipRate rate)
    {
        backend = new ManagedSpcAudioBackend(Ensure.NotNull(catalog));
        backend.Player.dsp.Interpolation = ClipInterpolation;
        Rate = Ensure.NotNull(rate);
        if (!rate.IsNative)
            backend.Player.dsp.Tap = atRate = new RateVoiceRender(rate);
    }

    /// <summary>The rate the clips are cut at.</summary>
    internal ClipRate Rate { get; }

    /// <summary>
    /// Makes room at once for a render that runs to native sample <paramref name="end"/> (<see cref="RateVoiceRender.Reserve"/>).
    /// </summary>
    internal void Reserve(long end) => atRate?.Reserve(end);

    /// <summary>
    /// The clip of native samples [<paramref name="start"/>, <paramref name="end"/>) at <see cref="Rate"/>:
    /// <paramref name="native"/>, the DSP's own output of the span, at the native rate, or the render at the rate,
    /// which keeps its own frames and reads nothing of <paramref name="native"/>.
    /// </summary>
    /// <exception cref="ArgumentException">At the native rate, <paramref name="native"/> is not the span's length.</exception>
    internal short[] Cut(short[] native, long start, long end)
    {
        if (atRate is not null)
            return atRate.Cut(start, end);
        if (native.Length != (end - start) * 2)
            throw new ArgumentException($"The native clip holds {native.Length / 2} frames, not the {end - start} of its span.", nameof(native));
        return native;
    }

    /// <summary>
    /// Sends the driver's tick, phrase and key events to <paramref name="observer"/>, which is built over this renderer
    /// and is attached before the first frame.
    /// </summary>
    internal void Observe(ISpcDriverObserver observer) => backend.Player.Music.observer = Ensure.NotNull(observer);

    /// <summary>Keeps in <paramref name="footprint"/> what the render reads once the first frame's loads are done.</summary>
    internal void KeepFootprint(RenderFootprint footprint) => backend.KeepFootprint(footprint);

    /// <summary>Frames advanced so far; the next frame's first native sample is <c>Frame * 534</c>.</summary>
    internal long Frame { get; private set; }

    /// <summary>The emulated driver, read by the analysis for its state.</summary>
    internal ManagedSpcPlayer Player => backend.Player;

    /// <summary>
    /// Queues an upload of <paramref name="bank"/> for the next frame: the change to the music data set it holds, or to
    /// only the shared sounds for the resident driver's upload.
    /// </summary>
    internal void LoadBank(AudioBank bank) =>
        pending.Add(AudioAssetCatalogDefinitions.Get(bank).DataSet is MusicDataSet set
            ? new AudioRequest.ChangeMusicDataSet(set)
            : new AudioRequest.InstallSharedSounds());

    /// <summary>Queues playing track <paramref name="track"/> of the loaded data set for the next frame.</summary>
    internal void PlayTrack(MusicTrack track) => pending.Add(new AudioRequest.PlayMusicTrack(track));

    /// <summary>Queues a request for <paramref name="sound"/> for the next frame; the library keeps it until changed.</summary>
    internal void RequestSound(SoundEffectId sound) => pending.Add(new AudioRequest.RequestSound(sound));

    /// <summary>Advances one frame and writes its native interleaved stereo PCM to <paramref name="native"/>.</summary>
    /// <exception cref="ArgumentException"><paramref name="native"/> is shorter than <see cref="NativeSamplesPerFrame"/>.</exception>
    internal void RenderFrame(Span<short> native) => backend.RenderNative(NextFrame(), native);

    /// <summary>Advances one frame's driver state without synthesizing PCM; the state matches <see cref="RenderFrame"/> exactly.</summary>
    internal void AdvanceSequencerFrame() => backend.AdvanceSequencer(NextFrame());

    /// <summary>Converts the queued requests and the frame's clock steps into its events.</summary>
    private AudioFrameEvents NextFrame()
    {
        AudioEvent[] events = eventSource.Advance(pending);
        pending.Clear();
        Frame++;
        return new AudioFrameEvents(events);
    }
}
