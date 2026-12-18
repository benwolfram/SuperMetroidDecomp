namespace Rebirth.Values;

/// <summary>What the data file of a fly gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class FlyValues : EnemyValues
{
    /// <summary>How near across Samus must come, in pixels, for it to dive.</summary>
    public int Reach { get; set; } = 112;

    /// <summary>How far round its wheeling it turns each update, in 256ths of a turn.</summary>
    public int WheelStep { get; set; } = 16;

    /// <summary>How many updates after a dive before it may dive again.</summary>
    public int RestUpdates { get; set; } = 24;

    /// <summary>The most speed across of a dive, in pixels.</summary>
    public int DiveAcrossSpeed { get; set; } = 2;

    /// <summary>The most speed up or down of a dive, in pixels.</summary>
    public int DiveDownSpeed { get; set; } = 4;
}
