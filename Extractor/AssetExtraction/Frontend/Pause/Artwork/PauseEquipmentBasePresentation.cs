using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Pause.Artwork;

/// <summary>
/// The equipment page's base art, independent of the inventory and reserve patches (#1615): all 1024 cells.
/// </summary>
public sealed partial class PauseEquipmentBasePresentation
{
    /// <summary>The page's every cell, in row-major order.</summary>
    private readonly BackgroundTile[] tilemap;
    /// <summary>Keeps every cell.</summary>
    internal PauseEquipmentBasePresentation(BackgroundTile[] tilemap) => this.tilemap = tilemap;

    /// <summary>The whole 32-by-32 tilemap.</summary>
    /// <returns>A new caller-owned 1024-tile tilemap in row-major order.</returns>
    public BackgroundTile[] CreateTilemap() => (BackgroundTile[])tilemap.Clone();

}
