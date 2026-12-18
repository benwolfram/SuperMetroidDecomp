namespace Rebirth.Values;

/// <summary>The shade a boss is shown in below a health.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class HealthShadeData
{
    /// <summary>The health it is shown below.</summary>
    public int Below { get; set; }

    /// <summary>The shade's name.</summary>
    public string Shade { get; set; } = "";
}
