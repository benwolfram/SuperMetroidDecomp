namespace Rebirth.Values;

/// <summary>What the data file of a baby turtle gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class BabyTurtleValues : EnemyValues
{
    /// <summary>How far it crawls each step, in pixels.</summary>
    public int CrawlSpeed { get; set; } = 1;

    /// <summary>How far to either side of where it was placed it crawls, in pixels.</summary>
    public int TravelDistance { get; set; } = 48;

    /// <summary>How many updates after Samus steps off it stays hidden before it counts her gone.</summary>
    public int RiderLeftDelay { get; set; } = 4;

    /// <summary>How many updates it stays hidden once she is gone.</summary>
    public int HideUpdates { get; set; } = 60;

    /// <summary>How far it spins across each update, in pixels.</summary>
    public int SpinSpeed { get; set; } = 3;

    /// <summary>How far it sinks each update while spinning, in pixels.</summary>
    public int SpinFallSpeed { get; set; } = 1;
}
