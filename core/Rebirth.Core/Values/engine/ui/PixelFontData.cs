namespace Rebirth.Values;

/// <summary>A font drawn from a picture of its characters side by side, each in a cell of one size.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class PixelFontData
{
    /// <summary>The size of each character's cell.</summary>
    public CellSizeData Cell { get; set; } = new();

    /// <summary>The characters, in the order the picture holds them.</summary>
    public string Characters { get; set; } = "";

    /// <summary>The picture of the characters.</summary>
    public string Picture { get; set; } = "";

    /// <summary>Where its capitals stand in their cells; none for a lettering with no H.</summary>
    public CapitalsData? Capitals { get; set; }

    /// <summary>How far apart its lines lie; the height of a cell when not given.</summary>
    public int? LineHeight { get; set; }

    /// <summary>
    /// How wide each character is, in the order of <see cref="Characters"/>, for a lettering whose letters are not all a
    /// cell wide (#4829): each still lies at the left of its own cell of the picture. A cell wide each when not given.
    /// </summary>
    public List<int>? Widths { get; set; }

    /// <summary>
    /// For a pair of letters spaced otherwise than a letter's width keeps (#4829), by the pair: how many pixels further
    /// apart, or nearer, the second lies. None when not given.
    /// </summary>
    public Dictionary<string, int>? Kerning { get; set; }
}
