namespace Rebirth.Values;

/// <summary>A path a Choot falls along.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ChootPathData
{
    /// <summary>The sample the fall loops back to.</summary>
    public int LoopFall { get; set; }

    /// <summary>The samples of the path, in order.</summary>
    public List<ChootSampleData> Samples { get; set; } = [];
}
