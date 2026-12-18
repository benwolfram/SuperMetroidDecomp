using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Bosses.MotherBrain.Artwork;

namespace SuperMetroid.AssetExtraction.Bosses.MotherBrain;

/// <summary>Reads the baby Metroid's pulse and target colours in its fight from the cartridge.</summary>
public static partial class BabyMetroidColorExtractor
{
    /// <summary>The eight frames of its normal pulse, and the sidehopper, baby Metroid and dead sidehopper targets.</summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">A colour sets bit 15.</exception>
    internal static BabyMetroidColorCatalog Decode(ISnesAddressSpace bus)
    {
        RgbColor[][] normal = [.. Enumerable.Range(0, BabyMetroidColorDefinitions.NormalFrameCount).Select(frame => Row(
            MotherBrainSourceDefinitions.BabyMetroidEnemy.NormalCycle +
                frame * BabyMetroidColorDefinitions.NormalColorsPerFrame * MotherBrainSourceDefinitions.ColorWordBytes,
            BabyMetroidColorDefinitions.NormalColorsPerFrame))];
        return new(normal,
            Row(MotherBrainSourceDefinitions.BabyMetroidEnemy.SidehopperTarget, BabyMetroidColorDefinitions.TargetColorCount),
            Row(MotherBrainSourceDefinitions.BabyMetroidEnemy.BabyMetroidTarget, BabyMetroidColorDefinitions.TargetColorCount),
            Row(MotherBrainSourceDefinitions.BabyMetroidEnemy.DeadSidehopperTarget, BabyMetroidColorDefinitions.TargetColorCount));

        RgbColor[] Row(int source, int count) => CartridgeColours.Row(bus, source, count, "Shitroid");
    }
}
