using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Reads the visor's colours from the cartridge.</summary>
public static partial class SamusVisorColorExtractor
{
    /// <summary>The visor's six colours: three as it widens, then three it cycles through.</summary>
    /// <param name="bus">The cartridge.</param>
    internal static SamusVisorColors Decode(ISnesAddressSpace bus) =>
        new(CartridgeColours.RowAsShown(bus, Address(0), SamusVisorColorFormat.ColorCount));

    /// <summary>
    /// Where the cartridge holds visor colour <paramref name="colour"/> of the six, the X-ray widening's three first and the
    /// visor's cycle's three after them.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="colour"/> is past the six.</exception>
    internal static int Address(int colour) => (uint)colour < SamusVisorColorFormat.ColorCount
        ? SamusSourceDefinitions.VisorColors.Value + colour * sizeof(ushort)
        : throw new ArgumentOutOfRangeException(nameof(colour));
}
