namespace Rebirth.Values;

/// <summary>What the data file of a ki hunter acid gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class KiHunterAcidValues
{
    /// <summary>How far forward it jumps as it is launched, in pixels.</summary>
    public int LaunchShift { get; set; } = 19;

    /// <summary>The downward speed it gains each update, as a number of pixels.</summary>
    public double Gravity { get; set; } = 0.0625;

    /// <summary>The fastest it falls, as a number of pixels an update.</summary>
    public double FastestFall { get; set; } = 2;

    /// <summary>
    /// The file of the timeline of its splash on the floor, by its name within the folder its own timeline is in.
    /// </summary>
    public string Splash { get; set; } = "";
}
