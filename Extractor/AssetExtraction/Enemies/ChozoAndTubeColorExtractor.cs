using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Enemies.Artwork;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>Reads the colours of the cracked glass tube and of the Wrecked Ship's and Lower Norfair's Chozo statues from the cartridge.</summary>
public static partial class ChozoAndTubeColorExtractor
{
    /// <summary>The tube cracks', Wrecked Ship Chozo's and Lower Norfair Chozo's colours.</summary>
    /// <param name="bus">The cartridge.</param>
    /// <exception cref="InvalidDataException">A colour sets bit 15.</exception>
    internal static ChozoAndTubeColorCatalog Decode(ISnesAddressSpace bus) => new(
        Row(bus, EnemySpeciesSourceDefinitions.ChozoAndTube.TubeCracksColors),
        Row(bus, EnemySpeciesSourceDefinitions.ChozoAndTube.WreckedShipColors),
        Row(bus, EnemySpeciesSourceDefinitions.ChozoAndTube.LowerNorfairColors));

    private static Core.Assets.RgbColor[] Row(ISnesAddressSpace bus, int source) =>
        CartridgeColours.Row(bus, source, ChozoAndTubeColorDefinitions.ColorCount, "Chozo/tube");
}
