namespace Rebirth.Values;

/// <summary>The scroll states the game keeps past some rooms' own screens.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ScrollLayoutsData
{
    /// <summary>The states past each room's screens, by the room's layout.</summary>
    public Dictionary<string, List<ScreenScroll>> Layouts { get; set; } = [];
}
