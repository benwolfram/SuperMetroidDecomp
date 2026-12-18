using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>
/// How a row is filtered for the file: by whichever of the five filters leaves the least sum of its bytes' sizes, each
/// taken as signed, the first of equals kept in the order None, Sub, Up, Average, Paeth. The five sums are taken in one
/// pass over the row, sixteen bytes at a time where the processor can, and only the filter chosen is then written; the
/// bytes are those each filter gives one byte at a time.
/// </summary>
public static partial class RgbaPng
{
    /// <summary>The bytes of a row the vector steps take at once.</summary>
    private const int VectorBytes = 16;

    /// <summary>
    /// The filter of the five that leaves <paramref name="here"/>, filtered against <paramref name="above"/>, with the
    /// least sum of its bytes' sizes taken as signed; the first of equals. A byte's neighbour to the left is the byte a
    /// pixel (<paramref name="channels"/> bytes) before it; left of the row's first pixel, and above-left of it, is zero.
    /// </summary>
    /// <param name="here">The row.</param>
    /// <param name="above">The row above, as long; zeros for the first row.</param>
    /// <param name="channels">The bytes of a pixel.</param>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    private static PngRowFilter BestFilter(ReadOnlySpan<byte> here, ReadOnlySpan<byte> above, int channels)
    {
        long none = 0, sub = 0, up = 0, average = 0, paeth = 0;
        int length = here.Length, first = Math.Min(channels, length), index = 0;
        for (; index < first; index++)
            Add(here[index], 0, above[index], 0, ref none, ref sub, ref up, ref average, ref paeth);

        if (Vector128.IsHardwareAccelerated && length - index >= VectorBytes)
        {
            Vector128<uint> noneSums = default, subSums = default, upSums = default, averageSums = default, paethSums = default;
            ref byte row = ref MemoryMarshal.GetReference(here);
            ref byte rowAbove = ref MemoryMarshal.GetReference(above);
            for (; index + VectorBytes <= length; index += VectorBytes)
            {
                (Vector128<short> h0, Vector128<short> h1) = Widened(ref row, index);
                (Vector128<short> a0, Vector128<short> a1) = Widened(ref row, index - channels);
                (Vector128<short> b0, Vector128<short> b1) = Widened(ref rowAbove, index);
                (Vector128<short> c0, Vector128<short> c1) = Widened(ref rowAbove, index - channels);
                noneSums += Summed(Size(h0) + Size(h1));
                subSums += Summed(Size(h0 - a0) + Size(h1 - a1));
                upSums += Summed(Size(h0 - b0) + Size(h1 - b1));
                averageSums += Summed(Size(h0 - Average(a0, b0)) + Size(h1 - Average(a1, b1)));
                paethSums += Summed(Size(h0 - Paeth(a0, b0, c0)) + Size(h1 - Paeth(a1, b1, c1)));
            }

            none += Vector128.Sum(noneSums);
            sub += Vector128.Sum(subSums);
            up += Vector128.Sum(upSums);
            average += Vector128.Sum(averageSums);
            paeth += Vector128.Sum(paethSums);
        }

        for (; index < length; index++)
            Add(here[index], here[index - channels], above[index], above[index - channels], ref none, ref sub, ref up, ref average, ref paeth);

        PngRowFilter best = PngRowFilter.None;
        long least = none;
        if (sub < least) (best, least) = (PngRowFilter.Sub, sub);
        if (up < least) (best, least) = (PngRowFilter.Up, up);
        if (average < least) (best, least) = (PngRowFilter.Average, average);
        if (paeth < least) best = PngRowFilter.Paeth;
        return best;

        static void Add(int value, int left, int up, int upLeft, ref long none, ref long sub, ref long up_, ref long average, ref long paeth)
        {
            none += Size(value);
            sub += Size(value - left);
            up_ += Size(value - up);
            average += Size(value - ((left + up) >> 1));
            paeth += Size(value - Paeth(left, up, upLeft));
        }
    }

    /// <summary>
    /// Writes <paramref name="here"/> filtered by <paramref name="filter"/> against <paramref name="above"/> into
    /// <paramref name="filtered"/>, as <see cref="BestFilter"/> takes the rows.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    private static void ApplyFilter(PngRowFilter filter, ReadOnlySpan<byte> here, ReadOnlySpan<byte> above, Span<byte> filtered, int channels)
    {
        int length = here.Length, first = Math.Min(channels, length), index = 0;
        for (; index < first; index++)
            filtered[index] = Filtered(filter, here[index], 0, above[index], 0);

        if (Vector128.IsHardwareAccelerated && length - index >= VectorBytes)
        {
            ref byte row = ref MemoryMarshal.GetReference(here);
            ref byte rowAbove = ref MemoryMarshal.GetReference(above);
            ref byte written = ref MemoryMarshal.GetReference(filtered);
            for (; index + VectorBytes <= length; index += VectorBytes)
            {
                (Vector128<short> h0, Vector128<short> h1) = Widened(ref row, index);
                (Vector128<short> a0, Vector128<short> a1) = Widened(ref row, index - channels);
                (Vector128<short> b0, Vector128<short> b1) = Widened(ref rowAbove, index);
                (Vector128<short> c0, Vector128<short> c1) = Widened(ref rowAbove, index - channels);
                (Vector128<short> low, Vector128<short> high) = filter switch
                {
                    PngRowFilter.None => (h0, h1),
                    PngRowFilter.Sub => (h0 - a0, h1 - a1),
                    PngRowFilter.Up => (h0 - b0, h1 - b1),
                    PngRowFilter.Average => (h0 - Average(a0, b0), h1 - Average(a1, b1)),
                    PngRowFilter.Paeth => (h0 - Paeth(a0, b0, c0), h1 - Paeth(a1, b1, c1)),
                    _ => throw new ArgumentOutOfRangeException(nameof(filter), filter, "No such PNG filter."),
                };
                Vector128<ushort> mask = Vector128.Create((ushort)0xFF);
                Vector128.Narrow(low.AsUInt16() & mask, high.AsUInt16() & mask).StoreUnsafe(ref written, (nuint)index);
            }
        }

        for (; index < length; index++)
            filtered[index] = Filtered(filter, here[index], here[index - channels], above[index], above[index - channels]);

        static byte Filtered(PngRowFilter filter, int value, int left, int up, int upLeft) => unchecked((byte)(value - filter switch
        {
            PngRowFilter.None => 0,
            PngRowFilter.Sub => left,
            PngRowFilter.Up => up,
            PngRowFilter.Average => (left + up) >> 1,
            PngRowFilter.Paeth => Paeth(left, up, upLeft),
            _ => throw new ArgumentOutOfRangeException(nameof(filter), filter, "No such PNG filter."),
        }));
    }

    /// <summary>The size of a filtered byte taken as signed: of <paramref name="difference"/>'s low byte, 0 through 128.</summary>
    private static int Size(int difference)
    {
        int value = difference & 0xFF;
        return value < 128 ? value : 256 - value;
    }

    /// <summary>The sixteen bytes at <paramref name="offset"/> from <paramref name="start"/>, each widened to a lane of its own.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static (Vector128<short> Low, Vector128<short> High) Widened(ref byte start, int offset)
    {
        (Vector128<ushort> low, Vector128<ushort> high) = Vector128.Widen(Vector128.LoadUnsafe(ref Unsafe.Add(ref start, offset)));
        return (low.AsInt16(), high.AsInt16());
    }

    /// <summary>Each lane's filtered byte's size taken as signed, as <see cref="Size(int)"/> gives it, from the lane's difference.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Vector128<short> Size(Vector128<short> difference)
    {
        Vector128<short> value = difference & Vector128.Create((short)0xFF);
        return Vector128.Min(value, Vector128.Create((short)256) - value);
    }

    /// <summary>The lanes of a sum of two sizes, each 0 through 256, added in pairs into four wider lanes.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Vector128<uint> Summed(Vector128<short> sizes)
    {
        (Vector128<uint> low, Vector128<uint> high) = Vector128.Widen(sizes.AsUInt16());
        return low + high;
    }

    /// <summary>The Average filter's prediction in each lane: the left and upper bytes' sum, halved down.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Vector128<short> Average(Vector128<short> left, Vector128<short> up) => Vector128.ShiftRightLogical(left + up, 1);

    /// <summary>The Paeth predictor in each lane, as <see cref="Paeth(int, int, int)"/> takes it.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Vector128<short> Paeth(Vector128<short> left, Vector128<short> up, Vector128<short> upLeft)
    {
        // With the estimate left + up - upLeft: its distance to left is that of up to upLeft, to up that of left to
        // upLeft, and to upLeft that of left + up to twice upLeft.
        Vector128<short> toLeft = Vector128.Abs(up - upLeft), toUp = Vector128.Abs(left - upLeft), toUpLeft = Vector128.Abs(left + up - upLeft - upLeft);
        Vector128<short> takesLeft = Vector128.LessThanOrEqual(toLeft, toUp) & Vector128.LessThanOrEqual(toLeft, toUpLeft);
        Vector128<short> takesUp = Vector128.LessThanOrEqual(toUp, toUpLeft);
        return Vector128.ConditionalSelect(takesLeft, left, Vector128.ConditionalSelect(takesUp, up, upLeft));
    }
}
