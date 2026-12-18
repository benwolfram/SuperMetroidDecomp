namespace Rebirth.Values;

/// <summary>How a map's highlight moves through its looks.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class MapHighlightData
{
    /// <summary>How long its first look lasts at the start.</summary>
    public int FirstUpdates { get; set; }

    /// <summary>How long each look lasts.</summary>
    public List<int> Updates { get; set; } = [];
}
