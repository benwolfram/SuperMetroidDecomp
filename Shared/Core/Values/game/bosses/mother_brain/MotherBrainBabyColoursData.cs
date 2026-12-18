namespace Rebirth.Values;

/// <summary>The colours of the baby Metroid at Mother Brain.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class MotherBrainBabyColoursData
{
    /// <summary>Its colours once it has come.</summary>
    public ColourChangeData Arrived { get; set; } = new();

    /// <summary>The steps of its colours fading as it dies, in order.</summary>
    public List<ColourChangeData> Fade { get; set; } = [];
}
