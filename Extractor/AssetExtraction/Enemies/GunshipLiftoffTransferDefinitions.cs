using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>The five gunship takeoff pages, in takeoff order, which its takeoff look copies (#1513, #1538).</summary>
internal static partial class GunshipLiftoffTransferDefinitions
{
    /// <summary>The takeoff's five pages, five consecutive extracted pages.</summary>
    internal static readonly GunshipLiftoffTransferDefinition[] Frames =
    [
        new(ArtworkId.GunshipLiftoffFirstTiles),
        new(ArtworkId.GunshipLiftoffSecondTiles),
        new(ArtworkId.GunshipLiftoffThirdTiles),
        new(ArtworkId.GunshipLiftoffFourthTiles),
        new(ArtworkId.GunshipLiftoffFifthTiles),
    ];
}
