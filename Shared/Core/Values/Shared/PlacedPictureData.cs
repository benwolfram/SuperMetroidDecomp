namespace Rebirth.Values;

/// <summary>A picture laid at a place.</summary>
[Rebirth.Json.JsonSerializable]
public partial class PlacedPictureData : PlaceData
{
    /// <summary>The picture.</summary>
    public string Picture { get; set; } = "";

    /// <summary>The words written over it, each placed from its corner (#4829); none for most pictures.</summary>
    public List<PlacedWordsData> Words { get; set; } = [];
}
