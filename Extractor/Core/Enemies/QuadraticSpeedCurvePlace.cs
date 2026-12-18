namespace SuperMetroid.Core.Enemies;

/// <summary>
/// A place along the shared quadratic speed curve (<c>QuadraticSpeedCurve</c>), counted in 256ths of a mark: its
/// whole marks select the mark whose speed applies, and its fraction carries a slower climb or fall toward the next mark.
/// The enemies that accelerate along the curve (the boulders, the Ki-Hunter's detached wing, the large Maridia snail,
/// Botwoon's falling head, the Puyo, and the whole-mark movers: the Beetom's, Choot's and hoppers' hops, the platforms,
/// the yellow Pipe Bug's arc, the Polyp's rock and the Yapping Maw's curl) step such a place each update instead of a
/// speed; a step is a place's difference in the same 256ths. Places only grow, shrink and compare; nothing wraps, because
/// each mover caps or floors its place well inside the curve, and a place past the curve's last mark or before its start
/// fails when its speed is read.
/// </summary>
public readonly partial record struct QuadraticSpeedCurvePlace : IComparable<QuadraticSpeedCurvePlace>
{
    /// <summary>The 256ths in a mark, as a power of two.</summary>
    private const int TwoHundredFiftySixthsPerMarkExponent = 8;

    /// <summary>The 256ths in a mark.</summary>
    private const int TwoHundredFiftySixthsPerMark = 1 << TwoHundredFiftySixthsPerMarkExponent;

    /// <summary>Keeps the place's reading in 256ths of a mark.</summary>
    private QuadraticSpeedCurvePlace(int twoHundredFiftySixthsOfMark) => InTwoHundredFiftySixthsOfMark = twoHundredFiftySixthsOfMark;

    /// <summary>The place in 256ths of a mark, below zero only for a mover that keeps a place it took before the start.</summary>
    public int InTwoHundredFiftySixthsOfMark { get; }

    /// <summary>The curve's start, its first mark with no fraction: the place an accelerating mover starts from.</summary>
    public static QuadraticSpeedCurvePlace Start => default;

    /// <summary>The place <paramref name="marks"/> whole marks along the curve, or the step of that many marks.</summary>
    public static QuadraticSpeedCurvePlace FromMarks(int marks) => new(checked(marks * TwoHundredFiftySixthsPerMark));

    /// <summary>
    /// The place <paramref name="numerator"/> <paramref name="denominator"/>ths of a mark along the curve, or the step of that
    /// much (#2555), the denominator a power of two from 1 through 256: a mark and a half, or three quarters of a mark.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The denominator is no power of two from 1 through 256.</exception>
    public static QuadraticSpeedCurvePlace FromMarkFraction(int numerator, int denominator) =>
        new(PowerOfTwoFraction.InFinestUnits(numerator, denominator, TwoHundredFiftySixthsPerMark));

    /// <summary>The whole marks of the place, its fraction dropped toward negative infinity.</summary>
    public int WholeMarks => InTwoHundredFiftySixthsOfMark >> TwoHundredFiftySixthsPerMarkExponent;

    /// <summary>Orders places by how far along the curve they lie.</summary>
    public int CompareTo(QuadraticSpeedCurvePlace other) => InTwoHundredFiftySixthsOfMark.CompareTo(other.InTwoHundredFiftySixthsOfMark);
}
