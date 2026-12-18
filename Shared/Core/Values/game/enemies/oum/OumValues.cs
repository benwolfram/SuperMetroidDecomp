namespace Rebirth.Values;

/// <summary>What the data file of an oum gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class OumValues : EnemyValues, IFollowsSpeedCurve
{
    /// <summary>How near across Samus must be, in pixels, to set it rolling, and to push or be pushed by it.</summary>
    public int PushingReachAcross { get; set; } = 24;

    /// <summary>How near Samus's height must be to its own, in pixels, to push or be pushed by it.</summary>
    public int PushingReachDown { get; set; } = 32;

    /// <summary>How near across Samus must be, in pixels, for it to lunge.</summary>
    public int AttackReach { get; set; } = 32;

    /// <summary>How many updates pass between its lunges at least.</summary>
    public int AttackCooldown { get; set; } = 129;

    /// <summary>How many times it bounces before it lies still.</summary>
    public int SettlingBounces { get; set; } = 3;

    /// <summary>How far along the curve a bounce moves each update, in 256ths of a mark.</summary>
    public int BounceStep { get; set; } = 384;

    /// <summary>The mark of the curve its fall speeds up to and stays at.</summary>
    public int FastestFallMark { get; set; } = 64;

    /// <summary>How many marks of the curve each landing takes off its bounce.</summary>
    public int ImpactLossMarks { get; set; } = 16;

    /// <summary>How far it rolls each update, in pixels.</summary>
    public int RollSpeed { get; set; } = 1;

    /// <summary>How much further ahead, in pixels, it feels for a wall while it rolls toward Samus near it.</summary>
    public int PushReach { get; set; } = 16;

    /// <summary>How far its touch shoves Samus aside, in pixels.</summary>
    public int ShoveDistance { get; set; } = 4;

    /// <summary>The data file of the speed curve its bounces follow.</summary>
    [Rebirth.Json.JsonName("speed_curve")]
    public string SpeedCurveFile { get; set; } = "";
    /// <summary>The poses of its colliders, each by its name.</summary>
    public Dictionary<string, OumPoseData> Poses { get; set; } = [];
}
