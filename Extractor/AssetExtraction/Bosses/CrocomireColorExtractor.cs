using SuperMetroid.AssetExtraction.Video;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Bosses.Crocomire.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Crocomire;

namespace SuperMetroid.AssetExtraction.Bosses;

/// <summary>Reads Crocomire's five palette transfers from the cartridge.</summary>
public static partial class CrocomireColorExtractor
{
    /// <summary>
    /// Crocomire's fight-body restoration, initial wall and projectile transfers, skeleton-arm palette and wall-spike
    /// palette, from bank $A4 at $B89D, $B8BD, $B8DD, $B8FD and $B91D, each its whole native length.
    /// </summary>
    /// <param name="bus">The cartridge.</param>
    /// <remarks>
    /// The seventeen-word initial transfers include the next palette's first word rather than stopping at sixteen.
    /// </remarks>
    /// <exception cref="InvalidDataException">A colour sets bit 15.</exception>
    internal static CrocomireColorCatalog Decode(ISnesAddressSpace bus) => new(new()
    {
        [CrocomireColorCatalog.Band.FightBody] =
            CartridgeColours.Row(bus, CrocomireSourceDefinitions.FightBodyColors, CrocomireColorDefinitions.FightBodyCount, "Crocomire"),
        [CrocomireColorCatalog.Band.InitialWall] =
            CartridgeColours.Row(bus, CrocomireSourceDefinitions.InitialWallColors, CrocomireColorDefinitions.InitialWallCount, "Crocomire"),
        [CrocomireColorCatalog.Band.InitialProjectile] =
            CartridgeColours.Row(bus, CrocomireSourceDefinitions.InitialProjectileColors, CrocomireColorDefinitions.InitialProjectileCount, "Crocomire"),
        [CrocomireColorCatalog.Band.SkeletonArm] =
            CartridgeColours.Row(bus, CrocomireSourceDefinitions.SkeletonArmColors, CrocomireColorDefinitions.SkeletonArmCount, "Crocomire"),
        [CrocomireColorCatalog.Band.WallSpikes] =
            CartridgeColours.Row(bus, CrocomireSourceDefinitions.WallSpikesColors, CrocomireColorDefinitions.WallSpikesCount, "Crocomire"),
    });
}
