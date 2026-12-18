using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Pause.Artwork;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Pause.Artwork;

/// <summary>
/// The wireframes, which the extractor reads to picture the equipment page (#1615): every variant's 136 cells.
/// It cannot change which equipment selects a visual.
/// </summary>
public sealed partial class PauseWireframePresentation
{
    /// <summary>The four equipment wireframe variants' cells, in eight-column row order.</summary>
    private readonly Dictionary<PauseWireframe, BackgroundTile[]> frames;
    /// <summary>Keeps the variants.</summary>
    internal PauseWireframePresentation(Dictionary<PauseWireframe, BackgroundTile[]> frames) => this.frames = frames;

    /// <summary>Patches the selected eight-column, seventeen-row wireframe into the equipment page at tile (12, 7), matching native <c>EquipmentScreen_WriteSamusWireframeTilemap</c> at <c>$82:B20C</c>; leaves all other cells untouched and does not choose the inventory variant or queue VRAM.</summary>
    /// <param name="equipmentPage">Complete 32-by-32 equipment page.</param>
    /// <param name="wireframe">One of the four compiled Power/Varia and regular/Hi-Jump visual variants.</param>
    public void ApplyTo(Span<BackgroundTile> equipmentPage, PauseWireframe wireframe)
    {
        if (!frames.TryGetValue(wireframe, out BackgroundTile[]? source)) throw new ArgumentOutOfRangeException(nameof(wireframe));
        Ensure.LengthEqual(equipmentPage, PauseWireframeDefinitions.PageTiles);
        for (int row = 0; row < PauseWireframeDefinitions.Rows; row++)
            source.AsSpan(row * PauseWireframeDefinitions.Columns, PauseWireframeDefinitions.Columns)
                .CopyTo(equipmentPage[(PauseWireframeDefinitions.FirstPageTile + row * PauseWireframeDefinitions.PageColumns)..]);
    }

}
