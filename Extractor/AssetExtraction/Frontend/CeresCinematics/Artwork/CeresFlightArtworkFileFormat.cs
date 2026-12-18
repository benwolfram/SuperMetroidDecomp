namespace SuperMetroid.AssetExtraction.Frontend.CeresCinematics.Artwork;

/// <summary>File identities and exact geometry of the extracted Ceres approach artwork.</summary>
public static partial class CeresFlightArtworkFileFormat
{
    /// <summary>The chunky 8-bpp pixels of one Mode 7 floor character.</summary>
    public const int FloorCharacterBytes = 64;
    /// <summary>Exact chunky Mode-7 character length, 16384 bytes for 256 characters at 64 bytes each.</summary>
    public const int FloorByteCount = 256 * FloorCharacterBytes;
    /// <summary>Number of tile cells per row in each view's editing-array layout, not the full Mode-7 map stride.</summary>
    public const int MapWidth = 32;
    /// <summary>Number of tile-cell rows in each view's editing-array layout.</summary>
    public const int MapHeight = 24;
    /// <summary>Number of one-byte tile indices in each front or rear tile slice: 768.</summary>
    public const int MapCellsPerView = MapWidth * MapHeight;
    /// <summary>The cells of the front and rear views together, front first.</summary>
    public const int MapCellCount = 2 * MapCellsPerView;
    /// <summary>The destruction's shared sprite characters loaded over the start of the station's: 208 of them.</summary>
    public const int SharedObjectCharacterBytes = 208 * ObjectCharacterBytes;
    /// <summary>The planar bytes of one 4-bpp OBJ character.</summary>
    public const int ObjectCharacterBytes = 32;
    /// <summary>Exact planar 4-bpp OBJ character length, 16384 bytes for 512 characters at 32 bytes each.</summary>
    public const int ObjectByteCount = 512 * ObjectCharacterBytes;
}
