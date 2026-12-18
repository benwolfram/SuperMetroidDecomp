namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>The extracted arm-cannon artwork files and their fixed table dimensions, separate from open/close mechanics.</summary>
public static partial class SamusArmCannonArtworkFormat
{
    /// <summary>
    /// The 656 extracted bytes of the drawing window, $90:C9D9 through $CC68 (#1638): the pose descriptors, then the
    /// special-attack cost table and the first bytes of the routine after it, which the cover's draw reads as displacements
    /// at the later animation frames the up-aiming transitions and landings show. The last byte is the vertical displacement
    /// of the left-facing aim-up transition descriptor at animation frame 37, the farthest any pose shows; the extractor fails
    /// rather than install a shown frame whose displacement lies past the window.
    /// </summary>
    public const int DrawingDataByteCount = 656;
    /// <summary>Bytes of one extracted cover tile: a single 4bpp 8x8 character.</summary>
    public const int CoverTileByteCount = 32;
}
