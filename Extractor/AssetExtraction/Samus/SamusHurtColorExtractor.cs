using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Reads Samus's hurt-flash palettes from the cartridge.</summary>
public static partial class SamusHurtColorExtractor
{
    /// <summary>The palette Samus flashes to when hurt, and the one the intro uses in its place.</summary>
    /// <param name="bus">The cartridge.</param>
    internal static SamusHurtColors Decode(ISnesAddressSpace bus) => new(
        CartridgeColours.RowAsShown(bus, Address(SamusHurtColorVariant.Hurt), SamusHurtColorFormat.ColorsPerPalette),
        CartridgeColours.RowAsShown(bus, Address(SamusHurtColorVariant.Intro), SamusHurtColorFormat.ColorsPerPalette));

    /// <summary>Where the cartridge holds <paramref name="variant"/>'s sixteen colours: its colour zero's word.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="variant"/> is no flash palette.</exception>
    internal static int Address(SamusHurtColorVariant variant) => variant switch
    {
        SamusHurtColorVariant.Hurt => SamusSourceDefinitions.HurtFlashColors.Value,
        SamusHurtColorVariant.Intro => SamusSourceDefinitions.IntroHurtFlashColors.Value,
        _ => throw new ArgumentOutOfRangeException(nameof(variant), variant, "No such flash palette."),
    };

}
