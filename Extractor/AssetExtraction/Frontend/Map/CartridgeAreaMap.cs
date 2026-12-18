using SuperMetroid.Core.Map;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Progression;

namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>One area's map and map-station reveal plane as the cartridge holds them (#1416, #1513).</summary>
internal sealed partial class CartridgeAreaMap : IAreaMapView
{
    /// <summary>The cell each map word shows (#1513), in logical 64-by-32 cell order.</summary>
    private readonly MapCell[] cells;

    /// <summary>The map-station reveal mask's bytes.</summary>
    private readonly byte[] stationRevealMask;

    /// <summary>Keeps the area's decoded cells and its reveal mask.</summary>
    internal CartridgeAreaMap(AreaId area, MapCell[] cells, byte[] stationRevealMask)
    {
        Area = area;
        this.cells = cells;
        this.stationRevealMask = stationRevealMask;
    }

    /// <summary>Gets the area whose tilemap and map-station reveal plane these are.</summary>
    public AreaId Area { get; }

    /// <summary>How the cell at logical 64-by-32 coordinates looks, decoded from its word.</summary>
    public MapCell Cell(Position16<MapTiles> cell)
    {
        _ = AreaMapPages.GetTilemapWordIndex(cell);
        return cells[AreaMapSize.Extent.RowMajorIndex(cell)];
    }

    /// <summary>Whether the area's ordinary map station reveals this coordinate.</summary>
    public bool IsRevealedByMapStation(Position16<MapTiles> cell) =>
        (stationRevealMask[AreaMapPages.GetBitByteIndex(cell)] & AreaMapPages.GetBitMask(cell.X)) != 0;

    /// <summary>Whether the tilemap defines a discoverable cell, including secret cells absent from the map-station reveal plane.</summary>
    public bool IsDiscoverable(Position16<MapTiles> cell) => AreaMapExplorationRules.IsDiscoverable(Cell(cell));

    /// <summary>Whether discovering this cell also reveals the logical cell immediately above it.</summary>
    public bool RevealsCellAbove(Position16<MapTiles> cell) => AreaMapExplorationRules.RevealsCellAbove(Cell(cell));
}
