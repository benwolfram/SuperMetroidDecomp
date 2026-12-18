
namespace SuperMetroid.AssetExtraction.Frontend.Ending.Artwork;

/// <summary>PNG and native transfer geometry for the 160-tile ending font resource.</summary>
public static partial class EndingFontAtlasFormat
{
    /// <summary>Four SNES bit planes per font tile, giving a 32-byte transfer per eight-by-eight character.</summary>
    public const int BitsPerPixel = 4;
    /// <summary>160 contiguous selected Font3 characters, including small/large letters, symbols, and post-shot subtitle artwork.</summary>
    public const int TileCount = 160;
    /// <summary>Eight pixels along each side of a native square font character; large glyphs occupy vertically adjacent characters.</summary>
    public const int TileSize = 8;
    /// <summary>$1400 bytes (5120) in the complete selected 4-bpp transfer: 160 characters at 32 bytes each.</summary>
    public const int ByteCount = TileCount * BitsPerPixel * TileSize;
}
