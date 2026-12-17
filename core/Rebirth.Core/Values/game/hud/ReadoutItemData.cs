namespace Rebirth.Values;

/// <summary>How the weapon readout shows a thing Samus can take in her hand.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ReadoutItemData
{
    /// <summary>Its picture.</summary>
    public string Picture { get; set; } = "";

    /// <summary>Its picture as it is taken in hand or used.</summary>
    public string LitPicture { get; set; } = "";

    /// <summary>The colour of its bar and its dot.</summary>
    public string Colour { get; set; } = "";
}
