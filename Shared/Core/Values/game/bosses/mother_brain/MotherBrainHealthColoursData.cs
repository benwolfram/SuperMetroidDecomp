namespace Rebirth.Values;

/// <summary>Mother Brain's colours from a health down.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class MotherBrainHealthColoursData
{
    /// <summary>The least health they are shown at.</summary>
    public int Least { get; set; }

    /// <summary>The colours.</summary>
    public ColourChangeData Colours { get; set; } = new();
}
