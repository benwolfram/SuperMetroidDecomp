namespace SuperMetroid.AssetExtraction.Frontend.Map.Artwork;

/// <summary>The world map's extracted character atlases: their file names and geometry.</summary>
public static partial class WorldMapArtworkFormat
{
    /// <summary>Number of eight-pixel character columns in each exported atlas.</summary>
    public const int TileColumns = 16;
    /// <summary>Size in bytes of the 4-bpp foreground character artwork.</summary>
    public const int ForegroundBytes = 22016;
    /// <summary>Number of 32-byte 4-bpp characters in the foreground atlas.</summary>
    public const int ForegroundTileCount = ForegroundBytes / 32;
    /// <summary>Size in bytes of the 2-bpp background character artwork.</summary>
    public const int BackgroundBytes = 1536;
    /// <summary>Number of 16-byte 2-bpp characters in the background atlas.</summary>
    public const int BackgroundTileCount = BackgroundBytes / 16;
}
