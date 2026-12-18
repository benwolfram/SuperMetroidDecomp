using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.Core.Enemies.Projectiles;
using SuperMetroid.Core.Areas.Ceres;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>Reads the enemy projectiles' bank-$8D compositions, not their animation control flow (#1463).</summary>
internal static partial class EnemyProjectileSpritemapExtractor
{
    /// <summary>
    /// The named enemy-projectile compositions, the Ceres elevator arrival's (#2425), and the program frames read through the
    /// bank-$86 operands they are stored at.
    /// </summary>
    /// <exception cref="InvalidDataException">A spritemap has too many parts.</exception>
    internal static EnemyProjectileSpritemapCatalog Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        int bank = CartridgeFormatDefinitions.EnemyProjectileSpritemapBank;
        Dictionary<EnemyProjectileFrameId, SpritePart[]> frames = EnemyProjectileSpritemapDefinitions.FrameNames.ToDictionary(EnemyProjectileFrames.Identity,
            name => EnemySpritemapExtractor.ExtractProjectileParts(bus, bank, EnemyProjectileCompositionSources.Spritemap(EnemyProjectileFrames.Identity(name))));
        var arrival = new Dictionary<CeresElevatorArrivalPose, SpritePart[]>();
        foreach ((CeresElevatorArrivalPose pose, string _) in EnemyProjectileSpritemapDefinitions.ElevatorArrivalFrameNames)
            arrival[pose] = EnemySpritemapExtractor.ExtractProjectileParts(bus, bank, EnemyProjectileCompositionSources.ElevatorArrivalSpritemap(pose));
        var programs = new Dictionary<EnemyProjectileFrameId, SpritePart[]>();
        foreach (EnemyProjectilePresentationFrameDefinition frame in EnemyProjectilePresentationFrameSets.All)
        {
            int pointer = bus.ReadCartridgeWordFixedBank(CartridgeBankWindow.At(EnemySourceDefinitions.ProjectileInstructionBank,
                EnemyProjectileProgramFrameSources.Operand(frame.Frame)));
            programs[frame.Frame] = EnemySpritemapExtractor.ExtractProjectileParts(bus, bank, pointer);
        }
        return new EnemyProjectileSpritemapCatalog(frames, programs, arrival);
    }
}
