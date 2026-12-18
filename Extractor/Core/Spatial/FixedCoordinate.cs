namespace SuperMetroid.Core.Spatial;

/// <summary>One axis of a 16.16 fixed-point position: the whole pixel and its fraction, each wrapping at sixteen bits.</summary>
public readonly partial record struct FixedCoordinate
{
    /// <summary>The position at <paramref name="whole"/> pixels and <paramref name="fraction"/> 65536ths, each 0 through 65535.</summary>
    /// <param name="whole">The whole pixel, 0 through 65535; the coordinate range wraps past either end.</param>
    /// <param name="fraction">The fraction of a pixel, in 65536ths.</param>
    public FixedCoordinate(int whole, int fraction)
    {
        Whole = checked((ushort)whole);
        Fraction = checked((ushort)fraction);
    }

    /// <summary>The whole pixel, 0 through 65535; the coordinate range wraps past either end.</summary>
    public ushort Whole { get; init; }

    /// <summary>The fraction of a pixel, in 65536ths, 0 through <c>LastFraction</c>.</summary>
    public ushort Fraction { get; init; }

    /// <summary>The position <paramref name="subpixels"/> 65536ths of a pixel from the origin, around the wrapping coordinate range.</summary>
    private static FixedCoordinate FromSubpixels(uint subpixels) =>
        new(unchecked((ushort)(subpixels >> 16)), unchecked((ushort)subpixels));

    /// <summary>The position counted in 65536ths of a pixel from the origin: the whole pixel times 65536 plus the fraction.</summary>
    private uint Subpixels => ((uint)Whole << 16) | Fraction;

    /// <summary>
    /// This position moved by <paramref name="displacement"/>: the fraction carries into the whole pixel, and the whole
    /// pixel wraps around the coordinate range in either direction, so a mover pushed past either edge reappears at the
    /// other, exactly as the game's 16.16 movers place it.
    /// </summary>
    public FixedCoordinate MovedBy(SignedSixteenSixteen displacement) =>
        FromSubpixels(unchecked(Subpixels + (uint)displacement.RawValue));
}
