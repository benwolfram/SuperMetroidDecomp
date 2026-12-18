using SuperMetroid.Core.Rooms.Scrolling;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>
/// The scrolling sky's tile rows by vertical world position (#1347). The cartridge streams two pairs of rows a frame
/// into a circular BG2 tilemap (<c>$88:AFA3</c>); each visible row holds the row its sky's chunk shows at that
/// position, so the sky is drawn from the rows directly and nothing is streamed.
/// </summary>
public sealed partial class SkyTilemap
{
    /// <summary>Tile columns in a row; the sky repeats every 256 pixels across.</summary>
    public const int Columns = 32;

    /// <summary>Rows in one chunk: the rows of one tilemap page.</summary>
    internal const int RowsPerChunk = RoomSkyTilemapFormat.RowsPerPage;

    /// <summary>Rows over the 2048-pixel span the chunk positions cover before they repeat: every chunk's rows.</summary>
    internal const int Rows = ScrollingSkyChunks.ChunkCount * RowsPerChunk;

    /// <summary>The tiles of every row, row-major.</summary>
    private readonly BackgroundTile[] tiles = new BackgroundTile[Rows * Columns];

    /// <summary>Reads each row from the page its chunk shows in <paramref name="sky"/>.</summary>
    /// <param name="pages">The extracted sky pages.</param>
    /// <param name="sky">The land or ocean sky.</param>
    public SkyTilemap(ReadOnlySpan<BackgroundTile> pages, ScrollingSky sky)
    {
        Sky = sky;
        for (int row = 0; row < Rows; row++)
        {
            int page = ScrollingSkyChunks.PageOf(sky, row / RowsPerChunk);
            RoomSkyTilemaps.Row(pages, page, row % RowsPerChunk).CopyTo(tiles.AsSpan(row * Columns, Columns));
        }
    }

    /// <summary>The land or ocean sky the rows show.</summary>
    public ScrollingSky Sky { get; }

    /// <summary>The tiles of every row, row-major; every row holds a row of the page its chunk shows.</summary>
    public ReadOnlySpan<BackgroundTile> Tiles => tiles;
}
