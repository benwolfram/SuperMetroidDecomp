namespace Rebirth.Values;

/// <summary>The map of the area saved in.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SaveMapRoomData
{
    /// <summary>The colour behind it.</summary>
    public string Backdrop { get; set; } = "";

    /// <summary>The frame of each area, by the area.</summary>
    public Dictionary<string, PlacedPictureData> Frames { get; set; } = [];

    /// <summary>How it scrolls.</summary>
    public ScrollingMapData Map { get; set; } = new();

    /// <summary>The folder of the areas' maps.</summary>
    public string AreaFolder { get; set; } = "";

    /// <summary>How its arrows' highlight moves.</summary>
    public MapHighlightData Highlight { get; set; } = new();

    /// <summary>Its arrow of each way, by the way.</summary>
    public Dictionary<string, PlacedPicturesData> Arrows { get; set; } = [];

    /// <summary>The sign of the station.</summary>
    public SaveMapMarkerData Marker { get; set; } = new();
}
