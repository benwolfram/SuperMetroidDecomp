namespace Rebirth.Values;

/// <summary>What the data file of a nuclear waffle gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class NuclearWaffleValues : EnemyValues
{
    /// <summary>
    /// The middle of its sweep, in angle steps: straight up, a turn on so that the sweep never passes nothing.
    /// </summary>
    public int SweepMiddle { get; set; } = 320;

    /// <summary>How far to either side of its middle the sweep reaches, in angle steps.</summary>
    public int SweepReach { get; set; } = 80;

    /// <summary>
    /// How far to either side of its middle the lava's surface is, in angle steps, where it splashes.
    /// </summary>
    public int SurfaceReach { get; set; } = 64;

    /// <summary>
    /// How far behind one another its burning links follow, in angle steps; the others lie halfway between.
    /// </summary>
    public int LinkSpacing { get; set; } = 24;

    /// <summary>
    /// The effect of the lava splashing where a part of it breaks the surface, by the data file of its timeline.
    /// </summary>
    public string SplashEffect { get; set; } = "";

    /// <summary>The effect thrown up to the left as it breaks the surface.</summary>
    public string LeftBurstEffect { get; set; } = "";

    /// <summary>The effect thrown up to the right as it breaks the surface.</summary>
    public string RightBurstEffect { get; set; } = "";

    /// <summary>The sound of it breaking the surface on its way out, by name.</summary>
    public string SurfaceSound { get; set; } = "";
}
