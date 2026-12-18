namespace SuperMetroid.Core.Enemies.Nuclear;

/// <summary>
/// An angle along a Nuclear Waffle's sweep (#2042): steps of the turn with a fraction of a step, counted on
/// past a full turn rather than wrapping. A sweep runs over the top of the orbit from just short of a full turn into
/// the next turn, and its links trail the head, so the angles a sweep compares
/// span more than one turn: an angle and the same direction a turn later stand at different places along the sweep and
/// clamp differently, which a <see cref="RotationAngle"/> that wraps at a full turn cannot tell apart. Only the orbit
/// reads the direction within the turn (<c>ToRotationAngle</c>).
/// </summary>
public readonly partial record struct NuclearWaffleSweepAngle : IComparable<NuclearWaffleSweepAngle>
{
    /// <summary>Number of fractions in one step.</summary>
    private const int FractionsPerStep = 256;

    /// <summary>The angle <paramref name="fractionsOfStep"/> fractions of a step on from zero.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The angle lies below zero.</exception>
    private NuclearWaffleSweepAngle(int fractionsOfStep) =>
        FractionsOfStep = Ensure.AtLeastZero(fractionsOfStep);

    /// <summary>The angle in fractions of a step from zero, counted on past each full turn.</summary>
    internal int FractionsOfStep { get; }

    /// <summary>The angle <paramref name="steps"/> whole steps on from zero, counted on past each full turn, with no fraction.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The angle lies below zero.</exception>
    public static NuclearWaffleSweepAngle FromSteps(int steps) =>
        new(Ensure.AtLeastZero(steps) * FractionsPerStep);

    /// <summary>The angle turned by <paramref name="steps"/> whole steps, back when negative, keeping its fraction.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The turned angle lies below zero.</exception>
    public NuclearWaffleSweepAngle TurnedBySteps(int steps) => new(FractionsOfStep + steps * FractionsPerStep);

    /// <inheritdoc />
    public int CompareTo(NuclearWaffleSweepAngle other) => FractionsOfStep.CompareTo(other.FractionsOfStep);

    /// <inheritdoc />
    public override string ToString() => $"{FractionsOfStep}/256 step";
}
