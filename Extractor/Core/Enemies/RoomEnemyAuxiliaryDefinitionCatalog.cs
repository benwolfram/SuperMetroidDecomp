using SuperMetroid.Core.Samus.Grapple;

namespace SuperMetroid.Core.Enemies;

/// <summary>
/// Enemy definitions used by actors the game creates as it runs but not selected by any room's enemy population or the
/// enemy artwork rooms load. They hold the same immutable gameplay fields as ordinary room definitions.
/// </summary>
internal static partial class RoomEnemyAuxiliaryDefinitionCatalog
{
    /// <summary>The Baby Metroid of Mother Brain's cutscene.</summary>
    internal static readonly RoomEnemyDefinition BabyMetroidCutscene = new(
        Health: 3200,
        Damage: 40,
        Radius: new(36, 36),
        HurtFlashFrames: 4,
        HurtSoundEffect: null,
        Boss: null,
        GrappleResponse: GrappleEnemyReaction.Cancel,
        HurtResponse: EnemyHurtResponse.Inert,
        DeathExplosion: EnemyDeathExplosion.Small,
        PowerBombReaction: EnemyReaction.CommonPowerBomb,
        Touch: SpeciesOwnReactions.BabyMetroidCutsceneTouch,
        Shot: EnemyReaction.Ignore,
        TouchHitboxScan: EnemyHitboxScan.Scanned,
        ShotHitboxScan: EnemyHitboxScan.Withheld,
        Drops: EnemyDrops.Rolling(new EnemyDropChances(smallEnergy: 0, bigEnergy: 0, missile: 0, nothing: 255, superMissile: 0, powerBomb: 0)),
        Vulnerability: EnemyVulnerabilityDefinitions.Standard,
        Stacking: EnemyStacking.InFrontOfSamus);

    /// <summary>The falling tubes of Mother Brain's cutscene.</summary>
    internal static readonly RoomEnemyDefinition MotherBrainTubes = new(
        Health: 1000,
        Damage: 0,
        Radius: new(0, 0),
        HurtFlashFrames: 4,
        HurtSoundEffect: null,
        Boss: null,
        GrappleResponse: GrappleEnemyReaction.Cancel,
        HurtResponse: EnemyHurtResponse.Inert,
        DeathExplosion: EnemyDeathExplosion.Small,
        PowerBombReaction: EnemyReaction.CommonPowerBomb,
        Touch: EnemyReaction.Ignore,
        Shot: EnemyReaction.Ignore,
        TouchHitboxScan: EnemyHitboxScan.Withheld,
        ShotHitboxScan: EnemyHitboxScan.Withheld,
        Drops: EnemyDrops.Nothing,
        Vulnerability: EnemyVulnerabilityDefinitions.Standard,
        Stacking: EnemyStacking.BehindSamus);

    /// <summary>
    /// A wall of Ceres Ridley's getaway chamber, which his getaway places (#1989), with the same fields as every Ceres door
    /// and wall.
    /// </summary>
    internal static readonly RoomEnemyDefinition CeresGetawayChamberWall = RoomEnemyDefinitionCatalog.CeresDoorAndWall;

    /// <summary>The cutscene actors' and getaway chamber walls' definitions, by identity.</summary>
    internal static readonly Dictionary<EnemyDefinitionId, RoomEnemyDefinition> Definitions =
        new Dictionary<EnemyDefinitionId, RoomEnemyDefinition>
    {
        [EnemyDefinitionId.BabyMetroidCutscene] = BabyMetroidCutscene,
        [EnemyDefinitionId.MotherBrainTubes] = MotherBrainTubes,
        [EnemyDefinitionId.CeresGetawayChamberWall] = CeresGetawayChamberWall,
    };
}
