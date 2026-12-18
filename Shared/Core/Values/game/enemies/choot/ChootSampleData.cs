namespace Rebirth.Values;

/// <summary>One sample of a Choot's falling path.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ChootSampleData
{
    /// <summary>How far across it lies from where the fall began.</summary>
    public int X { get; set; }

    /// <summary>How far down it lies from where the fall began.</summary>
    public int Y { get; set; }

    /// <summary>How many updates the Choot takes to reach it.</summary>
    public int Updates { get; set; }
}
