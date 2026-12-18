namespace Rebirth.Values;

/// <summary>The pause screen's map: how it scrolls, its highlight and arrows, and the sign of where Samus is.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class PauseMapData : ScrollingMapData
{
    /// <summary>How its arrows' highlight moves.</summary>
    public MapHighlightData Highlight { get; set; } = new();

    /// <summary>Its arrow of each way, by the way.</summary>
    public Dictionary<string, PlacedPicturesData> Arrows { get; set; } = [];

    /// <summary>The sign of where Samus is.</summary>
    public TimelineData Indicator { get; set; } = new();
}
