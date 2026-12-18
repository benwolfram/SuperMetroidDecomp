namespace Rebirth.Values;

/// <summary>An ink of a colouring as the cartridge gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class CartridgeInkData
{
    /// <summary>The address in the cartridge its colour is read from, in hexadecimal.</summary>
    public string? Address { get; set; }

    /// <summary>Its colour, as six hexadecimal digits.</summary>
    public string? Colour { get; set; }
}
