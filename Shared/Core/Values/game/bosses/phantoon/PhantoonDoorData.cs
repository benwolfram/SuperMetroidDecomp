namespace Rebirth.Values;

/// <summary>The door of Phantoon's fight.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class PhantoonDoorData
{
    /// <summary>The patch that holds it shut.</summary>
    public string Held { get; set; } = "";

    /// <summary>Its closing.</summary>
    public PatchSequenceData Closes { get; set; } = new();

    /// <summary>Its opening.</summary>
    public PatchSequenceData Opens { get; set; } = new();
}
