namespace Rebirth.Values;

/// <summary>A screen of a demo's room whose scrolling the demo sets before play.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class AttractScreenData : PlaceData
{
    /// <summary>How it scrolls.</summary>
    public ScreenScroll Scroll { get; set; }
}
