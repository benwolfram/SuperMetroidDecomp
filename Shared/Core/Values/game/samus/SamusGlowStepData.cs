namespace Rebirth.Values;

/// <summary>One step of a glow of Samus's.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SamusGlowStepData
{
    /// <summary>The colouring it shows, by name.</summary>
    public string Shade { get; set; } = "";

    /// <summary>How many updates it shows for.</summary>
    public int Updates { get; set; }
}
