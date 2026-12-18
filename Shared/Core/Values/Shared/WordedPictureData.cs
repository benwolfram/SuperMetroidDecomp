namespace Rebirth.Values;

/// <summary>A picture with words written over it where the cartridge spelt them (#4829): a menu's page, say.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class WordedPictureData
{
    /// <summary>The picture, without its words.</summary>
    public string Picture { get; set; } = "";

    /// <summary>Its words, each at its place in the picture.</summary>
    public List<PlacedWordsData> Words { get; set; } = [];
}
