namespace Rebirth.Values;

/// <summary>An area's label on the world's map.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SaveMapLabelData : PlaceData
{
    /// <summary>Its picture lit, for the area saved in.</summary>
    public string Lit { get; set; } = "";

    /// <summary>The words written over it lit, placed from its corner (#4829).</summary>
    public List<PlacedWordsData> LitWords { get; set; } = [];

    /// <summary>The words written over it dim, placed from its corner (#4829).</summary>
    public List<PlacedWordsData> DimWords { get; set; } = [];

    /// <summary>Its picture dim.</summary>
    public string Dim { get; set; } = "";
}
