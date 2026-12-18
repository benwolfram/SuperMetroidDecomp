using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>A background tilemap's placed tiles, in each 32-by-32 page's cell order.</summary>
public sealed partial class RoomBackgroundTilemapAtlas
{
    /// <summary>The placed tiles in page order, row-major inside each 32-by-32 page.</summary>
    private readonly BackgroundTile[] tiles;
    /// <summary>Keeps a one- or two-page tilemap.</summary>
    internal RoomBackgroundTilemapAtlas(BackgroundTile[] tiles) => this.tiles = tiles;

    /// <summary>The placed tiles in page order, row-major inside each 32-by-32 page.</summary>
    public ReadOnlyMemory<BackgroundTile> Tiles => tiles;

}
