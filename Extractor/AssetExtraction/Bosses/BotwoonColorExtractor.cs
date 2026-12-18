using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Bosses.Botwoon.Artwork;
using SuperMetroid.Core.Bosses.Botwoon;

namespace SuperMetroid.AssetExtraction.Bosses;

/// <summary>Reads Botwoon's eight health-band sprite palettes from the cartridge.</summary>
public static partial class BotwoonColorExtractor
{
    /// <summary>Botwoon's health-band palettes, read from its contiguous table (<c>$B3:971B-$981A</c>).</summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">A colour sets bit 15.</exception>
    internal static BotwoonColorCatalog Decode(ISnesAddressSpace bus) =>
        new(CartridgeColours.TableRows(BotwoonSourceDefinitions.HealthTableOrder, BotwoonHealthBandDefinitions.InOrderShown,
            row => CartridgeColours.Row(bus, BotwoonSourceDefinitions.HealthColors + row * BotwoonColorFormat.ColorsPerPalette * sizeof(ushort),
                BotwoonColorFormat.ColorsPerPalette, "Botwoon")));
}
