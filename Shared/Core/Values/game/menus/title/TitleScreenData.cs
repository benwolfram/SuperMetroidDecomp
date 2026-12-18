namespace Rebirth.Values;

/// <summary>A screen of the lab on the title's floor, whose light the lighting shows.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class TitleScreenData : PlaceData
{
    /// <summary>Its width.</summary>
    public int Width { get; set; }

    /// <summary>Its height.</summary>
    public int Height { get; set; }

    /// <summary>Its colour, as six hexadecimal digits.</summary>
    public string Colour { get; set; } = "";
}
