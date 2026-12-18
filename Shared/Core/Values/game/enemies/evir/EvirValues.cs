namespace Rebirth.Values;

/// <summary>What the data file of an evir gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class EvirValues : EnemyValues
{
    /// <summary>Where its arms are when it faces right, across from its middle, in pixels.</summary>
    public int ArmsAcross { get; set; } = 4;

    /// <summary>How far below its middle its arms are, in pixels.</summary>
    public int ArmsDown { get; set; } = 10;

    /// <summary>Where it holds its spine ball when it faces right, across from its middle, in pixels.</summary>
    public int GripAcross { get; set; } = 4;

    /// <summary>How far below its middle it holds its spine ball, in pixels.</summary>
    public int GripDown { get; set; } = 18;
}
