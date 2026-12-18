using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.Core.Bosses.Phantoon;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Bosses.Phantoon.Artwork;

namespace SuperMetroid.AssetExtraction.Bosses;

/// <summary>Reads Phantoon's health-band, fade-out and ship power-on target colours from the cartridge.</summary>
public static partial class PhantoonColorExtractor
{
    /// <summary>
    /// Each health band's palette, highest band first; the fade-out target; and each part the power-on fades, with its
    /// target colours.
    /// </summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">A colour sets bit 15.</exception>
    internal static PhantoonColorCatalog Decode(ISnesAddressSpace bus) => new(
        PhantoonHealthBandDefinitions.HighestFirst.ToDictionary(band => band,
            band => CartridgeColours.Row(bus, PhantoonSourceDefinitions.HealthBandColors +
                PhantoonSourceDefinitions.HealthBandPalettes[band] * PhantoonColorFormat.HealthBandColorCount * sizeof(ushort),
                PhantoonColorFormat.HealthBandColorCount, "Phantoon")),
        CartridgeColours.Row(bus, PhantoonSourceDefinitions.FadeOutColors, PhantoonColorFormat.FadeOutCount, "Phantoon"),
        PhantoonColorFormat.PoweredParts.ToDictionary(part => part,
            part => CartridgeColours.Row(bus, PhantoonSourceDefinitions.PowerOnColors +
                PhantoonSourceDefinitions.PowerOnGroups[part] * PhantoonColorFormat.PoweredPartColourCount * sizeof(ushort),
                PhantoonColorFormat.PoweredPartColourCount, "Phantoon")));
}
