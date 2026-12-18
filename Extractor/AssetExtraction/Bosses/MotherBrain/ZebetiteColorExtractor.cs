using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Bosses.MotherBrain.Artwork;

namespace SuperMetroid.AssetExtraction.Bosses.MotherBrain;

/// <summary>Reads the Zebetites' pulse colours from the cartridge.</summary>
public static partial class ZebetiteColorExtractor
{
    /// <summary>
    /// The eight pulse frames' two barrier-core colours. Each word is read as the palette hardware shows it, its top bit
    /// dropped.
    /// </summary>
    /// <param name="bus">The cartridge.</param>
    internal static ZebetiteColorCatalog Decode(ISnesAddressSpace bus) => new(
        [.. Enumerable.Range(0, ZebetiteColorFormat.FrameCount).Select(frame =>
            Enumerable.Range(0, ZebetiteColorFormat.ColorsPerFrame).Select(color => RgbColor.FromWordIgnoringTopBit(bus.ReadCartridgeWord(
                MotherBrainSourceDefinitions.Zebetite.PulseColors +
                (frame * ZebetiteColorFormat.ColorsPerFrame + color) * MotherBrainSourceDefinitions.ColorWordBytes))).ToArray())]);
}
