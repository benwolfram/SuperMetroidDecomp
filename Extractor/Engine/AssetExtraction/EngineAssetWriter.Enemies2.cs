using SuperMetroid.Core.Audio;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Beetom;
using SuperMetroid.Core.Enemies.Boyon;
using SuperMetroid.Core.Enemies.Choot;
using SuperMetroid.Core.Enemies.Dragon;
using SuperMetroid.Core.Enemies.Hoppers;
using SuperMetroid.Core.Enemies.Owtch;
using SuperMetroid.Core.Enemies.Projectiles;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Enemies.Skree;
using SuperMetroid.Core.Enemies.Skultera;
using SuperMetroid.Core.Enemies.Waver;
using SuperMetroid.Core.Enemies.Zoa;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>The enemies whose animations raise cues: what each of the old game's cues is to the Godot game.</summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>Writes the enemies whose old cues are a kind and nothing more.</summary>
    private void WriteCuedEnemies()
    {
        Enemy<BeetomValues>("enemies/beetom.json", EnemyDefinitionId.Beetom).BodyColliders(Ordinary)
            .With(v => v.BiteEvery = BeetomCadenceDefinitions.DrainDamage.Period)
            .With(v => v.FeedingSoundEvery = BeetomCadenceDefinitions.DrainSound.Period)
            .With(v => v.FeedingSoundLeastEnergy = BeetomCadenceDefinitions.DrainSoundLeastHealth)
            .With(v => v.ClingAbove = BeetomMotionDefinitions.DrainHoldAbove)
            .With(v => v.CrawlSpeed = EngineNames.Number(BeetomMotionDefinitions.CrawlSpeed))
            .With(v => v.CrawlUpdates = BeetomMotionDefinitions.CrawlDuration)
            .With(v => v.IdleUpdates = BeetomMotionDefinitions.IdleDuration)
            .With(v => v.LedgeReach = BeetomMotionDefinitions.LedgeProbeReach)
            .With(v => v.DropSpeed = EngineNames.Number(BeetomMotionDefinitions.DropSpeed))
            .With(v => v.FastestMark = EngineNames.Marks(BeetomMotionDefinitions.MaximumYSpeedCurvePlace))
            .With(v => v.FlungMarks = BeetomMotionDefinitions.FlungFallingMarks)
            .With(v => v.FlungSpeed = EngineNames.Number(BeetomMotionDefinitions.FlungSpeed))
            .With(v => v.ThrownDistance = BeetomMotionDefinitions.EscapeThrow)
            .With(v => v.ShakeOffCount = BeetomMotionDefinitions.MashCount)
            .With(v => v.HopSpeed = EngineNames.Number(BeetomMotionDefinitions.HopSpeed))
            .With(v => v.ShortHopHeight = Whole(BeetomLeapDefinitions.ShortLeap.Height))
            .With(v => v.ShortHopMarks = BeetomMotionDefinitions.ShortHopMarks)
            .With(v => v.LongHopHeight = Whole(BeetomLeapDefinitions.LongLeap.Height))
            .With(v => v.LongHopMarks = BeetomMotionDefinitions.LongHopMarks)
            .With(v => v.LungeDistance = BeetomMotionDefinitions.ProximityDistance)
            .With(v => v.LungeHeight = Whole(BeetomLeapDefinitions.Lunge.Height))
            .With(v => v.LungeAimMarks = EngineNames.Marks(BeetomLeapDefinitions.Lunge.StepPerPass))
            .With(v => v.LungeRisingMarks = BeetomMotionDefinitions.LungeRisingMarks)
            .With(v => v.LungeFallingMarks = BeetomMotionDefinitions.LungeFallingMarks)
            .With(v => v.LungeSpeed = EngineNames.Number(BeetomMotionDefinitions.LungeSpeed))
            .With(v => v.FeedingSound = EngineNames.Sound(RoomSound.IncrementalEnergy))
            .Looks(BeetomAnimations.Segments, BeetomAnimations.StartingWith,
                static (BeetomCue cue) => cue.Kind == BeetomCueKind.ProcessOffScreen ? EngineNames.AlwaysActive : EngineNames.NotAlwaysActive,
                ("crawling_left", BeetomSegment.CrawlingLeft), ("crawling_right", BeetomSegment.CrawlingRight),
                ("hop_left", BeetomSegment.HopLeft), ("hop_right", BeetomSegment.HopRight),
                ("draining_left", BeetomSegment.DrainingLeft), ("draining_right", BeetomSegment.DrainingRight))
            .Write();

        Enemy<EnemyValues>("enemies/boyon.json", EnemyDefinitionId.Boyon).BodyColliders(Ordinary)
            .Looks(BoyonAnimations.Segments, BoyonAnimations.StartingWith,
                static (BoyonCue cue) => cue.Kind switch
                {
                    BoyonCueKind.ProcessOffScreen => EngineNames.AlwaysActive,
                    BoyonCueKind.StopProcessingOffScreen => EngineNames.NotAlwaysActive,
                    BoyonCueKind.PlayBounceSound => EngineNames.SoundCue(EnemySoundEffectDefinitions.BoyonBounceSound),
                    _ => throw new InvalidDataException($"A Boyon's animation raises {cue.Kind}, which this does not know."),
                },
                ("idle", BoyonSegment.Idle), ("bouncing", BoyonSegment.Bouncing))
            .Write();

        var fallingPaths = new Dictionary<string, ChootPathData>(StringComparer.Ordinal);
        foreach (ChootFallingPath path in Enum.GetValues<ChootFallingPath>())
        {
            ChootFallingPathDefinition fall = ChootFallingPathDefinitions.Paths[path];
            fallingPaths[EngineSheets.FileName(path.ToString())] = new ChootPathData
            {
                LoopFall = fall.LoopYDistance,
                Samples = EngineNames.List(fall.Samples.Select(sample => new ChootSampleData
                {
                    X = sample.Offset.X, Y = sample.Offset.Y, Updates = sample.Updates,
                })),
            };
        }

        Enemy<ChootValues>("enemies/choot.json", EnemyDefinitionId.Choot).BodyColliders(Ordinary)
            .With(v => v.Reach = ChootMotionDefinitions.ActivationDistance)
            .With(v => v.AscentStep = MarkParts(ChootMotionDefinitions.AscentStep))
            .With(v => v.FallingPaths = fallingPaths)
            .Looks(ChootAnimations.Segments, ChootAnimations.StartingWith,
                static (ChootCue cue) => cue.Kind == ChootCueKind.ProcessOffScreen ? EngineNames.AlwaysActive : EngineNames.NotAlwaysActive,
                ("idle", ChootSegment.Idle), ("jumping", ChootSegment.Jumping), ("falling", ChootSegment.Falling))
            .Write();

        // The Dragon's attack tells it when it has spat its last.
        Enemy<DragonValues>("enemies/dragon.json", EnemyDefinitionId.Dragon).BodyColliders(Ordinary)
            .With(v => v.RiseUpdates = DragonTimingDefinitions.RiseOrSinkDuration)
            .With(v => v.ShotsPerAttack = DragonTimingDefinitions.ShotsPerAttack)
            .With(v => v.WaitBeforeSinking = DragonTimingDefinitions.WaitBeforeSink)
            .With(v => v.WaitBeforeRising = DragonTimingDefinitions.WaitBeforeRise)
            .With(v => v.FireballRise = EngineNames.Number(-DragonFireballDefinitions.LaunchRise))
            .With(v => v.MuzzleAcross = DragonFireballDefinitions.MuzzleFacingRight.X)
            .With(v => v.MuzzleUp = -DragonFireballDefinitions.MuzzleFacingRight.Y)
            // Each spit is heard whether or not the room has a place for its fireball.
            .With(v => v.SpitSound = EngineNames.Sound(EnemySoundEffectDefinitions.DragonFireballSound))
            // Its fireball rises and falls through everything, shown by other pictures once it falls.
            .Shot("fireball", RoomEnemyProjectileKind.DragonFireball, static (dragon, shot, projectile) =>
            {
                shot.Speed = EngineNames.Distance(DragonFireballDefinitions.SidewaysSpeed);
                foreach ((string name, DragonFireballSegment segment) in new[]
                         {
                             ("fireball_rising_left", DragonFireballSegment.RisingLeft), ("fireball_rising_right", DragonFireballSegment.RisingRight),
                             ("fireball_falling_left", DragonFireballSegment.FallingLeft), ("fireball_falling_right", DragonFireballSegment.FallingRight),
                         })
                {
                    dragon.SpawnedTimeline(name, DragonFireballAnimations.Segments, DragonFireballAnimations.StartingAt[segment], EngineEnemy.EndsOnly);
                }

                projectile.Timeline = $"{dragon.Folder}/fireball_rising_{{side}}.json";
                projectile.FallingTimeline = $"{dragon.Folder}/fireball_falling_{{side}}.json";
                projectile.PictureOffset = EngineEnemy.NoOffset();
                projectile.Motion = ProjectileMoves.Falling;
                projectile.Acceleration = EngineNames.Distance(DragonFireballDefinitions.Gravity);
                projectile.MeetingTerrain = ProjectileTerrain.PassesThrough;
                EngineEnemy.GoneFarBelowView(projectile);
            })
            .Looks(DragonAnimations.Segments, DragonAnimations.StartingWith, static (DragonCue _) => "spit",
                ("idle_left", DragonSegment.IdleFacingLeft), ("idle_right", DragonSegment.IdleFacingRight),
                ("wings_left", DragonSegment.WingsFacingLeft), ("wings_right", DragonSegment.WingsFacingRight),
                ("attack_left", DragonSegment.AttackingFacingLeft), ("attack_right", DragonSegment.AttackingFacingRight))
            .Write();

        Enemy<EnemyValues>("enemies/skultera.json", EnemyDefinitionId.Skultera).BodyColliders(Ordinary)
            .Looks(SkulteraAnimations.Segments, SkulteraAnimations.StartingWith, static (SkulteraCue _) => "turned",
                ("swimming_left", SkulteraSegment.SwimmingLeft), ("swimming_right", SkulteraSegment.SwimmingRight),
                ("turning_left", SkulteraSegment.TurningLeft), ("turning_right", SkulteraSegment.TurningRight))
            .Write();

        // The Waver's roll is over when its timeline is; the Godot game asks the timeline, not a cue.
        Enemy<WaverValues>("enemies/waver.json", EnemyDefinitionId.Waver).BodyColliders(Ordinary)
            .With(v => v.Speed = EngineNames.Number(WaverMotionDefinitions.HorizontalSpeed))
            .With(v => v.WaveHeight = WaverMotionDefinitions.WaveHeight)
            .With(v => v.WaveStep = WholeSteps(WaverMotionDefinitions.WaveStep))
            .With(v => v.SpinsAt = (int)WaverMotionDefinitions.SpinPlaceInHalfTurn.RawValue)
            .Looks(WaverAnimations.Segments, WaverAnimations.StartingWith, static (WaverCue _) => null,
                ("steady_left", WaverSegment.SteadyFacingLeft), ("steady_right", WaverSegment.SteadyFacingRight),
                ("spin_left", WaverSegment.SpinningFacingLeft), ("spin_right", WaverSegment.SpinningFacingRight))
            .Write();

        // A Zoa's animations say how fast it goes from then on.
        Enemy<ZoaValues>("enemies/zoa.json", EnemyDefinitionId.Zoa).BodyColliders(Ordinary)
            .With(v => v.Reach = ZoaSpeedDefinitions.ActivationDistance)
            .With(v => v.RiseSpeed = EngineNames.Number(ZoaSpeedDefinitions.RisingSpeed))
            .Looks(ZoaAnimations.Segments, ZoaAnimations.StartingWith, static (ZoaCue cue) => "speed:" + EngineNames.InCue(cue.LaunchSpeed),
                ("shooting_left", ZoaSegment.FacingLeftShooting), ("shooting_right", ZoaSegment.FacingRightShooting),
                ("rising_left", ZoaSegment.FacingLeftRising), ("rising_right", ZoaSegment.FacingRightRising))
            .Write();

        // An Owtch's walk says which way it walks.
        Enemy<OwtchValues>("enemies/owtch.json", EnemyDefinitionId.Owtch).BodyColliders("Hurtbox")
            .With(v => v.BurialDepth = OwtchMovementDefinitions.MaximumBurialDepth)
            .With(v => v.SinkChance = OwtchMovementDefinitions.Sinks.TakingValues)
            .Looks(OwtchAnimations.Segments, OwtchAnimations.StartingWith, static (OwtchCue cue) => "move:" + EngineNames.Side(cue.Direction),
                ("moving_left", OwtchSegment.MovingLeft), ("moving_right", OwtchSegment.MovingRight))
            .Write();

        // The divers: the Skree and the Metaree. The Metaree is set off from further away, steers harder, and dives the
        // faster the further below it Samus is: its slowest dive, and how much further down she must be for each pixel more.
        int slowestMetareeDive = SuperMetroid.Core.Compatibility.MetareeDiveSpeed.Of(0, 0);
        int distanceForFasterDive = Enumerable.Range(1, 4096).First(below => SuperMetroid.Core.Compatibility.MetareeDiveSpeed.Of(0, below) > slowestMetareeDive);
        foreach ((string file, EnemyDefinitionId id, SkreeMetareeSegment idle, SkreeMetareeSegment windup, SkreeMetareeSegment dive, SkreeMetareeParticleSegment debris,
                     int reach, int diveSpeed, int distancePerSpeed, int drift, int burrowUpdates, int debrisAt) in new[]
                 {
                     ("skree", EnemyDefinitionId.Skree, SkreeMetareeSegment.SkreeIdling, SkreeMetareeSegment.SkreePreparingAttack, SkreeMetareeSegment.SkreeDiving,
                         SkreeMetareeParticleSegment.Skree,
                         SkreeMotionDefinitions.WindUpDistance, SkreeMotionDefinitions.DiveStep, 0, SkreeMotionDefinitions.DiveDrift,
                         SkreeMotionDefinitions.BurrowDuration, SkreeMotionDefinitions.DebrisBurstAt),
                     ("metaree", EnemyDefinitionId.Metaree, SkreeMetareeSegment.MetareeIdling, SkreeMetareeSegment.MetareePreparingAttack, SkreeMetareeSegment.MetareeDiving,
                         SkreeMetareeParticleSegment.Metaree,
                         SuperMetroid.Core.Enemies.Metaree.MetareeMotionDefinitions.ActivationDistance, slowestMetareeDive, distanceForFasterDive,
                         SuperMetroid.Core.Enemies.Metaree.MetareeMotionDefinitions.DiveSteer,
                         SuperMetroid.Core.Enemies.Metaree.MetareeMotionDefinitions.BurrowLifetime, SuperMetroid.Core.Enemies.Metaree.MetareeMotionDefinitions.BurstCountdown),
                 })
        {
            // The debris it throws up: two pieces to each side, an outer and an inner, which fall through everything.
            var pieces = new List<DiverDebrisData>();
            foreach (PixelVelocity<RoomPixels> thrown in new[] { MetalParticleBurstDefinitions.OuterRightVelocity, MetalParticleBurstDefinitions.InnerRightVelocity })
            {
                pieces.Add(new DiverDebrisData
                {
                    Side = MetalParticleBurstDefinitions.SideOffset,
                    Across = EngineNames.Distance(thrown.X),
                    Up = EngineNames.Distance(-thrown.Y),
                });
            }

            Enemy<DiverValues>($"enemies/{file}.json", id).BodyColliders(Ordinary)
                .With(v => v.Reach = reach)
                .With(v => v.DiveSpeed = diveSpeed)
                .With(v => v.DistancePerSpeed = distancePerSpeed)
                .With(v => v.Drift = drift)
                .With(v => v.BurrowUpdates = burrowUpdates)
                .With(v => v.DebrisAt = debrisAt)
                .With(v => v.Debris = pieces)
                .Shot("debris", RoomEnemyProjectileKind.SkreeMetareeParticle, (diver, _, projectile) =>
                {
                    projectile.Timeline = diver.SpawnedTimeline("debris", SkreeMetareeParticleAnimations.Segments,
                        SkreeMetareeParticleAnimations.StartingAt[debris], EngineEnemy.EndsOnly);
                    projectile.PictureOffset = EngineEnemy.NoOffset();
                    projectile.Motion = ProjectileMoves.Falling;
                    projectile.Acceleration = EngineNames.Distance(MetalParticleBurstDefinitions.Gravity);
                    projectile.MeetingTerrain = ProjectileTerrain.PassesThrough;
                    EngineEnemy.GoneOutOfView(projectile);
                })
                .With(v => v.DiveSound = EngineNames.Sound(EnemySoundEffectDefinitions.DiveSound))
                .With(v => v.BurrowSound = EngineNames.Sound(EnemySoundEffectDefinitions.BurrowSound))
                .Looks(SkreeMetareeAnimations.Segments, SkreeMetareeAnimations.StartingWith,
                    static (SkreeMetareeCue cue) => cue.Kind == SkreeMetareeCueKind.SetAttackReady ? "ready" : EngineNames.AlwaysActive,
                    ("idle", idle), ("windup", windup), ("dive", dive))
                .Write();
        }

        // The hoppers: five kinds, each with its own pictures on a floor and on a ceiling.
        foreach ((string file, EnemyDefinitionId id) in new[]
                 {
                     ("sidehopper", EnemyDefinitionId.Sidehopper), ("sidehopper_large", EnemyDefinitionId.SidehopperLarge),
                     ("sidehopper_tourian", EnemyDefinitionId.SidehopperTourian), ("dessgeega", EnemyDefinitionId.Dessgeega),
                     ("dessgeega_large", EnemyDefinitionId.DessgeegaLarge),
                 })
        {
            HopperKind kind = HopperKindDefinitions.Kinds[id];
            HopperSegment Of(HopperSurface surface, HopperPhase phase) => HopperAnimationDefinitions.Animations[new(kind, surface, phase)];
            Enemy<HopperValues>($"enemies/{file}.json", id).BodyColliders(Ordinary)
                .With(v => v.AcrossSpeed = HopperHopDefinitions.HorizontalSpeed)
                .With(v => v.SmallHopHeight = Whole(HopperHopDefinitions.SmallHop.Height))
                .With(v => v.SmallHopStep = MarkParts(HopperHopDefinitions.SmallHop.StepPerPass))
                .With(v => v.BigHopHeight = Whole(HopperHopDefinitions.BigHop.Height))
                .With(v => v.BigHopStep = MarkParts(HopperHopDefinitions.BigHop.StepPerPass))
                .With(v => v.FastestMark = EngineNames.Marks(HopperHopDefinitions.FastestReturnPlace))
                .Looks(HopperAnimations.Segments, HopperAnimations.StartingWith,
                    static (HopperCue cue) => cue switch
                    {
                        HopperCue.PlaySound sound => EngineNames.SoundCue(sound.Sound),
                        HopperCue.Signal { Kind: HopperCueKind.ReadyToHop } => "ready",
                        HopperCue.Signal { Kind: HopperCueKind.ProcessOffScreen } => EngineNames.AlwaysActive,
                        HopperCue.Signal { Kind: HopperCueKind.StopProcessingOffScreen } => EngineNames.NotAlwaysActive,
                        _ => throw new InvalidDataException($"A hopper's animation raises {cue}, which this does not know."),
                    },
                    ("landed", Of(HopperSurface.Floor, HopperPhase.Landed)), ("jumping", Of(HopperSurface.Floor, HopperPhase.Jumping)),
                    ("landed_ceiling", Of(HopperSurface.Ceiling, HopperPhase.Landed)), ("jumping_ceiling", Of(HopperSurface.Ceiling, HopperPhase.Jumping)))
                .Write();
        }
    }
}
