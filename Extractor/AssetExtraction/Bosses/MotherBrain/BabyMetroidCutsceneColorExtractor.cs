using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.Core.Bosses.MotherBrain;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Bosses.MotherBrain.Artwork;

namespace SuperMetroid.AssetExtraction.Bosses.MotherBrain;

/// <summary>Reads the colours of the baby Metroid in Mother Brain's cutscene from the cartridge: its first image and its death fade.</summary>
public static partial class BabyMetroidCutsceneColorExtractor
{
    /// <summary>The baby's first fifteen colours and each of its six fade images' fourteen.</summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">A colour sets bit 15.</exception>
    internal static BabyMetroidCutsceneColorCatalog Decode(ISnesAddressSpace bus) => new(
        CartridgeColours.Row(bus, MotherBrainSourceDefinitions.BabyMetroid.InitialColors, BabyMetroidCutsceneColorFormat.InitialColorCount, "Cutscene Baby"),
        [.. Enumerable.Range(0, BabyMetroidCutsceneColorDefinitions.FadeFrameCount).Select(frame => CartridgeColours.Row(bus,
            MotherBrainSourceDefinitions.BabyMetroid.FadeColors(frame), BabyMetroidCutsceneColorFormat.FadeColorCount, "Cutscene Baby"))]);
}
