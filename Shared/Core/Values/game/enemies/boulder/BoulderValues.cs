namespace Rebirth.Values;

/// <summary>What the data file of a boulder gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class BoulderValues : EnemyValues, IFollowsSpeedCurve
{
    /// <summary>The mark of the curve its speeds while bouncing rise to and stay at.</summary>
    public int FastestBouncingMark { get; set; } = 80;

    /// <summary>The mark of the curve its rebound from its first drop starts at.</summary>
    public int FirstReboundMark { get; set; } = 32;

    /// <summary>
    /// How far along the curve its speed across moves each update while it bounces, in 256ths of a mark.
    /// </summary>
    public int BouncingTravelStep { get; set; } = 32;

    /// <summary>
    /// How far along the curve its speed across moves each update while it rolls, in 256ths of a mark.
    /// </summary>
    public int RollingTravelStep { get; set; } = 64;

    /// <summary>The mark of the curve its speed across while rolling rises to and stays at.</summary>
    public int FastestRollingMark { get; set; } = 64;

    /// <summary>
    /// How far it reaches down for the ground while it rolls, in pixels, until it has found level ground.
    /// </summary>
    public int GroundReach { get; set; } = 2;

    /// <summary>The effect it leaves when it breaks, by the data file of its timeline.</summary>
    public string BreakEffect { get; set; } = "";

    /// <summary>The sound of it landing, by name.</summary>
    public string ImpactSound { get; set; } = "";

    /// <summary>The sound of it breaking, by name.</summary>
    public string BreakSound { get; set; } = "";

    /// <summary>The data file of the speed curve its speeds come from.</summary>
    [Rebirth.Json.JsonName("speed_curve")]
    public string SpeedCurveFile { get; set; } = "";
    /// <summary>The mark each later rebound starts at, one for each landing; after the last it rolls.</summary>
    public List<int> ReboundMarks { get; set; } = [];
}
