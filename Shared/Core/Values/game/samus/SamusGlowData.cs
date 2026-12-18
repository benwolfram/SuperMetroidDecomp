namespace Rebirth.Values;

/// <summary>One of Samus's glows: the colourings it shows in turn.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SamusGlowData
{
    /// <summary>Its steps, in order.</summary>
    public List<SamusGlowStepData> Steps { get; set; } = [];

    /// <summary>The step it goes back to after its last; it ends there when not given.</summary>
    public int? LoopsFrom { get; set; }
}
