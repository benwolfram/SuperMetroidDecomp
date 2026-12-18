namespace Rebirth.Values;

/// <summary>How a message box's words are lettered.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class MessageLetteringData
{
    /// <summary>The font of its title.</summary>
    public string TitleFont { get; set; } = "";

    /// <summary>The font of its words.</summary>
    public string TextFont { get; set; } = "";

    /// <summary>The cell of its box.</summary>
    public string Box { get; set; } = "";

    /// <summary>Its width.</summary>
    public int Width { get; set; }

    /// <summary>Its margin.</summary>
    public int Margin { get; set; }

    /// <summary>The picture of each control, by the control.</summary>
    public Dictionary<string, string> Glyphs { get; set; } = [];

    /// <summary>The icon of each message, by the message.</summary>
    public Dictionary<string, string> Icons { get; set; } = [];
}
