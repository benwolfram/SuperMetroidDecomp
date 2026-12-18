namespace Rebirth.Values;

/// <summary>Words the game writes at a place on a screen (#4829): the words by name, and the lettering they are written in.</summary>
[Rebirth.Json.JsonSerializable]
public partial class PlacedWordsData : PlaceData
{
    /// <summary>The words, by the name the game's text files give them under.</summary>
    public string Words { get; set; } = "";

    /// <summary>The lettering they are written in, a font's data file.</summary>
    public string Lettering { get; set; } = "";

    /// <summary>
    /// Whether the cartridge laid them in the middle of what they are written on (#4834): in a language laid out as
    /// another, they keep their middle where that one's words have it.
    /// </summary>
    public bool Centred { get; set; }
}
