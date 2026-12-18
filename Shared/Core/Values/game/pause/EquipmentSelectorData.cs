namespace Rebirth.Values;

/// <summary>The equipment page's selector: how it moves through its looks, and its looks in each column.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class EquipmentSelectorData
{
    /// <summary>How long its first look lasts as the page is come to.</summary>
    public int FirstUpdates { get; set; }

    /// <summary>How long each look lasts.</summary>
    public List<int> Updates { get; set; } = [];

    /// <summary>Its looks in each column, by the column.</summary>
    public Dictionary<string, List<PlacedPictureData>> Looks { get; set; } = [];
}
