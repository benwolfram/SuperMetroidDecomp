namespace Rebirth.Values;

/// <summary>What the data file of a geega gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class GeegaValues : EnemyValues, IFollowsSpeedCurve
{
    /// <summary>How far in front of it Samus may be, in pixels, and still bring it out.</summary>
    public int TriggerDistance { get; set; } = 192;

    /// <summary>How near Samus's height must be to its own, in pixels, to bring it out.</summary>
    public int TriggerHeight { get; set; } = 48;

    /// <summary>How many updates it waits before flying out.</summary>
    public int EmergenceDelay { get; set; } = 24;

    /// <summary>How near across it must come to Samus, in pixels, to start its swoop.</summary>
    public int SwoopDistance { get; set; } = 48;

    /// <summary>The mark of the speed curve its swoop starts from.</summary>
    public int SwoopStartMark { get; set; } = 40;

    /// <summary>The data file of the speed curve its swoop follows.</summary>
    [Rebirth.Json.JsonName("speed_curve")]
    public string SpeedCurveFile { get; set; } = "";
}
