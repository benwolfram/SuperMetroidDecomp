namespace Rebirth.Values;

/// <summary>The lights of Mother Brain's room.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class MotherBrainLightsData
{
    /// <summary>Its colours with the lights out.</summary>
    public ColourChangeData Out { get; set; } = new();

    /// <summary>The steps of the lights coming back.</summary>
    public List<ColourChangeData> Back { get; set; } = [];
}
