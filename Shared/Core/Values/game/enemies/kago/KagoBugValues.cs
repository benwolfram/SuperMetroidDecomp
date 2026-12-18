namespace Rebirth.Values;

/// <summary>What the data file of a kago bug gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class KagoBugValues
{
    /// <summary>The upward speed its lowest jump starts with, in pixels.</summary>
    public int JumpSpeed { get; set; } = 8;

    /// <summary>How far it travels across each update of a jump, as a number of pixels.</summary>
    public double AcrossSpeed { get; set; } = 2;

    /// <summary>The downward speed it gains each update in the air.</summary>
    public double Gravity { get; set; } = 0.875;

    /// <summary>The downward speed its fall starts with when something stops its jump.</summary>
    public double FallStartSpeed { get; set; } = 1;

    /// <summary>The fewest updates it waits on the ground.</summary>
    public int ShortestWait { get; set; } = 2;

    /// <summary>How far across from its hive it must be, in pixels, before it always jumps back toward it.</summary>
    public int HomingDistance { get; set; } = 48;

    /// <summary>How far across from its hive it must be, in pixels, before shots can land on it.</summary>
    public int ClearDistance { get; set; } = 23;

    /// <summary>The sound it makes once, by name: a few updates into the air on its first jump.</summary>
    [Rebirth.Json.JsonName("sound")]
    public string BugSound { get; set; } = "";

    /// <summary>
    /// How many updates of jumping and falling pass, after its first wait, before it makes its sound.
    /// </summary>
    public int FirstSoundAfter { get; set; } = 3;

    /// <summary>The data file of the timeline it sets itself to jump on.</summary>
    public string JumpStartTimeline { get; set; } = "";

    /// <summary>The data file of the timeline it falls on.</summary>
    public string FallingTimeline { get; set; } = "";

    /// <summary>The data file of the timeline it lands on.</summary>
    public string LandedTimeline { get; set; } = "";
}
