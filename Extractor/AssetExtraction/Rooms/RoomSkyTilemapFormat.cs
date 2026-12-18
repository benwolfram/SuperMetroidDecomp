using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction.Rooms;

/// <summary>The scrolling sky's seven tilemap pages and their extracted file names.</summary>
public static partial class RoomSkyTilemapFormat
{
    /// <summary>One native 32x32 page of 16-bit BG tile words.</summary>
    public const int PageByteCount = RoomBackgroundTilemapFormat.BytesPerPage;
    /// <summary>The sky's pages, which the land and ocean skies show in their own runs.</summary>
    public const int PageCount = 7;

    /// <summary>Rows in one 32-by-32 page.</summary>
    public const int RowsPerPage = 32;

    /// <summary>Tiles in one sky page: 32 rows of 32.</summary>
    public const int PageTiles = RowsPerPage * RowsPerPage;
}
