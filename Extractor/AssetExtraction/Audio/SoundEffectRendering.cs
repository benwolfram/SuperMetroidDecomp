using System.Runtime.InteropServices;
using SuperMetroid.Core.Audio;
using SuperMetroid.AssetExtraction.Audio.Synthesis;

namespace SuperMetroid.AssetExtraction.Audio;

/// <summary>
/// Renders one sound-effect request alone from the driver's power-on state (#1305): the common
/// upload and the bank context's upload on frame 0, the request written on frame 1, and PCM
/// collected from the poll that accepts it. A one-shot effect renders as one layer; a
/// never-ending effect renders one looping layer per channel, each with only its own voice in the
/// mix, because the channels loop independently and their joint period can run for minutes. At a
/// rate other than the S-DSP's own a channel's loop is no whole number of frames, so each is
/// retimed to the nearest whole number (<see cref="RetimedLayer"/>): never off by a frame a loop.
/// </summary>
internal static partial class SoundEffectRendering
{
    /// <summary>A rendered one-shot effect: its clip through the release and its logical end.</summary>
    /// <param name="Clip">Interleaved stereo PCM from the start, ending at the last nonzero frame; empty for a silent effect.</param>
    /// <param name="ActiveFrames">Frames from the start to the library's logical end.</param>
    internal sealed partial record OneShot(short[] Clip, long ActiveFrames);

    /// <summary>One channel of a never-ending effect: its clip through its second state repeat and its loop.</summary>
    /// <param name="Clip">Interleaved stereo PCM of the channel's voice from the start to its E2.</param>
    /// <param name="LoopStart">The channel's E1: the clip repeats [E1, E2).</param>
    internal sealed partial record LoopingLayer(short[] Clip, long LoopStart);

    /// <summary>
    /// Prepares <paramref name="renderer"/>, attached to <paramref name="observer"/>, having uploaded the common and
    /// <paramref name="context"/> banks on frame 0 (rendered when <paramref name="synthesize"/>,
    /// otherwise only sequenced) and queued <paramref name="library"/>'s request
    /// <paramref name="command"/> for frame 1, over <paramref name="catalog"/>.
    /// </summary>
    internal static void Start(
        SpcAudioClipRenderer renderer,
        AudioBank? context,
        SoundEffectLibrary library,
        int command,
        SoundEffectObserver observer,
        bool synthesize)
    {
        renderer.Observe(observer);
        renderer.LoadBank(AudioAssetCatalogDefinitions.Common.AudioSet);
        if (context is not null)
            renderer.LoadBank(context.Value);
        if (synthesize)
            renderer.RenderFrame(new short[SpcAudioClipRenderer.NativeSamplesPerFrame]);
        else
            renderer.AdvanceSequencerFrame();
        renderer.RequestSound(SoundEffectCommands.Decode(library, command));
    }

    /// <summary>
    /// Renders frames, appending the samples from the observed start on to <paramref name="pcm"/>,
    /// until <paramref name="done"/> holds for the frame just rendered.
    /// </summary>
    internal static void RenderFromStart(SpcAudioClipRenderer renderer, SoundEffectObserver observer, List<short> pcm, Func<short[], bool> done)
    {
        short[] frame = new short[SpcAudioClipRenderer.NativeSamplesPerFrame];
        do
            RenderFrameFromStart(renderer, observer, pcm, frame);
        while (!done(frame));
    }

    /// <summary>
    /// Renders frames as <see cref="RenderFromStart"/> does until <paramref name="finished"/> yields its result for the
    /// frame just rendered, and returns that result.
    /// </summary>
    private static T RenderUntil<T>(SpcAudioClipRenderer renderer, SoundEffectObserver observer, List<short> pcm, Func<short[], T?> finished)
        where T : class
    {
        short[] frame = new short[SpcAudioClipRenderer.NativeSamplesPerFrame];
        T? result;
        do
        {
            RenderFrameFromStart(renderer, observer, pcm, frame);
            result = finished(frame);
        }
        while (result is null);
        return result;
    }

    /// <summary>Renders one frame into <paramref name="frame"/>, appending its samples from the observed start to <paramref name="pcm"/>.</summary>
    private static void RenderFrameFromStart(SpcAudioClipRenderer renderer, SoundEffectObserver observer, List<short> pcm, short[] frame)
    {
        renderer.RenderFrame(frame);
        if (observer.StartSample is long start)
        {
            long frameStart = (renderer.Frame - 1) * ManagedSnesDsp.NativeStereoFramesPerVideoFrame;
            int skip = (int)Math.Max(0, start - frameStart) * 2;
            pcm.AddRange(frame.AsSpan(skip));
        }
    }

    /// <summary>
    /// Renders a one-shot effect through its logical end and the silent frame after its release, keeping what the
    /// render reads of the state its loads leave in <paramref name="footprint"/>.
    /// </summary>
    /// <exception cref="InvalidDataException">The effect never ends, or never starts.</exception>
    internal static OneShot RenderOneShot(
        ExtractedAudioAssetCatalog catalog, AudioBank? context, SoundEffectLibrary library, int command, ClipRate rate,
        RenderFootprint? footprint = null)
    {
        var renderer = new SpcAudioClipRenderer(catalog, rate);
        if (footprint is not null)
            renderer.KeepFootprint(footprint);
        var observer = new SoundEffectObserver(renderer, library, command);
        Start(renderer, context, library, command, observer, synthesize: true);
        bool silentAfterEnd = false;
        var pcm = new List<short>();
        SoundEffectSpan lifetime = RenderUntil(renderer, observer, pcm, frame =>
        {
            if (observer.Ended is not { } ended)
                return null;
            if (silentAfterEnd)
                return ended;
            silentAfterEnd = Array.TrueForAll(frame, sample => sample == 0);
            return null;
        });
        int frames = pcm.Count / 2;
        while (frames > 0 && pcm[frames * 2 - 1] == 0 && pcm[frames * 2 - 2] == 0)
            frames--;
        short[] native = CollectionsMarshal.AsSpan(pcm)[..(frames * 2)].ToArray();
        long start = observer.StartSample ?? throw new InvalidDataException($"{library} ${command:X2} ended without starting.");
        return new OneShot(
            frames == 0 ? native : renderer.Cut(native, start, start + frames),
            rate.Frame(lifetime.EndSample) - rate.Frame(lifetime.StartSample));
    }

    /// <summary>
    /// Each channel's first repeated state of a never-ending effect, found with the sequencer alone: a layer of the
    /// effect for each, rendered by <see cref="RenderLayer"/>.
    /// </summary>
    /// <exception cref="InvalidDataException">The effect ends, or a channel the effect allocated ends instead of looping.</exception>
    internal static IReadOnlyList<ChannelLoop> FindChannelLoops(
        ExtractedAudioAssetCatalog catalog,
        AudioBank? context,
        SoundEffectLibrary library,
        int command,
        int allocatedChannels)
    {
        var sequencer = new SpcAudioClipRenderer(catalog, ClipRate.Native);
        var finder = new SoundEffectObserver(sequencer, library, command);
        Start(sequencer, context, library, command, finder, synthesize: false);
        while (!finder.AllChannelLoopsFound)
        {
            if (finder.Ended is not null)
                throw new InvalidDataException($"Never-ending {library} ${command:X2} reached its logical end.");
            sequencer.AdvanceSequencerFrame();
        }
        IReadOnlyList<ChannelLoop> loops = finder.ChannelLoops;
        if (loops.Count != allocatedChannels)
        {
            throw new InvalidDataException(
                $"Never-ending {library} ${command:X2} loops {loops.Count} of its {allocatedChannels} channels; a channel ended.");
        }

        return loops;
    }

    /// <summary>
    /// One channel of a never-ending effect, <paramref name="loop"/>, as a layer of its own: its voice by itself from the
    /// start to its E2, retimed at a rate other than the S-DSP's own (<see cref="RetimedLayer"/>). What the render reads
    /// of the state its loads leave is kept in <paramref name="footprint"/>; null keeps none.
    /// </summary>
    internal static LoopingLayer RenderLayer(
        ExtractedAudioAssetCatalog catalog,
        AudioBank? context,
        SoundEffectLibrary library,
        int command,
        ChannelLoop loop,
        ClipRate rate,
        RenderFootprint? footprint = null)
    {
        if (!rate.IsNative)
            return RetimedLayer(catalog, context, library, command, loop, rate, footprint);
        (short[] native, _) = RenderSpan(catalog, context, library, command, loop.Voice, loop.Second, rate, footprint);
        return new LoopingLayer(native, loop.First);
    }

    /// <summary>How far past what it needs a retimed channel is rendered, in native samples, for the reads about its end.</summary>
    private const int RetimeMargin = 64;

    /// <summary>
    /// At a rate other than the S-DSP's own, one channel's voice as a layer of its own: rendered at the rate from its
    /// start through two rounds of its loop, kept as rendered up to the frame its loop first comes round on, then its
    /// second round, where what lies about either end is the loop itself, read band-limited into the nearest whole
    /// number of frames to the round's length at the rate. The layer loops from the frame its loop comes round on; each
    /// round lasts that whole number of frames, less than a frame from the cartridge's.
    /// </summary>
    private static LoopingLayer RetimedLayer(
        ExtractedAudioAssetCatalog catalog,
        AudioBank? context,
        SoundEffectLibrary library,
        int command,
        ChannelLoop loop,
        ClipRate rate,
        RenderFootprint? footprint)
    {
        long round = loop.Second - loop.First;
        (short[] clip, long start) = RenderSpan(catalog, context, library, command, loop.Voice, checked(loop.Second + round + RetimeMargin), rate, footprint);
        long loopsFrom = rate.Frame(start + loop.First) - rate.Frame(start);
        // The second round, in the rendered clip's frames: where it starts, and how long it lasts.
        double perNative = rate.FramesPerUpdate / (double)ManagedSnesDsp.NativeStereoFramesPerVideoFrame;
        double from = (start + loop.Second) * perNative - rate.Frame(start);
        double length = round * perNative;
        int frames = checked((int)Math.Round(length));
        if (frames <= 0)
            throw new InvalidDataException($"{library} ${command:X2} loops a channel round in {round} native samples, which is no frame at {rate.SampleRate} a second.");
        double step = length / frames;
        var layer = new short[checked((loopsFrom + frames) * 2)];
        clip.AsSpan(0, checked((int)loopsFrom * 2)).CopyTo(layer);
        for (int channel = 0; channel < 2; channel++)
        {
            var source = ChannelFrames.Of(clip, channel);
            for (int frame = 0; frame < frames; frame++)
            {
                double value = BandLimitedRead.At(source, from + frame * step, step);
                layer[(loopsFrom + frame) * 2 + channel] = (short)Math.Clamp(Math.Round(value), short.MinValue, short.MaxValue);
            }
        }

        return new LoopingLayer(layer, loopsFrom);
    }

    /// <summary>
    /// The effect's <paramref name="voices"/> from its start for <paramref name="span"/> native samples, cut at
    /// <paramref name="rate"/>, and the native sample it started on; what the render reads of the state its loads leave
    /// is kept in <paramref name="footprint"/>.
    /// </summary>
    private static (short[] Clip, long Start) RenderSpan(
        ExtractedAudioAssetCatalog catalog,
        AudioBank? context,
        SoundEffectLibrary library,
        int command,
        int voices,
        long span,
        ClipRate rate,
        RenderFootprint? footprint)
    {
        var renderer = new SpcAudioClipRenderer(catalog, rate);
        if (footprint is not null)
            renderer.KeepFootprint(footprint);
        var observer = new SoundEffectObserver(renderer, library, command);
        Start(renderer, context, library, command, observer, synthesize: true);
        renderer.Player.dsp.OutputVoices = voices;
        // The last frame overshoots the span by less than a frame, so the buffer never regrows.
        int length = checked((int)(span * 2));
        var pcm = new List<short>(length + SpcAudioClipRenderer.NativeSamplesPerFrame);
        RenderFromStart(renderer, observer, pcm, _ => pcm.Count >= length);
        long start = observer.StartSample ?? throw new InvalidDataException($"{library} ${command:X2} rendered without starting.");
        return (renderer.Cut(CollectionsMarshal.AsSpan(pcm)[..length].ToArray(), start, start + span), start);
    }
}
