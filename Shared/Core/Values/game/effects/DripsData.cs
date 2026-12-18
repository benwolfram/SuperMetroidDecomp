namespace Rebirth.Values;

/// <summary>Where a room's water drips hang, and the blocks drawn over them.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class DripsData
{
    /// <summary>Where each drip hangs, across and down.</summary>
    public List<List<int>> Drips { get; set; } = [];

    /// <summary>The blocks drawn over them.</summary>
    public List<DripBlockData> Blocks { get; set; } = [];
}
