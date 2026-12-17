namespace Rebirth.Values;

/// <summary>How the weapon readout shows her beam while she has an ability.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ReadoutBeamData
{
    /// <summary>The ability; empty for a beam with none of those before it.</summary>
    public string Ability { get; set; } = "";

    /// <summary>Its picture.</summary>
    public string Picture { get; set; } = "";

    /// <summary>Its picture fully charged.</summary>
    public string LitPicture { get; set; } = "";

    /// <summary>The colour of its bar and its dot.</summary>
    public string Colour { get; set; } = "";
}
