namespace Rebirth.Values;

/// <summary>An area on the world's map.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SaveMapAreaData
{
    /// <summary>The colour behind it.</summary>
    public string Backdrop { get; set; } = "";

    /// <summary>Its foreground.</summary>
    public string Foreground { get; set; } = "";

    /// <summary>Its glow.</summary>
    public string Glow { get; set; } = "";

    /// <summary>Its label.</summary>
    public SaveMapLabelData Label { get; set; } = new();

    /// <summary>Where the window onto its map opens from.</summary>
    public PlaceData LabelAt { get; set; } = new();

    /// <summary>How the window onto its map opens.</summary>
    public SaveMapRevealData Reveal { get; set; } = new();
}
