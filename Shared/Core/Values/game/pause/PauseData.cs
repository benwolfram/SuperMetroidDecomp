namespace Rebirth.Values;

/// <summary>The pause screen: its backdrops, its bar, its pages, its fades and its sounds.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class PauseData
{
    /// <summary>The colour behind it.</summary>
    public string Backdrop { get; set; } = "";

    /// <summary>The backdrop of each area, by the area.</summary>
    public Dictionary<string, PlacedPictureData> Backdrops { get; set; } = [];

    /// <summary>The pictures of its bar.</summary>
    public List<PlacedPictureData> Frame { get; set; } = [];

    /// <summary>The buttons of its bar, by name.</summary>
    public Dictionary<string, PauseButtonData> Buttons { get; set; } = [];

    /// <summary>Its options page.</summary>
    public OptionsPageData OptionsPage { get; set; } = new();

    /// <summary>How it fades.</summary>
    public PauseFadeData Fade { get; set; } = new();

    /// <summary>How many updates a held button waits before it repeats.</summary>
    public int HeldRepeatDelay { get; set; }

    /// <summary>Its map.</summary>
    public PauseMapData Map { get; set; } = new();

    /// <summary>The folder of the areas' maps.</summary>
    public string AreaFolder { get; set; } = "";

    /// <summary>The areas the map page switches between, in turn.</summary>
    public List<string> SwitchedAreas { get; set; } = [];

    /// <summary>Its sounds.</summary>
    public PauseSoundsData Sounds { get; set; } = new();

    /// <summary>Its equipment page.</summary>
    public PauseEquipmentData Equipment { get; set; } = new();
}
