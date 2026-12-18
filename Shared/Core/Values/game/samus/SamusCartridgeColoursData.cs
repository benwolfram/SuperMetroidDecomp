namespace Rebirth.Values;

/// <summary>How the cartridge colours Samus's pictures, by which a sprite sheet made for it is coloured.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SamusCartridgeColoursData
{
    /// <summary>Each colouring's inks, by the ink's number, by the colouring.</summary>
    public Dictionary<string, Dictionary<string, CartridgeInkData>> Shades { get; set; } = [];

    /// <summary>The colourings each picture is stored in, by the picture.</summary>
    public Dictionary<string, List<string>> Pictured { get; set; } = [];

    /// <summary>The colouring her body is stored in.</summary>
    public string Unpictured { get; set; } = "";

    /// <summary>The cartridge's poses and animation frames that draw each picture, by the picture.</summary>
    public Dictionary<string, List<List<int>>> Frames { get; set; } = [];
}
