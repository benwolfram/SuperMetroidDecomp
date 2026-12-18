namespace SuperMetroid.Core.Spatial;

/// <summary>
/// An unsigned 16.16 fixed-point speed kept as its two halves: a whole part and a fraction, each 0 through 65535. It is how
/// fast something moves, never which way: a velocity type gives a speed its direction (Samus's vertical velocity,
/// <see cref="Samus.Movement.SamusVerticalVelocity"/>, and her running speed taken toward her side), and how a speed slowed
/// past zero reads is <c>SamusSpeedMagnitude</c>'s.
/// </summary>
public readonly partial record struct UnsignedSixteenSixteen
{
    /// <summary>Holds the two parts, each checked to lie in 0 through 65535.</summary>
    public UnsignedSixteenSixteen(int whole, int fraction)
    {
        Whole = Ensure.BetweenInclusive(0, ushort.MaxValue, whole);
        Fraction = Ensure.BetweenInclusive(0, ushort.MaxValue, fraction);
    }

    /// <summary>The whole part, 0 through 65535.</summary>
    public int Whole { get; }

    /// <summary>The fraction, 0 through 65535.</summary>
    public int Fraction { get; }

    /// <summary>Both parts as one unsigned 32-bit value, the whole part high.</summary>
    public uint RawValue => ((uint)Whole << 16) | (uint)Fraction;

    /// <summary>Splits an unsigned 32-bit value into its whole part and fraction.</summary>
    public static UnsignedSixteenSixteen FromRaw(uint rawValue) =>
        new(unchecked((ushort)(rawValue >> 16)), unchecked((ushort)rawValue));

    /// <summary>No speed or distance at all.</summary>
    public static UnsignedSixteenSixteen Zero => default;

    /// <summary>A distance of <paramref name="wholePixels"/> whole pixels and no fraction, 0 through 65535.</summary>
    public static UnsignedSixteenSixteen FromWholePixels(int wholePixels) => new(wholePixels, 0);

    /// <summary>
    /// A speed of <paramref name="numerator"/> <paramref name="denominator"/>ths of a pixel (#2539), the denominator a power
    /// of two from 1 through 65536 so the fraction is kept exactly, as <see cref="SignedSixteenSixteen.FromPixelFraction"/>
    /// reads a displacement.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The numerator is negative, or the denominator is no power of two from 1 through 65536.
    /// </exception>
    /// <exception cref="OverflowException">The speed lies outside the type's range.</exception>
    public static UnsignedSixteenSixteen FromPixelFraction(int numerator, int denominator) =>
        FromRaw((uint)PowerOfTwoFraction.InFinestUnits(Ensure.AtLeastZero(numerator), denominator, FractionsPerPixel));

    /// <summary>The fractions of a pixel the speed counts: 65536 to the pixel.</summary>
    private const int FractionsPerPixel = 65536;

    /// <summary>Whether this speed is slower than <paramref name="other"/>, comparing whole pixels and fraction together.</summary>
    public bool IsSlowerThan(UnsignedSixteenSixteen other) => RawValue < other.RawValue;

    /// <summary>
    /// Adds two values: a fraction sum that passes a whole moves the whole part by one, and the whole part wraps at its
    /// sixteen bits.
    /// </summary>
    public static UnsignedSixteenSixteen operator +(UnsignedSixteenSixteen left, UnsignedSixteenSixteen right) =>
        FromRaw(unchecked(left.RawValue + right.RawValue));
}
