using SuperMetroid.Core.Audio;
using SuperMetroid.Core;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Compatibility;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Progression;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Samus;
using SuperMetroid.Core.Samus.Abilities;
using SuperMetroid.Core.Samus.Drawing;
using SuperMetroid.Core.Samus.Grapple;
using SuperMetroid.Core.Samus.Movement;
using SuperMetroid.Core.Samus.Poses;
using SuperMetroid.Core.Samus.Projectiles;
using M = SuperMetroid.Core.Samus.Movement.SamusMovementType;
using P = SuperMetroid.Core.Samus.Poses.SamusPoseId;
using Seg = SuperMetroid.Core.Samus.Poses.SamusAnimationSegmentName;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// Samus's data file: her body's sizes, how she moves in air and in each liquid, her timings, her body's powers, where
/// her shots leave her, and everything it names.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The mediums the Godot Samus moves in, by name, with the old medium each is. A liquid's type gives one of the names.</summary>
    private static readonly (string Name, SamusLiquidMedium Medium)[] SamusMediums =
    [
        ("air", SamusLiquidMedium.Air), ("water", SamusLiquidMedium.Water), ("lava", SamusLiquidMedium.LavaOrAcid), ("acid", SamusLiquidMedium.LavaOrAcid),
    ];

    /// <summary>The move values the Godot game's states ask a medium for, by name, with the old movement each is.</summary>
    private static readonly (string State, M Movement)[] SamusMoves =
    [
        ("standing", M.Standing), ("running", M.Running), ("turning", M.TurningOnGround), ("crouching", M.Crouching), ("jumping", M.NormalJumping),
        ("falling", M.Falling), ("wall_jumping", M.WallJumping), ("crawling", M.MorphBallGround), ("crawling_in_air", M.MorphBallFalling),
        ("knocked_back", M.Knockback), ("spin_jumping", M.SpinJumping), ("moonwalking", M.Moonwalking), ("damage_boost", M.DamageBoost),
        ("crawling_jumping", M.SpringBallInAir), ("changing_posture", M.PostureTransition),
    ];

    /// <summary>The ways she aims, as her data names them, with the old direction of each facing right and facing left.</summary>
    private static readonly (string Aim, SamusProjectileDirection Right, SamusProjectileDirection Left)[] SamusAims =
    [
        ("forward", SamusProjectileDirection.Right, SamusProjectileDirection.Left),
        ("diagonal_up", SamusProjectileDirection.UpRight, SamusProjectileDirection.UpLeft),
        ("up", SamusProjectileDirection.UpFacingRight, SamusProjectileDirection.UpFacingLeft),
        ("diagonal_down", SamusProjectileDirection.DownRight, SamusProjectileDirection.DownLeft),
        ("down", SamusProjectileDirection.DownFacingRight, SamusProjectileDirection.DownFacingLeft),
    ];

    /// <summary>
    /// The aims in which her turn begun standing takes no jump: those whose turning pose the cartridge gives no input
    /// list at all (<see cref="SamusPoseInputList.NoInputTransitions"/>), so that nothing changes her pose until the
    /// turn ends, as the engine names them. Her movement through the turn still reads the way held.
    /// </summary>
    private static List<Aim> JumplessTurnAims() => EngineNames.List(new (P Pose, Aim Aim)[]
        {
            (P.TurningRightToLeftPose, Aim.Forward),
            (P.TurningRightToLeftAimUpPose, Aim.Up),
            (P.TurningRightToLeftAimDiagonalUpPose, Aim.DiagonalUp),
            (P.TurningRightToLeftAimDiagonalDownPose, Aim.DiagonalDown),
        }
        .Where(turn => SamusPoseDefinitions.Poses[turn.Pose].Inputs == SamusPoseInputList.NoInputTransitions)
        .Select(turn => turn.Aim));

    /// <summary>How many updates each picture of one segment of a pose's animation is held, in order: what a timed change of hers is counted by.</summary>
    private static int[] SamusPictureUpdates(P pose, Seg segment) => [.. SamusPoseTraits.Of(pose).Animation.Segment(segment).Delays];

    /// <summary>
    /// Which of a spin's pictures <paramref name="place"/> is, counted from the spin's first: every picture of the
    /// segments before its own, then its place in that one.
    /// </summary>
    private static int PictureOfSpin(SamusAnimationPlace place)
    {
        int before = 0;
        foreach (SamusAnimationSegment segment in place.Animation.Segments)
        {
            if (segment.Name == place.Frame.Segment)
                return before + place.Frame.Frame;
            before += segment.Delays.Count;
        }

        throw new InvalidOperationException($"The place {place.Name} names a segment its animation does not have.");
    }

    /// <summary>
    /// The most pixels the surface of any of the old game's sloped shapes (not its square ones, which are steps and
    /// walls) rises or falls between one pixel column and the next, within the block.
    /// </summary>
    private static int SteepestSlopeStep()
    {
        int steepest = 0;
        foreach (SlopeShape shape in SlopeShapeDefinitions.All.Where(shape => !shape.IsSquare))
        {
            for (int column = 1; column < SlopeShape.Columns; column++)
            {
                int here = Math.Min(shape.HeightAt(column), SlopeShape.Columns), before = Math.Min(shape.HeightAt(column - 1), SlopeShape.Columns);
                steepest = Math.Max(steepest, Math.Abs(here - before));
            }
        }

        return steepest;
    }

    /// <summary>How many counts of the clock lie between her breaths, which fall on the count that divides by it.</summary>
    /// <exception cref="InvalidDataException">The old cadence does not fall on that count.</exception>
    private static int BreathBubbleEvery() => SamusCadenceDefinitions.BreathBubble.Phase == 0
        ? SamusCadenceDefinitions.BreathBubble.Period
        : throw new InvalidDataException("Samus's breath falls on another count of the clock than the one its period divides.");

    /// <summary>A speed the old game keeps unsigned, as a plain number of pixels.</summary>
    private static double Number(UnsignedSixteenSixteen speed) => speed.RawValue / (double)UnsignedSixteenSixteen.FromWholePixels(1).RawValue;

    /// <summary>A turning speed as a plain number of steps of a turn.</summary>
    private static double Steps(AngularSpeed speed) => speed.FractionsOfStep / (double)AngularSpeed.FromSteps(1).FractionsOfStep;

    /// <summary>An angle as a plain number of steps of a turn.</summary>
    private static double Steps(RotationAngle angle) => angle.RawValue / (double)RotationAngle.FromSteps(1).RawValue;

    /// <summary>An angle that is a whole number of steps of a turn.</summary>
    /// <exception cref="InvalidDataException">The angle lies between two steps.</exception>
    private static int WholeSteps(RotationAngle angle) => angle == angle.WholeStep
        ? angle.RawValue / RotationAngle.FromSteps(1).RawValue
        : throw new InvalidDataException("An angle lies between two steps of a turn, where a whole step was wanted.");

    /// <summary>One set of move values.</summary>
    private static MoveData Moves(SamusHorizontalSpeeds speeds) => new()
    {
        Acceleration = Number(speeds.Acceleration),
        TopSpeed = Number(speeds.MaximumSpeed),
        Deceleration = Number(speeds.Deceleration),
    };

    /// <summary>Where shots leave her in one stance, by the way she faces and her aim.</summary>
    private static Dictionary<string, Dictionary<string, Point>> Origins(SamusProjectileDirectionMap<Offset16<RoomPixels>> places)
    {
        var right = new Dictionary<string, Point>(StringComparer.Ordinal);
        var left = new Dictionary<string, Point>(StringComparer.Ordinal);
        foreach ((string aim, SamusProjectileDirection toRight, SamusProjectileDirection toLeft) in SamusAims)
        {
            right[aim] = new() { X = places.For(toRight).X, Y = places.For(toRight).Y };
            left[aim] = new() { X = places.For(toLeft).X, Y = places.For(toLeft).Y };
        }

        return new(StringComparer.Ordinal) { ["right"] = right, ["left"] = left };
    }

    /// <summary>How she moves in each medium.</summary>
    private static Dictionary<string, PlayerMediumData> SamusMediumsWritten()
    {
        var mediums = new Dictionary<string, PlayerMediumData>(StringComparer.Ordinal);
        foreach ((string name, SamusLiquidMedium medium) in SamusMediums)
        {
            IReadOnlyDictionary<M, SamusHorizontalSpeeds> speeds = SamusHorizontalSpeedDefinitions.ByMedium[medium];
            var moves = new Dictionary<string, MoveData>(StringComparer.Ordinal);
            foreach ((string state, M movement) in SamusMoves)
                moves[state] = Moves(speeds[movement]);

            // A bomb jump thrown to one side goes by speeds of its own, the same in every medium.
            moves["bomb_jumping"] = Moves(SamusHorizontalSpeedDefinitions.DiagonalBombJump);

            // Her flight after letting go of a swing on the grapple beam slows by speeds of its own, the same in every medium.
            moves["grapple_release"] = Moves(SamusHorizontalSpeedDefinitions.GrappleRelease);
            bool liquid = medium != SamusLiquidMedium.Air;

            // In a liquid every picture of her animations is held longer, so the changes they time last longer.
            int pictureHold = !liquid ? 0
                : medium == SamusLiquidMedium.Water ? SamusAnimationDelayDefinitions.WaterAnimationDelay
                : SamusAnimationDelayDefinitions.LavaOrAcidAnimationDelay;
            mediums[name] = new PlayerMediumData
            {
                Gravity = Number(SamusVerticalMotionDefinitions.Gravities[medium]),
                FallSpeedLimit = SamusVerticalMotionDefinitions.TerminalFallWholeSpeed,
                JumpSpeed = Number(SamusVerticalMotionDefinitions.UnassistedLaunchSpeeds[medium][SamusLaunchKind.Jump]),
                BoostedJumpSpeed = Number(SamusVerticalMotionDefinitions.HighJumpLaunchSpeeds[medium][SamusLaunchKind.Jump]),
                WallJumpSpeed = Number(SamusVerticalMotionDefinitions.UnassistedLaunchSpeeds[medium][SamusLaunchKind.WallJump]),
                BoostedWallJumpSpeed = Number(SamusVerticalMotionDefinitions.HighJumpLaunchSpeeds[medium][SamusLaunchKind.WallJump]),
                KnockbackUpSpeed = Number(SamusVerticalMotionDefinitions.KnockbackSpeeds[medium]),
                Moves = moves,
                PictureHold = pictureHold,
                Speeds = new(StringComparer.Ordinal)
                {
                    ["bomb_jump"] = Number(SamusVerticalMotionDefinitions.BombJumpSpeeds[medium]),
                    ["space_jump_least_fall"] = Number(liquid
                        ? SamusVerticalMotionDefinitions.SpaceJumpLiquidMinimumFallingSpeed
                        : SamusVerticalMotionDefinitions.SpaceJumpAirMinimumFallingSpeed),
                    ["space_jump_most_fall"] = Number(SamusVerticalMotionDefinitions.SpaceJumpFallingSpeedLimit),
                },
            };
        }

        return mediums;
    }

    /// <summary>Writes Samus and all that is hers.</summary>
    private void WriteSamus()
    {
        WriteSamusParticles();
        WriteSamusBeam();
        WriteSamusMissile(super: false);
        WriteSamusMissile(super: true);
        WriteSamusBombs();
        WriteSamusSpecialShots();


        // The speed booster's boost is counted in strides of her run. Each stage has its own pace for the stride's
        // pictures and its own count of strides.
        var boostStrides = new List<int>();
        var boostCounts = new List<int>();
        for (int stage = 0; stage < SamusSpeedBoostCounter.AuthoredStages; stage++)
        {
            SamusRunningCadenceTiming timing = SamusRunningCadenceDefinitions.Timings.Values.Single(cadence => cadence.Boost?.Stage == stage);
            boostStrides.AddRange(timing.Delays);
            boostCounts.Add(timing.Boost!.CountdownAfterAdvance);
        }

        var file = new SamusValues();
        file.With(v => v.HalfWidth = SamusPoseCollisionDefinitions.HorizontalRadius)
            .With(v => v.KnockbackUpdates = EnemyCollisionDefinitions.SamusTouchKnockbackUpdates)
            .With(v => v.MostWholeAcross = SuperMetroid.Core.Samus.Movement.SamusHorizontalSpeedDefinitions.LargestWholeDisplacement)
            .With(v => v.InvincibleUpdates = EnemyCollisionDefinitions.SamusTouchInvincibilityUpdates)
            .With(v => v.HazardKnockbackUpdates = SpikeHazardDefinitions.KnockbackFrames)
            .With(v => v.HazardInvincibleUpdates = SpikeHazardDefinitions.InvincibilityFrames)

            // The old game sounds heat and a liquid's harm alike: the same sound, on the same updates, above the same energy.
            .With(v => v.RoomDamageSound = EngineNames.Sound(RoomSound.IncrementalEnergy))
            .With(v => v.RoomDamageSoundEvery = SamusCadenceDefinitions.LiquidDamageSound.Period)
            .With(v => v.RoomDamageSoundLeastEnergy = SamusLiquidDamageDefinitions.DamageSoundLeastEnergy)
            .With(v => v.TurnPictures = SamusPictureUpdates(P.TurningRightToLeftPose, Seg.Main))
            // The cartridge's turn standing with her arm level is its every other turn's; a physics profile may give it its own (#4859).
            .With(v => v.StandingTurnPictures = SamusPictureUpdates(P.TurningRightToLeftPose, Seg.Main))
            .With(v => v.JumplessTurnAims = JumplessTurnAims())
            .With(v => v.FastFallLookSpeed = SamusMovementDefinitions.FastFallAnimationSpeed)
            .With(v => v.LandEffect = SamusParticleFile(SamusParticleKind.Dust))

            // Her breath under water: a bubble on the clock's cadence, which holds the next off while it shows.
            .With(v => v.BreathBubbleEffect = SamusParticleFile(SamusParticleKind.Bubbles))
            .With(v => v.BreathBubbleEvery = BreathBubbleEvery())
            .With(v => v.BreathBubbleHoldUpdates = SamusParticle.UpdatesUntilFinished(
                SamusParticleKind.Bubbles, SuperMetroid.Core.Animation.AnimationPlace.StartOfAnimation, SamusLiquidParticleDefinitions.AtOnce))
            .With(v => v.BreathMouthAboveTop = SamusLiquidParticleDefinitions.BreathTestAboveTop)
            .With(v => v.BreathBubbleBelowTop = SamusLiquidParticleDefinitions.BubbleBelowTop)
            .With(v => v.BreathLowSound = EngineNames.Sound(EnemySound.LowBubbles))
            .With(v => v.BreathHighSound = EngineNames.Sound(EnemySound.HighBubbles))

            // She climbs as steeply as the old game's sloped shapes step from one pixel column to the next.
            .With(v => v.ClimbPerPixel = SteepestSlopeStep())
            .With(v => v.StartingEnergy = SamusEnergyDefinitions.StartingEnergy)

            // What she can do, and the ability each thing needs: the Godot game's own names.
            .With(v => v.CanCrouch = true)
            .With(v => v.CrouchWhileRunning = true)
            .With(v => v.CanCrawl = true)
            .With(v => v.CrawlNeeds = "morph")
            .With(v => v.CanJumpWhileCrawling = true)
            .With(v => v.JumpWhileCrawlingNeeds = "jump_in_ball")
            .With(v => v.JumpBoostNeeds = "high_jump")
            .With(v => v.DashAction = "run")
            .With(v => v.DashBoostNeeds = "speed_boost")

            // A wall jump: she leaves the wall with no speed given her across and gains it by the wall jump's own
            // values for as long as the jump is held. The spin is ready to jump off a wall it has found for as long as
            // its ready picture is shown.
            .With(v => v.WallJumpReach = SamusMovementDefinitions.WallJumpReachPixels)
            .With(v => v.WallJumpReadyPictures = SamusPictureUpdates(P.SpinJumpRightPose, Seg.WallJumpReady))

            // A wall jump kicks up the dust a landing raises, behind her as she leaves the wall.
            .With(v => v.WallJumpEffect = SamusParticleFile(SamusWallJumpDustDefinitions.Particle.Kind))
            .With(v => v.WallJumpEffectBehind = SamusWallJumpDustDefinitions.HorizontalOffset)

            // Crouching, standing up, curling up and uncurling each last as long as the pose between is shown, and a
            // jump from a plain crouch starts lifted.
            .With(v => v.CrouchPictures = SamusPictureUpdates(P.CrouchingTransitionRightPose, Seg.Main))
            .With(v => v.StandPictures = SamusPictureUpdates(P.StandingTransitionRightPose, Seg.Main))
            .With(v => v.CrawlEnterPictures = SamusPictureUpdates(P.MorphingTransitionRightPose, Seg.Main))
            .With(v => v.CrawlLeavePictures = SamusPictureUpdates(P.UnmorphingTransitionRightPose, Seg.Main))
            .With(v => v.CrouchJumpLift = SamusPoseCollisionDefinitions.CrouchJumpLift)

            // A jump from standing is gathered for as long as its first pose is shown. A jump held for fewer updates
            // than the old limit as she lands or finishes a turn counts as pressed afresh.
            .With(v => v.JumpStartPictures = SamusPictureUpdates(P.NeutralJumpTransitionRightPose, Seg.Main))
            .With(v => v.JumpBufferUpdates = SamusAutoJumpDefinitions.TimerComparisonLimit)
            .With(v => v.LandingPictures = SamusPictureUpdates(P.NormalLandingRightPose, Seg.Main))
            .With(v => v.SpinLandingPictures = SamusPictureUpdates(P.SpinLandingRightPose, Seg.Main))

            // Letting go of the jump while she rises stops her rise at once.
            .With(v => v.JumpCutSpeed = Number(SamusVerticalVelocity.FallFromRest.Speed))
            .With(v => v.CrawlBounceSpeed = Number(SamusVerticalMotionDefinitions.BallBounceSpeed))
            .With(v => v.CrawlSecondBounceSpeed = Number(SamusVerticalMotionDefinitions.SecondBallBounceSpeed))
            .With(v => v.CrawlBounceFallSpeed = SamusMovementDefinitions.FirstBallBounceMinimumSpeed)
            .With(v => v.DashAcceleration = Number(SamusMovementDefinitions.HorizontalMotion.ExtraRunAcceleration))
            .With(v => v.DashCap = Number(SamusHorizontalSpeedDefinitions.UnboostedExtraRunSpeedCap))
            .With(v => v.BoostedDashCap = Number(SamusHorizontalSpeedDefinitions.BoostedExtraRunSpeedCap))
            .With(v => v.WeaponFiles = SamusWeaponFiles.ToDictionary(file => Path.GetFileNameWithoutExtension(file), StringComparer.Ordinal))
            .With(v => v.VariaDamageOver = SamusSuitDamageDefinitions.VariaDivisor)
            .With(v => v.GravityDamageOver = SamusSuitDamageDefinitions.GravityDivisor)
            .With(v => v.LowEnergy = SamusEnergyDefinitions.HealthyEnergy - 1)
            .With(v => v.RunStrideUpdates = [.. SamusPoseTraits.Of(P.MovingRightNormalPose).Animation.Segment(Seg.Run).Delays])
            .With(v => v.DashStrideUpdates = [.. SamusRunningCadenceDefinitions.Timings[SamusRunningCadence.Ordinary].Delays])
            .With(v => v.BoostStrideUpdates = [.. boostStrides])
            .With(v => v.BoostStrideCounts = [.. boostCounts])
            // Each stage of the boost done climbs one; a physics profile may climb more (#4859).
            .With(v => v.BoostStageStep = 1)
            // The cartridge has none of the rules a physics profile may switch on (#4859).
            .With(v => v.StoredShineUpdates = ShinesparkDefinitions.StoredShineFrames)
            .With(v => v.StoredShineSoundUpdates = ShinesparkDefinitions.StoredShineSoundDelayFrames)
            .With(v => v.WallJumpLaunchPictures = SamusPictureUpdates(P.WallJumpRightPose, Seg.Launch))
            .With(v => v.SpinStartUpdates = SamusPoseTraits.Of(P.ScrewAttackRightPose).Animation.Segment(Seg.SpinStart).Delays.Sum())

            // A spin's pictures turn round after its first, each spin's at its own pace, and under a liquid without the
            // gravity suit the underwater spin's sound is asked for on the last update of two of them, counted through
            // the spin's pictures from its first (Classic: SamusAerialMovement.StepSpinJump).
            .With(v => v.SpinTurnPictures = SamusPictureUpdates(P.SpinJumpRightPose, Seg.Spin))
            .With(v => v.SpaceJumpTurnPictures = SamusPictureUpdates(P.SpaceJumpRightPose, Seg.Spin))
            .With(v => v.ScrewAttackTurnPictures = SamusPictureUpdates(P.ScrewAttackRightPose, Seg.Spin))
            .With(v => v.UnderwaterSpinSoundPictures =
                [PictureOfSpin(SamusAnimationFrames.SpaceJumpSpinStart), PictureOfSpin(SamusAnimationFrames.SpaceJumpSpinMiddle)])
            .With(v => v.HurtSoundCount = SuperMetroid.Core.Samus.Colours.SamusHurtFlashDefinitions.ImpactSoundUpdate)
            .With(v => v.HurtFlashColouredCounts = SuperMetroid.Core.Samus.Colours.SamusHurtFlashDefinitions.ColouredUpdates)
            .With(v => v.HurtRecoveryCount = SuperMetroid.Core.Samus.Colours.SamusHurtFlashDefinitions.SoundRecoveryCount)
            .With(v => v.HurtEndCount = SuperMetroid.Core.Samus.Colours.SamusHurtFlashDefinitions.EndingUpdate)
            .With(v => v.SparkHurtCount = ShinesparkDefinitions.MovingSparkHurtFlashCount)
            .With(v => v.SparkWindupGlowUpdates = ShinesparkDefinitions.WindupShadeFrames)
            .With(v => v.SparkGlowUpdates = ShinesparkDefinitions.SparkShadeFrames)
            .With(v => v.SparkFinishedGlowUpdates = ShinesparkDefinitions.FinishedShadeFrames)
            .With(v => v.ShinesparkWindupUpdates = ShinesparkDefinitions.WindupFrames)

            // A windup begun out of a jump takes the old lift off her place: that far up.
            .With(v => v.ShinesparkLift = SamusPoseCollisionDefinitions.NormalJumpLift.Y)
            .With(v => v.ShinesparkSpeed = Number(ShinesparkDefinitions.WindupRunSpeed))
            .With(v => v.ShinesparkTopSpeed = Number(ShinesparkDefinitions.MostRunSpeed))
            .With(v => v.ShinesparkRiseGain = (double)ShinesparkDefinitions.WindupInitialVerticalAcceleration.Pixels)
            .With(v => v.ShinesparkMostRise = ShinesparkDefinitions.MostRiseStep.Whole)
            .With(v => v.ShinesparkLeastEnergy = ShinesparkDefinitions.MinimumSustainingEnergy)
            .With(v => v.ShinesparkCrashUpdates = ShinesparkDefinitions.CrashHoldFrames)
            .With(v => v.ShinesparkEchoShot = ShinesparkEchoFile)
            .With(v => v.ShinesparkEchoPool = ShotPool)
            .With(v => v.SpecialAttackUpdates = BeamChargeDefinitions.SpecialAttackCounter)
            .With(v => v.ChargeSoundUpdates = BeamChargeDefinitions.ChargeSoundStartCounter)
            .With(v => v.BombJumpFuseLeft = MorphBallBombDefinitions.BombJumpExplosionCount)

            // A bomb spread: how long down can wind it up, how many updates of that throw it a pixel higher, and each
            // of its five bombs' fuse, left to right.
            .With(v => v.BombSpreadWindUpUpdates = MorphBallBombDefinitions.DownChargeTimeoutUpdates)
            .With(v => v.BombSpreadUpdatesPerPixel = MorphBallBombDefinitions.DownChargeUpdatesPerLaunchPixel)
            .With(v => v.BombSpreadFuses = [.. SamusBombSpreadLaunchDefinitions.LeftToRight.Select(launch => launch.FuseTimer)])
            .With(v => v.HardLandingSpeed = SamusMovementDefinitions.HardLandingSpeed.Whole)
            // The old refill from the reserve tanks gives one unit of energy an update (SamusReserveAutoRecoveryState),
            // a step it names no definition for.
            .With(v => v.ReserveRefillPerUpdate = 1)
            .With(v => v.CrystalFlashEnergyBelow = CrystalFlashDefinitions.AdmittingEnergyBelow)
            .With(v => v.CrystalFlashAmmunition = CrystalFlashDefinitions.AmmunitionPerKind)
            .With(v => v.CrystalFlashEnergyEach = CrystalFlashDefinitions.EnergyPerAmmunition)
            .With(v => v.CrystalFlashDrainEvery = SamusCadenceDefinitions.CrystalFlashDrain.Period)
            .With(v => v.ChargedSpinUpdates = BeamChargeDefinitions.FullyChargedCounter)
            .With(v => v.ChargePulseUpdates = BeamChargeDefinitions.FullyChargedCounter)
            .With(v => v.BombSpreadChargeUpdates = BeamChargeDefinitions.FullyChargedCounter)
            .With(v => v.IceSpecialAttackCircleRadius = BeamComboDefinitions.IceCircleRadius)
            .With(v => v.IceSpecialAttackCircleHoldUpdates = BeamComboDefinitions.IceCircleCooldown)
            .With(v => v.XrayWideningStep = Steps(XrayScopeDefinitions.Cone.WideningStep))
            .With(v => v.XrayWidestHalfWidth = WholeSteps(XrayScopeDefinitions.Cone.WidestHalfWidth))
            .With(v => v.XraySwingStep = WholeSteps(XrayScopeDefinitions.Cone.SwingStep))
            .With(v => v.XrayWarmUpUpdates = SuperMetroid.Core.Compatibility.XrayWarmUp.Updates)
            .With(v => v.XrayClosingUpdates = SuperMetroid.Core.Compatibility.XrayClosing.Updates)
            .With(v => v.XrayAimBands =
            [
                WholeSteps(XrayScopeDefinitions.AnimationAngles.RightRaisedFrom), WholeSteps(XrayScopeDefinitions.AnimationAngles.RightLevelFrom),
                WholeSteps(XrayScopeDefinitions.AnimationAngles.RightLoweredFrom), WholeSteps(XrayScopeDefinitions.AnimationAngles.RightDownFrom),
            ]);

        // Her body's height in each form: the old poses' own.
        file.With(v => v.Forms = new(StringComparer.Ordinal)
        {
            ["standing"] = SamusPoseTraits.Of(P.FacingRightNormalPose).VerticalRadius,
            ["crouching"] = SamusPoseTraits.Of(P.CrouchingRightPose).VerticalRadius,
            ["crawling"] = SamusPoseTraits.Of(P.MorphBallGroundRightPose).VerticalRadius,
            ["jumping"] = SamusPoseTraits.Of(P.NeutralJumpRightPose).VerticalRadius,
            ["falling"] = SamusPoseTraits.Of(P.FallingRightPose).VerticalRadius,
            ["aiming_down"] = SamusPoseTraits.Of(P.NormalJumpAimDownRightPose).VerticalRadius,
            ["spinning"] = SamusPoseTraits.Of(P.SpinJumpRightPose).VerticalRadius,
            ["swinging"] = SamusPoseTraits.Of(P.GrappleSwingRightPose).VerticalRadius,
            ["facing_forward"] = SamusPoseTraits.Of(P.ForwardFacingPowerSuitPose).VerticalRadius,
        });
        file.With(v => v.Mediums = SamusMediumsWritten());

        // How each bomb of a spread is thrown, left to right, in pixels an update, upward and leftward below nought.
        file.With(v => v.BombSpreadThrows = EngineNames.List(SamusBombSpreadLaunchDefinitions.LeftToRight.Select(launch => new FinePoint
        {
            X = EngineNames.Distance(launch.HorizontalVelocity),
            Y = EngineNames.Distance(launch.VerticalVelocity),
        })));

        // Heat is the one harm of a room itself her suits spare her; a liquid's type says what spares her its own.
        file.With(v => v.OngoingDamageCancelledBy = new(StringComparer.Ordinal) { ["heat"] = ["heat_protection"] });
        file.With(v => v.BodyPowers = new(StringComparer.Ordinal)
        {
            ["screw_attack"] = new() { Damage = EnemyCollisionDefinitions.ScrewAttackContactDamage, Kinds = ["screw_attack"] },
            ["speed_boost"] = new() { Damage = EnemyCollisionDefinitions.SpeedBoosterContactDamage, Kinds = ["speed_boost"] },
            ["shinespark"] = new() { Damage = EnemyCollisionDefinitions.ShinesparkContactDamage, Kinds = ["shinespark"] },
            ["charged_spin"] = new() { Damage = EnemyCollisionDefinitions.PseudoScrewContactDamage, Kinds = ["charged_spin"] },
        });
        file.With(v => v.Muzzles = new(StringComparer.Ordinal)
        {
            ["standing"] = Origins(SamusMuzzleOriginDefinitions.Standing),
            ["running"] = Origins(SamusMuzzleOriginDefinitions.Running),
        });
        file.With(v => v.ChargeFlare = ChargeFlareWritten());
        file.With(v => v.GrappleOrigins = new(StringComparer.Ordinal)
        {
            ["standing"] = Origins(GrappleFiringDefinitions.StandingOrigins),
            ["running"] = Origins(GrappleFiringDefinitions.RunningOrigins),
        });

        // The old grapple beam takes no health: what it destroys, it destroys by the reaction written for it, which
        // counts in its hit's damage.
        file.With(v => v.Grapple = new()
        {
            ExtendSpeed = EngineNames.Distance(GrappleFiringDefinitions.CardinalSpeed),
            ExtendDiagonalSpeed = EngineNames.Distance(GrappleFiringDefinitions.DiagonalSpeed),
            Reach = GrappleBeamDefinitions.Physics.FiringCancelLength,
            LengthEachUpdate = GrappleBeamDefinitions.Physics.FiringExtension,
            Substeps = GrappleExtensionStepCarryover.Substeps,

            // The line's end takes up a pickup that has lain a while and lies near it.
            PickupReach = SuperMetroid.Core.Enemies.EnemyPickupDefinitions.GrappleReach,
            PickupDelay = SuperMetroid.Core.Enemies.EnemyPickupDefinitions.GrappleDelay,

            // While the line is out her beams' colours are those of one set of beams.
            FiringBeams = EngineSheets.FileName(GrappleBeamDefinitions.BeamShades.FiringSelection.ToString()),
            Damage = EngineReactions.GrappleHitDamage,

            // The line's touch on what hurts her through it: how long she is safe after, and how long knocked back.
            ShockInvincibleUpdates = GrappleBeamDefinitions.Contact.HurtInvincibilityFrames,
            ShockKnockbackUpdates = GrappleBeamDefinitions.Contact.HurtKnockbackFrames,

            // The line's own pictures, shown in her colours.
            Line = SamusGrappleLine(),

            // The swing's own numbers: its speeds of turning in 256ths of an angle step an update, its lengths in pixels.
            Swing = new()
            {
                Gravity = GrappleBeamDefinitions.Physics.GravityMagnitude.FractionsOfStep,
                Push = GrappleBeamDefinitions.Physics.DirectionInputMagnitude.FractionsOfStep,
                Correction = GrappleBeamDefinitions.Physics.VelocityCorrectionMagnitude.FractionsOfStep,
                MostTurning = GrappleBeamDefinitions.Physics.MaximumAngularVelocity.FractionsOfStep,
                JumpKick = GrappleBeamDefinitions.Physics.JumpImpulseMagnitude.FractionsOfStep,
                KickDecay = GrappleBeamDefinitions.Physics.JumpImpulseDecay.FractionsOfStep,
                StillKick = GrappleBeamDefinitions.Physics.MotionlessPumpKick.FractionsOfStep,
                RestingTurning = GrappleBeamDefinitions.Physics.RestingAngularVelocity.FractionsOfStep,
                SubmergedShare = GrappleBeamDefinitions.Physics.SubmergedShare,
                SubmergedTurnShare = GrappleBeamDefinitions.Physics.SubmergedSwingShare,
                SubmergedTurnParts = GrappleBeamDefinitions.Physics.SubmergedSwingParts,
                UpperShare = GrappleBeamDefinitions.Physics.UpperQuadrantShare,
                BounceUpdates = GrappleBeamDefinitions.Physics.CollisionBounceFrames,
                LengthStep = GrappleBeamDefinitions.Swing.RopeLengthStep,
                Shortest = GrappleBeamDefinitions.Swing.ShortestRope,
                LongestLetOut = GrappleBeamDefinitions.Swing.LongestLetOutRope,
                LengthCap = GrappleBeamDefinitions.Swing.RopeLengthCap,
                ShorteningProbe = GrappleBeamDefinitions.Swing.ShorteningProbeOffset,
                LengtheningProbe = GrappleBeamDefinitions.Swing.LengtheningProbeOffset,
                BodyPointSpacing = GrappleBeamDefinitions.Swing.BodyPointSpacing,
                BodyPoints = GrappleBeamDefinitions.Swing.BodyPointCount,
                StoppingPoints = GrappleBeamDefinitions.Swing.StoppingPointsNearHand,
                AnchorTowardPositive = GrappleBeamDefinitions.Swing.AnchorBiasTowardPositive,
                AnchorTowardNegative = GrappleBeamDefinitions.Swing.AnchorBiasTowardNegative,
                ReleaseLead = GrappleBeamDefinitions.Physics.ReleaseLeadSteps,
                ReleaseLeadPerStep = GrappleBeamDefinitions.Physics.ReleaseLeadStepsPerSwingStep,
                Retraction = GrappleBeamDefinitions.Physics.InitialConnectionRetraction,
                LongLine = GrappleBeamDefinitions.Connection.LongRope,
                LongLineShortening = GrappleBeamDefinitions.Connection.LongRopeShortening,
                FastTurning = GrappleSlowScrollDefinitions.FastSwingAngularSpeed.FractionsOfStep,
                WallJumpWindow = GrappleBeamDefinitions.WallGrab.WallJumpWindowFrames,
                WallJumpProbe = GrappleBeamDefinitions.WallGrab.WallJumpProbePixels,

                // The exact angles at which a swing stopped by her hand leaves her in a pose of its own.
                Stops = EngineNames.List(GrappleConnections.SpecialConnections.Select(stop =>
                {
                    (string kind, string facing) = stop.Pose switch
                    {
                        P.GrappleCrouchingDownRightPose => ("held", "right"),
                        P.GrappleCrouchingDownLeftPose => ("held", "left"),

                        // Each wall pose is named for the side she is on, and faces the other way, toward the wall ($9B:C43E, $91:B629).
                        P.GrappleWallContactRightPose => ("wall", "left"),
                        P.GrappleWallContactLeftPose => ("wall", "right"),
                        _ => throw new InvalidDataException($"A stop of the grapple's swing takes the pose {stop.Pose}, which this does not know."),
                    };
                    if ((kind == "wall") != (stop.Phase == GrapplePhase.WallGrab))
                        throw new InvalidDataException($"The grapple's stop in the pose {stop.Pose} is in the phase {stop.Phase}, which its pose does not say.");
                    return new GrappleStopData
                    {
                        Angle = stop.Angle.RawValue, Kind = kind, Facing = facing, X = stop.SamusOffset.X, Y = stop.SamusOffset.Y,
                    };
                })),
                BodyLeft = EngineNames.List(GrappleSwingDirection.All.Select(way =>
                {
                    Offset16<RoomPixels> place = GrappleBodyPlacements.Offset(way, SamusFacingDirection.Left);
                    return new Point { X = place.X, Y = place.Y };
                })),
                BodyRight = EngineNames.List(GrappleSwingDirection.All.Select(way =>
                {
                    Offset16<RoomPixels> place = GrappleBodyPlacements.Offset(way, SamusFacingDirection.Right);
                    return new Point { X = place.X, Y = place.Y };
                })),
            },
        });
        var specialAttacks = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach ((SamusBeamFlags beam, SamusComboKind kind) in SamusComboDefinitions.KindsOfSingleBeams)
            specialAttacks[SamusBeams.Single(one => one.Beam == beam).Ability] = SpecialAttackFile(kind);
        file.With(v => v.SpecialAttacks = specialAttacks);

        // The spazer attack's trailing pair of lights are a shot of their own.
        file.With(v => v.SpecialAttackTrails = new(StringComparer.Ordinal)
        {
            [SamusBeams.Single(one => one.Beam == SamusBeamFlags.Spazer).Ability] = SpazerAttackTrailFile,
        });

        var timelines = new Dictionary<string, TimelineData>(StringComparer.Ordinal);
        var heights = new Dictionary<string, int>(StringComparer.Ordinal);
        var coverPlaces = new Dictionary<string, List<ArmCannonPlaceData>>(StringComparer.Ordinal);
        var coverAims = new HashSet<SamusProjectileDirection>();
        WriteSamusLooks(timelines, heights, coverPlaces, coverAims);
        WriteSamusColours();
        file.With(v => v.ShotHeights = heights);
        file.With(v => v.ArmCannon = ArmCannonWritten(coverPlaces, [.. coverAims.Order()]));
        file.With(v => v.BallRoll = WriteBallRoll(timelines));
        file.With(v => v.SuitLight = SuitLightWritten());
        file.Timelines = timelines;
        _tree.WriteData("samus/samus.json", file.Serialize());
    }

    /// <summary>
    /// The light that puts a suit on her as she collects it, as the old pickup's beam runs: its wait, its lines, how
    /// it appears, widens evenly and then by its rounded sides, and thins out to nothing; the speeds its edges move at,
    /// in 256ths of a pixel; and its colours, as levels of red, green and blue, each suit's own and the white it
    /// brightens to, with the levels they move by.
    /// </summary>
    private static SuitLightData SuitLightWritten()
    {
        static List<int> Levels(FadeLevelColour colour) => [colour.Red, colour.Green, colour.Blue];
        static SidesData Edges(SuitPickupBeamEdges edges) => new() { Left = edges.Left, Right = edges.Right };
        SuitPickupBeamEdges narrow = SuitPickupBeamDefinitions.NarrowBeamEdges;
        if (narrow.Left != narrow.Right)
            throw new InvalidDataException("The suit pickup's narrow beam is wider than one column, which the light's one column cannot say.");
        if (SuitPickupBeamDefinitions.FullScreenEdges != new SuitPickupBeamEdges(0, SuitPickupClosingLineWrap.RowColumns - 1))
            throw new InvalidDataException("The suit pickup's beam does not widen to the screen's whole row, as the light takes it to.");
        return new SuitLightData
        {
            Wait = SuitPickupBeamDefinitions.UpdatesBeforeLightBeam,
            Lines = SuitPickupBeamDefinitions.BeamLines,
            AppearingLines = SuitPickupBeamDefinitions.AppearingLinesPerUpdate,
            Narrow = narrow.Left,
            EvenUntil = SuitPickupBeamDefinitions.UniformWideningEndColumn,
            CurveFrom = Edges(SuitPickupBeamDefinitions.CurvedWideningStart),
            CurveWidth = SuitPickupBeamDefinitions.CurveWidth,
            ThinningFrom = Edges(SuitPickupBeamDefinitions.DissipationStart),
            ThinningStep = SuitPickupClosingLineWrap.NarrowedLeft(0),
            ThinnedAt = SuitPickupBeamDefinitions.DissipatedColumn,
            Speed = SuitPickupBeamDefinitions.InitialWideningSpeed.InTwoHundredFiftySixthsOfPixel,
            SpeedGain = SuitPickupBeamDefinitions.WideningAcceleration.InTwoHundredFiftySixthsOfPixel,
            SpeedLoss = SuitPickupBeamDefinitions.ShrinkingDeceleration.InTwoHundredFiftySixthsOfPixel,
            LeastSpeed = SuitPickupBeamDefinitions.MinimumShrinkingSpeed.InTwoHundredFiftySixthsOfPixel,
            FullLevel = FadeLevelColour.FullLevel,
            White = Levels(SuperMetroid.Core.Samus.Colours.SamusShadeDefinitions.SuitPickup.White),
            Whitening = SuperMetroid.Core.Samus.Colours.SamusShadeDefinitions.SuitPickup.WhiteningLevelsPerUpdate,
            Settling = SuperMetroid.Core.Samus.Colours.SamusShadeDefinitions.SuitPickup.SettlingLevelsPerUpdate,
            Suits = new(StringComparer.Ordinal)
            {
                ["varia_suit"] = new()
                {
                    Starts = Levels(SuperMetroid.Core.Samus.Colours.SamusShadeDefinitions.SuitPickup.VariaBeam),
                    Settles = Levels(SuperMetroid.Core.Samus.Colours.SamusShadeDefinitions.SuitPickup.VariaOrange),
                },
                ["gravity_suit"] = new()
                {
                    Starts = Levels(SuperMetroid.Core.Samus.Colours.SamusShadeDefinitions.SuitPickup.GravityBeam),
                    Settles = Levels(SuperMetroid.Core.Samus.Colours.SamusShadeDefinitions.SuitPickup.GravityBeam),
                },
            },
        };
    }
}
