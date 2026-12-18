using SuperMetroid.Core.Enemies.Magdollite;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Enemies.Artwork;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>Reads the Magdollite's glow cycle from the cartridge.</summary>
public static partial class MagdollitePaletteCycleExtractor
{
    /// <summary>The colours each of the cycle's four frames writes over the Magdollite's animated colours.</summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">A colour sets bit 15.</exception>
    internal static MagdollitePaletteCycle Decode(ISnesAddressSpace bus) => new(new ColourRows(
        [.. Enumerable.Range(0, MagdolliteGlowAnimations.Cycle.Count).Select(frame => CartridgeColours.Row(bus,
            EnemySpeciesSourceDefinitions.Magdollite.CycleColors + (frame * EnemySpeciesSourceDefinitions.Magdollite.RowColors +
                MagdollitePaletteCycle.FirstAnimatedColor) * EnemySpeciesSourceDefinitions.ColorWordBytes,
            MagdollitePaletteCycle.AnimatedColorCount, "Magdollite"))],
        MagdolliteGlowAnimations.Cycle.Count, MagdollitePaletteCycle.AnimatedColorCount, "Magdollite palette cycle"));
}
