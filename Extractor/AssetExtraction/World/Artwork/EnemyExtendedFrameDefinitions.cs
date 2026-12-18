using System.Collections.Immutable;
using SuperMetroid.AssetExtraction.Bosses;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.AssetExtraction.Bosses.MotherBrain;
using SuperMetroid.AssetExtraction.Bosses.Crocomire.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Kraid.Artwork;
using SuperMetroid.AssetExtraction.Bosses.MotherBrain.Artwork;

namespace SuperMetroid.AssetExtraction.World.Artwork;

/// <summary>
/// Named visual identities for Pirate, Ridley, Draygon, Spore Spawn, Ceres steam,
/// Maridia's Oum snail, Crocomire's tongue, fight-body and skeleton composite frames,
/// Bomb Torizo's dormant statue frame, the Torizos' third stand-up pose, Golden Torizo's awakening and
/// walking, turning and jump-back poses, Kraid's independently animated arm and foot,
/// Mother Brain's mixed body poses, and Phantoon/Draygon BG2-only poses.
/// Their selectors come from compiled instruction catalogs;
/// component hitbox pointers remain gameplay-owned and absent from the asset.
/// </summary>
internal static partial class EnemyExtendedFrameDefinitions
{
    /// <summary>OAM component bound for ordinary extended frames outside Crocomire's skeleton.</summary>
    internal const int MaximumComponents = 8;
    /// <summary><paramref name="frame"/> with its document name.</summary>
    private static EnemyFrameName Named(EnemyFrameId frame) => new(frame, EnemyFrameNameDefinitions.Names[frame]);

    /// <summary>$10: the high byte of Ceres steam's spritemap headers, cartridge drawing metadata after the component count (#1415).</summary>
    private const int CeresSteamHeaderHighByte = 16;

    /// <summary>The document's frames as runs of one enemy family each, in the document's order (#1623).</summary>
    internal static ImmutableArray<EnemyExtendedFrameRun> FamilyRuns { get; } =
    [
        new(EnemyExtendedFrameFamily.WalkingPirate, EnemyExtendedFrameDocumentOrder.WalkingPirate),
        new(EnemyExtendedFrameFamily.WallPirate, EnemyExtendedFrameDocumentOrder.WallPirate),
        new(EnemyExtendedFrameFamily.NinjaPirate, EnemyExtendedFrameDocumentOrder.NinjaPirate),
        new(EnemyExtendedFrameFamily.RidleyBody, EnemyExtendedFrameDocumentOrder.RidleyBody),
        new(EnemyExtendedFrameFamily.Draygon, EnemyExtendedFrameDocumentOrder.DraygonSprites),
        new(EnemyExtendedFrameFamily.SporeSpawn, EnemyExtendedFrameDocumentOrder.SporeSpawn),
        new(EnemyExtendedFrameFamily.CeresSteam, EnemyExtendedFrameDocumentOrder.CeresSteam, HeaderHighByte: CeresSteamHeaderHighByte),
        new(EnemyExtendedFrameFamily.Oum, EnemyExtendedFrameDocumentOrder.Oum),
        new(EnemyExtendedFrameFamily.CrocomireTongue, EnemyExtendedFrameDocumentOrder.CrocomireTongue),
        new(EnemyExtendedFrameFamily.CrocomireBody, EnemyExtendedFrameDocumentOrder.CrocomireBody, EnemyExtendedFrameLayers.SpritesBesideBg2),
        new(EnemyExtendedFrameFamily.BombTorizo, EnemyExtendedFrameDocumentOrder.BombTorizoDormant),
        new(EnemyExtendedFrameFamily.GoldenTorizo, EnemyExtendedFrameDocumentOrder.TorizoFacingLeftStandingUpThird),
        new(EnemyExtendedFrameFamily.KraidArm, EnemyExtendedFrameDocumentOrder.KraidArm),
        new(EnemyExtendedFrameFamily.GoldenTorizo, EnemyExtendedFrameDocumentOrder.GoldenTorizoAwakeningWalkingAndTurning),
        new(EnemyExtendedFrameFamily.TorizoJumpBack, EnemyExtendedFrameDocumentOrder.TorizoJumpBack),
        new(EnemyExtendedFrameFamily.GoldenTorizo, EnemyExtendedFrameDocumentOrder.GoldenTorizoRightOrbAndSonic),
        new(EnemyExtendedFrameFamily.TorizoFacingLeftSpringing, EnemyExtendedFrameDocumentOrder.TorizoFacingLeftSpringing),
        new(EnemyExtendedFrameFamily.GoldenTorizo, EnemyExtendedFrameDocumentOrder.GoldenTorizoLeftFootOrb),
        new(EnemyExtendedFrameFamily.TorizoJumpBack, EnemyExtendedFrameDocumentOrder.TorizoJumpBackLeft),
        new(EnemyExtendedFrameFamily.GoldenTorizo, EnemyExtendedFrameDocumentOrder.GoldenTorizoLeftOrb),
        new(EnemyExtendedFrameFamily.TorizoCombat, EnemyExtendedFrameDocumentOrder.TorizoCombat),
        new(EnemyExtendedFrameFamily.MotherBrainBody, EnemyExtendedFrameDocumentOrder.MotherBrainBody, EnemyExtendedFrameLayers.SpritesBesideBg2,
            MotherBrainBodyBg2FrameDefinitions.MaximumComponents),
        new(EnemyExtendedFrameFamily.Phantoon, EnemyExtendedFrameDocumentOrder.PhantoonBg2, EnemyExtendedFrameLayers.Bg2Only, PhantoonBg2FrameDefinitions.MaximumComponents),
        new(EnemyExtendedFrameFamily.Draygon, EnemyExtendedFrameDocumentOrder.DraygonBg2, EnemyExtendedFrameLayers.Bg2Only, DraygonBg2FrameDefinitions.MaximumComponents),
        new(EnemyExtendedFrameFamily.CrocomireSkeleton, EnemyExtendedFrameDocumentOrder.CrocomireSkeleton,
            MaximumComponents: CrocomireSkeletonVisualDefinitions.MaximumComponents),
        new(EnemyExtendedFrameFamily.KraidFoot, EnemyExtendedFrameDocumentOrder.KraidFoot),
    ];

    /// <summary>Every extended frame, each with its document name, in the document's order: each family run's frames in turn.</summary>
    internal static ImmutableArray<EnemyFrameName> Frames { get; } = [.. FamilyRuns.SelectMany(run => run.Frames).Select(Named)];
}
