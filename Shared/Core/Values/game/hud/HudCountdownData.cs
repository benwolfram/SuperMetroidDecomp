namespace Rebirth.Values;

/// <summary>Where the visor shows the escape's countdown.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class HudCountdownData
{
    /// <summary>How far down its place lies at the top of the display's middle.</summary>
    public int Top { get; set; }

    /// <summary>How far down its place lies under the map, where the strip's items have the middle.</summary>
    public int UnderMap { get; set; }

    /// <summary>The corner of what the visor lights about it, from its place.</summary>
    public Point Corner { get; set; } = new();

    /// <summary>How wide that is.</summary>
    public int Width { get; set; }

    /// <summary>How tall that is.</summary>
    public int Height { get; set; }

    /// <summary>From how many hundredths of a second left it turns red.</summary>
    public int RedFromHundredths { get; set; }
}
