namespace SuperMetroid.Core.Rooms.Doors;

/// <summary>
/// How far a door transition pushes Samus on each step of the door-opening scroll: a door's own speed, or the game's
/// default for the door's axis.
/// </summary>
public readonly partial record struct DoorSamusSpeed
{
    /// <summary>The door's own speed, or <see langword="null"/> for the axis default.</summary>
    private readonly SignedEightEight? _perStep;

    /// <summary>Keeps <paramref name="perStep"/>.</summary>
    private DoorSamusSpeed(SignedEightEight? perStep) => _perStep = perStep;

    /// <summary>The game's default push for the door's axis; most doors use it.</summary>
    public static DoorSamusSpeed AxisDefault { get; } = new(null);

    /// <summary>No push: Samus keeps her position through the scroll, as elevator doors leave her.</summary>
    public static DoorSamusSpeed None { get; } = new(SignedEightEight.Zero);

    /// <summary>
    /// A door's own push of <paramref name="wholePixels"/> and <paramref name="numerator"/>/<paramref name="denominator"/>
    /// of a pixel per step (#2356): a forward push, so it is not negative.
    /// </summary>
    /// <param name="wholePixels">The push's whole pixels forward.</param>
    /// <param name="numerator">The parts of a pixel past the whole pixels, less than
    /// <paramref name="denominator"/>.</param>
    /// <param name="denominator">The parts of a pixel the push's fraction counts, a fraction the push's speed can hold
    /// (<see cref="SignedSixteenSixteen"/>).</param>
    /// <exception cref="ArgumentOutOfRangeException">A part of the push lies outside its range.</exception>
    public static DoorSamusSpeed PixelsPerStep(int wholePixels, int numerator = 0, int denominator = 1) =>
        new(Pixels(wholePixels, numerator, denominator));

    /// <summary>A forward speed of <paramref name="wholePixels"/> and <paramref name="numerator"/>/<paramref name="denominator"/> of a pixel.</summary>
    /// <exception cref="ArgumentOutOfRangeException">A part of the speed lies outside its range.</exception>
    private static SignedEightEight Pixels(int wholePixels, int numerator, int denominator) =>
        SignedEightEight.FromPixels(Ensure.AtLeastZero(wholePixels)) +
        SignedEightEight.FromPixelFraction(Ensure.BetweenInclusive(0, denominator - 1, numerator), denominator);
}
