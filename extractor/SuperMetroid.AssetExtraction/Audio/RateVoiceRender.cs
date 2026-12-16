using System.Runtime.CompilerServices;
using SuperMetroid.AssetExtraction.Audio.Synthesis;

namespace SuperMetroid.AssetExtraction.Audio;

/// <summary>
/// A render at another <see cref="ClipRate"/> of what the S-DSP plays: the DSP runs as ever, keying the voices and running
/// their envelopes, volumes, noise and echo cycle by cycle, while this reads every sample voice band-limited at each
/// frame of the rate, at the exact place the DSP's voice is in its sample at that moment. The DSP's echo and noise-voice
/// output, which this does not play itself, is carried to the rate with the same band-limited read and added. The whole
/// render from frame 0 is kept, so any span of native samples can be cut out of it at the rate: kept as it is cut, in
/// 16 bits, each frame cut as soon as the DSP's output reaches past its read, and what it was cut from let go (#4898).
/// </summary>
internal sealed partial class RateVoiceRender : IDspVoiceTap
{
    /// <summary>The rate rendered at.</summary>
    private readonly ClipRate rate;
    /// <summary>Each voice's reading this cycle.</summary>
    private readonly VoiceReading[] voices = new VoiceReading[ManagedSnesDsp.VoiceCount];
    /// <summary>
    /// The sample voices' interleaved stereo at the rate, before the master volume's clamp, of the frames not yet cut:
    /// from the frame <see cref="cut"/> on.
    /// </summary>
    private readonly List<float> dry = [];

    /// <summary>
    /// The DSP's echo and noise-voice output at the native rate, each channel's frames one after another, of the
    /// frames the frames not yet cut are read from: <see cref="sideHeld"/> of them, from the frame <see cref="sideFirst"/> on.
    /// </summary>
    private readonly short[][] side = [[], []];

    /// <summary>The first native frame <see cref="side"/> holds.</summary>
    private long sideFirst;

    /// <summary>How many native frames <see cref="side"/> holds.</summary>
    private int sideHeld;

    /// <summary>The frames cut so far, interleaved stereo at the rate from frame 0, as <see cref="Cut"/> gives them.</summary>
    private short[] cutFrames = [];

    /// <summary>How many frames at the rate are cut: every frame whose read lies within the DSP's output so far.</summary>
    private long cut;

    /// <summary>Native cycles run.</summary>
    private long cycle;
    /// <summary>The next frame at the rate to render.</summary>
    private long frame;

    /// <summary>Creates a render at <paramref name="rate"/>.</summary>
    internal RateVoiceRender(ClipRate rate) => this.rate = rate;

    /// <summary>
    /// Makes room at once for a render that runs to native sample <paramref name="end"/>, in whole frames, so what it
    /// keeps is held without growing: a song's render is long, and grown as it went it was copied again and again.
    /// </summary>
    internal void Reserve(long end)
    {
        long natives = checked(end + ManagedSnesDsp.NativeStereoFramesPerVideoFrame);
        int frames = checked((int)((rate.Frame(natives) + 1) * 2));
        if (cutFrames.Length < frames)
            Array.Resize(ref cutFrames, frames);
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Cycled(int voice, PlayedSamples played, double position, double step, int envelope, int volumeLeft, int volumeRight, bool dry)
    {
        ref VoiceReading reading = ref voices[voice];
        // The frames change only at a key-on; stored only then, as storing what holds arrays costs the collector's
        // bookkeeping each time.
        if (!reading.Played.SameAs(played))
            reading.Played = played;
        reading.Position = position;
        reading.Step = step;
        reading.Gain = dry ? envelope / 2048.0 : 0;
        reading.Left = volumeLeft / 64.0;
        reading.Right = volumeRight / 64.0;
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public void CycleEnded(int masterLeft, int masterRight, bool mute)
    {
        // The frames at the rate whose moment falls within this cycle, each read where the voices are by then.
        double framesPerOutput = (double)ManagedSnesDsp.NativeStereoFramesPerVideoFrame / rate.FramesPerUpdate;
        double moment;
        while ((moment = rate.NativeAt(frame)) < cycle + 1)
        {
            double within = moment - cycle;
            double left = 0, right = 0;
            if (!mute)
            {
                for (int voice = 0; voice < voices.Length; voice++)
                {
                    ref readonly VoiceReading reading = ref voices[voice];
                    if (reading.Gain == 0)
                        continue;
                    double value = BandLimitedRead.At(reading.Played, reading.Position + reading.Step * within, reading.Step * framesPerOutput)
                        * reading.Gain;
                    left += value * reading.Left;
                    right += value * reading.Right;
                }
            }
            dry.Add((float)(left * masterLeft / 128));
            dry.Add((float)(right * masterRight / 128));
            frame++;
        }
        cycle++;
    }

    /// <inheritdoc />
    public void FrameEnded(ReadOnlySpan<short> side)
    {
        int frames = side.Length / 2;
        for (int channel = 0; channel < 2; channel++)
        {
            ref short[] held = ref this.side[channel];
            if (held.Length < sideHeld + frames)
                Array.Resize(ref held, Math.Max(held.Length * 2, sideHeld + frames));
            for (int at = 0; at < frames; at++)
                held[sideHeld + at] = side[at * 2 + channel];
        }

        sideHeld += frames;
        CutWhatIsHeld();
    }

    /// <summary>Native frames stepped through per frame at the rate.</summary>
    private double FramesPerOutput => (double)ManagedSnesDsp.NativeStereoFramesPerVideoFrame / rate.FramesPerUpdate;

    /// <summary>
    /// Cuts every frame at the rate whose read lies wholly within the DSP's output so far, which more output never
    /// changes, and lets go of what only those frames were cut from.
    /// </summary>
    private void CutWhatIsHeld()
    {
        double framesPerOutput = FramesPerOutput;
        int reach = BandLimitedRead.Reach(framesPerOutput);
        long natives = sideFirst + sideHeld, from = cut, to = cut;
        while (to < frame && (long)Math.Floor(rate.NativeAt(to)) + reach < natives)
            to++;
        if (to == from)
            return;
        if (cutFrames.Length < to * 2)
            Array.Resize(ref cutFrames, checked((int)Math.Max(cutFrames.Length * 2L, to * 2)));
        CutFrames(from, to, cutFrames.AsSpan(checked((int)(from * 2))), framesPerOutput);
        dry.RemoveRange(0, checked((int)((to - from) * 2)));
        cut = to;

        // The next frame's read begins a reach before where it lies: what lies before that is read no more.
        long kept = (long)Math.Floor(rate.NativeAt(cut)) - reach + 1;
        if (kept <= sideFirst)
            return;
        int gone = checked((int)(kept - sideFirst));
        for (int channel = 0; channel < 2; channel++)
            Array.Copy(side[channel], gone, side[channel], 0, sideHeld - gone);
        sideHeld -= gone;
        sideFirst = kept;
    }

    /// <summary>
    /// The render of native samples [<paramref name="start"/>, <paramref name="end"/>) at the rate, as 16-bit interleaved
    /// stereo: the sample voices with the echo and noise carried over and added, held within 16 bits as the DSP holds its
    /// own output. A frame whose read reaches past the DSP's output so far is read as silent there, and is not kept: it
    /// is cut again once there is more.
    /// </summary>
    /// <exception cref="InvalidOperationException">The span reaches past what has been rendered.</exception>
    internal short[] Cut(long start, long end)
    {
        long first = rate.Frame(start), last = rate.Frame(end);
        if (last > frame || end > sideFirst + sideHeld)
            throw new InvalidOperationException($"Native samples {start} to {end} reach past the {sideFirst + sideHeld} rendered.");
        var output = new short[checked((last - first) * 2)];
        long held = Math.Min(cut, last);
        if (first < held)
            cutFrames.AsSpan(checked((int)(first * 2)), checked((int)((held - first) * 2))).CopyTo(output);
        long from = Math.Max(first, cut);
        if (from < last)
            CutFrames(from, last, output.AsSpan(checked((int)((from - first) * 2))), FramesPerOutput);
        return output;
    }

    /// <summary>
    /// Cuts the frames [<paramref name="first"/>, <paramref name="last"/>) at the rate, none of them cut before, into
    /// <paramref name="output"/>, interleaved: each the sample voices' frame with the DSP's output read at its moment added.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    private void CutFrames(long first, long last, Span<short> output, double framesPerOutput)
    {
        for (int channel = 0; channel < 2; channel++)
        {
            var native = new HeldFrames(side[channel], sideFirst, sideHeld);
            for (long at = first; at < last; at++)
            {
                double value = dry[(int)((at - cut) * 2 + channel)] + BandLimitedRead.At(native, rate.NativeAt(at), framesPerOutput);
                output[(int)((at - first) * 2 + channel)] = (short)Math.Clamp(Math.Round(value), short.MinValue, short.MaxValue);
            }
        }
    }

    /// <summary>
    /// One channel of the DSP's output from the native frame <paramref name="first"/> on, <paramref name="held"/> frames
    /// of it at the start of <paramref name="frames"/>: silent before frame 0 and after the last held. The frames
    /// between frame 0 and the first held were let go of, and are never read.
    /// </summary>
    private readonly partial struct HeldFrames(short[] frames, long first, int held) : IFrameSource
    {
        /// <inheritdoc />
        public void Read(int from, Span<double> into)
        {
            for (int at = 0; at < into.Length; at++)
            {
                long index = from + at;
                into[at] = index < 0 || index >= first + held ? 0 : frames[index - first];
            }
        }

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryHeld(int from, int count, out ReadOnlySpan<short> span)
        {
            if (from < first || from + count > first + held)
            {
                span = default;
                return false;
            }

            span = new ReadOnlySpan<short>(frames, (int)(from - first), count);
            return true;
        }
    }

    /// <summary>One voice's reading this cycle, changed in place each cycle.</summary>
    private partial struct VoiceReading
    {
        /// <summary>The frames it plays.</summary>
        public PlayedSamples Played;
        /// <summary>Where it reads this cycle.</summary>
        public double Position;
        /// <summary>The frames it advances a cycle.</summary>
        public double Step;
        /// <summary>Its envelope as a share of full, zero when this does not play it.</summary>
        public double Gain;
        /// <summary>Its left volume as a multiplier.</summary>
        public double Left;
        /// <summary>Its right volume as a multiplier.</summary>
        public double Right;
    }
}
