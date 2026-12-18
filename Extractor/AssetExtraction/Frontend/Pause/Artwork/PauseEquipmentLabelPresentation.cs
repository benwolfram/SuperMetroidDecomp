using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Pause;
using SuperMetroid.Core.Frontend.Pause.Artwork;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Pause.Artwork;

/// <summary>Editable label artwork and placement for the pause equipment page, kept as extracted (#1615).</summary>
public sealed partial class PauseEquipmentLabelPresentation
{
    /// <summary>Each label's extracted placement and tiles.</summary>
    private readonly Dictionary<PauseEquipmentLabelId, CompiledLabel> labels;
    /// <summary>The extracted nine-cell blank strip used when inventory text is absent.</summary>
    private readonly BackgroundTile[] blank;

    /// <summary>Keeps the extracted labels, blank strip and disabled palette.</summary>
    private PauseEquipmentLabelPresentation(Dictionary<PauseEquipmentLabelId, CompiledLabel> labels, BackgroundTile[] blank,
        int disabledPalette)
    {
        this.labels = labels;
        this.blank = blank;
        DisabledPalette = disabledPalette;
    }

    /// <summary>Colour variant 0..7 substituted into collected but unequipped labels; the retail gray-text variant is three.</summary>
    public int DisabledPalette { get; }
    /// <summary>
    /// The equipment-page cells a write of <paramref name="label"/> covers, first to last (#1467): an ordinary label's own
    /// width, and Hyper's five displayed cells.
    /// </summary>
    internal IEnumerable<int> PageCells(PauseEquipmentLabelId label)
    {
        CompiledLabel compiled = labels[label];
        return Enumerable.Range(compiled.PageCell, PauseEquipmentLabelWidths.WordCount(PauseEquipmentLabelDefinitions.Labels[label].ShownWidth));
    }

    /// <summary>Clears uncollected strips, recolors collected but unequipped strips, and replaces ordinary beam labels with Hyper when active.</summary>
    public void ApplyInventory(Span<BackgroundTile> tilemap, SuperMetroid.Core.Progression.SamusBeamFlags collectedBeams, SuperMetroid.Core.Progression.SamusBeamFlags equippedBeams,
        SuperMetroid.Core.Progression.SamusEquipmentFlags collectedItems, SuperMetroid.Core.Progression.SamusEquipmentFlags equippedItems, bool hyperBeam)
    {
        ValidateTilemap(tilemap);
        if (hyperBeam)
        {
            foreach (PauseUpgradeControl beam in PauseEquipmentControls.Beams)
            {
                CompiledLabel destination = labels[beam.Label];
                WriteBlank(tilemap.Slice(destination.PageCell, PauseEquipmentLabelArtworkDefinitions.BeamWords));
            }
            CompiledLabel hyper = labels[PauseEquipmentLabelId.Hyper];
            hyper.CopyTo(tilemap.Slice(hyper.PageCell, PauseEquipmentLabelArtworkDefinitions.BeamWords));
        }
        foreach (PauseUpgradeControl control in PauseEquipmentControls.Upgrades)
        {
            if (control.Category == PauseEquipmentCategory.Beams && hyperBeam) continue;

            PauseUpgrade upgrade = control.Upgrade;
            CompiledLabel label = labels[control.Label];
            Span<BackgroundTile> destination = tilemap.Slice(label.PageCell, label.CellCount);
            if (!upgrade.IsIn(collectedBeams, collectedItems))
                WriteBlank(destination);
            else
            {
                label.CopyTo(destination);
                if (!upgrade.IsIn(equippedBeams, equippedItems)) Recolor(destination, DisabledPalette);
            }
        }
    }

    /// <summary>
    /// Builds the presentation from every label's place and tiles, the blank strip and the disabled colour set, checking
    /// each label lies on the page, holds its width's tiles and overlaps neither another label nor the wireframe or reserve
    /// cells.
    /// </summary>
    /// <param name="places">Each label's place and tiles.</param>
    /// <param name="blank">The blank strip.</param>
    /// <param name="disabledPalette">The colour set of a collected but unequipped label.</param>
    /// <exception cref="InvalidDataException">A label is missing, misshapen or out of place.</exception>
    internal static PauseEquipmentLabelPresentation Create(Dictionary<PauseEquipmentLabelId, PauseEquipmentLabelPlace> places, BackgroundTile[] blank,
        int disabledPalette)
    {
        if (blank.Length != PauseEquipmentLabelArtworkDefinitions.EquipmentWords)
            throw new InvalidDataException("Pause equipment labels require nine blank cells.");
        PauseEquipmentLabelId[] expected = Enum.GetValues<PauseEquipmentLabelId>();
        if (places.Count != expected.Length)
            throw new InvalidDataException("Pause equipment labels require the fourteen ordinary labels and Hyper exactly once.");
        var compiled = new Dictionary<PauseEquipmentLabelId, CompiledLabel>();
        var occupied = new HashSet<int>();
        foreach (PauseEquipmentLabelId id in expected)
        {
            PauseEquipmentLabelPlace label = places[id];
            PauseEquipmentLabelDefinition definition = PauseEquipmentLabelDefinitions.Labels[id];
            int words = PauseEquipmentLabelWidths.WordCount(definition.StoredWidth);
            if (label.Tiles.Length != words ||
                (uint)label.Column >= PauseEquipmentLabelArtworkDefinitions.TilemapColumns ||
                (uint)label.Row >= PauseEquipmentLabelArtworkDefinitions.TilemapRows ||
                label.Column + PauseEquipmentLabelWidths.WordCount(definition.ShownWidth) > PauseEquipmentLabelArtworkDefinitions.TilemapColumns)
                throw new InvalidDataException($"Pause equipment label {id} has invalid cells or placement.");
            int destinationCell = label.Row * PauseEquipmentLabelArtworkDefinitions.TilemapColumns + label.Column;
            if (!definition.BorrowsPageCells)
            {
                for (int cell = destinationCell; cell < destinationCell + words; cell++)
                {
                    if (PauseEquipmentBaseTiles.IsNonInventoryLiveOwnedCell(cell))
                        throw new InvalidDataException($"Pause equipment label {id} overlaps wireframe or reserve state at cell {cell}.");
                    if (!occupied.Add(cell)) throw new InvalidDataException($"Pause equipment label {id} overlaps another label.");
                }
            }
            compiled.Add(id, new CompiledLabel(destinationCell, label.Tiles));
        }
        return new(compiled, blank, disabledPalette);
    }
    /// <summary>
    /// Uncollected labels and Hyper's discarded beam slots show the extracted blank strip across their selected width.
    /// </summary>
    private void WriteBlank(Span<BackgroundTile> destination) => blank.AsSpan(0, destination.Length).CopyTo(destination);

    /// <summary>Rejects partial tilemaps so fixed label destinations remain within the complete 32-by-32 pause tilemap.</summary>
    private static void ValidateTilemap(Span<BackgroundTile> tilemap)
    {
        if (tilemap.Length != PauseEquipmentLabelArtworkDefinitions.TilemapColumns * PauseEquipmentLabelArtworkDefinitions.TilemapRows)
            throw new ArgumentException("Pause equipment labels require a complete 32x32 tilemap.", nameof(tilemap));
    }

    /// <summary>Changes each tile's colour variant while retaining its character, priority and mirroring.</summary>
    private static void Recolor(Span<BackgroundTile> tiles, int palette)
    {
        foreach (ref BackgroundTile tile in tiles)
            tile = tile with { ColourVariant = palette };
    }

    /// <summary>One label's extracted placement and tiles.</summary>
    /// <param name="pageCell">The equipment-page cell the label's first tile shows in.</param>
    /// <param name="tiles">The label's extracted tiles, first to last.</param>
    private sealed partial class CompiledLabel(int pageCell, BackgroundTile[] tiles)
    {
        /// <summary>The extracted equipment-page cell of the label's first tile.</summary>
        internal int PageCell => pageCell;
        /// <summary>The label strip's width, as extracted.</summary>
        internal int CellCount => tiles.Length;

        /// <summary>Writes the label's first <paramref name="destination"/>-length tiles.</summary>
        internal void CopyTo(Span<BackgroundTile> destination) => tiles.AsSpan(0, destination.Length).CopyTo(destination);
    }
}
