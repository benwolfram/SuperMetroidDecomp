namespace Rebirth.Values;

/// <summary>What the data file of a puyo gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class PuyoValues : EnemyValues, IFollowsSpeedCurve
{
    /// <summary>The data file of the speed curve its hops follow.</summary>
    [Rebirth.Json.JsonName("speed_curve")]
    public string SpeedCurveFile { get; set; } = "";
    /// <summary>The kinds of hop it makes, each by its name.</summary>
    public Dictionary<string, PuyoHopData> Hops { get; set; } = [];
}
