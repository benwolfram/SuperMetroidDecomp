using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Alcoon;
using SuperMetroid.Core.Enemies.Cacatac;
using SuperMetroid.Core.Enemies.Evir;
using SuperMetroid.Core.Enemies.FuneNamihe;
using SuperMetroid.Core.Enemies.Hibashi;
using SuperMetroid.Core.Enemies.Kzan;
using SuperMetroid.Core.Enemies.Polyp;
using SuperMetroid.Core.Enemies.Projectiles;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>The enemies whose old cues carry something with them: a way to throw, a place to reach.</summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>
    /// What a Cacatac's spike is: it flies straight through everything and is gone once out of view, and it is shown
    /// by a picture for the way it was thrown. One thrown to a side is shown as <paramref name="left"/> or
    /// <paramref name="right"/>, which differ by whether the Cacatac is on the floor or the ceiling.
    /// </summary>
    private static void CacatacSpike(EngineEnemy<CacatacValues> cacatac, ProjectileData projectile, string name, CacatacSpikeDirection left, CacatacSpikeDirection right)
    {
        (string Direction, CacatacSpikeDirection Spike)[] thrown =
        [
            ("left", left), ("right", right), ("up_left", CacatacSpikeDirection.UpLeft), ("up", CacatacSpikeDirection.Up),
            ("up_right", CacatacSpikeDirection.UpRight), ("down_left", CacatacSpikeDirection.DownLeft), ("down", CacatacSpikeDirection.Down),
            ("down_right", CacatacSpikeDirection.DownRight),
        ];
        foreach ((string direction, CacatacSpikeDirection spike) in thrown)
            cacatac.SpawnedTimeline($"{name}_{direction}", CacatacProjectileAnimations.Segments, CacatacProjectileAnimations.StartingAt[spike], EngineEnemy.EndsOnly);
        projectile.Timeline = $"{cacatac.Folder}/{name}_{{direction}}.json";
        projectile.PictureOffset = EngineEnemy.NoOffset();
        projectile.MeetingTerrain = ProjectileTerrain.PassesThrough;
        EngineEnemy.GoneOutOfView(projectile);
    }

    /// <summary>
    /// What a Fune's or a Namihe's fireball is: it flies level through everything and is gone once out of view, shown
    /// by its pictures for the side it flies to.
    /// </summary>
    private static void FuneFireball(EngineEnemy<FuneValues> fune, ProjectileData projectile)
    {
        fune.SpawnedTimeline("fireball_left", FuneNamiheFireballAnimations.Segments, FuneNamiheFireballAnimations.StartingAt[FuneNamiheFireballSegment.Left], EngineEnemy.EndsOnly);
        fune.SpawnedTimeline("fireball_right", FuneNamiheFireballAnimations.Segments, FuneNamiheFireballAnimations.StartingAt[FuneNamiheFireballSegment.Right], EngineEnemy.EndsOnly);
        projectile.Timeline = $"{fune.Folder}/fireball_{{side}}.json";
        projectile.PictureOffset = EngineEnemy.NoOffset();
        projectile.MeetingTerrain = ProjectileTerrain.PassesThrough;
        EngineEnemy.GoneOutOfView(projectile);
    }

    /// <summary>Writes the enemies that spit, throw and erupt by their animations.</summary>
    private void WriteSpittingEnemies()
    {
        // The Alcoon: its leap out looks up, and coming down it looks ahead. Its fire is thrown up, level or down.
        Enemy<AlcoonValues>("enemies/alcoon.json", EnemyDefinitionId.Alcoon).BodyColliders(Ordinary)
            .With(v => v.EmergeAcrossDistance = AlcoonMotionDefinitions.EmergeXDistance)
            .With(v => v.EmergeDownDistance = AlcoonMotionDefinitions.EmergeYDistance)
            .With(v => v.HideDistance = AlcoonMotionDefinitions.HideXDistance)
            .With(v => v.EmergeJumpSpeed = EngineNames.Number(-AlcoonMotionDefinitions.EmergeJumpVelocity))
            .With(v => v.HideJumpSpeed = EngineNames.Number(-AlcoonMotionDefinitions.HideJumpVelocity))
            .With(v => v.Gravity = EngineNames.Number(AlcoonMotionDefinitions.Gravity))
            .With(v => v.Stride = Whole(AlcoonWalkDefinitions.StrideDistance))
            .With(v => v.MuzzleAcross = AlcoonFireballLaunchDefinitions.MuzzleFacingRight.X)
            .With(v => v.MuzzleUp = -AlcoonFireballLaunchDefinitions.MuzzleFacingRight.Y)
            .With(v => v.EmergeSound = EngineNames.Sound(EnemySoundEffectDefinitions.AlcoonEmergeSound))
            // Each spit is heard whether or not the room has a place for its fireball.
            .With(v => v.FireSound = EngineNames.Sound(EnemySoundEffectDefinitions.AlcoonFireSound))
            .Shot("fireball", RoomEnemyProjectileKind.AlcoonFireball, static (alcoon, shot, projectile) =>
            {
                shot.Speed = EngineNames.Distance(AlcoonFireballLaunchDefinitions.LaunchSpeed);
                shot.Scene = "res://game/enemies/alcoon/alcoon_fireball.tscn";
                projectile.Timeline = alcoon.SpawnedTimeline("fireball", AlcoonFireballAnimations.Segments,
                    AlcoonFireballAnimations.StartingAt[AlcoonFireballSegment.Spinning], EngineEnemy.EndsOnly);
                projectile.PictureOffset = EngineEnemy.NoOffset();
            })
            .ProjectileData("enemies/alcoon_fireball.json", new AlcoonFireballValues
                {
                    Slowing = EngineNames.Number(AlcoonFireballLaunchDefinitions.Deceleration),
                    SteadySpeed = EngineNames.Number(AlcoonFireballLaunchDefinitions.TerminalSpeed),
                }.Serialize())
            .Looks(AlcoonAnimations.Segments, AlcoonAnimations.StartingWith,
                static (AlcoonCue cue) => cue switch
                {
                    AlcoonCue.Fire fire => fire.Launch.YVelocity.Pixels switch { < 0 => "fire:up", > 0 => "fire:down", _ => "fire:level" },
                    AlcoonCue.Signal { Kind: AlcoonCueKind.Move } => "move",
                    AlcoonCue.Signal { Kind: AlcoonCueKind.StartWalking } => "start_walking",
                    AlcoonCue.Signal { Kind: AlcoonCueKind.CompleteWalkCycle } => "walk_cycle",
                    _ => throw new InvalidDataException($"An Alcoon's animation raises {cue}, which this does not know."),
                },
                ("walking_left", AlcoonSegment.WalkingLeft), ("walking_right", AlcoonSegment.WalkingRight),
                ("fire_left", AlcoonSegment.FireLeft), ("fire_right", AlcoonSegment.FireRight),
                ("leap_left", AlcoonSegment.AirborneLeftLookingUp), ("leap_right", AlcoonSegment.AirborneRightLookingUp),
                ("airborne_left", AlcoonSegment.AirborneLeftLookingForward), ("airborne_right", AlcoonSegment.AirborneRightLookingForward))
            .Write();

        // The Cacatac: each spike of its attack is thrown one way.
        Enemy<CacatacValues>("enemies/cacatac.json", EnemyDefinitionId.Cacatac).BodyColliders(Ordinary)
            .With(v => v.AttackChances = CacatacAttackDefinitions.Attacks.TakingValues)
            .With(v => v.SpikeSpeed = EngineNames.Number(CacatacProjectileDefinitions.CardinalSpeed))
            .With(v => v.DiagonalSpikeSpeed = EngineNames.Number(CacatacProjectileDefinitions.DiagonalSpeed))
            .Shot("spike", RoomEnemyProjectileKind.CacatacSpike, static (cacatac, _, projectile) =>
                CacatacSpike(cacatac, projectile, "spike", CacatacSpikeDirection.LeftFacingUp, CacatacSpikeDirection.RightFacingUp))
            .Shot("spike_from_ceiling", RoomEnemyProjectileKind.CacatacSpike, static (cacatac, _, projectile) =>
                CacatacSpike(cacatac, projectile, "spike_from_ceiling", CacatacSpikeDirection.LeftFacingDown, CacatacSpikeDirection.RightFacingDown))
            .Looks(CacatacAnimations.Segments, CacatacAnimations.StartingWith,
                static (CacatacCue cue) => cue switch
                {
                    CacatacCue.SpawnSpike spike => "spike:" + spike.Direction switch
                    {
                        CacatacSpikeDirection.LeftFacingUp or CacatacSpikeDirection.LeftFacingDown => "left",
                        CacatacSpikeDirection.RightFacingUp or CacatacSpikeDirection.RightFacingDown => "right",
                        CacatacSpikeDirection.UpLeft => "up_left",
                        CacatacSpikeDirection.Up => "up",
                        CacatacSpikeDirection.UpRight => "up_right",
                        CacatacSpikeDirection.DownLeft => "down_left",
                        CacatacSpikeDirection.Down => "down",
                        CacatacSpikeDirection.DownRight => "down_right",
                        _ => throw new InvalidDataException($"A Cacatac throws a spike {spike.Direction}, which this does not know."),
                    },
                    CacatacCue.Signal { Kind: CacatacCueKind.PlaySpikeSound } => EngineNames.SoundCue(EnemySoundEffectDefinitions.CacatacSpikeSound),
                    CacatacCue.Signal { Kind: CacatacCueKind.RestorePatrol } => "patrol",
                    _ => throw new InvalidDataException($"A Cacatac's animation raises {cue}, which this does not know."),
                },
                ("idle", CacatacSegment.OnFloorIdle), ("attack", CacatacSegment.OnFloorAttack),
                ("idle_ceiling", CacatacSegment.OnCeilingIdle), ("attack_ceiling", CacatacSegment.OnCeilingAttack))
            .Write();

        // The Fune and the Namihe: one Godot type, each with its own pictures.
        static string? FuneCue(FuneNamiheCue cue) => cue switch
        {
            FuneNamiheCue.Fire => "fire",
            FuneNamiheCue.Signal { Kind: FuneNamiheCueKind.FinishActivity } => "done",
            FuneNamiheCue.Signal { Kind: FuneNamiheCueKind.SpitSound } => EngineNames.SoundCue(FuneNamiheDefinitions.SpitSoundEffect),
            _ => throw new InvalidDataException($"A Fune's animation raises {cue}, which this does not know."),
        };
        // Every room places a Fune and a Namihe solid to Samus: a head in the wall she is stopped by and can stand on.
        Enemy<FuneValues>("enemies/fune.json", EnemyDefinitionId.Fune).BodyColliders("Body", "Hurtbox", "Solid")
            .Shot("fireball", RoomEnemyProjectileKind.FuneFireball, static (fune, _, projectile) => FuneFireball(fune, projectile))
            .Looks(FuneNamiheAnimations.Segments, FuneNamiheAnimations.StartingWith, FuneCue,
                ("idle_left", FuneNamiheSegment.FuneIdleLeft), ("idle_right", FuneNamiheSegment.FuneIdleRight),
                ("active_left", FuneNamiheSegment.FuneActiveLeft), ("active_right", FuneNamiheSegment.FuneActiveRight))
            .Write();
        Enemy<FuneValues>("enemies/namihe.json", EnemyDefinitionId.Namihe).BodyColliders("Body", "Hurtbox", "Solid")
            // The Namihe's mouth is lower in its pictures than the Fune's.
            .With(v => v.MouthDrop = 4)
            .Shot("fireball", RoomEnemyProjectileKind.NamiheFireball, static (namihe, _, projectile) => FuneFireball(namihe, projectile))
            .Looks(FuneNamiheAnimations.Segments, FuneNamiheAnimations.StartingWith, FuneCue,
                ("idle_left", FuneNamiheSegment.NamiheIdleLeft), ("idle_right", FuneNamiheSegment.NamiheIdleRight),
                ("active_left", FuneNamiheSegment.NamiheActiveLeft), ("active_right", FuneNamiheSegment.NamiheActiveRight))
            .Write();

        // The Hibashi: each step of its eruption says how high the part of the flame that burns has climbed.
        Enemy<HibashiValues>("enemies/hibashi.json", EnemyDefinitionId.Hibashi)
            .With(v => v.FirstWait = HibashiDefinitions.FirstWait)
            .With(v => v.HalfWidth = HibashiDefinitions.RestoredHalfWidth)
            .Looks(HibashiAnimations.Segments, HibashiAnimations.StartingWith,
                static (HibashiCue cue) => cue switch
                {
                    HibashiCue.EruptionStep step => $"reach:{step.Step.YOffset}:{step.Step.YRadius}",
                    HibashiCue.Signal { Kind: HibashiCueKind.FinishActivity } => "done",
                    HibashiCue.Signal { Kind: HibashiCueKind.PlayEruptionSound } => EngineNames.SoundCue(HibashiDefinitions.EruptionSoundEffect),
                    _ => throw new InvalidDataException($"A Hibashi's animation raises {cue}, which this does not know."),
                },
                ("flame", HibashiSegment.Flame))
            .Write();

        // The Evir, and the spine ball it holds, which is an enemy of its own.
        Enemy<EvirValues>("enemies/evir.json", EnemyDefinitionId.Evir).BodyColliders(Ordinary)
            .With(v => v.ArmsAcross = EvirMotionDefinitions.ArmsFacingRight.X)
            .With(v => v.ArmsDown = EvirMotionDefinitions.ArmsFacingRight.Y)
            .With(v => v.GripAcross = EvirMotionDefinitions.IdleSpitFacingRight.X)
            .With(v => v.GripDown = EvirMotionDefinitions.IdleSpitFacingRight.Y)
            .Looks(EvirAnimations.Segments, EvirAnimations.StartingWith,
                static (EvirCue cue) => cue.Kind == EvirCueKind.PlaySpitSound ? EngineNames.SoundCue(EnemySoundEffectDefinitions.EvirSpitSound) : null,
                ("body_left", EvirSegment.BodyFacingLeft), ("body_right", EvirSegment.BodyFacingRight),
                ("arms_left", EvirSegment.ArmsFacingLeft), ("arms_right", EvirSegment.ArmsFacingRight))
            .Write();
        Enemy<EvirSpitValues>("enemies/evir_spit.json", EnemyDefinitionId.EvirProjectile).BodyColliders(Ordinary)
            .With(v => v.ThrowDistance = EvirMotionDefinitions.SpitActivationDistance)
            .With(v => v.Speed = EvirMotionDefinitions.SpitSpeed)
            .With(v => v.RegrowMargin = EvirMotionDefinitions.SpitRegenerationMargin)
            .With(v => v.RegrowDistance = EvirMotionDefinitions.RegenerationStartDistance)
            .Looks(EvirAnimations.Segments, EvirAnimations.StartingWith,
                static (EvirCue cue) => cue.Kind switch
                {
                    EvirCueKind.SetInitialRegenerationOffset => "regrow_start",
                    EvirCueKind.AdvanceRegenerationOffset => "regrow_step",
                    EvirCueKind.FinishRegeneration => "regrown",
                    EvirCueKind.PlaySpitSound => EngineNames.SoundCue(EnemySoundEffectDefinitions.EvirSpitSound),
                    _ => throw new InvalidDataException($"An Evir's animation raises {cue.Kind}, which this does not know."),
                },
                ("idle", EvirSegment.ProjectileIdle), ("regrowing", EvirSegment.ProjectileRegenerating))
            .Write();

        // The Kzan's top is what Samus stands on and its underside what hurts; both are sized as the old game sizes it.
        Enemy<KzanValues>("enemies/kzan.json", EnemyDefinitionId.KzanTop).BodyColliders("Solid", "Hitbox", "Hurtbox")
            .With(v => v.RiseWait = KzanMotionDefinitions.RiseWait)
            .With(v => v.RiseSpeed = EngineNames.Number(-KzanMotionDefinitions.RisingStep))
            .With(v => v.FallQuickening = EngineNames.Number(KzanMotionDefinitions.FallAcceleration))
            .With(v => v.FastestFall = EngineNames.Number(KzanMotionDefinitions.FastestFall))
            .With(v => v.LandingSound = EngineNames.Sound(EnemySoundEffectDefinitions.KzanLandingSoundEffect))
            .Looks(KzanAnimations.Segments, KzanAnimations.StartingWith, ("idle", KzanSegment.Idle))
            .Write();
        Enemy<PolypValues>("enemies/polyp.json", EnemyDefinitionId.Polyp)
            .With(v => v.FirstLaunchMark = EngineNames.Marks(PolypLaunchDefinitions.FirstLaunchPlace))
            .With(v => v.Reach = PolypLaunchDefinitions.LaunchReach)
            // The sixteen speeds across a rock may be lobbed with and the eight waits between rocks, each picked by a number drawn.
            .With(v => v.RockDrifts = EngineNames.List(EngineNames.Each(PolypLaunchDefinitions.XVelocity).Select(EngineNames.Distance)))
            .With(v => v.Cooldowns = EngineNames.List(EngineNames.Each(PolypLaunchDefinitions.Cooldown)))
            .Shot("rock", RoomEnemyProjectileKind.PolypRock, static (polyp, shot, projectile) =>
            {
                shot.Scene = "res://game/enemies/polyp/polyp_rock.tscn";
                projectile.Timeline = polyp.SpawnedTimeline("rock", PolypRockAnimations.Segments, PolypRockAnimations.StartingAt[PolypRockSegment.LavaRock], EngineEnemy.EndsOnly);
                projectile.PictureOffset = EngineEnemy.NoOffset();
                projectile.MeetingTerrain = ProjectileTerrain.PassesThrough;
                EngineEnemy.GoneOutOfView(projectile);
            })
            .ProjectileData("enemies/polyp_rock.json", new PolypRockValues
                {
                    SpeedCurveFile = SpeedCurveFile,
                    CurveMarks = EngineNames.Marks(PolypLaunchDefinitions.RockFallStep),
                    FastestFallMark = EngineNames.Marks(PolypLaunchDefinitions.RockFastestFallPlace),
                }.Serialize())
            // It has no look: the cartridge places every Polyp hidden, and only its rocks are seen (#3709).
            .Write();
    }
}
