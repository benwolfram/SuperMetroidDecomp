using SuperMetroid.Core.Progression;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Pause.Artwork;

/// <summary>
/// The pause backdrops, including the areas' lettering (#1615): every area's 1024 cells and the button page's 512 cells.
/// </summary>
public sealed partial class PauseBackdropPresentation
{
    /// <summary>Every area's backdrop.</summary>
    private readonly IReadOnlyDictionary<AreaId, BackgroundTile[]> areas;
    /// <summary>The button page.</summary>
    private readonly BackgroundTile[] buttons;
    /// <summary>Retains the backdrops and button page.</summary>
    private PauseBackdropPresentation(IReadOnlyDictionary<AreaId, BackgroundTile[]> areas, BackgroundTile[] buttons)
    { this.areas = areas; this.buttons = buttons; }

    /// <summary>Materializes the selected 32-by-16 button/foreground image without caching or modifying the presentation.</summary>
    /// <returns>A new caller-owned array of 512 tiles in row-major order, which the extractor pictures the button page from.</returns>
    public BackgroundTile[] CreateButtonTilemap() => (BackgroundTile[])buttons.Clone();

    /// <summary>Copies the selected area's complete 32-by-32 backdrop cells, including its authored area lettering, into the extractor's page buffer for picturing.</summary>
    /// <param name="destination">The extractor's page buffer; tiles outside the 32-by-32 image remain unchanged.</param>
    /// <param name="area">Retail area whose extracted backdrop is selected; the native Ceres label is COLONY.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="area"/> is not a retail area.</exception>
    public void LoadTo(Span<BackgroundTile> destination, AreaId area)
    {
        var selected = areas[area];
        Ensure.BetweenInclusive(PauseBackdropDefinitions.Cells, int.MaxValue, destination.Length);
        selected.AsSpan().CopyTo(destination);
    }

    /// <summary>
    /// Builds the presentation from its tilemaps (one 1024-cell page per area, plus the 512-cell button page), keeping
    /// every tile.
    /// </summary>
    internal static PauseBackdropPresentation FromTilemaps(Dictionary<AreaId, BackgroundTile[]> areaTilemaps, BackgroundTile[] buttonTilemap)
    {
        Ensure.NotNull(areaTilemaps);
        Ensure.NotNull(buttonTilemap);
        if (areaTilemaps.Count != AreaIds.All.Count)
            throw new InvalidDataException("Pause backdrops require one tilemap per area.");
        if (buttonTilemap.Length != PauseBackdropDefinitions.ButtonCells)
            throw new InvalidDataException("Pause buttons require 512 cells.");
        var areas = new Dictionary<AreaId, BackgroundTile[]>();
        foreach (AreaId area in AreaIds.All)
        {
            BackgroundTile[] tilemap = areaTilemaps.GetValueOrDefault(area) ?? throw new InvalidDataException($"Pause backdrop {area} is missing.");
            if (tilemap.Length != PauseBackdropDefinitions.Cells)
                throw new InvalidDataException($"Pause backdrop {area} requires 1024 cells.");
            areas.Add(area, (BackgroundTile[])tilemap.Clone());
        }
        return new(areas, (BackgroundTile[])buttonTilemap.Clone());
    }
}
