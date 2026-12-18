using SuperMetroid.Core.Progression;

namespace SuperMetroid.AssetExtraction.Frontend.Map.Artwork;

/// <summary>Presentation-only page identities and fixed map-screen geometry; no navigation state.</summary>
public static partial class MapScreenDefinitions
{
    /// <summary>The shared world-map foreground page.</summary>
    public static MapScreenPageId WorldForeground => MapScreenPageId.WorldForeground.Instance;
    /// <summary>Number of columns and rows in each complete tilemap page.</summary>
    public const int PageColumns = 32, PageRows = 32;
    /// <summary>Number of tilemap cells in one 32-by-32 page.</summary>
    public const int PageCells = PageColumns * PageRows;
    /// <summary>Serialized byte count of one page of 16-bit tilemap words.</summary>
    public const int PageBytes = PageCells * sizeof(ushort);
    /// <summary>The map tiles a map screen's planes can place: as many as each of the map and pause interface tile sets holds.</summary>
    public const int MapTileCount = 256;
    /// <summary>The map tiles across one row of the room-frame pages' tile set.</summary>
    public const int MapTileColumns = 32;
    /// <summary>Number of playable Zebes areas represented by world and room pages.</summary>
    public const int ZebesAreas = 6;
    /// <summary>Total required page count: one foreground plus two pages per area.</summary>
    public const int PageCount = 1 + ZebesAreas * 2;

    /// <summary>The world-map background page of an area.</summary>
    /// <param name="area">One of the playable Zebes areas.</param>
    public static MapScreenPageId WorldBackground(AreaId area) => new MapScreenPageId.WorldBackground(area);
    /// <summary>The room-map frame page of an area.</summary>
    /// <param name="area">One of the playable Zebes areas.</param>
    public static MapScreenPageId RoomFrame(AreaId area) => new MapScreenPageId.RoomFrame(area);
}
