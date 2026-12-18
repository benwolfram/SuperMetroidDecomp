using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.Core;
using SuperMetroid.Core.Bosses.MotherBrain;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Bosses.MotherBrain.Artwork;

namespace SuperMetroid.AssetExtraction.Bosses.MotherBrain;

/// <summary>Decodes Mother Brain's colours for each health band.</summary>
internal static partial class MotherBrainHealthPaletteExtractor
{
    /// <summary>
    /// Her body's and rear legs' colours in each health band, highest band first, followed from the cartridge's body and
    /// rear-leg pointer tables.
    /// </summary>
    /// <param name="bus">The cartridge.</param>
    internal static MotherBrainHealthPalettePresentation Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        IReadOnlyList<MotherBrainHealthBand> bands = MotherBrainHealthBandDefinitions.HighestFirst;
        return new(Rows(MotherBrainSourceDefinitions.Palettes.HealthBodyPointerTable, "body"),
            Rows(MotherBrainSourceDefinitions.Palettes.HealthRearLegPointerTable, "rear legs"));

        KeyedColourRows<MotherBrainHealthBand> Rows(int table, string name) => new(
            CartridgeColours.TableRows(MotherBrainSourceDefinitions.Palettes.HealthTableOrder, bands, state => CartridgeColours.RowAsShown(bus,
                MotherBrainSourceDefinitions.Palettes.PaletteBank | bus.ReadCartridgeWord(table + state * sizeof(ushort)),
                MotherBrainRainbowPaletteGeometry.ColorCount)),
            bands, MotherBrainRainbowPaletteGeometry.ColorCount, $"Mother Brain {name}");
    }
}
