namespace Rebirth.Values;

/// <summary>An icon of the HUD.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class HudIconData
{
    /// <summary>How far across it lies.</summary>
    public int X { get; set; }

    /// <summary>How far down it lies.</summary>
    public int Y { get; set; }

    /// <summary>Its picture.</summary>
    public string Picture { get; set; } = "";

    /// <summary>Its picture selected.</summary>
    public string SelectedPicture { get; set; } = "";
}
