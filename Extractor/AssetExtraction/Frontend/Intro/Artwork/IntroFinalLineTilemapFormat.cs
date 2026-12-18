
namespace SuperMetroid.AssetExtraction.Frontend.Intro.Artwork;

/// <summary>File identity and dimensions of the final-line map: the four rows of the opening's Japanese subtitle line.</summary>
public static partial class IntroFinalLineTilemapFormat
{
    /// <summary>Destination cells per BG3 row.</summary>
    public const int Columns = 32;
    /// <summary>$8B:A72B-A82A: two selected subtitle lines, each composed of an upper and lower glyph half.</summary>
    public const int Rows = 2 * 2;
    /// <summary>Required tile-reference count, 128, corresponding to the $0100-byte native map copied into BG3 rows 24-27.</summary>
    public const int CellCount = Columns * Rows;
}
