namespace SuperMetroid.Core.Spatial;

/// <summary>A signed 8.8 fixed-point velocity: eight whole bits and eight fraction bits, kept exactly.</summary>
public readonly partial record struct SignedEightEight : IComparable<SignedEightEight>, System.Numerics.IUnaryNegationOperators<SignedEightEight, SignedEightEight>
{
    /// <summary>The value whose sixteen-bit two's-complement form is <paramref name="rawValue"/>, 0 through 65535.</summary>
    /// <param name="rawValue">The unchanged two's-complement form, eight whole and eight fractional bits.</param>
    public SignedEightEight(int rawValue) => RawValue = checked((ushort)rawValue);

    /// <summary>The unchanged two's-complement form, eight whole and eight fractional bits.</summary>
    internal ushort RawValue { get; init; }

    /// <summary>No velocity at all.</summary>
    public static SignedEightEight Zero => default;

    /// <summary>
    /// A speed of <paramref name="twoHundredFiftySixths"/> 256ths of a pixel an update, -32768 through 32767: the precision
    /// the game's speeds and accelerations are authored in.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The speed lies outside the type's range.</exception>
    public static SignedEightEight FromTwoHundredFiftySixthsOfPixel(int twoHundredFiftySixths) =>
        new(unchecked((ushort)Ensure.BetweenInclusive(short.MinValue, short.MaxValue, twoHundredFiftySixths)));

    /// <summary>
    /// A speed of <paramref name="numerator"/> <paramref name="denominator"/>ths of a pixel an update (#2555), the denominator
    /// a power of two from 1 through 256 so the fraction is kept exactly: three eighths of a pixel, a pixel and a half.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The denominator is no power of two from 1 through 256, or the speed lies outside the type's range.
    /// </exception>
    public static SignedEightEight FromPixelFraction(int numerator, int denominator) =>
        FromTwoHundredFiftySixthsOfPixel(PowerOfTwoFraction.InFinestUnits(numerator, denominator, FractionsPerPixel));

    /// <summary>The fractions of a pixel the speed counts: 256 to the pixel.</summary>
    private const int FractionsPerPixel = 256;

    /// <summary>The speed in pixels an update, its fraction kept exactly: the amount an extracted file states (#2555).</summary>
    public decimal Pixels => InTwoHundredFiftySixthsOfPixel / (decimal)FractionsPerPixel;

    /// <summary>A speed of <paramref name="pixels"/> whole pixels an update, -128 through 127, with no fraction.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The speed lies outside the type's range.</exception>
    public static SignedEightEight FromPixels(int pixels) => FromParts(pixels, 0);

    /// <summary>The speed in 256ths of a pixel an update, negative toward decreasing coordinates.</summary>
    public int InTwoHundredFiftySixthsOfPixel => unchecked((short)RawValue);

    /// <summary>
    /// The value a raw computation lands on: a sum or difference of 8.8 values, in 1/256 units, wraps at sixteen bits,
    /// so a velocity stepped past the largest positive value continues from the most negative one and the reverse,
    /// as the game's velocity arithmetic does.
    /// </summary>
    /// <param name="rawValue">The computed raw value, in 1/256 units, which may lie outside sixteen bits.</param>
    public static SignedEightEight Wrapped(int rawValue) => new(unchecked((ushort)rawValue));

    /// <summary>The fraction's eight bits, 0 through 255 256ths of a pixel.</summary>
    public int FractionSubpixels => RawValue & byte.MaxValue;

    /// <summary>The velocity's whole pixels, its fraction dropped toward negative infinity.</summary>
    public int WholePixels => InTwoHundredFiftySixthsOfPixel >> 8;

    /// <summary>
    /// A velocity changed by an acceleration, as the game's velocity arithmetic adds them: a sum past the largest
    /// positive value continues from the most negative one and the reverse (<see cref="Wrapped"/>).
    /// </summary>
    public static SignedEightEight operator +(SignedEightEight velocity, SignedEightEight acceleration) =>
        Wrapped(velocity.RawValue + acceleration.RawValue);

    /// <summary>The velocity reversed; the most negative value has no reversal within the type's range and fails.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The value is the most negative one.</exception>
    public static SignedEightEight operator -(SignedEightEight value) =>
        FromTwoHundredFiftySixthsOfPixel(-value.InTwoHundredFiftySixthsOfPixel);

    /// <summary>Whether the velocity is no movement at all.</summary>
    public bool IsZero => RawValue == 0;

    /// <summary>The velocity of <paramref name="wholePixels"/> pixels, -128 through 127, and <paramref name="fraction"/> 256ths, 0 through 255, an update.</summary>
    public static SignedEightEight FromParts(int wholePixels, int fraction) =>
        FromTwoHundredFiftySixthsOfPixel(Ensure.BetweenInclusive(sbyte.MinValue, sbyte.MaxValue, wholePixels) * 256 + Ensure.BetweenInclusive(0, byte.MaxValue, fraction));

    /// <summary>Orders velocities by their signed value.</summary>
    public int CompareTo(SignedEightEight other) => InTwoHundredFiftySixthsOfPixel.CompareTo(other.InTwoHundredFiftySixthsOfPixel);
}
