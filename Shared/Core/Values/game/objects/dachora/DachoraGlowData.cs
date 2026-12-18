namespace Rebirth.Values;

/// <summary>The frames of the Dachora's glows, each the colours it changes.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class DachoraGlowData
{
    /// <summary>The frames of its glow running at speed; at least one.</summary>
    public List<Dictionary<string, string>> Speed { get; set; } = [];

    /// <summary>The frames of its glow shining; at least one.</summary>
    public List<Dictionary<string, string>> Shine { get; set; } = [];
}
