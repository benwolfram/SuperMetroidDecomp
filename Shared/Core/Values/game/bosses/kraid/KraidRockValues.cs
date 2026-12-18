namespace Rebirth.Values;

/// <summary>What the data file of a kraid rock gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class KraidRockValues
{
    /// <summary>The downward speed it gains each update, as a number of pixels.</summary>
    public double Gravity { get; set; } = 0.25;

    /// <summary>The speed across to the right it gains each update; nothing for one that falls straight.</summary>
    public double Drift { get; set; } = 0.03125;

    /// <summary>The speed to the right at which its drift starts over, flying left as fast.</summary>
    public double DriftLimit { get; set; } = 1;
}
