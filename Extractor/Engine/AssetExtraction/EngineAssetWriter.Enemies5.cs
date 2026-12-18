using SuperMetroid.Core.Audio;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.EffectActors;
using SuperMetroid.Core.Enemies.Metroids;
using SuperMetroid.Core.Enemies.Powamp;
using SuperMetroid.Core.Enemies.Projectiles;
using SuperMetroid.Core.Enemies.Rios;
using SuperMetroid.Core.Enemies.WorkRobots;
using SuperMetroid.Core.Enemies.YappingMaws;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>The enemies that are more than one picture at once: a body and its flames, a body and what crackles round it.</summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>Writes the Geruta, the Holtz and the Metroid.</summary>
    private void WritePartedEnemies()
    {
        // The Geruta: its animations say where its flames lie and which way they blow.
        Enemy<SwooperValues>("enemies/geruta.json", EnemyDefinitionId.Geruta).BodyColliders(Ordinary)
            .With(v => v.Reach = RioLaunchDefinitions.NorfairTriggerDistance)
            .With(v => v.AcrossSpeed = EngineNames.Number(RioLaunchDefinitions.NorfairXVelocity))
            .With(v => v.DiveSpeed = EngineNames.Number(RioLaunchDefinitions.NorfairFastYVelocity))
            .With(v => v.SlowDiveSpeed = EngineNames.Number(RioLaunchDefinitions.NorfairSlowYVelocity))
            .With(v => v.Lift = EngineNames.Number(RioLaunchDefinitions.NorfairGravity))
            .With(v => v.ReturnSpeed = EngineNames.Number(-RioLaunchDefinitions.ReturnYVelocity))
            .With(v => v.DiveSound = EngineNames.Sound(EnemySoundEffectDefinitions.GerutaDiveSound))
            .Looks(GerutaAnimations.Segments, GerutaAnimations.StartingWith,
                static (GerutaCue cue) => cue switch
                {
                    GerutaCue.PlaceFlames { Flames: GerutaFlames.Descending } place => $"flames_down:{place.Below}",
                    GerutaCue.PlaceFlames { Flames: GerutaFlames.Ascending } place => $"flames_up:{place.Below}",
                    GerutaCue.SwoopStartFinished => "finished",
                    _ => throw new InvalidDataException($"A Geruta's animation raises {cue}, which this does not know."),
                },
                ("idle", GerutaSegment.Idle), ("takeoff", GerutaSegment.StartDescending), ("dive", GerutaSegment.Descending),
                ("climb_start", GerutaSegment.StartAscending), ("climb", GerutaSegment.Ascending),
                ("flames_down", GerutaSegment.FlamesDescending), ("flames_up", GerutaSegment.FlamesAscending))
            .Write();

        // The Holtz: it has one swoop, takes a moment to land, and its flames only show or hide, always as far below it.
        // Unlike the Geruta, it shows its idle on every update it stays perched.
        Enemy<SwooperValues>("enemies/holtz.json", EnemyDefinitionId.Holtz).BodyColliders(Ordinary)
            .With(v => v.IdlesWheneverPerched = true)
            .With(v => v.Reach = RioLaunchDefinitions.LowerNorfairTriggerDistance)
            .With(v => v.AcrossSpeed = EngineNames.Number(RioLaunchDefinitions.LowerNorfairXVelocity))
            .With(v => v.DiveSpeed = EngineNames.Number(RioLaunchDefinitions.LowerNorfairYVelocity))
            .With(v => v.SlowDiveSpeed = EngineNames.Number(RioLaunchDefinitions.LowerNorfairYVelocity))
            .With(v => v.Lift = EngineNames.Number(RioLaunchDefinitions.LowerNorfairGravity))
            .With(v => v.ReturnSpeed = EngineNames.Number(-RioLaunchDefinitions.ReturnYVelocity))
            .With(v => v.ReturnSound = EngineNames.Sound(EnemySoundEffectDefinitions.HoltzReturnSound))
            .Looks(HoltzAnimations.Segments, HoltzAnimations.StartingWith,
                static (HoltzCue cue) => cue.Kind switch
                {
                    HoltzCueKind.AnimationFinished => "finished",
                    HoltzCueKind.HideFlames => "flames_off",
                    HoltzCueKind.ShowFlames => $"flames_up:{RioLaunchDefinitions.LowerNorfairFlameDrop}",
                    _ => throw new InvalidDataException($"A Holtz's animation raises {cue.Kind}, which this does not know."),
                },
                ("idle", HoltzSegment.Idle), ("takeoff", HoltzSegment.PrepareToSwoop), ("dive", HoltzSegment.Descending),
                ("climb_start", HoltzSegment.AscentOpening), ("climb", HoltzSegment.Ascending), ("land", HoltzSegment.Cooldown),
                ("flames_up", HoltzSegment.Flames))
            .Write();

        // The Metroid: the lightning inside it and its shell are drawn over its body, from the sheets of what it spawns.
        Enemy<MetroidValues>("enemies/metroid.json", EnemyDefinitionId.Metroid).BodyColliders(Ordinary)
            .With(v => v.AimAbove = MetroidBehaviorDefinitions.AimAboveSamus)
            .With(v => v.LatchDistance = MetroidBehaviorDefinitions.LatchDistance)
            .With(v => v.FastestChase = MetroidBehaviorDefinitions.FastestChase)
            .With(v => v.FrozenUpdates = MetroidBehaviorDefinitions.FrozenDuration)
            .With(v => v.FeedingSoundLeastEnergy = MetroidBehaviorDefinitions.DrainSoundLeastHealth)
            // What it drains from Samus in her first suit; her other suits lessen it.
            .With(v => v.DrainHundredths = Hundredths(MetroidBehaviorDefinitions.PowerSuitDrainFraction))
            .With(v => v.FeedingSoundEvery = MetroidCadenceDefinitions.DrainSound.Period)
            .With(v => v.DropCount = MetroidBehaviorDefinitions.FrozenDeathDropCount)
            .With(v => v.IceFlashUpdates = MetroidBehaviorDefinitions.IceFlashDuration)
            .With(v => v.EscapeFlashUpdates = MetroidBehaviorDefinitions.EscapeFlashDuration)
            .With(v => v.FeedingSound = EngineNames.Sound(RoomSound.IncrementalEnergy))
            .With(v => v.RecoilSound = EngineNames.Sound(EnemySoundEffectDefinitions.MetroidRecoilSoundEffect))
            // The eight cries its cry is picked from by a number drawn.
            .With(v => v.Cries = EngineNames.List(EngineNames.Each(MetroidBehaviorDefinitions.Cry).Select(cry => 
                EngineNames.Sound(cry) ?? throw new InvalidDataException("One of a Metroid's cries only stops a sound."))))
            .Looks(MetroidAnimations.Segments, MetroidAnimations.StartingWith,
                static (MetroidCue cue) => cue.Kind switch
                {
                    MetroidCueKind.PlayRandomCry => "cry",
                    MetroidCueKind.PlayDrainingSound => EngineNames.SoundCue(EnemySoundEffectDefinitions.MetroidAnimationSoundEffect),
                    _ => throw new InvalidDataException($"A Metroid's animation raises {cue.Kind}, which this does not know."),
                },
                ("chasing", MetroidSegment.ChasingSamus), ("draining", MetroidSegment.DrainingSamus))
            .SpawnedLook("electricity", RoomEffectActorKind.MetroidElectricity)
            .SpawnedLook("shell", RoomEffectActorKind.MetroidShell)
            .Write();

        // The Yapping Maw: a look for each way it bites, and its root, its neck and its drawing back for each of the
        // two ways it can be set: striking upward or downward.
        static string Way(YappingMawAim aim) => EngineSheets.FileName(aim.ToString());
        static string? MawCue(YappingMawCue cue) => cue switch
        {
            YappingMawCue.HoldSamus hold => "hold:" + Way(hold.Aim),
            YappingMawCue.Signal { Kind: YappingMawCueKind.PlayBiteSound } => "bite",
            _ => throw new InvalidDataException($"A Yapping Maw's animation raises {cue}, which this does not know."),
        };
        var heldOffsets = new Dictionary<string, Point>(StringComparer.Ordinal);
        var maw = Enemy<YappingMawValues>("enemies/yapping_maw.json", EnemyDefinitionId.YappingMaw).BodyColliders("Hurtbox")
            .With(v => v.SafetyDistance = YappingMawAttackDefinitions.GrabSafetyDistance)
            .With(v => v.GrabCooldown = YappingMawAttackDefinitions.GrabCooldown)
            .With(v => v.RetractedHold = YappingMawAttackDefinitions.RetractedHold)
            .With(v => v.RootDistance = YappingMawAttackDefinitions.RootDistance)
            .With(v => v.LongestReach = YappingMawAttackGeometry.MaximumTargetDistance)
            .With(v => v.BiteSound = EngineNames.Sound(EnemySoundEffectDefinitions.YappingMawAttackSound))
            .With(v => v.HeldOffsets = heldOffsets);
        foreach (YappingMawAim aim in Enum.GetValues<YappingMawAim>())
        {
            Offset16<RoomPixels> held = YappingMawHoldDefinitions.HeldSamusOffsets[aim];
            heldOffsets[Way(aim)] = new Point { X = held.X, Y = held.Y };
            maw.Timeline("attack_" + Way(aim), YappingMawAnimations.Segments, YappingMawAnimations.StartingWith(YappingMawAnimationDefinitions.Attacks[aim]), MawCue);
        }

        foreach ((string after, YappingMawReach reach) in new[] { ("", YappingMawReach.Up), ("_down", YappingMawReach.Down) })
        {
            maw.Timeline("cooldown_straight" + after, YappingMawAnimations.Segments, YappingMawAnimations.StartingWith(reach.StraightCooldown), MawCue)
                .Timeline("cooldown_right" + after, YappingMawAnimations.Segments, YappingMawAnimations.StartingWith(reach.RightCooldown), MawCue)
                .Timeline("cooldown_left" + after, YappingMawAnimations.Segments, YappingMawAnimations.StartingWith(reach.LeftCooldown), MawCue)
                .SpawnedLook("root" + after, reach.Root)
                .SpawnedLook("link" + after, YappingMawBodyProjectileAnimations.Segments, YappingMawBodyProjectileAnimations.StartingAt[reach.Body], EngineEnemy.EndsOnly);
        }

        maw.Write();

        // The Powamp: a body and the balloon over it. The balloon's timelines say how full it is at each step, which is
        // how high it sits.
        static string Pose(PowampBalloonPose pose) => EngineSheets.FileName(pose.ToString());
        var balloonHeights = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (PowampBalloonPose pose in Enum.GetValues<PowampBalloonPose>())
            balloonHeights[Pose(pose)] = PowampMotionDefinitions.BalloonHeights[pose];
        var powamp = Enemy<PowampValues>("enemies/powamp.json", EnemyDefinitionId.Powamp).BodyColliders("Body", "Hurtbox", "BalloonHurtbox")
            .With(v => v.RiseDistance = PowampMotionDefinitions.UngrappledRise)
            .With(v => v.RestUpdates = PowampMotionDefinitions.RestDuration)
            .With(v => v.InflationUpdates = PowampMotionDefinitions.InflationDuration)
            .With(v => v.DeathDelay = PowampMotionDefinitions.DeathDelay)
            // Its delayed death, by a shot, a bomb or a power bomb, takes its explosion from the place its burst's last
            // spike took among the enemies' shots (LeftoverNumberDeathExplosion, which reads twice the place): the first
            // place names the small explosion, the second the normal one, the third the big one, and any later place,
            // or a last spike the places ran out for, the small one again.
            .With(v => v.Death = Death(EnemyDeathExplosion.Small, raisedBySuperMissile: false))
            .With(v => v.BurstDeath = DeathFile(EnemyDeathExplosion.Small))
            .With(v => v.BurstDeathSecondPlace = DeathFile(EnemyDeathExplosion.Normal))
            .With(v => v.BurstDeathThirdPlace = DeathFile(EnemyDeathExplosion.Big))
            .With(v => v.WiggleStepUpdates = PowampMotionDefinitions.WiggleStepDuration)
            .With(v => v.RiseSpeed = EngineNames.Number(-PowampMotionDefinitions.RiseVelocity))
            .With(v => v.SinkSpeed = EngineNames.Number(PowampMotionDefinitions.SinkVelocity))
            .With(v => v.SpikeQuickening = EngineNames.Number(PowampMotionDefinitions.SpikeAccelerations[CompassDirection.Right].X))
            .With(v => v.BalloonHeights = balloonHeights)
            .With(v => v.Wiggle = EngineNames.List(PowampMotionDefinitions.WiggleOffsets))
            .Timeline("body_slow", PowampAnimations.BodySegments, PowampAnimations.BodyStartingAt[PowampBodySegment.BodySlow])
            .Timeline("body_fast", PowampAnimations.BodySegments, PowampAnimations.BodyStartingAt[PowampBodySegment.BodyFast])
            // Its eight spikes gather speed the way each is thrown, and end on what they meet.
            .Shot("spike", RoomEnemyProjectileKind.PowampSpike, static (thrower, _, projectile) =>
            {
                projectile.Timeline = thrower.SpawnedTimeline("spike", PowampSpikeAnimations.Segments, PowampSpikeAnimations.StartingAt[PowampSpikeSegment.Flying], EngineEnemy.EndsOnly);
                projectile.PictureOffset = EngineEnemy.NoOffset();
                projectile.Motion = ProjectileMoves.Accelerating;
                projectile.Acceleration = EngineNames.Distance(PowampMotionDefinitions.SpikeAccelerations[CompassDirection.Right].X);
            });
        foreach ((string name, PowampBalloonSegment segment) in new[]
                 {
                     ("deflated", PowampBalloonSegment.Deflated), ("inflating", PowampBalloonSegment.InflatingFromDeflated),
                     ("inflating_from_halfway", PowampBalloonSegment.InflatingFromHalfway), ("sinking", PowampBalloonSegment.StartSinking),
                 })
        {
            (List<SuperMetroid.Core.Animation.IAnimationBeat<PowampBalloonPose, SuperMetroid.Core.Animation.NoAnimationCue>> lead,
                List<SuperMetroid.Core.Animation.IAnimationBeat<PowampBalloonPose, SuperMetroid.Core.Animation.NoAnimationCue>>? cycle) =
                EngineTimelines.Played(PowampAnimations.BalloonSegments, PowampAnimations.BalloonStartingAt[segment]);
            TimelineData timeline = EngineTimelines.Of(lead, cycle, pose => powamp.Picture(PowampAnimations.BalloonFrames[pose]),
                static (SuperMetroid.Core.Animation.NoAnimationCue _) => null);
            // Each step says which pose its picture is, for the balloon's height.
            foreach (TimelineStepData step in timeline.Steps)
            {
                string shown = step.Picture;
                PowampBalloonPose pose = Enum.GetValues<PowampBalloonPose>().Single(posed => powamp.Picture(PowampAnimations.BalloonFrames[posed]) == shown);
                step.Cues = ["pose:" + Pose(pose)];
            }

            powamp.Timeline(name, timeline);
        }

        powamp.Write();

        // The work robot: all it does is written in its animations, so each of its timelines is named for the old
        // segment it plays, and its cues name the timelines they lead to. The robot without power is an enemy of its
        // own in the old game's list, read by the same class from a file of its own: it stands in one of three poses,
        // drawn from sheets of its own, in a look for each room that places it.
        WorkRobotSegment[] unpoweredPoses = [WorkRobotSegment.NoPowerNeutral, WorkRobotSegment.NoPowerLeaningLeft, WorkRobotSegment.NoPowerLeaningRight];
        static string RobotLook(WorkRobotSegment segment) => segment switch
        {
            WorkRobotSegment.StandingFacingLeft => "standing_left",
            WorkRobotSegment.FacingLeftShotSamusAhead => "shot_left_ahead",
            WorkRobotSegment.FacingLeftShotSamusBehind => "shot_left_behind",
            WorkRobotSegment.FacingRightShotSamusAhead => "shot_right_ahead",
            WorkRobotSegment.FacingRightShotSamusBehind => "shot_right_behind",
            _ => EngineSheets.FileName(segment.ToString()),
        };
        static string? RobotCue(WorkRobotCue cue) => cue switch
        {
            WorkRobotCue.Step { Move: var move } => $"step:{move.HorizontalPixels}:{EngineNames.Side(move.Facing)}:{RobotLook(move.WallAnimation)}" +
                (move.Ledge is { } ledge ? $":{EngineNames.Side(ledge.ProbeSide)}:{RobotLook(ledge.FallAnimation)}:{EngineNames.Side(ledge.FallFacing)}" : ""),
            WorkRobotCue.TryLaser fire => "laser:" + fire.Laser switch
            {
                WorkRobotLaser.Upward => "up",
                WorkRobotLaser.Horizontal => "level",
                WorkRobotLaser.Downward => "down",
                _ => throw new InvalidDataException($"A work robot fires a laser {fire.Laser}, which this does not know."),
            } + ":" + RobotLook(fire.Firing),
            WorkRobotCue.Signal { Kind: WorkRobotCueKind.Footstep } => "footstep",
            WorkRobotCue.Signal { Kind: WorkRobotCueKind.CountDownLaserCooldown } => "cool",
            _ => throw new InvalidDataException($"A work robot's animation raises {cue}, which this does not know."),
        };
        // Its level laser and its slanted one play the one timeline, cut once.
        string? laser = null;
        void RobotLaser(EngineEnemy<WorkRobotValues> robot, ShotData shot, ProjectileData projectile)
        {
            shot.Speed = EngineNames.Distance(WorkRobotLaserDefinitions.Speed);
            projectile.Timeline = laser ??= robot.SpawnedTimeline("laser", WorkRobotLaserAnimations.Segments,
                WorkRobotLaserAnimations.StartingAt[WorkRobotLaserSegment.Flare], EngineEnemy.EndsOnly);
            projectile.PictureOffset = EngineEnemy.NoOffset();
        }

        var robot = Enemy<WorkRobotValues>("enemies/work_robot.json", EnemyDefinitionId.WorkRobot)
            .BodyColliders("Body", "Solid", "Hurtbox")
            .With(v => v.Gravity = EngineNames.Number(WorkRobotMotionDefinitions.Gravity))
            .With(v => v.TouchPush = WorkRobotMotionDefinitions.TouchPush)
            .With(v => v.LaserCooldown = WorkRobotLaserDefinitions.CooldownBase)
            .With(v => v.TurnDelay = WorkRobotLaserDefinitions.TurnDelay)
            .With(v => v.RecoilDelay = WorkRobotLaserDefinitions.RecoilDelay)
            .With(v => v.MuzzleAhead = WorkRobotLaserDefinitions.MuzzleAhead)
            .With(v => v.MuzzleAbove = WorkRobotLaserDefinitions.MuzzleAbove)
            .With(v => v.LaserSlantSpeed = EngineNames.Number(WorkRobotLaserDefinitions.DiagonalVerticalSpeed))
            .With(v => v.FootstepSound = EngineNames.Sound(EnemySoundEffectDefinitions.WorkRobotFootstepSound))
            .With(v => v.LaserSound = EngineNames.Sound(EnemySoundEffectDefinitions.WorkRobotLaserSound))
            .Shot("laser_level", RoomEnemyProjectileKind.WorkRobotLaserHorizontal, RobotLaser)
            .Shot("laser_diagonal", RoomEnemyProjectileKind.WorkRobotLaserDiagonal, RobotLaser);
        foreach ((WorkRobotSegment segment, SuperMetroid.Core.Animation.Animation<WorkRobotSegment> animation) in WorkRobotAnimations.StartingAt)
        {
            if (unpoweredPoses.Contains(segment))
                continue;
            if (segment != WorkRobotSegment.StandingFacingLeft)
            {
                robot.Timeline(RobotLook(segment), WorkRobotAnimations.Segments, animation, RobotCue);
                continue;
            }

            // A powered robot is set up with its list to be read on its fourth turn: through the three before it
            // shows nothing and its list waits. The timeline it is set up on, and never comes back to, waits those
            // turns first, showing nothing.
            robot.TimelineAfter(RobotLook(segment), WorkRobotAnimations.Segments, animation, RobotCue, WorkRobotMotionDefinitions.FirstStepDelay - 1);
        }

        // The glow a powered robot shows, as its setup starts it: resting a step on its last place, then its steps from
        // the first, over and over. Each step is a change of the robot's colours.
        const string robotFamily = SheetFamilies.AssetFamilyNames.EnemySheetDirectoryName;
        var robotPlaces = new Dictionary<string, IReadOnlyList<string>>
        {
            [robot.Folder] = [_sheets.EnemySheet(EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.WorkRobot))],
        };
        var glowSteps = new List<ColourStepData>();
        foreach (WorkRobotGlowSegment segment in new[] { WorkRobotGlowSegment.Restarting, WorkRobotGlowSegment.Glowing })
        {
            foreach (SuperMetroid.Core.Animation.AnimationBeat<WorkRobotGlowPlace, SuperMetroid.Core.Animation.NoAnimationCue> beat in
                     WorkRobotGlowAnimations.Segments.Beats(segment))
            {
                if (beat is not SuperMetroid.Core.Animation.AnimationBeat<WorkRobotGlowPlace, SuperMetroid.Core.Animation.NoAnimationCue>.Frame shown)
                    throw new InvalidDataException($"The Work Robots' glow has a beat this does not know: {beat}.");
                glowSteps.Add(new ColourStepData
                {
                    Updates = shown.Duration,
                    Colours = ShadeChange(SuperMetroid.Core.Enemies.WorkRobots.Artwork.WorkRobotShades.Glow(shown.Shown).Key, robotFamily, robotPlaces),
                });
            }
        }

        robot.With(v => v.Glow = new ColourStepsData
        {
            Steps = glowSteps,
            LoopsTo = WorkRobotGlowAnimations.Segments.Beats(WorkRobotGlowSegment.Restarting).Count,
        });
        robot.Write();

        // The robot without power stands in its pose where it is placed and does nothing else: it never falls.
        var unpowered = Enemy<WorkRobotValues>("enemies/work_robot_unpowered.json", EnemyDefinitionId.UnpoweredWorkRobot)
            .BodyColliders("Body", "Solid", "Hurtbox");
        foreach (WorkRobotSegment pose in unpoweredPoses)
            unpowered.Timeline(RobotLook(pose), WorkRobotAnimations.Segments, WorkRobotAnimations.StartingWith(pose), RobotCue);
        unpowered.Write();
    }

    /// <summary>An amount of energy as a whole number of hundredths of a point.</summary>
    /// <exception cref="InvalidDataException">The amount is no whole number of hundredths.</exception>
    private static int Hundredths(SuperMetroid.Core.Compatibility.EnergyAmount amount)
    {
        const int partsOfPoint = 1 << 16;
        int parts = amount.FractionParts * 100;
        return parts % partsOfPoint == 0
            ? amount.WholeEnergy * 100 + parts / partsOfPoint
            : throw new InvalidDataException("An amount of energy is no whole number of hundredths of a point.");
    }
}
