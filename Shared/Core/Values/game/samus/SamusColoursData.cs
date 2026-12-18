namespace Rebirth.Values;

/// <summary>Samus's colourings: what each shows, and which she shows for her suits, beams, hurts and death.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SamusColoursData
{
    /// <summary>The colouring of her suit at the start.</summary>
    public string Starting { get; set; } = "";

    /// <summary>The colouring of her beams at the start.</summary>
    public string StartingBeams { get; set; } = "";

    /// <summary>The colouring of each set of beams, by the beams.</summary>
    public Dictionary<string, string> Beams { get; set; } = [];

    /// <summary>The colouring of each suit, by the suit.</summary>
    public Dictionary<string, string> Suits { get; set; } = [];

    /// <summary>The colouring of a hurt's flash.</summary>
    public string Hurt { get; set; } = "";

    /// <summary>The colouring she flashes while something drains her, by the suit.</summary>
    public Dictionary<string, string> DrainFlash { get; set; } = [];

    /// <summary>The colourings of her death.</summary>
    public SamusDeathColoursData Death { get; set; } = new();

    /// <summary>Her glows, by name.</summary>
    public Dictionary<string, SamusGlowData> Glows { get; set; } = [];

    /// <summary>Each colouring's colours, by the place it colours, by the colouring.</summary>
    public Dictionary<string, ColourChangeData> Shades { get; set; } = [];

    /// <summary>How the cartridge colours her pictures.</summary>
    public SamusCartridgeColoursData Cartridge { get; set; } = new();
}
