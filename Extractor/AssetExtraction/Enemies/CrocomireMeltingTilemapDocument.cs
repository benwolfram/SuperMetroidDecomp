using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>
/// The extractor's layout of one Crocomire melt image (#1638): the cartridge's tile placements, cartridge data only the extractor
/// composes his body sheet's melt pictures from; mechanics are not configurable.
/// </summary>
public sealed partial record CrocomireMeltingTilemapDocument
{
    /// <summary>Visual tile-layout revision; loading requires <see cref="CrocomireMeltingArtworkFormat.TilemapVersion"/>.</summary>
    public required int Version { get; init; }
    /// <summary>The layout's width in cells, 32: each row of the layout is one row of the image.</summary>
    public required int Width { get; init; }
    /// <summary>The layout's height in cells, 8.</summary>
    public required int Height { get; init; }
    /// <summary>The layout's cells row by row, top first, blank margins included.</summary>
    public required CrocomireMeltingTilemapCell[] Cells { get; init; }
}
