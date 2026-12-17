namespace Rebirth.Values;

/// <summary>How the visor shows a station's work, as a bar at the top of the display.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class HudStationData
{
    /// <summary>Its words for each station, by the station's message that says its work is done.</summary>
    public Dictionary<string, HudStationWordsData> Works { get; set; } = [];

    /// <summary>The lettering of its words, where both fit across it.</summary>
    public string Letters { get; set; } = "";

    /// <summary>The lettering of those that do not.</summary>
    public string SmallLetters { get; set; } = "";

    /// <summary>The lettering of its percentage.</summary>
    public string Figures { get; set; } = "";

    /// <summary>The percent sign, white.</summary>
    public string Percent { get; set; } = "";

    /// <summary>The colour of its words and of the part of it done.</summary>
    public string Colour { get; set; } = "";

    /// <summary>The colour of its percentage and of the part last done.</summary>
    public string Bright { get; set; } = "";

    /// <summary>How far down its words lie at the top of the display's middle.</summary>
    public int Top { get; set; }

    /// <summary>How far down they lie under the map, where the strip's items have the middle.</summary>
    public int UnderMap { get; set; }

    /// <summary>Its sizes, places and timing.</summary>
    public HudStationBarData Bar { get; set; } = new();
}
