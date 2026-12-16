namespace Rebirth.Values;

/// <summary>How the equipment page shows Samus's reserves.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ReserveData
{
    /// <summary>Their place with none.</summary>
    public PlacedPictureData Absent { get; set; } = new();

    /// <summary>Their arrow with none.</summary>
    public PlacedPictureData ArrowNone { get; set; } = new();

    /// <summary>A tank.</summary>
    public PlacedPictureData Tank { get; set; } = new();

    /// <summary>Their arrow dim.</summary>
    public PlacedPictureData Arrow { get; set; } = new();

    /// <summary>Their arrow lit.</summary>
    public PlacedPictureData ArrowLit { get; set; } = new();

    /// <summary>Their arrow pulsing.</summary>
    public ReserveArrowPulseData ArrowPulse { get; set; } = new();

    /// <summary>The energy poured each update.</summary>
    public int PourPerUpdate { get; set; }

    /// <summary>The bar of their tanks.</summary>
    public ReserveBarData Bar { get; set; } = new();

    /// <summary>Their mode when they refill by themselves.</summary>
    public PlacedPictureData Auto { get; set; } = new();

    /// <summary>Their mode when they are poured.</summary>
    public PlacedPictureData Manual { get; set; } = new();

    /// <summary>The lettering the figures of how much they hold are written in (#4829).</summary>
    public string Figures { get; set; } = "";

    /// <summary>Where each figure of how much they hold lies, the most significant first.</summary>
    public List<PlaceData> FigurePlaces { get; set; } = [];

    /// <summary>Where the selector rests on the line of their mode.</summary>
    public PlaceData ModeSelector { get; set; } = new();

    /// <summary>Where the selector rests on the pouring line.</summary>
    public PlaceData TransferSelector { get; set; } = new();
}
