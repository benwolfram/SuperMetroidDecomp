using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Samus.Artwork;
using SuperMetroid.Core.Samus.Colours;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Reads the three suits' palettes from the cartridge.</summary>
public static partial class SamusSuitColorExtractor
{
    /// <summary>The Power, Varia and Gravity suits' palettes.</summary>
    /// <param name="bus">The cartridge.</param>
    internal static SamusSuitColors Decode(ISnesAddressSpace bus) => new(Palette(bus, SamusSuit.Power), Palette(bus, SamusSuit.Varia),
        Palette(bus, SamusSuit.Gravity));

    /// <summary>One suit's palette.</summary>
    private static RgbColor[] Palette(ISnesAddressSpace bus, SamusSuit suit) =>
        CartridgeColours.RowAsShown(bus, Address(suit), SamusSuitColorFormat.ColorsPerSuit);

    /// <summary>Where the cartridge holds <paramref name="suit"/>'s ordinary palette: its colour zero's word.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="suit"/> is no suit Samus wears.</exception>
    internal static int Address(SamusSuit suit) => suit switch
    {
        SamusSuit.Power => SamusSourceDefinitions.PowerSuitPalette.Value,
        SamusSuit.Varia => SamusSourceDefinitions.VariaSuitPalette.Value,
        SamusSuit.Gravity => SamusSourceDefinitions.GravitySuitPalette.Value,
        _ => throw new ArgumentOutOfRangeException(nameof(suit), suit, "Samus has no such suit."),
    };
}
