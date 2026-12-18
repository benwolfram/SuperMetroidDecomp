using SuperMetroid.AssetExtraction.Enemies;
using SuperMetroid.Core.Audio;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.FallingSparks;
using SuperMetroid.Core.Enemies.KiHunters;
using SuperMetroid.Core.Enemies.LavaJumpers;
using SuperMetroid.Core.Enemies.MamaTurtles;
using SuperMetroid.Core.Enemies.MaridiaSnails;
using SuperMetroid.Core.Bosses.MotherBrain;
using SuperMetroid.Core.Enemies.Platforms;
using SuperMetroid.Core.Enemies.Projectiles;
using SuperMetroid.Core.Enemies.Rios;
using SuperMetroid.Core.Enemies.Sbug;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Enemies.Sparks;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>More enemies whose animations tell them what to do next.</summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>
    /// The name of the timeline of a Ki-Hunter's acid splashing on the floor, within the Ki-Hunter's own folder: the
    /// acid is of its Ki-Hunter's colours, so each has a splash of its own beside its acid's flight.
    /// </summary>
    private const string AcidSplashName = "acid_splash";

    /// <summary>What an event of a Ki-Hunter's acid becomes: it is launched, it stops, it is gone.</summary>
    private static string? AcidCue(KiHunterAcidSpitCue cue) => cue switch
    {
        KiHunterAcidSpitCue.Launch => "launch",
        KiHunterAcidSpitCue.Signal { Kind: KiHunterAcidSpitCueKind.StopMoving } => "stop",
        KiHunterAcidSpitCue.Signal { Kind: KiHunterAcidSpitCueKind.Delete } => "end",
        _ => throw new InvalidDataException($"A Ki-Hunter's acid raises {cue}, which this does not know."),
    };

    /// <summary>What a box of the Oum does with a shot, as the Godot Oum names it: its shell or its soft part.</summary>
    private static string OumShotBox(EnemyReaction reaction) =>
        reaction == EnemyReaction.Ignore ? "shell"
        : reaction == OumReactions.Shot ? "soft"
        : throw new InvalidDataException($"A box of the Oum meets a shot with {reaction}, which this does not know.");

    /// <summary>What a box of the Oum does to Samus's touch, as the Godot Oum names it: hurts her, or only shoves her.</summary>
    private static string OumTouchBox(EnemyReaction reaction) =>
        reaction == OumReactions.DamagingTouch ? "hurts"
        : reaction == OumReactions.NonDamagingTouch ? "shoves"
        : throw new InvalidDataException($"A box of the Oum meets Samus's touch with {reaction}, which this does not know.");

    /// <summary>Writes the Ki-Hunters, the Rio, the Squeept, the Oum, the turtles and the Spark.</summary>
    private void WriteMoreCuedEnemies()
    {
        // The Ki-Hunters: three colours, each a body and its wings, which are sheets of their own.
        foreach (string colour in new[] { "Green", "Red", "Yellow" })
        {
            EnemyDefinitionId id = Enum.Parse<EnemyDefinitionId>("Kihunter" + colour);
            // Its loose wings meet the ground by the size the old game gives the wings.
            RoomEnemyDefinition wings = RoomEnemyDefinitionCatalog.ById[Enum.Parse<EnemyDefinitionId>($"Kihunter{colour}Wings")];
            Enemy<KiHunterValues>($"enemies/ki_hunter_{colour.ToLowerInvariant()}.json", id, $"Kihunter{colour}", $"Kihunter{colour}Wings")
                .BodyColliders(Ordinary)
                .With(v => v.SwoopDistance = KiHunterMotionDefinitions.SwoopTriggerDistance)
                .With(v => v.SwoopLeastDepth = KiHunterMotionDefinitions.SwoopLeastDepth)
                .With(v => v.PatrolSpeed = KiHunterMotionDefinitions.PatrolSpeed)
                .With(v => v.PatrolRise = KiHunterMotionDefinitions.PatrolRise)
                .With(v => v.PatrolDepth = KiHunterMotionDefinitions.PatrolDepth)
                .With(v => v.SwoopQuickening = KiHunterMotionDefinitions.SwoopAcceleration.FractionsOfStep)
                .With(v => v.SwoopFastestTurn = KiHunterMotionDefinitions.SwoopMaximumAngularVelocity.WholeSteps)
                .With(v => v.StrikeAfterSteps = KiHunterMotionDefinitions.RightSwoopAnimationChangeAngle.TurnFrom(KiHunterMotionDefinitions.RightSwoopStartAngle) / RotationAngle.FractionsPerStep)
                .With(v => v.Gravity = EngineNames.Number(KiHunterMotionDefinitions.Gravity))
                .With(v => v.HopAcrossSpeed = KiHunterMotionDefinitions.GroundJumpHorizontalSpeed)
                .With(v => v.HopUpSpeed = KiHunterMotionDefinitions.GroundJumpUpwardSpeed)
                .With(v => v.LandingWait = KiHunterMotionDefinitions.LandingWait)
                .With(v => v.SpitWait = KiHunterMotionDefinitions.SpitWait)
                .With(v => v.SpitRange = KiHunterMotionDefinitions.SpitRange)
                .With(v => v.WingArcRadius = KiHunterMotionDefinitions.DetachedWingRadius)
                .With(v => v.WingArcClimb = KiHunterMotionDefinitions.DetachedWingClimb.Height.WholePixels)
                .With(v => v.WingArcStep = KiHunterMotionDefinitions.DetachedWingClimb.StepPerPass.InTwoHundredFiftySixthsOfMark)
                .With(v => v.WingHalfWidth = wings.Radius.X)
                .With(v => v.WingHalfHeight = wings.Radius.Y)
                .With(v => v.SpitReach = KiHunterMotionDefinitions.AcidSpitReach)
                .With(v => v.SpitHeight = KiHunterMotionDefinitions.AcidSpitHeight)
                // Each spit is heard, before its acid is made, whether or not the room has a place for the acid.
                .With(v => v.SpitSound = EngineNames.Sound(EnemySound.AcidSpit))
                // Its acid gathers at its mouth, shoots forward and falls; where it meets the floor it splashes.
                .Shot("acid", RoomEnemyProjectileKind.KiHunterAcidSpit, static (hunter, shot, projectile) =>
                {
                    shot.Speed = EngineNames.Distance(KiHunterMotionDefinitions.AcidHorizontalSpeed);
                    shot.Scene = "res://game/enemies/ki_hunter/ki_hunter_acid.tscn";
                    hunter.SpawnedTimeline("acid_left", KiHunterAcidSpitAnimations.Segments, KiHunterAcidSpitAnimations.StartingAt[KiHunterAcidSpitSegment.Left], AcidCue);
                    hunter.SpawnedTimeline("acid_right", KiHunterAcidSpitAnimations.Segments, KiHunterAcidSpitAnimations.StartingAt[KiHunterAcidSpitSegment.Right], AcidCue);
                    // Every Ki-Hunter's acid splashes alike, in its own colours; the one data file of the acid names
                    // the splash's file, which lies beside the acid's flight.
                    (List<SuperMetroid.Core.Animation.IAnimationBeat<EnemyProjectileFrameId, KiHunterAcidSpitCue>> splash, _) =
                        EngineTimelines.Played(KiHunterAcidSpitAnimations.Segments, KiHunterAcidSpitAnimations.StartingAt[KiHunterAcidSpitSegment.HitFloor]);
                    hunter.SpawnedTimeline(AcidSplashName, splash, null, AcidCue);
                    projectile.Timeline = $"{hunter.Folder}/acid_{{side}}.json";
                    projectile.PictureOffset = EngineEnemy.NoOffset();
                    projectile.MeetingTerrain = ProjectileTerrain.PassesThrough;
                })
                .ProjectileData("enemies/ki_hunter_acid.json", new KiHunterAcidValues
                    {
                        LaunchShift = KiHunterMotionDefinitions.AcidLaunchShift,
                        Gravity = EngineNames.Number(KiHunterMotionDefinitions.AcidGravity),
                        FastestFall = EngineNames.Number(KiHunterMotionDefinitions.AcidFastestFall),
                        Splash = AcidSplashName + ".json",
                    }.Serialize())
                .Looks(KiHunterAnimations.Segments, KiHunterAnimations.StartingWith,
                    static (KiHunterCue cue) => cue switch
                    {
                        KiHunterCue.Spit => "spit",
                        KiHunterCue.Signal { Kind: KiHunterCueKind.ReturnToFlying } => "return_to_flying",
                        KiHunterCue.Signal { Kind: KiHunterCueKind.StartHop } => "hop",
                        KiHunterCue.Signal { Kind: KiHunterCueKind.StartWinglessThinking } => "think",
                        _ => throw new InvalidDataException($"A Ki-Hunter's animation raises {cue}, which this does not know."),
                    },
                    ("flying_left", KiHunterSegment.FlyingLeft), ("flying_right", KiHunterSegment.FlyingRight),
                    ("swoop_left", KiHunterSegment.SwoopLeft), ("swoop_right", KiHunterSegment.SwoopRight),
                    ("jump_left", KiHunterSegment.JumpLeft), ("jump_right", KiHunterSegment.JumpRight),
                    ("land_left", KiHunterSegment.LandLeft), ("land_right", KiHunterSegment.LandRight),
                    ("spit_left", KiHunterSegment.SpitLeft), ("spit_right", KiHunterSegment.SpitRight),
                    ("wings_left", KiHunterSegment.WingsLeft), ("wings_right", KiHunterSegment.WingsRight),
                    ("detached_wings", KiHunterSegment.DetachedWings))
                .Write();
        }

        // The Rio: its swoop begins and ends with animations that say when they are done.
        Enemy<RioValues>("enemies/rio.json", EnemyDefinitionId.Rio).BodyColliders(Ordinary)
            .With(v => v.Reach = RioLaunchDefinitions.RioTriggerDistance)
            .With(v => v.AcrossSpeed = EngineNames.Number(RioLaunchDefinitions.RioXVelocity))
            .With(v => v.DiveSpeed = EngineNames.Number(RioLaunchDefinitions.RioYVelocity))
            .With(v => v.Lift = EngineNames.Number(RioLaunchDefinitions.RioGravity))
            .With(v => v.ReturnSpeed = EngineNames.Number(-RioLaunchDefinitions.ReturnYVelocity))
            .With(v => v.DiveSound = EngineNames.Sound(EnemySoundEffectDefinitions.RioDiveSound))
            .Looks(RioAnimations.Segments, RioAnimations.StartingWith, static (RioCue _) => "finished",
                ("idle", RioSegment.TuckedWingbeat), ("swoop_start", RioSegment.SwoopOpening), ("swoop", RioSegment.SwoopLoop),
                ("land", RioSegment.SwoopCooldown))
            .Timeline("hover", RioAnimations.Segments, RioAnimations.PostSwoopHover, static (RioCue _) => "finished")
            .Write();

        // The Squeept: its flame is the old game's second enemy, which only follows the first.
        Enemy<SqueeptValues>("enemies/squeept.json", EnemyDefinitionId.Squeept).BodyColliders("Hurtbox")
            .With(v => v.Gravity = EngineNames.Number(NorfairLavaJumpDefinitions.Gravity))
            .With(v => v.FlipSpeed = EngineNames.Number(-NorfairLavaJumpDefinitions.AnimationSwitchVelocity))
            // It is back in the lava once it is in the lowest row of blocks of any screen of the room.
            .With(v => v.ScreenHeight = RoomGridConversions.BlocksPerScreen * RoomGridConversions.BlockPixels)
            .With(v => v.BlockHeight = RoomGridConversions.BlockPixels)
            // The four upward speeds a leap may start with, picked by a number drawn.
            .With(v => v.LaunchSpeeds = EngineNames.List(EngineNames.Each(NorfairLavaJumpDefinitions.Launch).Select(speed => EngineNames.Distance(-speed))))
            .With(v => v.JumpSound = EngineNames.Sound(EnemySoundEffectDefinitions.SqueeptJumpSound))
            .Looks(NorfairLavaJumperAnimations.Segments, NorfairLavaJumperAnimations.StartingWith, static (NorfairLavaJumperCue _) => "flipped",
                ("hidden", NorfairLavaJumperSegment.Hidden), ("jump", NorfairLavaJumperSegment.Jump), ("flame", NorfairLavaJumperSegment.Follower))
            .Write();

        Enemy<OumValues>("enemies/oum.json", EnemyDefinitionId.Oum).BodyColliders("Body", "Solid")
            .With(v => v.PushingReachAcross = OumMotionDefinitions.PushingReachX)
            .With(v => v.PushingReachDown = OumMotionDefinitions.PushingReachY)
            .With(v => v.AttackReach = OumMotionDefinitions.AttackReach)
            .With(v => v.AttackCooldown = OumMotionDefinitions.InitialAttackCooldown)
            .With(v => v.SettlingBounces = OumMotionDefinitions.SettlingBounces)
            .With(v => v.BounceStep = OumMotionDefinitions.BounceAcceleration.InTwoHundredFiftySixthsOfMark)
            .With(v => v.FastestFallMark = EngineNames.Marks(OumMotionDefinitions.FastestFallPlace))
            .With(v => v.ImpactLossMarks = EngineNames.Marks(OumMotionDefinitions.ImpactCurveLoss))
            .With(v => v.RollSpeed = OumMotionDefinitions.RollSpeed.WholePixels)
            .With(v => v.PushReach = OumMotionDefinitions.PushReach.WholePixels)
            .With(v => v.ShoveDistance = OumMotionDefinitions.ShoveDistance)
            .Looks(OumAnimations.Segments, OumAnimations.StartingWith,
                static (OumCue cue) => cue.Kind switch
                {
                    OumCueKind.AllowAttackRotation => "can_attack",
                    OumCueKind.DisallowAttackRotation => "cannot_attack",
                    OumCueKind.FinishAttack => "attack_done",
                    OumCueKind.PlaySplash => EngineNames.SoundCue(EnemySoundEffectDefinitions.OumSplashSound),
                    _ => throw new InvalidDataException($"An Oum's animation raises {cue.Kind}, which this does not know."),
                },
                ("idle_left", OumSegment.FacingLeftIdle), ("idle_right", OumSegment.FacingRightIdle),
                ("attack_left", OumSegment.FacingLeftAttacking), ("attack_right", OumSegment.FacingRightAttacking),
                ("roll_forward_left", OumSegment.FacingLeftRollingForwards), ("roll_forward_right", OumSegment.FacingRightRollingForwards),
                ("roll_backward_left", OumSegment.FacingLeftRollingBackwards), ("roll_backward_right", OumSegment.FacingRightRollingBackwards))
            // Shots and Samus meet the boxes of the picture it shows: its shell swallows a shot, its soft part takes one,
            // and only the boxes of its jet hurt her.
            .PosedByFrame(OumCollisionDefinitions.Frames, v => v.Poses,
                static (colliders, shots, touches) => new OumPoseData { Colliders = colliders, Shots = shots, Touches = touches }, OumShotBox, OumTouchBox)
            .Write();

        Enemy<MamaTurtleValues>("enemies/mama_turtle.json", EnemyDefinitionId.MamaTurtle).BodyColliders("Solid", "Hurtbox")
            // What hurts Samus is the box her spin looks for her in ($A2:9315), not her body: eight pixels wider than her
            // 20 each way and four shorter than her 16, met where Samus's left edge is short of its right edge by a pixel
            // more and her right edge reaches its left, her top short of its bottom and her bottom reaching its top.
            .Collider("Hitbox", -29, -13, 58, 24)
            // How high her shell stands at each pixel out from her middle, to the left and to the right.
            .With(v => v.ShellLeft = EngineNames.List(MamaTurtleShellContourDefinitions.LeftOfOrigin))
            .With(v => v.ShellRight = EngineNames.List(MamaTurtleShellContourDefinitions.RightOfOrigin))
            .With(v => v.WallSound = EngineNames.Sound(EnemySoundEffectDefinitions.MamaTurtleWallSound))
            .With(v => v.AwakeHalfHeight = MamaTurtleMotionDefinitions.AwakeHalfHeight)
            .With(v => v.RiseUpdates = MamaTurtleMotionDefinitions.RiseToHoverDuration)
            .With(v => v.HoverQuickening = EngineNames.Number(MamaTurtleMotionDefinitions.HoverAcceleration))
            .With(v => v.FastestHover = MamaTurtleMotionDefinitions.FastestHover.WholePixels)
            .With(v => v.RiddenPeak = MamaTurtleMotionDefinitions.RiddenAscentPeak)
            .With(v => v.RiddenClimbSpeed = MamaTurtleMotionDefinitions.RiddenAscentSpeed)
            .With(v => v.PeakPause = MamaTurtleMotionDefinitions.PeakPause)
            .With(v => v.FallQuickening = EngineNames.Number(MamaTurtleMotionDefinitions.FallAcceleration))
            .With(v => v.FastestFall = MamaTurtleMotionDefinitions.FastestFall.WholePixels)
            .With(v => v.WallShakeStrength = (int)MamaTurtleMotionDefinitions.WallQuake.Strength - (int)SuperMetroid.Core.Earthquakes.EarthquakeStrength.Light + 1)
            .With(v => v.WallShakeUpdates = MamaTurtleMotionDefinitions.WallQuakeDuration)
            .Looks(MamaTurtleAnimations.Segments, MamaTurtleAnimations.StartingWith,
                static (MamaTurtleCue cue) => cue switch
                {
                    MamaTurtleCue.RiseToHover rise => "rise:" + EngineNames.Side(rise.Direction),
                    MamaTurtleCue.Signal { Kind: MamaTurtleCueKind.EnterShell } => "enter_shell",
                    MamaTurtleCue.Signal { Kind: MamaTurtleCueKind.PlaySpinningSound } => EngineNames.SoundCue(EnemySoundEffectDefinitions.MamaTurtleSpinSound),
                    _ => throw new InvalidDataException($"The Mama Turtle's animation raises {cue}, which this does not know."),
                },
                ("asleep", MamaTurtleSegment.Asleep), ("spinning", MamaTurtleSegment.Spinning),
                ("leave_shell_left", MamaTurtleSegment.LeaveShellLeft), ("leave_shell_right", MamaTurtleSegment.LeaveShellRight),
                ("enter_shell_left", MamaTurtleSegment.EnterShellLeft), ("enter_shell_right", MamaTurtleSegment.EnterShellRight))
            .Write();

        Enemy<BabyTurtleValues>("enemies/baby_turtle.json", EnemyDefinitionId.BabyTurtle).BodyColliders("Body", "Solid", "Hurtbox")
            .With(v => v.CrawlSpeed = MamaTurtleMotionDefinitions.BabyCrawlSpeed)
            .With(v => v.TravelDistance = MamaTurtleMotionDefinitions.BabyTravelDistance)
            .With(v => v.RiderLeftDelay = MamaTurtleMotionDefinitions.BabyRiderLeftDelay)
            .With(v => v.HideUpdates = MamaTurtleMotionDefinitions.BabyHideDuration)
            .With(v => v.SpinSpeed = (int)MamaTurtleMotionDefinitions.BabySpinVelocity.X)
            .With(v => v.SpinFallSpeed = (int)MamaTurtleMotionDefinitions.BabySpinVelocity.Y)
            .Looks(BabyTurtleAnimations.Segments, BabyTurtleAnimations.StartingWith,
                static (BabyTurtleCue cue) => cue.Kind switch
                {
                    BabyTurtleCueKind.Crawl => "crawl",
                    BabyTurtleCueKind.LoopOrTurnAround => "loop",
                    BabyTurtleCueKind.LeaveShell => "come_out",
                    BabyTurtleCueKind.LeftShell => "out",
                    BabyTurtleCueKind.SetSpinningStoppable => "stoppable",
                    BabyTurtleCueKind.PlaySpinningSound => EngineNames.SoundCue(EnemySoundEffectDefinitions.MamaTurtleSpinSound),
                    _ => throw new InvalidDataException($"A Baby Turtle's animation raises {cue.Kind}, which this does not know."),
                },
                ("crawling_left", BabyTurtleSegment.CrawlingLeft), ("crawling_right", BabyTurtleSegment.CrawlingRight),
                ("hiding_left", BabyTurtleSegment.HidingLeft), ("hiding_right", BabyTurtleSegment.HidingRight),
                ("leave_shell", BabyTurtleSegment.LeaveShell), ("spinning", BabyTurtleSegment.Spinning))
            .Write();

        // The Rinka: it forms unseen, and then comes out to take aim.
        Enemy<RinkaValues>("enemies/rinka.json", EnemyDefinitionId.Rinka).BodyColliders(Ordinary)
            // Whatever destroys it, its own removal raises the small explosion (RinkaBehavior.RunRinkaDeathAnimation).
            .With(v => v.Death = DeathWhateverDestroysIt(EnemyDeathExplosion.Small))
            .With(v => v.PuffEffect = DustFile(DustExplosionAnimation.SmallExplosion))
            .With(v => v.AimUpdates = RinkaLifeDefinitions.AimDelayUpdates)
            .With(v => v.Speed = EngineNames.Number(RinkaLifeDefinitions.Speed))
            .With(v => v.ViewMargin = RinkaLifeDefinitions.FlightMargin)
            .Looks(RinkaAnimations.Segments, RinkaAnimations.StartingWith,
                static (RinkaCue cue) => cue.Kind switch
                {
                    RinkaCueKind.Fire => "fire",
                    RinkaCueKind.Hide => "hide",
                    RinkaCueKind.HideAndProcessOffScreen => $"hide{EngineTimelines.And}{EngineNames.AlwaysActive}",
                    _ => throw new InvalidDataException($"A Rinka's animation raises {cue.Kind}, which this does not know."),
                },
                ("life", RinkaSegment.Ordinary))
            .Write();

        // The Sbug: a look for each of the eight ways it can point.
        Enemy<SbugValues>("enemies/sbug.json", EnemyDefinitionId.Sbug).BodyColliders("Hurtbox")
            .With(v => v.DashUpdates = SbugMovementDefinitions.LegDuration)
            .With(v => v.ZigZagLegUpdates = SbugDefinitions.ZigZagSecondLeg.CountsEachWay)
            .Looks(SbugAnimations.Segments, SbugAnimations.StartingWith,
                ("facing_right", CompassDirection.Right), ("facing_up_right", CompassDirection.UpRight), ("facing_up", CompassDirection.Up),
                ("facing_up_left", CompassDirection.UpLeft), ("facing_left", CompassDirection.Left),
                ("facing_down_left", CompassDirection.DownLeft), ("facing_down", CompassDirection.Down),
                ("facing_down_right", CompassDirection.DownRight))
            .Write();

        // The Tripper, and the suspensor platform, which is the same thing with one look whether it sinks or not.
        Enemy<TripperValues>("enemies/tripper.json", EnemyDefinitionId.Tripper).BodyColliders("Body", "Solid", "Hurtbox")
            .With(v => v.RestingDepth = PlatformMotionDefinitions.RestingDepthBelowPlacement)
            .Looks(PlatformAnimations.Segments, PlatformAnimations.StartingWith, static (PlatformCue _) => null,
                ("moving_left", PlatformSegment.TripperMovingLeft), ("moving_right", PlatformSegment.TripperMovingRight),
                ("still_left", PlatformSegment.TripperStillMovingLeft), ("still_right", PlatformSegment.TripperStillMovingRight))
            .Write();
        Enemy<TripperValues>("enemies/suspensor_platform.json", EnemyDefinitionId.SuspensorPlatform).BodyColliders("Body", "Solid", "Hurtbox")
            .With(v => v.RestingDepth = PlatformMotionDefinitions.RestingDepthBelowPlacement)
            .Looks(PlatformAnimations.Segments, PlatformAnimations.StartingWith, static (PlatformCue _) => null,
                ("moving_left", PlatformSegment.SuspensorPlatformHeadingLeft), ("moving_right", PlatformSegment.SuspensorPlatformHeadingRight),
                ("still_left", PlatformSegment.SuspensorPlatformHeadingLeft), ("still_right", PlatformSegment.SuspensorPlatformHeadingRight))
            .Write();

        SuperMetroid.Core.Compatibility.FallingSparkUnauthoredLaunch pastTheList = EnemyOverreadDecoding.Decode(_cartridge.Cartridge).FallingSparkUnauthoredLaunch;
        Enemy<SparkValues>("enemies/spark.json", EnemyDefinitionId.Spark).BodyColliders(Ordinary)
            .With(v => v.DripBelow = FallingSparkMotionDefinitions.SpawnBelowSource)
            .With(v => v.ExtraOffUpdates = SparkTimingDefinitions.ExtraTimeOut)
            // The eight speeds across a falling spark may drip with; the old game lists seven and reads the eighth from past its list.
            .With(v => v.SparkDrifts = EngineNames.List(EngineNames.Each(FallingSparkLaunchDefinitions.Launch).Select(launch => EngineNames.Distance(launch.DriftWith(() => pastTheList)))))
            .Shot("falling_spark", RoomEnemyProjectileKind.FallingSpark, static (spark, shot, projectile) =>
            {
                shot.Scene = "res://game/enemies/spark/falling_spark.tscn";
                projectile.Timeline = spark.SpawnedTimeline("falling_spark", FallingSparkAnimations.Segments,
                    FallingSparkAnimations.StartingAt[FallingSparkSegment.Falling], EngineEnemy.EndsOnly);
                projectile.PictureOffset = EngineEnemy.NoOffset();
                projectile.MeetingTerrain = ProjectileTerrain.PassesThrough;
                spark.ProjectileData("enemies/falling_spark.json", new FallingSparkValues
                    {
                        Gravity = EngineNames.Number(FallingSparkMotionDefinitions.Gravity),
                        FallSpeedLimit = FallingSparkMotionDefinitions.TerminalWholeSpeed,
                        SkitterTimes = FallingSparkMotionDefinitions.ImpactDriftScale,
                        SkipSpeed = EngineNames.Number(-FallingSparkMotionDefinitions.ImpactBounce),
                        SkipLift = FallingSparkMotionDefinitions.ImpactLift,
                        // The Godot spark leaves its trail on the first update of each period.
                        TrailEvery = FallingSparkCadenceDefinitions.SparkTrail.Phase == 0
                        ? FallingSparkCadenceDefinitions.SparkTrail.Period
                        : throw new InvalidDataException("A falling spark's trail falls on a place of its period other than the first."),
                        SkitterTimeline = spark.SpawnedTimeline("falling_spark_skitter", FallingSparkAnimations.Segments,
                        FallingSparkAnimations.StartingAt[FallingSparkSegment.HitFloor], EngineEnemy.EndsOnly),
                        TrailEffect = spark.SpawnedEffect("falling_spark_trail", SuperMetroid.Core.Enemies.EffectActors.RoomEffectActorKind.FallingSparkTrail),
                    }.Serialize());
            })
            .Looks(SparkAnimations.Segments, SparkAnimations.StartingWith,
                static (SparkCue cue) => cue.Kind == SparkCueKind.BecomeTangible ? "tangible" : "intangible",
                ("active", SparkSegment.Active), ("flicker_on", SparkSegment.FlickerOn), ("flicker_out", SparkSegment.FlickerOut),
                ("emitter", SparkSegment.Emitter))
            .Write();
    }
}
