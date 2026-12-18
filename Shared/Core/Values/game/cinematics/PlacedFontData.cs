namespace Rebirth.Values;

/// <summary>Words of the ending: their font and where they lie.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class PlacedFontData : PlaceData
{
    /// <summary>Their font.</summary>
    public string Font { get; set; } = "";
}
