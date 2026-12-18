namespace Rebirth.Values;

/// <summary>What the data file of a hopper gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class HopperValues : EnemyValues, IFollowsSpeedCurve
{
    /// <summary>The data file of the speed curve its hops follow.</summary>
    [Rebirth.Json.JsonName("speed_curve")]
    public string SpeedCurveFile { get; set; } = "";

    /// <summary>How far it travels across each update of a hop, in pixels.</summary>
    public int AcrossSpeed { get; set; } = 3;

    /// <summary>How far from its surface a small hop carries it, in pixels.</summary>
    public int SmallHopHeight { get; set; } = 16;

    /// <summary>How far along the curve a small hop moves each update, in 256ths of a mark.</summary>
    public int SmallHopStep { get; set; } = 768;

    /// <summary>How far from its surface a big hop carries it, in pixels.</summary>
    public int BigHopHeight { get; set; } = 48;

    /// <summary>How far along the curve a big hop moves each update, in 256ths of a mark.</summary>
    public int BigHopStep { get; set; } = 1024;

    /// <summary>The furthest place along the curve its fall back reaches, in marks.</summary>
    public int FastestMark { get; set; } = 64;
}
