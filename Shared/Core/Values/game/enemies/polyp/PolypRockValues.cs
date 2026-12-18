namespace Rebirth.Values;

/// <summary>What the data file of a polyp rock gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class PolypRockValues
{
    /// <summary>How many marks of the curve it moves along each update.</summary>
    public int CurveMarks { get; set; } = 2;

    /// <summary>The mark of the curve its fall speeds up to and stays at.</summary>
    public int FastestFallMark { get; set; } = 64;

    /// <summary>The data file of the speed curve it rises and falls by.</summary>
    [Rebirth.Json.JsonName("speed_curve")]
    public string SpeedCurveFile { get; set; } = "";
}
