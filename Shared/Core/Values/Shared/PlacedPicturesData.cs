namespace Rebirth.Values;

/// <summary>Pictures laid at a place, one shown at a time.</summary>
[Rebirth.Json.JsonSerializable]
public partial class PlacedPicturesData : PlaceData
{
    /// <summary>The pictures.</summary>
    public List<string> Pictures { get; set; } = [];
}
