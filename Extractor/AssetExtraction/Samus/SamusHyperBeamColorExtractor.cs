using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Reads the Hyper Beam's full-body palettes from the cartridge.</summary>
public static partial class SamusHyperBeamColorExtractor
{
    /// <summary>The Hyper Beam's ten full-body palettes, in the cartridge's order.</summary>
    /// <param name="bus">The cartridge.</param>
    internal static SamusHyperBeamColors Decode(ISnesAddressSpace bus) => new(
        [.. Enumerable.Range(0, SamusHyperBeamColorFormat.FrameCount).Select(frame =>
            CartridgeColours.RowAsShown(bus, Address(frame), SamusHyperBeamColorFormat.ColorsPerFrame))]);

    /// <summary>Where the cartridge holds the Hyper Beam's suit colours shown at <paramref name="frame"/>: later frames descend.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="frame"/> is past the cycle's frames.</exception>
    internal static int Address(int frame) => (uint)frame < SamusHyperBeamColorFormat.FrameCount
        ? SamusSourceDefinitions.HyperBeamPalettes.Value - frame * SamusSourceDefinitions.HyperBeamPaletteStride
        : throw new ArgumentOutOfRangeException(nameof(frame));
}
