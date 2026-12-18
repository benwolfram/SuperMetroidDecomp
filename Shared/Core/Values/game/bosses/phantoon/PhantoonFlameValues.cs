namespace Rebirth.Values;

/// <summary>What the data file of a phantoon flame gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class PhantoonFlameValues
{
    /// <summary>The downward speed it gains each update falling, as a number of pixels.</summary>
    public double Gravity { get; set; } = 0.0625;

    /// <summary>The radius of the ring the opening flames keep, in pixels.</summary>
    public int RingRadius { get; set; } = 48;

    /// <summary>How many updates the opening ring keeps its size before it closes in.</summary>
    public int RingHoldUpdates { get; set; } = 181;

    /// <summary>How far a landed flame sinks into the floor, in pixels.</summary>
    public int LandingDrop { get; set; } = 8;

    /// <summary>How many updates a dropped flame rests where it lands before it leaps up.</summary>
    public int LandingPause { get; set; } = 8;

    /// <summary>
    /// The upward speed a dropped flame leaps with, and the speed of its next two bounces, in pixels an update.
    /// </summary>
    public int LeapSpeed { get; set; } = 3;

    /// <summary>How fast a leaping flame drifts across, as a number of pixels an update.</summary>
    public double DriftSpeed { get; set; } = 0.5;

    /// <summary>The timeline of a flame falling from Phantoon's mouth.</summary>
    public string FallingTimeline { get; set; } = "";

    /// <summary>The timeline of a dropped flame hitting the ground.</summary>
    public string LandingTimeline { get; set; } = "";

    /// <summary>The timeline of a flame burning.</summary>
    public string BurningTimeline { get; set; } = "";

    /// <summary>The timeline of a flame burning out where it came to rest.</summary>
    public string RestingTimeline { get; set; } = "";

    /// <summary>The timeline of a rained flame bursting on the ground.</summary>
    public string RainImpactTimeline { get; set; } = "";

    /// <summary>The sound of a rained flame starting to fall, and landing, by name.</summary>
    public string RainSound { get; set; } = "";
}
