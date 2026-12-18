using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.Core.Bosses.Ridley;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Ridley.Artwork;

namespace SuperMetroid.AssetExtraction.Bosses.Ridley;

/// <summary>Reads the floor's nine palette rows the Ceres getaway's zoom steps through, from the cartridge.</summary>
public static partial class CeresRidleyMode7ColorExtractor
{
    /// <summary>The nine zoom rows' colours, read at the cartridge's fixed row stride.</summary>
    /// <param name="bus">The cartridge.</param>
    internal static CeresRidleyFloorColorCatalog Decode(ISnesAddressSpace bus) => new(
        [.. Enumerable.Range(0, CeresRidleyShadeDefinitions.GetawayZoomStepCount).Select(row => CartridgeColours.RowAsShown(Ensure.NotNull(bus),
            RidleySourceDefinitions.Ceres.GetawayZoomColors + row * RidleySourceDefinitions.Ceres.GetawayZoomRowBytes,
            CeresRidleyColorFormat.GetawayZoomColorCount))]);
}
