using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SuperMetroid.AssetExtraction.Audio.Synthesis;

/// <summary>Frames of a sampled signal by index, silent or wrapped outside its stored frames as the source defines.</summary>
internal interface IFrameSource
{
    /// <summary>
    /// The frames from <paramref name="first"/> on, as many as <paramref name="into"/> holds: read in one pass, which a
    /// read about every output frame does many millions of times.
    /// </summary>
    void Read(int first, Span<double> into);

    /// <summary>
    /// The <paramref name="count"/> frames from <paramref name="first"/> on where the source holds them one after another
    /// in its own storage, without a silence or a wrap among them; false where it does not, and they are read
    /// (<see cref="Read"/>).
    /// </summary>
    bool TryHeld(int first, int count, out ReadOnlySpan<short> frames);
}

/// <summary>
/// Reads a sampled signal at a fractional position with a Blackman-windowed sinc, low-passed below the reader's own
/// Nyquist when it steps through the source faster than one frame per output frame.
/// </summary>
internal static partial class BandLimitedRead
{
    /// <summary>Zero crossings of the kernel on each side of its centre.</summary>
    private const int KernelHalfWidth = 8;

    /// <summary>Kernel table entries per zero crossing.</summary>
    private const int KernelResolution = 512;

    /// <summary>The kernel from 0 to <see cref="KernelHalfWidth"/>.</summary>
    private static readonly float[] Kernel = BuildKernel();

    /// <summary>
    /// The least position from which a read without a low-pass finds each frame's kernel entry from the position's
    /// fraction alone. From 16 on a double's step is at least 2^-48, so the position less any whole frame within the
    /// kernel's reach, under 9 frames away, is held exactly: each distance is the fraction, or its complement, plus a
    /// whole number of frames, and the entry it gives is the fraction's entry offset by whole frames of the table.
    /// </summary>
    private const double FractionReadFrom = 16;

    /// <summary>
    /// The source at <paramref name="position"/>, read by an output that steps <paramref name="framesPerOutput"/> source
    /// frames per frame.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
    internal static double At<TSource>(TSource source, double position, double framesPerOutput) where TSource : IFrameSource
    {
        int centre = (int)Math.Floor(position);
        if (framesPerOutput <= 1)
        {
            // No low-pass: the kernel at its own width, the most common read by far, without its scaling by one.
            int nearest = centre - KernelHalfWidth + 1;
            if (position >= FractionReadFrom)
            {
                // Read where the source holds the frames, as they are; copied out only where it does not.
                if (source.TryHeld(nearest, 2 * KernelHalfWidth, out ReadOnlySpan<short> held))
                    return FromFraction(ref MemoryMarshal.GetReference(held), position - centre);
                Span<double> copied = Window(2 * KernelHalfWidth);
                source.Read(nearest, copied);
                return FromFraction(ref MemoryMarshal.GetReference(copied), position - centre);
            }

            return Measured(source, position, nearest);
        }

        return LowPassed(source, position, framesPerOutput, centre);
    }

    /// <summary>
    /// How far a read reaches (<see cref="At"/>) for an output stepping <paramref name="framesPerOutput"/> frames per
    /// frame: a read at a position in frame n takes the frames n - reach + 1 through n + reach.
    /// </summary>
    internal static int Reach(double framesPerOutput) =>
        framesPerOutput <= 1 ? KernelHalfWidth : (int)Math.Ceiling(KernelHalfWidth / (1 / framesPerOutput));

    /// <summary>The read without a low-pass before <see cref="FractionReadFrom"/>, each frame's distance measured.</summary>
    private static double Measured<TSource>(TSource source, double position, int nearest) where TSource : IFrameSource
    {
        Span<double> near = Window(2 * KernelHalfWidth);
        source.Read(nearest, near);
        double sum = 0;
        for (int at = 0; at < near.Length; at++)
        {
            double distance = Math.Abs(position - (nearest + at));
            if (distance >= KernelHalfWidth)
                continue;
            sum += near[at] * Kernel[(int)(distance * KernelResolution)];
        }

        return sum;
    }

    /// <summary>The read low-passed for an output stepping <paramref name="framesPerOutput"/> frames per frame.</summary>
    private static double LowPassed<TSource>(TSource source, double position, double framesPerOutput, int centre) where TSource : IFrameSource
    {
        double sum = 0;
        double cutoff = 1 / framesPerOutput;
        int reach = Reach(framesPerOutput);
        int first = centre - reach + 1, count = 2 * reach;
        Span<double> frames = Window(count);
        source.Read(first, frames);
        for (int at = 0; at < count; at++)
        {
            double distance = Math.Abs(position - (first + at)) * cutoff;
            if (distance >= KernelHalfWidth)
                continue;
            sum += frames[at] * Kernel[(int)(distance * KernelResolution)];
        }
        return sum * cutoff;
    }

    /// <summary>
    /// The read without a low-pass of the frames from the kernel's reach before the position on, the first at
    /// <paramref name="frames"/>, at <paramref name="fraction"/> of a frame past the frame it lies in
    /// (<see cref="FractionReadFrom"/>): the same products, summed in the same order, as measuring each frame's distance
    /// gives. The frames before it and the one it lies in are the fraction and whole frames more away, those after it
    /// whole frames less the fraction; the farthest after is a whole reach away, and left out, only where the fraction is
    /// none. Each frame is widened to a double as it is multiplied, as a frame read into a window of doubles is.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static double FromFraction<TFrame>(ref TFrame frames, double fraction) where TFrame : unmanaged
    {
        double scaled = fraction * KernelResolution;
        int below = (int)scaled, above = scaled > below ? below + 1 : below;
        ref float kernel = ref MemoryMarshal.GetArrayDataReference(Kernel);
        double sum = 0;
        for (int at = 0; at < KernelHalfWidth; at++)
            sum += Widened(ref Unsafe.Add(ref frames, at)) * Unsafe.Add(ref kernel, below + (KernelHalfWidth - 1 - at) * KernelResolution);
        int end = above == 0 ? 2 * KernelHalfWidth - 1 : 2 * KernelHalfWidth;
        for (int at = KernelHalfWidth; at < end; at++)
            sum += Widened(ref Unsafe.Add(ref frames, at)) * Unsafe.Add(ref kernel, (at - KernelHalfWidth + 1) * KernelResolution - above);
        return sum;
    }

    /// <summary>A frame as a double: a sixteen-bit frame widened, or a frame already read into one.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static double Widened<TFrame>(ref TFrame frame) where TFrame : unmanaged =>
        typeof(TFrame) == typeof(short) ? Unsafe.As<TFrame, short>(ref frame)
        : typeof(TFrame) == typeof(double) ? Unsafe.As<TFrame, double>(ref frame)
        : throw new NotSupportedException($"A frame is a short or a double, not a {typeof(TFrame)}.");

    /// <summary>Each thread's room for the frames a read takes, kept from read to read: filled before it is read.</summary>
    [ThreadStatic]
    private static double[]? window;

    /// <summary>Room for <paramref name="count"/> frames, this thread's own.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Span<double> Window(int count)
    {
        if (window is null || window.Length < count)
            window = new double[Math.Max(count, 64)];
        return window.AsSpan(0, count);
    }

    /// <summary>Tabulates the Blackman-windowed sinc.</summary>
    private static float[] BuildKernel()
    {
        var table = new float[KernelHalfWidth * KernelResolution + 1];
        for (int entry = 0; entry < table.Length; entry++)
        {
            double x = (double)entry / KernelResolution;
            double sinc = x == 0 ? 1 : Math.Sin(Math.PI * x) / (Math.PI * x);
            double window = 0.42 + 0.5 * Math.Cos(Math.PI * x / KernelHalfWidth) + 0.08 * Math.Cos(2 * Math.PI * x / KernelHalfWidth);
            table[entry] = (float)(sinc * window);
        }
        return table;
    }
}

/// <summary>
/// One channel of stereo frames, taken apart from the other once so that its frames lie one after another: silent
/// before its first frame and after its last.
/// </summary>
internal readonly partial struct ChannelFrames : IFrameSource
{
    /// <summary>The channel's frames.</summary>
    private readonly short[] frames;

    private ChannelFrames(short[] frames) => this.frames = frames;

    /// <summary>Channel <paramref name="channel"/> (0 left, 1 right) of <paramref name="stereo"/>, interleaved left and right.</summary>
    internal static ChannelFrames Of(ReadOnlySpan<short> stereo, int channel)
    {
        var frames = new short[stereo.Length / 2];
        for (int frame = 0; frame < frames.Length; frame++)
            frames[frame] = stereo[frame * 2 + channel];
        return new ChannelFrames(frames);
    }

    /// <inheritdoc />
    public void Read(int first, Span<double> into)
    {
        for (int at = 0; at < into.Length; at++)
        {
            int index = first + at;
            into[at] = index < 0 || index >= frames.Length ? 0 : frames[index];
        }
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryHeld(int first, int count, out ReadOnlySpan<short> held)
    {
        if (first < 0 || first + count > frames.Length)
        {
            held = default;
            return false;
        }

        held = new ReadOnlySpan<short>(frames, first, count);
        return true;
    }
}
