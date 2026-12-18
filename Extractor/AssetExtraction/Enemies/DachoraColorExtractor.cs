using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Enemies.Animals;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Enemies.Artwork;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>Reads the Dachora's colours from the cartridge: its own, and the frames of its speed run and shine.</summary>
public static partial class DachoraColorExtractor
{
    /// <summary>The Dachora's normal palette and each frame of its speed and shine palettes.</summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">A colour sets bit 15.</exception>
    internal static DachoraColorCatalog Decode(ISnesAddressSpace bus)
    {
        return new(Image(EnemySpeciesSourceDefinitions.Dachora.DefaultColors),
            Frames(EnemySpeciesSourceDefinitions.Dachora.SpeedColors),
            Frames(EnemySpeciesSourceDefinitions.Dachora.ShineColors));

        RgbColor[][] Frames(int source) => [.. Enumerable.Range(0, DachoraColorDefinitions.AnimatedFrameCount)
            .Select(frame => Image(source + frame * EnemySpeciesSourceDefinitions.Dachora.ImageBytes))];

        RgbColor[] Image(int source) => CartridgeColours.Row(bus, source, DachoraColorFormat.ColorsPerFrame, "Dachora");
    }
}
