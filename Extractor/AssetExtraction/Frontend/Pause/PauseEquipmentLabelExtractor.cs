using System.Collections.Immutable;
using SuperMetroid.Core.Frontend.Pause;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Frontend.Pause.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Pause.Artwork;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Pause;

/// <summary>Decodes the equipment page's labels.</summary>
public static partial class PauseEquipmentLabelExtractor
{
    /// <summary>
    /// Every equipment label's place and tiles, read through the cartridge's label tables, the Hyper Beam's label in the
    /// Wave Beam's place, and the blank strip.
    /// </summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">The Hyper Beam's label table is not one label among blanks, or a label is out of place.</exception>
    internal static PauseEquipmentLabelPresentation Decode(ISnesAddressSpace bus)
    {
        var labels = new Dictionary<PauseEquipmentLabelId, PauseEquipmentLabelPlace>();
        // The cartridge's label tables list each column's labels in the column's cursor order.
        foreach (ImmutableArray<PauseUpgradeControl> column in PauseEquipmentControls.UpgradeColumns)
        {
            PauseEquipmentCategory category = column[0].Category;
            PauseEquipmentLabelTables tables = PauseMenuSourceDefinitions.EquipmentLabelTables[category];
            for (int item = 0; item < column.Length; item++)
            {
                int destination = RomDataReader.ReadWordFixedBank(bus, tables.Places + item * 2);
                int source = RomDataReader.ReadWordFixedBank(bus, tables.Labels + item * 2);
                labels.Add(column[item].Label, new(
                    ((destination - PauseMenuSourceDefinitions.EquipmentTilemapBase) / 2) % PauseEquipmentLabelArtworkDefinitions.TilemapColumns,
                    ((destination - PauseMenuSourceDefinitions.EquipmentTilemapBase) / 2) / PauseEquipmentLabelArtworkDefinitions.TilemapColumns,
                    ReadTiles(bus, source, PauseEquipmentLabelWidths.WordCount(category), column[item].Anchor)));
            }
        }

        // The cartridge's Hyper label table lists a strip for each beam in the beams' order, and gives Hyper's only nonblank
        // strip the Wave Beam's place, where Hyper's label shows.
        PauseUpgradeControl hyperBeamPlace = PauseEquipmentControls.Wave;
        int hyperItem = PauseEquipmentControls.Beams.IndexOf(hyperBeamPlace);
        int hyper = RomDataReader.ReadWordFixedBank(bus, PauseMenuSourceDefinitions.HyperBeamLabels +
            hyperItem * sizeof(ushort));
        for (int index = 0; index < PauseEquipmentControls.Beams.Length; index++)
        {
            int pointer = RomDataReader.ReadWordFixedBank(bus,
                PauseMenuSourceDefinitions.HyperBeamLabels + index * sizeof(ushort));
            int expected = index == hyperItem
                ? hyper : PauseMenuSourceDefinitions.BlankEquipmentLabel;
            if (pointer != expected)
                throw new InvalidDataException("Native Hyper Beam pause pointers do not match the compiled one-label layout.");
        }
        labels.Add(PauseEquipmentLabelId.Hyper, labels[hyperBeamPlace.Label] with
        {
            Tiles = ReadTiles(bus, hyper, PauseEquipmentLabelArtworkDefinitions.EquipmentWords, "Beam.Hyper"),
        });
        return PauseEquipmentLabelPresentation.Create(labels, ReadTiles(bus, PauseMenuSourceDefinitions.BlankEquipmentLabel,
            PauseEquipmentLabelArtworkDefinitions.EquipmentWords, "Equipment.Blank"), PauseEquipmentLabelArtworkDefinitions.DisabledPalette);
    }

    /// <summary>The tiles of a bank-$82 label tilemap.</summary>
    private static BackgroundTile[] ReadTiles(ISnesAddressSpace bus, int source, int count, string name) =>
        Enumerable.Range(0, count)
            .Select(index => PauseTileWords.Tile(RomDataReader.ReadWordFixedBank(bus,
                CartridgeBankWindow.At(PauseMenuSourceDefinitions.MenuBank, unchecked((ushort)(source + index * 2)))), $"{name}.{index}"))
            .ToArray();
}
