namespace Rebirth.Values;

/// <summary>What the messages shown on Samus's visor are drawn with.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class VisorMessagesData
{
    /// <summary>The white key each button's glyph is shown as, by the glyph's picture.</summary>
    public Dictionary<string, string> Keys { get; set; } = [];

    /// <summary>The frame about an item's picture.</summary>
    public string Frame { get; set; } = "";

    /// <summary>The lettering of an item's description, small.</summary>
    public string SmallLetters { get; set; } = "";

    /// <summary>The lettering of the marks that has not.</summary>
    public string SmallMarks { get; set; } = "";

    /// <summary>The sound of a message closing.</summary>
    public string CloseSound { get; set; } = "";
}
