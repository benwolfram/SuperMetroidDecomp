namespace Rebirth.Values;

/// <summary>The world's map, the areas on it and their labels.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SaveMapWorldData
{
    /// <summary>Its title.</summary>
    public PlacedPictureData Title { get; set; } = new();

    /// <summary>The areas, in the order their labels are laid.</summary>
    public List<string> Order { get; set; } = [];

    /// <summary>Each area, by name.</summary>
    public Dictionary<string, SaveMapAreaData> Areas { get; set; } = [];
}
