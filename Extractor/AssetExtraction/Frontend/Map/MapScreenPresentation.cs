using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Frontend.Map.Artwork;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>
/// The map screen's pages as tile grids: the world map's foreground and each area's background and room frame. Only the
/// extractor reads them; it pictures each page once (#1467).
/// </summary>
public sealed partial class MapScreenPresentation
{
    /// <summary>The named map pages, each 1024 placed tiles in 32-column row order.</summary>
    private readonly Dictionary<MapScreenPageId, BackgroundTile[]> pages;
    /// <summary>Takes ownership of the pages.</summary>
    internal MapScreenPresentation(Dictionary<MapScreenPageId, BackgroundTile[]> pages) => this.pages = pages;

    /// <summary>The named page's tiles, row by row.</summary>
    internal ReadOnlySpan<BackgroundTile> Page(MapScreenPageId page) => pages[page];
}
