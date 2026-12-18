namespace Rebirth.Values;

/// <summary>What the data file of a falling spark gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class FallingSparkValues
{
    /// <summary>The downward speed it gains each update, as a number of pixels.</summary>
    public double Gravity { get; set; } = 0.25;

    /// <summary>The whole pixels of falling speed at which it stops gaining more.</summary>
    public int FallSpeedLimit { get; set; } = 4;

    /// <summary>How many times faster it moves across after meeting the floor.</summary>
    public int SkitterTimes { get; set; } = 4;

    /// <summary>The upward speed it skips with on meeting the floor.</summary>
    public double SkipSpeed { get; set; } = 0.5;

    /// <summary>How far it is lifted clear of the floor it met, in pixels.</summary>
    public int SkipLift { get; set; } = 2;

    /// <summary>How many updates pass between one piece of its trail and the next.</summary>
    public int TrailEvery { get; set; } = 4;

    /// <summary>
    /// The data file of the timeline it is shown by once it has met the floor, which ends it; empty to go on as it was.
    /// </summary>
    public string SkitterTimeline { get; set; } = "";

    /// <summary>The data file of the timeline of each piece of its trail.</summary>
    public string TrailEffect { get; set; } = "";
}
