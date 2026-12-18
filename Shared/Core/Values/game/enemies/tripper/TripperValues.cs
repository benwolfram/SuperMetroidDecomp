namespace Rebirth.Values;

/// <summary>What the data file of a tripper gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class TripperValues : EnemyValues, IFollowsSpeedCurve
{
    /// <summary>How far below where it is placed it rides, in pixels.</summary>
    public int RestingDepth { get; set; } = 1;

    /// <summary>The data file of the speed curve its sinking and rising follow.</summary>
    [Rebirth.Json.JsonName("speed_curve")]
    public string SpeedCurveFile { get; set; } = "";
}
