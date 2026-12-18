namespace SuperMetroid.Core.Earthquakes;

/// <summary>
/// One earthquake's look: how strongly and which way it throws the room, and what it shakes. A producer starts the
/// room's earthquake with one (the room's earthquake); its displacement comes from
/// <c>EarthquakeShakeDefinitions</c>.
/// </summary>
/// <param name="Strength">How far the shake throws what it shakes.</param>
/// <param name="Direction">Which way the shake throws what it shakes.</param>
/// <param name="Reach">What the shake shakes.</param>
public readonly partial record struct EarthquakeShake(EarthquakeStrength Strength, EarthquakeDirection Direction, EarthquakeReach Reach)
{
}
