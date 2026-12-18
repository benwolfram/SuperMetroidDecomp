using SuperMetroid.Core.Samus.Projectiles;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Audio;
using SuperMetroid.Core.Enemies.Projectiles;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Atomic;
using SuperMetroid.Core.Enemies.Boulder;
using SuperMetroid.Core.Enemies.Bull;
using SuperMetroid.Core.Enemies.Corpses;
using SuperMetroid.Core.Enemies.Crawlers;
using SuperMetroid.Core.Enemies.Fireflea;
using SuperMetroid.Core.Enemies.Flies;
using SuperMetroid.Core.Enemies.Kago;
using SuperMetroid.Core.Enemies.Kzan;
using SuperMetroid.Core.Enemies.Metroids;
using SuperMetroid.Core.Enemies.PipeBugs;
using SuperMetroid.Core.Enemies.Polyp;
using SuperMetroid.Core.Enemies.Puyo;
using SuperMetroid.Core.Enemies.Ripper;
using SuperMetroid.Core.Enemies.Shutters;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The enemies' data files: for each, the Godot type that reads it, the old enemy it is, and the old animation that
/// each timeline the type plays is.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The colliders an ordinary enemy's scene has: what moves it through the room, and what a hit lands on.</summary>
    private static readonly string[] Ordinary = ["Body", "Hurtbox"];

    /// <summary>Writes every enemy's data file.</summary>
    private void WriteEnemies()
    {
        WriteAtomic();
        WriteCrawlers();
        WriteSimpleEnemies();
        WritePipeBugs();
        WriteShutters();
        WriteCuedEnemies();
        WriteSpittingEnemies();
        WriteMoreCuedEnemies();
        WritePartedEnemies();
        WritePirates();
        WriteCorpses();
        WriteGlowingEnemies();
        WriteBarriersAndFakeKraid();
    }

    /// <summary>The Atomic: its four ways of spinning.</summary>
    private void WriteAtomic() =>
        Enemy<EnemyValues>("enemies/atomic.json", EnemyDefinitionId.Atomic).BodyColliders(Ordinary)
            .Looks(AtomicAnimations.Segments, AtomicAnimations.StartingWith,
                ("up_right_turning", AtomicSegment.UpRightTurning), ("up_left_turning", AtomicSegment.UpLeftTurning),
                ("up_right_turning_back", AtomicSegment.UpRightTurningBack), ("up_left_turning_back", AtomicSegment.UpLeftTurningBack))
            .Write();

    /// <summary>The crawlers: one Godot type, each kind with its own pictures of itself on each surface.</summary>
    private void WriteCrawlers()
    {
        (string File, EnemyDefinitionId Id, CrawlerAnimationFamily Family)[] kinds =
        [
            ("zoomer", EnemyDefinitionId.Zoomer, CrawlerAnimationFamily.Shared),
            ("armored_zoomer", EnemyDefinitionId.ArmoredZoomer, CrawlerAnimationFamily.Shared),
            ("orange_zoomer", EnemyDefinitionId.OrangeZoomer, CrawlerAnimationFamily.Shared),
            ("zeela", EnemyDefinitionId.Zeela, CrawlerAnimationFamily.Shared),
            ("sova", EnemyDefinitionId.Sova, CrawlerAnimationFamily.Shared),
            ("sciser", EnemyDefinitionId.Sciser, CrawlerAnimationFamily.Sciser),
            ("zero", EnemyDefinitionId.Zero, CrawlerAnimationFamily.Zero),
            ("viola", EnemyDefinitionId.Viola, CrawlerAnimationFamily.Viola),
        ];
        foreach ((string file, EnemyDefinitionId id, CrawlerAnimationFamily family) in kinds)
        {
            var crawler = Enemy<CrawlerValues>($"enemies/{file}.json", id).BodyColliders(Ordinary);

            // It lets go of its surface as the shake of a super missile striking a wall begins, and at no other.
            crawler.Data.FallsWithShake = Shake(SuperMissileDefinitions.WallImpactEarthquake, SuperMissileDefinitions.EarthquakeDuration);
            crawler
                .With(v => v.LandingSpeed = EngineNames.Number(CrawlerMotionDefinitions.DefaultCrawlSpeed.X))
                // The orange Zoomer is the one that turns toward Samus.
                .With(v => v.Pursues = id == EnemyDefinitionId.OrangeZoomer)
                .Looks(CrawlerAnimations.Segments, CrawlerAnimations.StartingWith,
                    ("floor", CrawlerSurfaceAnimations.AnimationFor(family, CrawlerSurfaceOrientation.OnFloor)),
                    ("ceiling", CrawlerSurfaceAnimations.AnimationFor(family, CrawlerSurfaceOrientation.OnCeiling)),
                    ("left_wall", CrawlerSurfaceAnimations.AnimationFor(family, CrawlerSurfaceOrientation.OnLeftWall)),
                    ("right_wall", CrawlerSurfaceAnimations.AnimationFor(family, CrawlerSurfaceOrientation.OnRightWall)))
                .Write();
        }
    }

    /// <summary>The enemies whose animations raise nothing the Godot game hears, and whose values are their types' own.</summary>
    private void WriteSimpleEnemies()
    {
        Enemy<BoulderValues>("enemies/boulder.json", EnemyDefinitionId.Boulder).BodyColliders(Ordinary)
            .With(v => v.FirstReboundMark = EngineNames.Marks(BoulderMotionDefinitions.FirstReboundBounceSpeed))
            .With(v => v.FastestBouncingMark = EngineNames.Marks(BoulderMotionDefinitions.MaximumBouncingSpeed))
            .With(v => v.BouncingTravelStep = MarkParts(BoulderMotionDefinitions.BouncingTravelSpeedStep))
            .With(v => v.RollingTravelStep = MarkParts(BoulderMotionDefinitions.RollingTravelSpeedStep))
            .With(v => v.FastestRollingMark = EngineNames.Marks(BoulderMotionDefinitions.MaximumRollingTravelSpeed))
            .With(v => v.GroundReach = BoulderMotionDefinitions.RollingGroundReach)
            .With(v => v.BreakEffect = DustFile(BoulderMotionDefinitions.BreakDust))
            .With(v => v.BreakSound = EngineNames.Sound(EnemySoundEffectDefinitions.BoulderBreakSound))
            .With(v => v.ImpactSound = EngineNames.Sound(EnemySoundEffectDefinitions.BoulderImpactSound))
            // Where on the curve each of its rebounds starts, one for each time it lands; after the last it rolls.
            .With(v => v.ReboundMarks = EngineNames.List(Enumerable.Range(0, BoulderBounces.ImpactCount).Select(landed => EngineNames.Marks(BoulderBounces.RestartPlace(landed)))))
            .Looks(BoulderAnimations.Segments, BoulderAnimations.StartingWith, ("left", BoulderSegment.Left), ("right", BoulderSegment.Right))
            .Write();
        Enemy<BullValues>("enemies/bull.json", EnemyDefinitionId.Bull).BodyColliders(Ordinary)
            .With(v => v.AccelerationStep = EngineNames.Number(BullMovementDefinitions.AccelerationStep))
            .With(v => v.KickAcceleration = EngineNames.Number(BullMovementDefinitions.ShotKickAcceleration))
            .With(v => v.KickSpeed = EngineNames.Number(BullMovementDefinitions.ShotKickSpeed))
            .With(v => v.KickGuardUpdates = BullMovementDefinitions.ShotReactionGuardDuration)
            .With(v => v.OffTargetTurn = (int)BullMovementDefinitions.OffTargetTurn.RawValue)
            .With(v => v.WaitUpdates = BullMovementDefinitions.MovementDelay)
            .Looks(BullAnimations.Segments, BullAnimations.StartingWith, ("idle", BullSegment.Idle))
            .Timeline("shot", BullAnimations.Segments, BullAnimations.Shot)
            .Write();
        Enemy<EnemyValues>("enemies/multiviola.json", EnemyDefinitionId.Multiviola).BodyColliders(Ordinary)
            .Looks(MultiviolaAnimations.Segments, MultiviolaAnimations.StartingWith, ("flying", MultiviolaSegment.Flying))
            .Write();
        Enemy<FirefleaValues>("enemies/fireflea.json", EnemyDefinitionId.Fireflea).BodyColliders(Ordinary)
            // The second death its touch runs on a place her body's blow already emptied names the small explosion.
            .With(v => v.SecondDeathEffect = DeathFile(EnemyDeathExplosion.Small))
            .Looks(FirefleaAnimations.Segments, FirefleaAnimations.StartingWith, ("flying", FirefleaSegment.BrightestWingbeat))
            .Write();
        foreach ((string file, EnemyDefinitionId id) in new[]
                 {
                     ("mellow", EnemyDefinitionId.Mellow), ("mella", EnemyDefinitionId.Mella), ("maridia_fly", EnemyDefinitionId.MaridiaFly),
                 })
        {
            Enemy<FlyValues>($"enemies/{file}.json", id).BodyColliders(Ordinary)
                .With(v => v.Reach = FlyMotionDefinitions.AttackHorizontalRange)
                .With(v => v.WheelStep = FlyMotionDefinitions.CircleTurnSteps)
                .With(v => v.RestUpdates = FlyMotionDefinitions.AttackCooldown)
                .With(v => v.DiveAcrossSpeed = FlyMotionDefinitions.DiveAcrossSpeed)
                .With(v => v.DiveDownSpeed = FlyMotionDefinitions.DiveDownSpeed)
                .Looks(FlyAnimations.Segments, FlyAnimations.StartingWith, ("flying", FlySegment.Flight))
                .Write();
        }

        // Every room that places a Kago places it solid to Samus: she stands on it and is stopped by it.
        WithKagoBug(Enemy<KagoValues>("enemies/kago.json", EnemyDefinitionId.Kago).BodyColliders("Body", "Solid", "Hurtbox")
            .With(v => v.ShakeStrength = ShakeStrength(KagoDefinitions.ShotQuake))
            .With(v => v.ShakeUpdates = KagoDefinitions.ShotQuakeDuration)
            .With(v => v.ShakeWay = ShakeWayOf(KagoDefinitions.ShotQuake))
            .With(v => v.ShakeReach = ShakeReachOf(KagoDefinitions.ShotQuake))
            .Looks(KagoAnimations.Segments, KagoAnimations.StartingWith, ("slow", KagoSegment.Slow), ("fast", KagoSegment.Fast)))
            .Write();
        Enemy<MochtroidValues>("enemies/mochtroid.json", EnemyDefinitionId.Mochtroid).BodyColliders(Ordinary)
            .With(v => v.AttachedSpeed = Whole(MochtroidBehaviorDefinitions.AttachedSpeed))
            .With(v => v.BiteEvery = MochtroidBehaviorDefinitions.AttachedDrainPeriod)
            .With(v => v.FastestFlight = Whole(MochtroidBehaviorDefinitions.FastestFlight))
            .With(v => v.FeedingSoundEvery = MetroidCadenceDefinitions.DrainSound.Period)
            .With(v => v.FeedingSoundLeastEnergy = MetroidBehaviorDefinitions.DrainSoundLeastHealth)
            .With(v => v.FeedingSound = EngineNames.Sound(RoomSound.IncrementalEnergy))
            .Looks(MochtroidAnimations.Segments, MochtroidAnimations.StartingWith,
                ("free", MochtroidSegment.FreeFlight), ("attached", MochtroidSegment.Attached))
            .Write();
        var hops = new Dictionary<string, PuyoHopData>(StringComparer.Ordinal);
        foreach ((string name, PuyoHopType type) in new[]
                 {
                     ("small", PuyoHopType.NormalSmall), ("big", PuyoHopType.NormalBig), ("long", PuyoHopType.NormalLong), ("giant", PuyoHopType.Giant),
                     // A drop falls at the speed of the hop it cut short, so the drop itself is no hop of its own here.
                     ("dropped_small", PuyoHopType.DroppedSmall), ("dropped_big", PuyoHopType.DroppedBig),
                 })
        {
            PuyoHopDefinition hop = PuyoHopDefinitions.Hops[type];
            hops[name] = new PuyoHopData
            {
                Height = hop.JumpHeight,
                Across = hop.XPixels,
                // Both steps are in the parts of a mark the Godot game's curve counts by, which are the old game's.
                SearchStep = hop.LaunchSearchStep.InTwoHundredFiftySixthsOfMark,
                CurveStep = hop.CurveStep.InTwoHundredFiftySixthsOfMark,
                DropSpeed = EngineNames.Distance(hop.DropSpeed),
            };
        }

        Enemy<PuyoValues>("enemies/puyo.json", EnemyDefinitionId.Puyo).BodyColliders(Ordinary)
            .With(v => v.Hops = hops)
            .Looks(PuyoAnimations.Segments, PuyoAnimations.StartingWith,
                ("grounded_slow", PuyoSegment.GroundedSlow), ("grounded_medium", PuyoSegment.GroundedMedium),
                ("grounded_fast", PuyoSegment.GroundedFast), ("upright", PuyoSegment.Upright),
                ("tilted_left", PuyoSegment.TiltedLeft), ("tilted_right", PuyoSegment.TiltedRight),
                ("tilted_far_left", PuyoSegment.TiltedFarLeft), ("tilted_far_right", PuyoSegment.TiltedFarRight))
            .Write();
        Enemy<DeadTorizoValues>("enemies/dead_torizo.json", EnemyDefinitionId.CorpseTorizo).BodyColliders("Body", "Hurtbox", "Solid")

            .With(v => v.Rows = DeadTorizoCorpseDefinitions.RowCount)
            .With(v => v.SandRows = DeadTorizoCorpseDefinitions.SandRowCount)
            .With(v => v.SandLines = DeadTorizoCorpseDefinitions.SandLines)
            .With(v => v.SandLineUpdates = DeadTorizoCorpseDefinitions.RotUpdatesPerSandLine)
            .With(v => v.DustEffect = DustFile(DustExplosionAnimation.CorpseDustCloud))
            .With(v => v.DustSound = EngineNames.Sound(EnemySound.LiquidDamage))
            .With(v => v.TouchAreas = EngineNames.List(DeadTorizoTouchDefinitions.TouchHitboxes.ToArray().Select(area => new DeadTorizoAreaData
            {
                Left = area.Left, Top = area.Top, Right = area.Right, Bottom = area.Bottom,
            })))
            .Looks(DeadTorizoAnimations.Segments, DeadTorizoAnimations.StartingWith, ("corpse", DeadTorizoSegment.Stationary))
            .Write();

        // The Rippers: the jet one shows the grapple one's flying, as the cartridge has it; the plain one has its own.
        foreach ((string file, EnemyDefinitionId id, RipperSegment left, RipperSegment right) in new[]
                 {
                     ("ripper", EnemyDefinitionId.Ripper, RipperSegment.RipperMovingLeft, RipperSegment.RipperMovingRight),
                     ("jet_ripper", EnemyDefinitionId.JetRipper, RipperSegment.GrappleRipperMovingLeft, RipperSegment.GrappleRipperMovingRight),
                     ("grapple_ripper", EnemyDefinitionId.GrappleRipper, RipperSegment.GrappleRipperMovingLeft, RipperSegment.GrappleRipperMovingRight),
                 })
        {
            Enemy<RipperValues>($"enemies/{file}.json", id).BodyColliders(Ordinary)
                .With(v => v.Latchable = id == EnemyDefinitionId.GrappleRipper)
                .Looks(RipperAnimations.Segments, RipperAnimations.StartingWith, ("left", left), ("right", right))
                .Write();
        }
    }

    /// <summary>The bugs that live in pipes: four kinds over three Godot types.</summary>
    private void WritePipeBugs()
    {
        Enemy<PipeBugValues>("enemies/zeb.json", EnemyDefinitionId.Zeb).BodyColliders("Hurtbox")
            .With(v => v.EmergenceHeight = PipeBugDefinitions.BrinstarEmergenceHeight)
            .With(v => v.FlightStep = PipeBugDefinitions.BrinstarFlightStep)
            .With(v => v.RespawnWait = PipeBugDefinitions.BrinstarRespawnWait)
            .With(v => v.TriggerTop = PipeBugDefinitions.BrinstarTriggerTop)
            .With(v => v.TriggerWidth = PipeBugDefinitions.BrinstarTriggerWidth)
            .Looks(PipeBugAnimations.Segments, PipeBugAnimations.StartingWith,
                ("rising_left", PipeBugSegment.ZebRisingLeft), ("rising_right", PipeBugSegment.ZebRisingRight),
                ("shooting_left", PipeBugSegment.ZebShootingLeft), ("shooting_right", PipeBugSegment.ZebShootingRight))
            .Write();
        Enemy<PipeBugValues>("enemies/zebbo.json", EnemyDefinitionId.Zebbo).BodyColliders("Hurtbox")
            .With(v => v.EmergenceHeight = PipeBugDefinitions.BrinstarEmergenceHeight)
            .With(v => v.FlightStep = PipeBugDefinitions.BrinstarFlightStep)
            .With(v => v.RespawnWait = PipeBugDefinitions.BrinstarRespawnWait)
            .With(v => v.TriggerTop = PipeBugDefinitions.BrinstarTriggerTop)
            .With(v => v.TriggerWidth = PipeBugDefinitions.BrinstarTriggerWidth)
            .Looks(PipeBugAnimations.Segments, PipeBugAnimations.StartingWith,
                ("rising_left", PipeBugSegment.ZebboRisingLeft), ("rising_right", PipeBugSegment.ZebboRisingRight),
                ("shooting_left", PipeBugSegment.ZebboShootingLeft), ("shooting_right", PipeBugSegment.ZebboShootingRight))
            .Write();
        Enemy<GametValues>("enemies/gamet.json", EnemyDefinitionId.Gamet).BodyColliders("Hurtbox")
            .With(v => v.RiseSpeed = Whole(PipeBugDefinitions.NorfairRiseSpeed))
            .Looks(PipeBugAnimations.Segments, PipeBugAnimations.StartingWith,
                ("rising_left", PipeBugSegment.GametRisingLeft), ("rising_right", PipeBugSegment.GametRisingRight),
                ("flying_left", PipeBugSegment.GametFlyingLeft), ("flying_right", PipeBugSegment.GametFlyingRight))
            .Write();
        Enemy<GeegaValues>("enemies/geega.json", EnemyDefinitionId.Geega).BodyColliders("Hurtbox")
            .With(v => v.EmergenceDelay = PipeBugDefinitions.YellowEmergenceDelay)
            .With(v => v.SwoopDistance = PipeBugDefinitions.YellowArcTriggerDistance)
            .With(v => v.SwoopStartMark = EngineNames.Marks(PipeBugDefinitions.YellowArcStart))
            .With(v => v.TriggerDistance = PipeBugDefinitions.YellowTriggerDistance)
            .With(v => v.TriggerHeight = PipeBugDefinitions.YellowTriggerHeight)
            .Looks(PipeBugAnimations.Segments, PipeBugAnimations.StartingWith,
                ("flying_left", PipeBugSegment.GeegaFlyingLeft), ("flying_right", PipeBugSegment.GeegaFlyingRight),
                ("arcing_left", PipeBugSegment.GeegaArcingLeft), ("arcing_right", PipeBugSegment.GeegaArcingRight))
            .Write();
    }

    /// <summary>
    /// The sound a shutter in view asks for as it sets off or turns: the room library's gate, sound 0Eh of library
    /// 3, as the cartridge queues it (<c>$A2:EF5A</c>), and not the enemies' library's sound of that number.
    /// </summary>
    private static readonly SoundEffectId ShutterMovingSound = RoomSound.GateMoving;

    /// <summary>The shutters: three that slide, each one picture, and the one that grows a section at a time.</summary>
    private void WriteShutters()
    {
        foreach ((string file, EnemyDefinitionId id, ShutterSegment look) in new[]
                 {
                     ("shutter_shootable", EnemyDefinitionId.ShutterShootable, ShutterSegment.FullyGrown),
                     ("shutter_destroyable", EnemyDefinitionId.ShutterDestroyable, ShutterSegment.FullyGrown),
                     ("kamer", EnemyDefinitionId.Kamer, ShutterSegment.KamerPlatform),
                 })
        {
            Enemy<ShutterValues>($"enemies/{file}.json", id).BodyColliders("Body", "Hurtbox", "Solid")
                .With(v => v.ActivationSound = EngineNames.Sound(ShutterMovingSound))
                .Looks(ShutterAnimations.Segments, ShutterAnimations.StartingWith, ("idle", look))
                .Write();
        }

        Enemy<GrowingShutterValues>("enemies/shutter_growing.json", EnemyDefinitionId.ShutterGrowing).BodyColliders("Body", "Hurtbox", "Solid")
            .With(v => v.ActivationSound = EngineNames.Sound(ShutterMovingSound))
            .Looks(ShutterAnimations.Segments, ShutterAnimations.StartingWith,
                ("quarter", ShutterSegment.QuarterGrown), ("half", ShutterSegment.HalfGrown),
                ("three_quarters", ShutterSegment.ThreeQuartersGrown), ("full", ShutterSegment.FullyGrown))
            .Write();
    }
}
