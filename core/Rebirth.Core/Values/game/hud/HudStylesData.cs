namespace Rebirth.Values;

/// <summary>What the HUD styles other than CLASSIC show the HUD by: FLOATING over the room, and VISOR on Samus's visor.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class HudStylesData
{
    /// <summary>Each picture of the strip's, with the copy of it these styles draw: its ground clear and a dark edge about it, a pixel larger each way.</summary>
    public Dictionary<string, string> Pictures { get; set; } = [];

    /// <summary>The word over her energy, which on the strip is part of its picture, and where it lies on the strip.</summary>
    public PlacedPictureData EnergyLabel { get; set; } = new();

    /// <summary>The edges of the map the strip draws, its top and its right, and where they lie.</summary>
    public PlacedPictureData MapBorder { get; set; } = new();

    /// <summary>The colour of the dark edge drawn about what has no picture of its own: a bar, a dot, the map.</summary>
    public string Edge { get; set; } = "";

    /// <summary>How far past each part of the HUD the visor lights, in pixels.</summary>
    public int LightMargin { get; set; }

    /// <summary>
    /// How much further in from the display's edges the VISOR style lays the HUD than FLOATING does, in pixels, each way: a
    /// visor's HUD sits inside its rim, not against the edge of what is seen.
    /// </summary>
    public int VisorInset { get; set; }

    /// <summary>The colour of the mark about the item selected.</summary>
    public string Selection { get; set; } = "";

    /// <summary>Where the mark about the item selected lies.</summary>
    public HudMarkerData Marker { get; set; } = new();

    /// <summary>Where the visor shows the escape's countdown.</summary>
    public HudCountdownData Countdown { get; set; } = new();

    /// <summary>How the visor shows a station's work.</summary>
    public HudStationData Station { get; set; } = new();
}
