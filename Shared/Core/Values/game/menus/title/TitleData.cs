namespace Rebirth.Values;

/// <summary>The title: its floor, its opening, its haze and screens, and its demos.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class TitleData
{
    /// <summary>Its music.</summary>
    public string Music { get; set; } = "";

    /// <summary>The colour behind it.</summary>
    public string Backdrop { get; set; } = "";

    /// <summary>The floor's picture.</summary>
    public string Floor { get; set; } = "";

    /// <summary>Where the floor's picture's corner lies.</summary>
    public PlaceData FloorCorner { get; set; } = new();

    /// <summary>How much of the floor each pixel shows at rest.</summary>
    public Pixels FloorPerPixel { get; set; }

    /// <summary>The floor's centre.</summary>
    public PlaceData FloorCentre { get; set; } = new();

    /// <summary>How far the floor is moved at rest.</summary>
    public PlaceData FloorScroll { get; set; } = new();

    /// <summary>Its opening.</summary>
    public TitleOpeningData Opening { get; set; } = new();

    /// <summary>The baby Metroid.</summary>
    public TitleBabyData Baby { get; set; } = new();

    /// <summary>The haze over its floors.</summary>
    public TitleHazeData Haze { get; set; } = new();

    /// <summary>The lab's screens.</summary>
    public List<TitleScreenData> Screens { get; set; } = [];

    /// <summary>How many idle updates pass before a demo.</summary>
    public int DemoAfterUpdates { get; set; }

    /// <summary>Its sets of demos, each the files of its demos.</summary>
    public List<List<string>> DemoSets { get; set; } = [];

    /// <summary>The sets shown after a completed game.</summary>
    public List<List<string>> CompletedDemoSets { get; set; } = [];
}
