namespace SuperMetroid.Core.Spatial;

/// <summary>
/// A rotation angle that wraps at a full turn, measured in steps of a 256th of a turn, each with a 256th-of-a-step
/// fraction. Callers speak in angles: the named turns, angle arithmetic and comparison, the sector a heading lies in, and
/// the trigonometry angle (<see cref="ToTrigonometryAngle"/>) the sine and cosine lookups read, the angle's whole steps. Keeping
/// the fraction lets grapple and neck motion turn at sub-step precision while whole-step callers share the same turns.
/// </summary>
public readonly partial record struct RotationAngle : IComparable<RotationAngle>, System.Numerics.IUnaryNegationOperators<RotationAngle, RotationAngle>
{
    /// <summary>Number of whole steps in one complete turn.</summary>
    public const int StepsPerTurn = 256;

    /// <summary>Number of fractions in one step.</summary>
    internal const int FractionsPerStep = 256;

    /// <summary>Holds the angle in 256ths of a step, 0 through 65535: whole steps and their fraction.</summary>
    internal RotationAngle(ushort rawValue) => RawValue = rawValue;

    /// <summary>The angle in 256ths of a step, 0 through 65535; a full turn wraps to zero.</summary>
    internal ushort RawValue { get; }

    /// <summary>The whole steps of the angle, 0 through 255.</summary>
    private int Steps => RawValue / FractionsPerStep;

    /// <summary>The angle as the trigonometry angle the sine and cosine lookups read: its whole steps.</summary>
    public TrigonometryAngle ToTrigonometryAngle() => new(Steps);

    /// <summary>The whole step the angle lies in: the angle with its fraction dropped.</summary>
    public RotationAngle WholeStep => FromSteps(Steps);

    /// <summary>Zero turns: the sine wave's zero angle.</summary>
    public static RotationAngle Zero { get; } = FromSteps(0);

    /// <summary>One quarter turn on from <see cref="Zero"/>: where the sine wave peaks.</summary>
    public static RotationAngle QuarterTurn { get; } = FromSteps(StepsPerTurn / 4);

    /// <summary>One half turn on from <see cref="Zero"/>: the opposite direction.</summary>
    public static RotationAngle HalfTurn { get; } = FromSteps(StepsPerTurn / 2);

    /// <summary>Three quarters of a turn on from <see cref="Zero"/>: where the sine wave is lowest.</summary>
    public static RotationAngle ThreeQuarterTurn { get; } = FromSteps(3 * StepsPerTurn / 4);

    /// <summary>The angle of <paramref name="steps"/> whole steps, 0 through 255, with no fraction.</summary>
    public static RotationAngle FromSteps(int steps) => FromSteps(steps, 0);

    /// <summary>The angle of <paramref name="steps"/> whole steps and <paramref name="fraction"/> 256ths of a step, each 0 through 255.</summary>
    internal static RotationAngle FromSteps(int steps, int fraction) =>
        new(checked((ushort)(Ensure.BetweenInclusive(0, StepsPerTurn - 1, steps) * FractionsPerStep +
            Ensure.BetweenInclusive(0, FractionsPerStep - 1, fraction))));

    /// <summary>
    /// The angle <paramref name="numerator"/> <paramref name="denominator"/>ths of a step round from zero (#2555), the
    /// denominator a power of two from 1 through 256 so the fraction is kept exactly: an eighth of a step, a step and a half.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The denominator is no power of two from 1 through 256, or the angle lies outside one turn.
    /// </exception>
    public static RotationAngle FromStepFraction(int numerator, int denominator) =>
        new(checked((ushort)Ensure.BetweenInclusive(0, StepsPerTurn * FractionsPerStep - 1,
            PowerOfTwoFraction.InFinestUnits(numerator, denominator, FractionsPerStep))));

    /// <summary>The angle a computation in 256ths of a step lands on: past a full turn, or below zero, it continues around the circle.</summary>
    public static RotationAngle NormalizeRaw(int rawValue) => new(unchecked((ushort)rawValue));

    /// <summary>Turns the angle by <paramref name="delta"/> 256ths of a step, continuing around the circle.</summary>
    internal RotationAngle AddRaw(int delta) => NormalizeRaw(RawValue + delta);

    /// <summary>Turns the angle by <paramref name="steps"/> whole steps, keeping its fraction, continuing around the circle.</summary>
    public RotationAngle TurnedBySteps(int steps) => AddRaw(steps * FractionsPerStep);

    /// <summary>
    /// The turn from <paramref name="origin"/> to this angle the shorter way round, in 256ths of a step, -32768 through
    /// 32767: negative when this angle lies behind the origin, as a heading compares itself with its target.
    /// </summary>
    public int TurnFrom(RotationAngle origin) => CoordinateAxis.Difference(RawValue, origin.RawValue);

    /// <summary>
    /// Which of <paramref name="sectors"/> equal arcs of the turn, numbered from zero at <see cref="Zero"/>, holds the
    /// angle's whole step (#1461): for a power of two, the step's top bits, which a pose or heading choice reads.
    /// </summary>
    /// <param name="sectors">The number of arcs the turn divides into, 1 through <see cref="StepsPerTurn"/>.</param>
    public int Sector(int sectors) =>
        Steps * Ensure.BetweenInclusive(1, StepsPerTurn, sectors) / StepsPerTurn;

    /// <summary>The angle turned back by <paramref name="turn"/>, continuing around the circle below zero.</summary>
    public static RotationAngle operator -(RotationAngle angle, RotationAngle turn) => angle.AddRaw(-turn.RawValue);

    /// <summary>The turn <paramref name="turn"/> taken the other way round the circle (#2563).</summary>
    public static RotationAngle operator -(RotationAngle turn) => Zero - turn;

    /// <summary>Whether <paramref name="left"/> lies earlier in the turn from <see cref="Zero"/> than <paramref name="right"/>.</summary>
    public static bool operator <(RotationAngle left, RotationAngle right) => left.CompareTo(right) < 0;

    /// <summary>Whether <paramref name="left"/> lies later in the turn from <see cref="Zero"/> than <paramref name="right"/>.</summary>
    public static bool operator >(RotationAngle left, RotationAngle right) => left.CompareTo(right) > 0;

    /// <summary>Whether <paramref name="left"/> lies no later in the turn from <see cref="Zero"/> than <paramref name="right"/>.</summary>
    public static bool operator <=(RotationAngle left, RotationAngle right) => left.CompareTo(right) <= 0;

    /// <summary>Whether <paramref name="left"/> lies no earlier in the turn from <see cref="Zero"/> than <paramref name="right"/>.</summary>
    public static bool operator >=(RotationAngle left, RotationAngle right) => left.CompareTo(right) >= 0;

    /// <inheritdoc />
    public int CompareTo(RotationAngle other) => RawValue.CompareTo(other.RawValue);

    /// <inheritdoc />
    public override string ToString() => $"{RawValue}/65536 turn";
}
