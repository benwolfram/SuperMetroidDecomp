namespace Rebirth.Values;

/// <summary>
/// A message the box shows as the cartridge laid it out (#4829): its box, and the words the game writes over it, each
/// line where the cartridge's lies, in a lettering of the cartridge's own letters.
/// </summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class NoticeData
{
    /// <summary>The box, without its words.</summary>
    public string Picture { get; set; } = "";

    /// <summary>The words, by name: a line of them for each line of the box.</summary>
    public string Words { get; set; } = "";

    /// <summary>The lettering the words are written in, a font's data file.</summary>
    public string Lettering { get; set; } = "";

    /// <summary>Where each line of the words begins in the box, in pixels.</summary>
    public List<PlaceData> Lines { get; set; } = [];

    /// <summary>For a question, its answers, each in the lettering it shows in with this answer chosen.</summary>
    public List<PlacedWordsData> Answers { get; set; } = [];
}
