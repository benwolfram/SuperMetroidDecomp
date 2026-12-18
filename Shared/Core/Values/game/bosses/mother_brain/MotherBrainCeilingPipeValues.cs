namespace Rebirth.Values;

/// <summary>What the data file of a mother brain ceiling pipe gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class MotherBrainCeilingPipeValues
{
    /// <summary>The downward speed it gains each update, as a number of pixels.</summary>
    public double Gravity { get; set; } = 0.0234375;

    /// <summary>How far down the room it ends, in pixels.</summary>
    public int Floor { get; set; } = 208;
}
