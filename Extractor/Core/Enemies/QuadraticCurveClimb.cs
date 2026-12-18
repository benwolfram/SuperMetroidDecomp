namespace SuperMetroid.Core.Enemies;

/// <summary>
/// How a climb that accelerates along the shared quadratic speed curve is planned (#2026, #2065): the height it climbs and
/// how far it steps along the curve each pass, which fix the place it starts its climb from (<c>StartPlace</c>).
/// The Beetom's leaps, the hoppers' hops and the Ki-Hunter's detached wings plan their climbs this way.
/// </summary>
/// <param name="Height">How high the climb rises, none or more: 16 to 64 pixels for the climbs the game plans.</param>
/// <param name="StepPerPass">How far along the curve each pass of the search steps.</param>
internal readonly partial record struct QuadraticCurveClimb(SignedSixteenSixteen Height, QuadraticSpeedCurvePlace StepPerPass)
{
}
