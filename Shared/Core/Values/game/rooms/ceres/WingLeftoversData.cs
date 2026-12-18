namespace Rebirth.Values;

/// <summary>What each of Ridley's wing pictures leaves behind as he flies off.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class WingLeftoversData
{
    /// <summary>The updates of each stride, by the wing picture.</summary>
    public List<List<int>> StrideUpdates { get; set; } = [];
}
