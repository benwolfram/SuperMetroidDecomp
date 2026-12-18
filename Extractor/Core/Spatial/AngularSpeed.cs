namespace SuperMetroid.Core.Spatial;

/// <summary>
/// How far, and which way, an angle turns each update (#2042): whole steps of the turn with a fraction of a step,
/// positive toward increasing angles and negative toward decreasing ones. Unlike a <see cref="RotationAngle"/>
/// it does not wrap at a full turn, so a speed toward decreasing angles reads as negative steps: its whole steps round
/// toward decreasing angles, as an enemy that steps its angle by a speed's whole steps reads them, with the fraction
/// carrying beneath them from update to update. Its fraction is a rotation angle's, so a speed turns a rotation angle
/// exactly. The same measure serves the change a turning speed takes each update.
/// </summary>
public readonly partial record struct AngularSpeed : IComparable<AngularSpeed>, System.Numerics.IUnaryNegationOperators<AngularSpeed, AngularSpeed>
{
    /// <summary>Number of fractions in one step.</summary>
    private const int FractionsPerStep = 256;

    /// <summary>The most whole steps a speed turns an update either way: half a turn.</summary>
    private const int MostWholeSteps = RotationAngle.StepsPerTurn / 2;

    /// <summary>The speed of <paramref name="fractionsOfStep"/> fractions of a step an update, within half a turn
    /// either way.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The speed turns half a turn or more an update.</exception>
    internal AngularSpeed(int fractionsOfStep) =>
        FractionsOfStep = Ensure.BetweenInclusive(-MostWholeSteps * FractionsPerStep, MostWholeSteps * FractionsPerStep - 1, fractionsOfStep);

    /// <summary>The speed in fractions of a step an update: negative toward decreasing angles.</summary>
    public int FractionsOfStep { get; }

    /// <summary>A speed of <paramref name="steps"/> whole steps an update, -128 through 127, with no fraction.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The speed turns half a turn or more an update.</exception>
    public static AngularSpeed FromSteps(int steps) =>
        new(Ensure.BetweenInclusive(-MostWholeSteps, MostWholeSteps - 1, steps) * FractionsPerStep);

    /// <summary>
    /// A speed of <paramref name="numerator"/> <paramref name="denominator"/>ths of a step an update (#2555), the denominator
    /// a power of two from 1 through 256 so the fraction is kept exactly: a step and a half an update, or a quarter step.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The denominator is no power of two from 1 through 256, or the speed turns half a turn or more an update.
    /// </exception>
    public static AngularSpeed FromStepFraction(int numerator, int denominator) =>
        new(PowerOfTwoFraction.InFinestUnits(numerator, denominator, FractionsPerStep));

    /// <summary>
    /// The speed's whole steps, rounded toward decreasing angles: a speed of a fraction of a step toward decreasing
    /// angles reads minus one step, as an angle stepped by whole steps turns.
    /// </summary>
    public int WholeSteps
    {
        get
        {
            int whole = Math.DivRem(FractionsOfStep, FractionsPerStep, out int remainder);
            return remainder < 0 ? whole - 1 : whole;
        }
    }

    /// <summary>
    /// The speed split into <paramref name="parts"/> equal shares: one share, rounded toward no turning to a whole 256th
    /// of a step.
    /// </summary>
    /// <param name="parts">The number of equal shares, at least one.</param>
    public AngularSpeed DividedBy(int parts) => new(FractionsOfStep / Ensure.BetweenInclusive(1, int.MaxValue, parts));

    /// <summary>The same speed turning the other way.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The speed is the most negative one, which has no reversal within the range.</exception>
    public static AngularSpeed operator -(AngularSpeed speed) => new(-speed.FractionsOfStep);

    /// <inheritdoc />
    public int CompareTo(AngularSpeed other) => FractionsOfStep.CompareTo(other.FractionsOfStep);

    /// <inheritdoc />
    public override string ToString() => $"{FractionsOfStep}/256 step per update";
}
