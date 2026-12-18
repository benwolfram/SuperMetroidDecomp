
namespace SuperMetroid.AssetExtraction.Frontend.Ending.Artwork;

/// <summary>File identities and transfer geometry for the three ending backdrops.</summary>
public static partial class EndingFloorArtworkFormat
{
    /// <summary>16384 high-lane character bytes: 256 tiles of 64 chunky eight-bit pixels each.</summary>
    public const int CharacterByteCount = 256 * CharacterBytes;
    /// <summary>The chunky 8-bpp pixels of one Mode 7 character.</summary>
    public const int CharacterBytes = 64;

    /// <summary>Width of one ending backdrop half-map in tile indices.</summary>
    public const int MapWidth = 128;
    /// <summary>Height of the editable backdrop half-map, whose 64 rows are repeated to fill the full 128-row map.</summary>
    public const int MapHeight = 64;
    /// <summary>8192 low-lane tile indices per half-map, loaded into both halves of the map.</summary>
    public const int MapByteCount = MapWidth * MapHeight;
}
