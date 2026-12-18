using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Fx;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Reads only the authored Hyper Beam palette-FX color words from the validated cartridge.</summary>
public static partial class HyperBeamFxColorExtractor
{
    /// <summary>The ten eight-colour payloads of Hyper Beam palette-FX program $8D:D900, without its duration and terminator words.</summary>
    /// <param name="bus">The cartridge.</param>
    internal static HyperBeamFxColorSet Decode(ISnesAddressSpace bus) =>
        new(PaletteFxColorExtraction.ReadFrames(Ensure.NotNull(bus), HyperBeamPaletteFxColorDefinitions.ColorFrames));
}
