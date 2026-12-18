using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Bosses.SporeSpawn.Artwork;
using SuperMetroid.Core.Bosses.SporeSpawn;

namespace SuperMetroid.AssetExtraction.Bosses;

/// <summary>Reads Spore Spawn's spore, health and death colour images from the cartridge.</summary>
public static partial class SporeSpawnColorExtractor
{
    /// <summary>
    /// The spores' palette, the four health bands' body images (highest band first), and the death sequence's sprite,
    /// level and background images, from bank $A5 at $E359, $E379, $E3F9, $E4F9 and $E5D9. Every image holds all sixteen
    /// colours of its palette, colour zero among them, in the cartridge's order.
    /// </summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">A colour sets bit 15.</exception>
    internal static SporeSpawnColorCatalog Decode(ISnesAddressSpace bus)
    {
        return new(
            Image(SporeSpawnSourceDefinitions.SporeColors),
            CartridgeColours.TableRows(SporeSpawnSourceDefinitions.HealthTableOrder, SporeSpawnHealthBandDefinitions.HighestFirst,
                row => Image(SporeSpawnSourceDefinitions.HealthColors + row * SporeSpawnSourceDefinitions.ImageBytes)),
            Images(SporeSpawnSourceDefinitions.DeathSpriteColors, SporeSpawnColorFormat.DeathSpriteFrameCount),
            Images(SporeSpawnSourceDefinitions.DeathLevelColors, SporeSpawnColorFormat.DeathSceneFrameCount),
            Images(SporeSpawnSourceDefinitions.DeathBackgroundColors, SporeSpawnColorFormat.DeathSceneFrameCount));

        RgbColor[][] Images(int source, int count) =>
            [.. Enumerable.Range(0, count).Select(frame => Image(source + frame * SporeSpawnSourceDefinitions.ImageBytes))];

        RgbColor[] Image(int source) => CartridgeColours.Row(bus, source, SporeSpawnColorFormat.ColorsPerFrame, "Spore Spawn");
    }
}
