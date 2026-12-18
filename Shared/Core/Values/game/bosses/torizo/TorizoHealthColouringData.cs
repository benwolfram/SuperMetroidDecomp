namespace Rebirth.Values;

/// <summary>A Torizo's colours from a health down.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class TorizoHealthColouringData
{
    /// <summary>The health they are shown from.</summary>
    public int Health { get; set; }

    /// <summary>The colours.</summary>
    public ColourChangeData Colours { get; set; } = new();
}
