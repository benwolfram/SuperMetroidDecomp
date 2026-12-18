namespace Rebirth.Values;

/// <summary>One barrier of a Zebetite.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ZebetiteBarrierData
{
    /// <summary>How far across it lies from the Zebetite's place.</summary>
    public int X { get; set; }

    /// <summary>How far down it lies from the Zebetite's place.</summary>
    public int Y { get; set; }

    /// <summary>How far it reaches above and below its middle.</summary>
    public int HalfHeight { get; set; }

    /// <summary>Whether it is one of a pair.</summary>
    public bool Pair { get; set; }
}
