using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Bosses.Draygon.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Draygon;
using SuperMetroid.Core.Bosses.Draygon;

namespace SuperMetroid.AssetExtraction.Bosses;

/// <summary>Reads Draygon's four palette transfers and its eight health bands' colours from the cartridge.</summary>
public static partial class DraygonColorExtractor
{
    /// <summary>Draygon's intro, background, sprite and white-flash palettes, and each health band's colours, highest band first.</summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">A colour sets bit 15.</exception>
    internal static DraygonColorCatalog Decode(ISnesAddressSpace bus) => new(
        CartridgeColours.Row(bus, DraygonSourceDefinitions.IntroColors, DraygonColorDefinitions.IntroCount, "Draygon"),
        CartridgeColours.Row(bus, DraygonSourceDefinitions.BackgroundColors, DraygonColorDefinitions.BackgroundCount, "Draygon"),
        CartridgeColours.Row(bus, DraygonSourceDefinitions.SpriteColors, DraygonColorDefinitions.SpriteCount, "Draygon"),
        CartridgeColours.Row(bus, DraygonSourceDefinitions.WhiteFlashColors, DraygonColorDefinitions.WhiteFlashCount, "Draygon"),
        CartridgeColours.TableRows(DraygonSourceDefinitions.HealthTableOrder, DraygonHealthBandDefinitions.HighestFirst,
            row => CartridgeColours.Row(bus, DraygonSourceDefinitions.HealthBandColors + row * DraygonColorDefinitions.HealthBandColorCount * sizeof(ushort),
                DraygonColorDefinitions.HealthBandColorCount, "Draygon")));
}
