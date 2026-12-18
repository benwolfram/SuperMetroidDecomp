namespace Rebirth.Values;

/// <summary>What the data file of a mother brain glass shard gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class MotherBrainGlassShardValues
{
    /// <summary>The downward speed it gains each update, as a number of pixels.</summary>
    public double Gravity { get; set; } = 0.125;

    /// <summary>How far down the room it is gone, in pixels.</summary>
    public int Bottom { get; set; } = 256;

    /// <summary>The effect of a sparkle it sheds, by the data file of its timeline.</summary>
    public string SparkleEffect { get; set; } = "";

    /// <summary>How many pixels across, and down, the places a sparkle may show at span: a power of two.</summary>
    public int SparkleSpread { get; set; } = 32;

    /// <summary>How far into that span its own place lies, each way.</summary>
    public int SparkleCentre { get; set; } = 16;
}
