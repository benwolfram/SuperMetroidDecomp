namespace Rebirth.Values;

/// <summary>The save map's sounds.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SaveMapSoundsData
{
    /// <summary>A choice confirmed.</summary>
    public string Confirm { get; set; } = "";

    /// <summary>The window opening.</summary>
    public string Expand { get; set; } = "";

    /// <summary>The window closing.</summary>
    public string Return { get; set; } = "";

    /// <summary>The map scrolling into an edge.</summary>
    public string Scroll { get; set; } = "";

    /// <summary>The highlight coming round.</summary>
    public string Highlight { get; set; } = "";
}
