namespace Rebirth.Values;

/// <summary>What the data file of a choot gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ChootValues : EnemyValues, IFollowsSpeedCurve
{
    /// <summary>How near across Samus must come, in pixels, to set it off.</summary>
    public int Reach { get; set; } = 80;

    /// <summary>The data file of the speed curve its spring follows.</summary>
    [Rebirth.Json.JsonName("speed_curve")]
    public string SpeedCurveFile { get; set; } = "";

    /// <summary>How far along the curve its spring moves each update, in 256ths of a mark.</summary>
    public int AscentStep { get; set; } = 256;
    /// <summary>The paths it falls along, each by its name.</summary>
    public Dictionary<string, ChootPathData> FallingPaths { get; set; } = [];
}
