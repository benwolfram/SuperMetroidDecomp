using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Rooms;

namespace SuperMetroid.AssetExtraction.Bosses;

/// <summary>One of Kraid's 32-by-11 head frames of placed BG2 tiles.</summary>
public sealed partial class KraidHeadTilemapAtlas
{
    /// <summary>Owned 32-column BG2 tiles the Kraid head-copy operation places.</summary>
    private readonly BackgroundTile[] tiles;
    /// <summary>Keeps the frame's tiles.</summary>
    private KraidHeadTilemapAtlas(BackgroundTile[] tiles) => this.tiles = tiles;

    /// <summary>Read-only view of all 352 placed BG2 tiles in 32-column row-major order, with each tile's colour variant, priority and mirroring, for the head-copy operation at $A7:AF3D.</summary>
    public ReadOnlyMemory<BackgroundTile> Tiles => tiles;

    /// <summary>The head frame of <paramref name="tilemap"/>: 352 little-endian tilemap entries in 32-column row-major order.</summary>
    /// <exception cref="InvalidDataException">The source length is incorrect.</exception>
    internal static KraidHeadTilemapAtlas Decode(ReadOnlySpan<byte> tilemap) =>
        tilemap.Length == KraidWorkingMapDefinitions.HeadImageCells * sizeof(ushort)
            ? new(BackgroundTileWords.ToTiles(tilemap))
            : throw new InvalidDataException("Kraid head tilemap source has wrong length.");}
