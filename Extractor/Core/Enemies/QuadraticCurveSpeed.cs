namespace SuperMetroid.Core.Enemies;

/// <summary>
/// The speed at one mark of the shared quadratic enemy speed curve, used in either direction (#2157): the speed toward
/// increasing coordinates, negated at use for the way back.
/// </summary>
/// <param name="Speed">The speed toward increasing coordinates, rightward or downward, in pixels per frame.</param>
/// <remarks>
/// Several jump and orbit calculations choose their place along the curve by summing a mark's coarse speed
/// (<c>CoarseRise</c>), the speed kept to a 256th of a pixel: Beetom's and the hoppers'
/// climbs, <see cref="QuadraticCurveClimb"/>, Puyo's hop estimate, and Ki-Hunter wing orbits.
/// </remarks>
public readonly partial record struct QuadraticCurveSpeed(SignedSixteenSixteen Speed)
{
}
