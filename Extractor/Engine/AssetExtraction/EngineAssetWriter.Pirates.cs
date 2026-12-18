using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Enemies.EffectActors;
using SuperMetroid.Core.Enemies.Projectiles;
using SuperMetroid.Core.Enemies.SpacePirates;
using SuperMetroid.Core.Enemies.SpacePirates.Artwork;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>The Space Pirates: those that walk, those that climb walls and the ninjas, each in its colours.</summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>Writes every Space Pirate.</summary>
    private void WritePirates()
    {
        foreach (string colour in new[] { "Gold", "Green", "Grey", "Magenta", "Red", "Silver" })
        {
            Enemy<WalkingPirateValues>($"enemies/walking_pirate_{colour.ToLowerInvariant()}.json", Enum.Parse<EnemyDefinitionId>($"Pirate{colour}Walking"))
                .BodyColliders("Body")
                .With(v => v.WalkSpeedLeft = EngineNames.Number(-SpacePirateMotionDefinitions.WalkingLeftStep))
                .With(v => v.WalkSpeedRight = EngineNames.Number(SpacePirateMotionDefinitions.WalkingRightStep))
                .With(v => v.FiringBand = SpacePirateMotionDefinitions.WalkingFiringBand)
                .With(v => v.FlinchReach = SpacePirateMotionDefinitions.WalkingFlinchReach)
                .With(v => v.LedgeReachLeft = SpacePirateMotionDefinitions.WalkingLeftLedgeProbe)
                .With(v => v.LedgeReachRight = SpacePirateMotionDefinitions.WalkingRightLedgeProbe)
                .With(v => v.MuzzleAhead = SpacePirateMotionDefinitions.WalkingLaserMuzzleAhead)
                .Looks(WalkingSpacePirateAnimations.Segments, WalkingSpacePirateAnimations.StartingWith,
                    static (WalkingSpacePirateCue cue) => cue switch
                    {
                        WalkingSpacePirateCue.Begin { Action: WalkingSpacePirateAction.StandingStill } => "still",
                        WalkingSpacePirateCue.BeginHeading { Action: WalkingSpacePirateAction.Walking } heading => "walk:" + EngineNames.Side(heading.Heading),
                        WalkingSpacePirateCue.FireLaser fire => $"fire:{EngineNames.Side(fire.Direction)}:{fire.LaserHeight}",
                        WalkingSpacePirateCue.Signal => "choose",
                        _ => throw new InvalidDataException($"A walking Space Pirate's animation raises {cue}, which this does not know."),
                    },
                    ("walking_left", WalkingSpacePirateSegment.WalkingLeft), ("walking_right", WalkingSpacePirateSegment.WalkingRight),
                    ("looking_left", WalkingSpacePirateSegment.LookingFacingLeft), ("looking_right", WalkingSpacePirateSegment.LookingFacingRight),
                    ("fire_lasers_left", WalkingSpacePirateSegment.FireLasersLeft), ("fire_lasers_right", WalkingSpacePirateSegment.FireLasersRight),
                    ("flinch_left", WalkingSpacePirateSegment.FlinchFacingLeft), ("flinch_right", WalkingSpacePirateSegment.FlinchFacingRight))
                .PosedByFrame(SpacePirateCollisionDefinitions.Frames, v => v.Poses, PiratePose)
                .Shot("laser", RoomEnemyProjectileKind.PirateMotherBrainLaser, PirateLaser)
                .Write();
        }

        foreach (string colour in new[] { "Gold", "Grey", "Magenta", "Silver" })
        {
            Enemy<WallPirateValues>($"enemies/wall_pirate_{colour.ToLowerInvariant()}.json", Enum.Parse<EnemyDefinitionId>($"Pirate{colour}Wall"))
                .BodyColliders("Body")
                .With(v => v.DetectionBand = SpacePirateMotionDefinitions.WallDetectionBand)
                .With(v => v.MuzzleAbove = SpacePirateMotionDefinitions.WallLaserMuzzleAbove)
                .With(v => v.MuzzleAhead = SpacePirateMotionDefinitions.WalkingLaserMuzzleAhead)
                // Its two leaps: how fast each turns, and how far short of the far wall the slow one is aimed.
                .With(v => v.FastJumpTurn = (int)SpacePirateMotionDefinitions.FastWallJump.TurnPerUpdate.ToTrigonometryAngle().RawValue)
                .With(v => v.SlowJumpTurn = (int)SpacePirateMotionDefinitions.SlowWallJump.TurnPerUpdate.ToTrigonometryAngle().RawValue)
                .With(v => v.SlowJumpShortBy = SpacePirateMotionDefinitions.FastWallJump.RightTarget.ToTrigonometryAngle()
                    .StepsFrom(SpacePirateMotionDefinitions.SlowWallJump.RightTarget.ToTrigonometryAngle()))
                .With(v => v.BlockSize = SuperMetroid.Core.Spatial.RoomGridConversions.BlockPixels)
                .Looks(WallSpacePirateAnimations.Segments, WallSpacePirateAnimations.StartingWith,
                    static (WallSpacePirateCue cue) => cue switch
                    {
                        WallSpacePirateCue.BeginOnWall { Action: WallSpacePirateAction.Climbing } on => "on_wall:" + EngineNames.Side(on.Wall),
                        WallSpacePirateCue.BeginOnWall { Action: WallSpacePirateAction.WallJumping } to => "jump:" + EngineNames.Side(to.Wall),
                        WallSpacePirateCue.Begin { Action: WallSpacePirateAction.Attacking } => "attacking",
                        WallSpacePirateCue.Climb climb => $"climb:{climb.ClimbPixels}",
                        WallSpacePirateCue.ChooseClimb => "choose_climb",
                        WallSpacePirateCue.FireLaser fire => "fire:" + EngineNames.Side(fire.Direction),
                        WallSpacePirateCue.PrepareJump prepare => "prepare_jump:" + EngineNames.Side(prepare.Direction),
                        // Its one plain signal is the yell of its leap.
                        WallSpacePirateCue.Signal => EngineNames.SoundCue(EnemySoundEffectDefinitions.WallPirateJumpSound),
                        _ => throw new InvalidDataException($"A wall Space Pirate's animation raises {cue}, which this does not know."),
                    },
                    ("moving_up_left_wall", WallSpacePirateSegment.MovingUpLeftWall), ("moving_down_left_wall", WallSpacePirateSegment.MovingDownLeftWall),
                    ("moving_up_right_wall", WallSpacePirateSegment.MovingUpRightWall), ("moving_down_right_wall", WallSpacePirateSegment.MovingDownRightWall),
                    ("fire_and_jump_left", WallSpacePirateSegment.FireAndJumpLeft), ("fire_and_jump_right", WallSpacePirateSegment.FireAndJumpRight),
                    ("landed_on_left_wall", WallSpacePirateSegment.LandedOnLeftWall), ("landed_on_right_wall", WallSpacePirateSegment.LandedOnRightWall))
                .PosedByFrame(SpacePirateCollisionDefinitions.Frames, v => v.Poses, PiratePose)
                .Shot("laser", RoomEnemyProjectileKind.PirateMotherBrainLaser, PirateLaser)
                .Write();
        }

        foreach (string colour in new[] { "Gold", "Silver" })
        {
            var ninja = Enemy<NinjaPirateValues>($"enemies/ninja_pirate_{colour.ToLowerInvariant()}.json", Enum.Parse<EnemyDefinitionId>($"Pirate{colour}Ninja"));
            // The colours its dive-kick flashes in: the gold wall Pirates', over its own pictures.
            ninja.With(v => v.GoldColours = ShadeChange(NinjaSpacePirateShades.GoldWall.Key, AssetFamilyNames.EnemySheetDirectoryName, ninja.Places));
            ninja
                .BodyColliders("Body")
                .With(v => v.ActivationDistance = SpacePirateMotionDefinitions.NinjaActivationDistance)
                .With(v => v.FlinchDistance = SpacePirateMotionDefinitions.NinjaFlinchDistance)
                .With(v => v.MidpointDistance = SpacePirateMotionDefinitions.NinjaMidpointTriggerDistance)
                .With(v => v.KickDistance = SpacePirateMotionDefinitions.NinjaKickDistance)
                .With(v => v.SpinSpeedChange = EngineNames.Number(SpacePirateMotionDefinitions.NinjaSpinSpeedChange))
                .With(v => v.SpinClimbStep = SpacePirateMotionDefinitions.NinjaSpinClimbStep)
                .With(v => v.DiveStartSpeed = (int)SpacePirateMotionDefinitions.NinjaDiveStartSpeed.Pixels)
                .With(v => v.DiveSpeedChange = EngineNames.Number(SpacePirateMotionDefinitions.NinjaDiveSpeedChange))
                .With(v => v.DiveStep = SpacePirateMotionDefinitions.NinjaDiveStep)
                .With(v => v.ReturnStep = SpacePirateMotionDefinitions.NinjaReturnStep)
                .With(v => v.LandingDustSpread = SpacePirateMotionDefinitions.NinjaLandingDustSpread)
                .With(v => v.LandingDustDrop = SpacePirateMotionDefinitions.NinjaLandingDustDrop)
                .With(v => v.ClawAttackEvery = NinjaSpacePirateCadenceDefinitions.ClawAttack.Period)
                // The gold one scatters drops about itself as a shot destroys it.
                .With(v => v.ScatteredDrops = colour == "Gold" ? GoldNinjaSpacePirateDefinitions.DropScatterCount : 0)
                .Looks(NinjaSpacePirateAnimations.Segments, NinjaSpacePirateAnimations.StartingWith,
                    static (NinjaSpacePirateCue cue) => cue switch
                    {
                        NinjaSpacePirateCue.Begin begin => "state:" + begin.Action switch
                        {
                            NinjaSpacePirateAction.StandingStill => "still",
                            NinjaSpacePirateAction.AwaitingSamus => "awaiting",
                            NinjaSpacePirateAction.Active => "active",
                            NinjaSpacePirateAction.ReadyToDivekick => "ready",
                            _ => throw new InvalidDataException($"A ninja Space Pirate's animation begins {begin.Action} with no heading, which this does not know."),
                        },
                        NinjaSpacePirateCue.BeginHeading heading => "state:" + heading.Action switch
                        {
                            NinjaSpacePirateAction.SpinJumpRising => "spin_rising",
                            NinjaSpacePirateAction.DivekickJump => "dive_jump",
                            NinjaSpacePirateAction.DivekickDive => "dive",
                            NinjaSpacePirateAction.DivekickWalkToPost => "walk_to_post",
                            _ => throw new InvalidDataException($"A ninja Space Pirate's animation begins {heading.Action} with a heading, which this does not know."),
                        } + ":" + EngineNames.Side(heading.Heading),
                        NinjaSpacePirateCue.Signal { Kind: NinjaSpacePirateCueKind.StartActive } => "start_active",
                        NinjaSpacePirateCue.Signal { Kind: NinjaSpacePirateCueKind.ResetSpinSpeed } => "reset_spin",
                        NinjaSpacePirateCue.Signal { Kind: NinjaSpacePirateCueKind.StartDivekick } => "start_dive",
                        NinjaSpacePirateCue.ThrowClaw thrown => $"claw:{EngineNames.Side(thrown.Throw)}:{thrown.Offset.X}:{thrown.Offset.Y}",
                        NinjaSpacePirateCue.PlaySound sound => EngineNames.SoundCue(sound.Sound),
                        // Its dive-kick flashes it in the gold wall Pirates' colours, and its landing shows its own again.
                        NinjaSpacePirateCue.SetShading set when set.Shading == NinjaSpacePirateShades.GoldWallFlash => "shade:gold",
                        NinjaSpacePirateCue.SetShading set when set.Shading == NinjaSpacePirateShades.Stance => "shade:own",
                        _ => throw new InvalidDataException($"A ninja Space Pirate's animation raises {cue}, which this does not know."),
                    },
                    ("awaiting_left", NinjaSpacePirateSegment.AwaitingSamusFacingLeft), ("awaiting_right", NinjaSpacePirateSegment.AwaitingSamusFacingRight),
                    ("active_left", NinjaSpacePirateSegment.ActiveFacingLeft), ("active_right", NinjaSpacePirateSegment.ActiveFacingRight),
                    ("flinch_left", NinjaSpacePirateSegment.FlinchFacingLeft), ("flinch_right", NinjaSpacePirateSegment.FlinchFacingRight),
                    ("kick_left", NinjaSpacePirateSegment.KickFacingLeft), ("kick_right", NinjaSpacePirateSegment.KickFacingRight),
                    ("claw_attack_left", NinjaSpacePirateSegment.ClawAttackLeft), ("claw_attack_right", NinjaSpacePirateSegment.ClawAttackRight),
                    ("spin_jump_left", NinjaSpacePirateSegment.SpinJumpLeft), ("spin_jump_right", NinjaSpacePirateSegment.SpinJumpRight),
                    ("divekick_jump_left", NinjaSpacePirateSegment.DivekickLeftJump), ("divekick_jump_right", NinjaSpacePirateSegment.DivekickRightJump),
                    ("divekick_dive_left", NinjaSpacePirateSegment.DivekickLeftDive), ("divekick_dive_right", NinjaSpacePirateSegment.DivekickRightDive),
                    ("walk_to_post_left", NinjaSpacePirateSegment.WalkToLeftPost), ("walk_to_post_right", NinjaSpacePirateSegment.WalkToRightPost),
                    ("land_left", NinjaSpacePirateSegment.LandFacingLeft), ("land_right", NinjaSpacePirateSegment.LandFacingRight))
                // Its claw flies out, slows, and comes back through everything until it is out of view.
                .Shot("claw", RoomEnemyProjectileKind.PirateClaw, static (ninja, shot, projectile) =>
                {
                    shot.Speed = Pixels.FromWhole(SpacePirateMotionDefinitions.NinjaClawLaunchSpeed.WholePixels);
                    shot.Scene = "res://game/enemies/space_pirate/pirate_claw.tscn";
                    // The claw's throw starts its flight, from its next turn.
                    static string? ClawCue(SpacePirateProjectileCue cue) => cue.Kind == SpacePirateProjectileCueKind.ThrowClaw ? "throw" : null;
                    ninja.SpawnedTimeline("claw_left", SpacePirateProjectileAnimations.Segments,
                        SpacePirateProjectileAnimations.StartingAt[SpacePirateProjectileSegment.ClawLeft], ClawCue);
                    ninja.SpawnedTimeline("claw_right", SpacePirateProjectileAnimations.Segments,
                        SpacePirateProjectileAnimations.StartingAt[SpacePirateProjectileSegment.ClawRight], ClawCue);
                    projectile.Timeline = $"{ninja.Folder}/claw_{{side}}.json";
                    projectile.PictureOffset = EngineEnemy.NoOffset();
                    projectile.MeetingTerrain = ProjectileTerrain.PassesThrough;
                    // The view is asked by the claw's own flight, which a claw on the turn it is thrown has not begun.
                    projectile.ViewMargin = -1;
                    // The dust of its landing, as its rooms draw it.
                    ninja.With(v => v.LandingDustEffect = ninja.SpawnedEffect("landing_dust", RoomEffectActorKind.RisingDustPuff));
                })
                .ProjectileData("enemies/pirate_claw.json", new PirateClawValues().Serialize())
                // The gold one answers a shot by the box it lands on; every other pirate's boxes answer alike.
                .PosedByFrame(SpacePirateCollisionDefinitions.Frames, v => v.Poses, PiratePose, colour == "Gold" ? GoldNinjaBox : null)
                .With(v => v.ReflectUnhittableUpdates = SpacePirateCollisionDefinitions.ReflectInvincibility)
                .With(v => v.ReflectSound = EngineNames.Sound(EnemySoundEffectDefinitions.WalkingPirateReflectSound))
                .Write();
        }
    }

    /// <summary>A pirate's pose: its boxes, and what each of them does to a shot where it says so.</summary>
    private static PiratePoseData PiratePose(Dictionary<string, Box> colliders, Dictionary<string, string>? shots, Dictionary<string, string>? _) =>
        new() { Colliders = colliders, Shots = shots };

    /// <summary>What the gold ninja's box of a reaction does with a shot, as the Godot ninja names it.</summary>
    private static string GoldNinjaBox(EnemyReaction reaction) =>
        SpacePirateReactions.InvincibleArmour.Contains(reaction) ? "armour"
        : reaction == SpacePirateReactions.GoldNinjaVulnerableHitboxShot ? "vulnerable"
        : SpacePirateReactions.GoldNinjaOrdinary.Contains(reaction) ? "plain"
        : throw new InvalidDataException($"A box of the gold ninja pirate meets a shot with {reaction}, which this does not know.");

    /// <summary>
    /// What a Space Pirate's laser is: it gathers at the muzzle for as long as the old one's animation takes to fire
    /// it, then flies level through everything until it is out of view, and it hurts as much as the Pirate itself.
    /// </summary>
    private static void PirateLaser<TValues>(EngineEnemy<TValues> pirate, ShotData shot, ProjectileData projectile)
        where TValues : EnemyValues, new()
    {
        shot.Damage = pirate.Definition.Damage;
        shot.Sound = EngineNames.Sound(EnemySoundEffectDefinitions.PirateMotherBrainLaserSound);
        pirate.SpawnedTimeline("laser_left", SpacePirateProjectileAnimations.Segments,
            SpacePirateProjectileAnimations.StartingAt[SpacePirateProjectileSegment.LaserLeft], static (SpacePirateProjectileCue _) => null);
        pirate.SpawnedTimeline("laser_right", SpacePirateProjectileAnimations.Segments,
            SpacePirateProjectileAnimations.StartingAt[SpacePirateProjectileSegment.LaserRight], static (SpacePirateProjectileCue _) => null);
        projectile.Timeline = $"{pirate.Folder}/laser_{{side}}.json";
        projectile.PictureOffset = EngineEnemy.NoOffset();
        projectile.MeetingTerrain = ProjectileTerrain.PassesThrough;
        projectile.MeetingTarget = ProjectileTarget.Ends;
        projectile.MetByShot = ProjectileMetBy.Ignored;
        projectile.LaunchDelayUpdates = UpdatesBefore(
            SpacePirateProjectileAnimations.Segments.Beats(SpacePirateProjectileSegment.LaserLeft),
            static (SpacePirateProjectileCue cue) => cue.Kind == SpacePirateProjectileCueKind.FireLaser);
        EngineEnemy.GoneOutOfView(projectile);
    }

    /// <summary>How many updates of frames an animation shows before it first raises an event that <paramref name="awaited"/> picks out.</summary>
    /// <exception cref="InvalidDataException">The animation never raises such an event.</exception>
    private static int UpdatesBefore<TFrame, TEvent>(IEnumerable<IAnimationBeat<TFrame, TEvent>> beats, Func<TEvent, bool> awaited)
        where TFrame : struct
        where TEvent : notnull
    {
        int updates = 0;
        foreach (IAnimationBeat<TFrame, TEvent> beat in beats)
        {
            switch (beat)
            {
                case AnimationBeat<TFrame, TEvent>.Frame frame:
                    updates += frame.Duration;
                    break;
                case AnimationBeat<TFrame, TEvent>.Event raised when awaited(raised.Raised):
                    return updates;
            }
        }

        throw new InvalidDataException("An animation never raises the event its launch waits for.");
    }
}
