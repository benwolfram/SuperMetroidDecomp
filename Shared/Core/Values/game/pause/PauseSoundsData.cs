namespace Rebirth.Values;

/// <summary>The pause screen's sounds.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class PauseSoundsData
{
    /// <summary>The selector moving.</summary>
    public string Move { get; set; } = "";

    /// <summary>The map scrolling into an edge.</summary>
    public string Scroll { get; set; } = "";

    /// <summary>A piece of equipment switched.</summary>
    public string Switch { get; set; } = "";

    /// <summary>The reserves' mode changed.</summary>
    public string Mode { get; set; } = "";

    /// <summary>A page turned to.</summary>
    public string Page { get; set; } = "";

    /// <summary>The screen left.</summary>
    public string Leave { get; set; } = "";

    /// <summary>The highlight coming round.</summary>
    public string Highlight { get; set; } = "";

    /// <summary>The reserves poured.</summary>
    public string Pour { get; set; } = "";

    /// <summary>How much energy is poured between sounds of pouring.</summary>
    public int PourEvery { get; set; }
}
