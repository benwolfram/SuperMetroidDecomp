using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Audio;
using SuperMetroid.Core.Bosses.MotherBrain;
using SuperMetroid.Core.Bosses.MotherBrain.Artwork;
using SuperMetroid.Core.Bosses.Ridley;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Enemies.Projectiles;
using SuperMetroid.Core.Enemies.SpacePirates;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.World.RoomStates;
using SoundRequestPriority = SuperMetroid.Core.Compatibility.SoundRequestPriority;
using B = SuperMetroid.Core.Bosses.MotherBrain.MotherBrainBodySegment;
using H = SuperMetroid.Core.Bosses.MotherBrain.MotherBrainHeadSegment;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// Mother Brain: her body, her brain and her neck, what she spits, breathes and fires, the pipes of her tank, and
/// what her fight and her death do to her room. Then the giant Metroid that comes to Samus's aid.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The name of the timeline her brain plays for one of the old game's animations of it.</summary>
    private static string MotherBrainHeadName(H segment) => segment switch
    {
        // The Godot Mother Brain knows her last form's volley at Samus by this name.
        H.AttackingSamusFourOnionRingsPhase3 => EngineSheets.FileName(nameof(H.FourOnionRingsPhase3)),
        _ => EngineSheets.FileName(segment.ToString()),
    };

    /// <summary>
    /// Where one of the effects her fight lays on her room's acid has it go: the height, in pixels down from the
    /// room's top, how far it moves an update, and how many updates it waits first.
    /// </summary>
    /// <exception cref="InvalidDataException">The effect gives the acid nowhere to go, or no speed.</exception>
    private static LiquidMotionData AcidMotion(SuperMetroid.Core.Fx.RoomEffectDefinition effect)
    {
        if (effect.LiquidTargetLevel is not int height || effect.LiquidLevelSpeed.Pixels == 0)
            throw new InvalidDataException("An effect of Mother Brain's fight gives her room's acid nowhere to go, or no speed.");
        return new LiquidMotionData { Height = height, Speed = Pixels.FromNumber((double)Math.Abs(effect.LiquidLevelSpeed.Pixels)), Delay = effect.LiquidMoveDelay };
    }

    /// <summary>Writes Mother Brain, everything of hers, and the giant Metroid of her fight.</summary>
    private void WriteMotherBrain()
    {
        List<(RoomDefinition Room, RoomStateSettings State)> states = StatesHolding(EnemyDefinitionId.MotherBrainBody);
        WriteMotherBrainTurret();
        WriteMotherBrainGlass(states);
        WriteMotherBrainHerself(states);
        WriteMotherBrainBaby();
    }

    /// <summary>Writes Mother Brain's own data file, the files of what she launches, and the patches of her room.</summary>
    private void WriteMotherBrainHerself(IReadOnlyList<(RoomDefinition Room, RoomStateSettings State)> states)
    {
        const string file = "bosses/mother_brain.json", folder = "bosses/mother_brain";
        const string scenes = "res://game/bosses/mother_brain/";
        const string family = AssetFamilyNames.EnemySheetDirectoryName;

        // A frame of her body is her far leg, which the extracted sheet keeps apart, the rest of the old game's
        // sprites over it, and the frame of her body's sheet of the same name over both. She is hurt as her head is,
        // which is the part of her that can be.
        string standing = EnemySheetDefinitions.FrameName(EnemyFrameId.MotherBrainBodyStanding);
        string farLegOfStanding = MotherBrainBodyVisualDefinitions.SecondPictureName(EnemyFrameId.MotherBrainBodyStanding);
        if (!farLegOfStanding.EndsWith(standing, StringComparison.Ordinal) || farLegOfStanding.Length == standing.Length)
            throw new InvalidDataException($"Mother Brain's far leg is kept as {farLegOfStanding}, which is not her frame's name with something before it.");
        // Her body's pictures are a folder of their own, so a change of colours of her body is of them alone.
        EngineSheetPictures pictures = _sheets.CutWithBossBodyAndBehind(_tree, $"{folder}/body", "MotherBrain",
            farLegOfStanding[..^standing.Length], _sheets.EnemySheet(EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.MotherBrainBody)));
        var mother = new EngineEnemy<MotherBrainValues>(_tree, _sheets, file, EnemyDefinitionId.MotherBrainHead, pictures, EngineEnemy.NoPlaces);
        string headSheet = _sheets.EnemySheet(EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.MotherBrainHead));
        EngineSheetPictures head = _sheets.Cut(_tree, family, $"{folder}/head", headSheet);
        Point HeadOffset() => new() { X = head.OffsetX - pictures.OffsetX, Y = head.OffsetY - pictures.OffsetY };

        // Her head, alone of her, shows the cartridge's one flash shade as she is hurt; the rest of her keeps its colours.
        mother.With(v => v.HurtColours = ShadeChange(SuperMetroid.Core.Enemies.Drawing.EnemyShades.HurtFlash.Key, family,
            new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { [$"{folder}/head"] = [headSheet] }));
        mother.With(v => v.Colours = MotherBrainColours(folder, headSheet));

        // ---- Her body ----
        static string? BodyCue(MotherBrainBodyCue cue) => cue switch
        {
            MotherBrainBodyCue.SetPose pose => "pose:" + pose.Pose switch
            {
                MotherBrainBodyPose.Standing => "standing",
                MotherBrainBodyPose.Walking => "walking",
                MotherBrainBodyPose.CrouchingTransition => "crouching",
                MotherBrainBodyPose.Crouched => "crouched",
                MotherBrainBodyPose.DeathBeam => "death_beam",
                MotherBrainBodyPose.LeaningDown => "leaning",
                _ => throw new InvalidDataException($"Mother Brain's body takes the pose {pose.Pose}, which this does not know."),
            },
            MotherBrainBodyCue.Move move => $"move:{move.Offset.X}:{move.Offset.Y}",
            MotherBrainBodyCue.StepAndMove step => $"step:{step.Offset.X}:{step.Offset.Y}",
            MotherBrainBodyCue.SpawnHandDust dust => $"hand_dust:{dust.Offset.X}:{dust.Offset.Y}:{DustFile(dust.Dust)}",
            MotherBrainBodyCue.Signal { Kind: MotherBrainBodyCueKind.FireHandBeam } => "fire_hand_beam",
            MotherBrainBodyCue.Signal { Kind: MotherBrainBodyCueKind.AdvanceHandBeamPhase } => "hand_beam_done",
            _ => throw new InvalidDataException($"Mother Brain's body raises {cue}, which this does not know."),
        };
        foreach ((B segment, Animation<B> animation) in MotherBrainAnimations.BodyStartingAt)
        {
            mother.Timeline(EngineSheets.FileName(segment.ToString()),
                WithShapeCues(EngineTimelines.Of(MotherBrainAnimations.BodySegments, animation, mother.Picture, BodyCue)));
        }

        // Where a shot meets her body, for each picture of it: the old game's rectangles of her legs, her trunk and
        // what is above it, each set where that picture has it.
        var shapes = new Dictionary<string, ColliderPoseData>(StringComparer.Ordinal);
        foreach ((EnemyFrameId frame, EnemyCollisionComponent[] components) in MotherBrainCollisionDefinitions.FrameComponents)
        {
            if (frame == EnemyFrameId.MotherBrainBrainHitArea)
                continue;
            string[][] parts = [["RightLeg"], ["Trunk", "Chest"], ["NeckPart", "Arm"], ["LeftLeg"]];
            if (components.Length != parts.Length)
                throw new InvalidDataException($"Mother Brain's body in {frame} is {components.Length} parts, where this knows {parts.Length}.");
            var colliders = new Dictionary<string, Box>(StringComparer.Ordinal);
            for (int part = 0; part < parts.Length; part++)
            {
                EnemyCollisionComponent component = components[part];
                if (component.Hitboxes.Count != parts[part].Length)
                    throw new InvalidDataException($"A part of Mother Brain's body in {frame} is {component.Hitboxes.Count} rectangles, where this knows {parts[part].Length}.");
                for (int box = 0; box < parts[part].Length; box++)
                {
                    EnemyCollisionHitbox hitbox = component.Hitboxes[box];
                    // These take shots alone (her touch goes by her own rule), so each is written as a shot meets it.
                    colliders[parts[part][box]] = EngineEnemy.ShotRect(component.Offset.X + hitbox.Left, component.Offset.Y + hitbox.Top,
                        component.Offset.X + hitbox.Right, component.Offset.Y + hitbox.Bottom);
                }
            }

            shapes[EngineEnemy.PoseName(frame)] = new ColliderPoseData { Colliders = colliders };
        }

        // ---- Her brain and her neck ----
        static string? HeadCue(MotherBrainHeadCue cue) => cue switch
        {
            MotherBrainHeadCue.PlaySound sound => EngineNames.SoundCue(sound.Effect),
            MotherBrainHeadCue.SpawnBomb bomb => $"bomb:{bomb.Afterburns}",
            MotherBrainHeadCue.Signal { Kind: var kind } => kind switch
            {
                MotherBrainHeadCueKind.ShakeBrain => "shake",
                MotherBrainHeadCueKind.SpawnDrool => "drool",
                MotherBrainHeadCueKind.SpawnBigPurpleBreath => "big_breath",
                MotherBrainHeadCueKind.DisableNeckMovement => "neck:off",
                MotherBrainHeadCueKind.EnableNeckMovement => "neck:on",
                MotherBrainHeadCueKind.AimOnionRingsAtSamus => "aim_rings",
                MotherBrainHeadCueKind.AimOnionRingsAtBabyMetroid => "aim_rings_at_baby",
                MotherBrainHeadCueKind.SpawnOnionRing => "ring",
                MotherBrainHeadCueKind.SpawnLaser => "laser",
                MotherBrainHeadCueKind.CountBabyMetroidAttack => "count_baby_attack",
                MotherBrainHeadCueKind.ResetBabyMetroidAttacks => "reset_baby_attacks",
                MotherBrainHeadCueKind.QueueBabyMetroidAttackSound => "baby_attack_sound",
                MotherBrainHeadCueKind.PrepareRainbowBeamCharge => "charge",
                MotherBrainHeadCueKind.SpawnRainbowBeamChargeParticle => "charge_particle",
                MotherBrainHeadCueKind.MaybeHoldNeutralPhase2 => "maybe_hold:" + MotherBrainHeadName(H.NeutralPhase2Hold),
                MotherBrainHeadCueKind.MaybeHoldNeutralPhase3 => "maybe_hold_late:" + MotherBrainHeadName(H.NeutralPhase3Hold),
                MotherBrainHeadCueKind.MaybeDroolAgain => "maybe_drool:" + MotherBrainHeadName(H.DyingDroolBurst),
                _ => throw new InvalidDataException($"Mother Brain's brain raises {kind}, which this does not know."),
            },
            _ => throw new InvalidDataException($"Mother Brain's brain raises {cue}, which this does not know."),
        };
        string HeadPicture(EnemyFrameId frame) => head.Of(EnemySheetDefinitions.FrameName(frame));
        foreach ((H segment, Animation<H> animation) in MotherBrainAnimations.HeadStartingAt)
        {
            TimelineData timeline = EngineTimelines.Of(MotherBrainAnimations.HeadSegments, animation, HeadPicture, HeadCue);
            timeline.Offset = HeadOffset();
            mother.Timeline(MotherBrainHeadName(segment), timeline);
        }

        TimelineData neck = EngineTimelines.Of<EnemyFrameId, NoAnimationCue>(
            [new AnimationBeat<EnemyFrameId, NoAnimationCue>.HeldFrame(MotherBrainVisualDefinitions.NeckJointFrame)], null, HeadPicture, static _ => null);
        neck.Offset = HeadOffset();
        mother.Timeline("neck", neck);

        // ---- What she launches ----
        // A ring grows as it forms: each step gives it its size, twice the old game's reach each way.
        static string? RingCue(MotherBrainEffectCue cue) => cue is MotherBrainEffectCue.SetRadius { Radius: var radius }
            ? $"size:{radius.X * 2}:{radius.Y * 2}"
            : throw new InvalidDataException($"A ring of Mother Brain's raises {cue}, which this does not know.");
        static string? NoEffectCue(MotherBrainEffectCue cue) =>
            throw new InvalidDataException($"Something of Mother Brain's raises {cue}, which this does not know.");
        static string? BreathCue(MotherBrainEffectCue cue) => cue is MotherBrainEffectCue.Signal
        {
            Kind: MotherBrainEffectCueKind.StopMoving or MotherBrainEffectCueKind.EndSmallPurpleBreath or MotherBrainEffectCueKind.Delete,
        }
            // A breath is an effect left where it was; it neither moves nor needs taking away, and the Godot
            // Mother Brain watches for her little breath's end herself.
            ? null
            : throw new InvalidDataException($"A breath of Mother Brain's raises {cue}, which this does not know.");
        static string? HangingCue(MotherBrainEffectCue cue) => cue switch
        {
            MotherBrainEffectCue.Signal { Kind: MotherBrainEffectCueKind.ReleaseDrool } => "fall",
            MotherBrainEffectCue.Signal { Kind: MotherBrainEffectCueKind.DropDrool } => "drop",
            // Its splash is where it landed already.
            MotherBrainEffectCue.Signal { Kind: MotherBrainEffectCueKind.StopMoving } => null,
            MotherBrainEffectCue.Signal { Kind: MotherBrainEffectCueKind.Delete } => "end",
            _ => throw new InvalidDataException($"Something that hangs from Mother Brain raises {cue}, which this does not know."),
        };
        IReadOnlyDictionary<MotherBrainEffectSegment, Animation<MotherBrainEffectSegment>> effects = MotherBrainEffectAnimations.StartingAt;
        string Effect(string name, MotherBrainEffectSegment segment, Func<MotherBrainEffectCue, string?> cue, bool rests = false) =>
            mother.SpawnedTimelineFrom(mother.Spawner, name, MotherBrainEffectAnimations.Segments, effects[segment], cue, rests);
        string explosionSound = EngineNames.SoundOrStop(MotherBrainSoundDefinitions.Explosion.SoundEffect);
        // The burst of a ring or a bomb joins only a queue holding at most two.
        string burstSound = EngineNames.Sound(MotherBrainSoundDefinitions.Explosion);

        // Her rings sit at her mouth, then fly straight; one bursts on Samus and where it leaves the fighting floor.
        mother.Shot("ring", RoomEnemyProjectileKind.MotherBrainOnionRing, (_, shot, projectile) =>
        {
            shot.Speed = EngineNames.Distance(MotherBrainOnionRingDefinitions.Speed);
            shot.Scene = scenes + "mother_brain_ring.tscn";
            projectile.Timeline = Effect("ring", MotherBrainEffectSegment.OnionRing, RingCue, rests: true);
            projectile.PictureOffset = EngineEnemy.NoOffset();
            // The old ring is harmless to the common touch because Mother Brain's own code makes it hurt.
            projectile.DeliversHit = null;
            projectile.MeetingTerrain = ProjectileTerrain.PassesThrough;
            projectile.MeetingTarget = ProjectileTarget.Ends;
            projectile.EndingEffect = DustFile(DustExplosionAnimation.SmallExplosion);
            // The old ring is deleted before its explosion is made, which is one more of the things the enemies launch.
            projectile.EndingEffectHoldsPlace = true;
            // It is the old dust and explosions' kind, gone on its first update outside the view the enemies count.
            projectile.EndingEffectStaysWithin = EnemyView.Extent;
            projectile.EndingSound = burstSound;
        });
        mother.ProjectileData("bosses/mother_brain_ring.json", new MotherBrainRingValues
            {
                MouthUpdates = MotherBrainOnionRingDefinitions.MouthWaitUpdates,
                Top = MotherBrainOnionRingDefinitions.ArenaTopY,
                Floor = MotherBrainOnionRingDefinitions.ArenaFloorY,
                ViewRight = MotherBrainOnionRingDefinitions.ScreenRightEdgeX,
            }.Serialize());

        // The fire a bomb leaves: the middle of it, from which flames race away both ways along the floor.
        static string? FireCue(RidleyFireballCue cue) => cue switch
        {
            RidleyFireballCue.StopMoving => "stop",
            RidleyFireballCue.SpawnHorizontalAfterburns => "flames",
            RidleyFireballCue.Delete => "end",
            _ => throw new InvalidDataException($"The fire a bomb of Mother Brain's leaves raises {cue}, which this does not know."),
        };
        mother.Shot("bomb_flare", RoomEnemyProjectileKind.RidleyAfterburnCenter, (owner, shot, projectile) =>
        {
            shot.Scene = "res://game/bosses/ridley/ridley_flare.tscn";
            // The shot is written to a file named for it; its timeline has a name of its own.
            projectile.Timeline = owner.SpawnedTimeline("bomb_fire", RidleyFireballAnimations.Segments,
                RidleyFireballAnimations.StartingAt[RidleyFireballSegment.HorizontalCenter], FireCue);
            projectile.PictureOffset = EngineEnemy.NoOffset();
            projectile.MeetingTerrain = ProjectileTerrain.PassesThrough;
        });
        string flare = mother.ShotFile("bomb_flare");

        // Her bombs bounce along the floor; only the burst of one of Samus's bombs destroys one, and then it may
        // leave what her head would.
        mother.Shot("bomb", RoomEnemyProjectileKind.MotherBrainBomb, (_, shot, projectile) =>
        {
            shot.Scene = scenes + "mother_brain_bomb.tscn";
            projectile.Timeline = Effect("bomb", MotherBrainEffectSegment.Bomb, NoEffectCue);
            projectile.PictureOffset = EngineEnemy.NoOffset();
            projectile.MeetingTerrain = ProjectileTerrain.PassesThrough;
            projectile.MetByShot = ProjectileMetBy.Destroyed;
            if (Drops(RoomEnemyDefinitionCatalog.ById[EnemyDefinitionId.MotherBrainHead].Drops) is { } drops)
                projectile.Drops = drops;
        });
        mother.ProjectileData("bosses/mother_brain_bomb.json", new MotherBrainBombValues
            {
                // The old game gives each flame of the fire the harm of Ridley's fire in the room's area, which is hers.
                Flare = flare,
                FlameDamage = RidleyProjectileDamage.ForArea(SuperMetroid.Core.Progression.AreaId.Tourian),
                DustEffect = DustFile(DustExplosionAnimation.SmallDustCloud),
                ExplosionEffect = DustFile(DustExplosionAnimation.SmallExplosion),
                ExplosionSound = burstSound,
                Floor = MotherBrainBombBounceDefinitions.FloorY,
                RightWall = MotherBrainBombBounceDefinitions.RightWallX,
            }.Serialize());

        // The laser from her eye is a Space Pirate's, and hurts as much as she does.
        mother.Shot("laser", RoomEnemyProjectileKind.PirateMotherBrainLaser, (owner, shot, projectile) =>
        {
            PirateLaser(owner, shot, projectile);
            // The Godot Mother Brain sounds it herself.
            shot.Sound = null;
            shot.Speed = Pixels.FromWhole(SpacePirateMotionDefinitions.WalkingFastLaserStep);
        });

        // Her drool hangs from her mouth, lets go, falls and splashes; the sparks of the beam she gathers hang at
        // her head until they are spent.
        string hanging = Effect("drool", MotherBrainEffectSegment.Drool, HangingCue, rests: true);
        string splash = Effect("drool_splash", MotherBrainEffectSegment.DroolHitFloor, HangingCue);
        foreach ((string name, RoomEnemyProjectileKind kind) in new[]
                 {
                     ("drool", RoomEnemyProjectileKind.MotherBrainDrool), ("dying_drool", RoomEnemyProjectileKind.MotherBrainDyingDrool),
                 })
        {
            mother.Shot(name, kind, (_, shot, projectile) =>
            {
                shot.Scene = $"{scenes}mother_brain_{name}.tscn";
                projectile.Timeline = hanging;
                projectile.PictureOffset = EngineEnemy.NoOffset();
                projectile.MeetingTerrain = ProjectileTerrain.PassesThrough;
            });
        }

        mother.Shot("charge_particle", RoomEnemyProjectileKind.MotherBrainRainbowBeamCharging, (_, shot, projectile) =>
        {
            shot.Scene = scenes + "mother_brain_charge_particle.tscn";
            projectile.Timeline = Effect("charge_particle", MotherBrainEffectSegment.RainbowBeamCharging, HangingCue);
            projectile.PictureOffset = EngineEnemy.NoOffset();
            projectile.MeetingTerrain = ProjectileTerrain.PassesThrough;
        });
        foreach (string hangs in new[] { "bosses/mother_brain_drool.json", "bosses/mother_brain_dying_drool.json", "bosses/mother_brain_charge_particle.json" })
        {
            mother.ProjectileData(hangs, new MotherBrainDroolValues
                {
                    Floor = MotherBrainFightDefinitions.DroolFloorY,
                    ReleaseDrop = MotherBrainFightDefinitions.DroolReleaseDrop,
                    SplashRise = MotherBrainFightDefinitions.DroolSplashRise,
                    SplashTimeline = splash,
                }.Serialize());
        }

        // The beam from her hand: the glow at her hand and every piece of the beam lays down the next piece, three
        // times over, as its timeline goes.
        static string? HandBeamCue(MotherBrainHandBeamCue cue) => cue switch
        {
            MotherBrainHandBeamCue.SpawnNextBeam => "piece",
            MotherBrainHandBeamCue.Delete => "end",
            _ => throw new InvalidDataException($"The beam from Mother Brain's hand raises {cue}, which this does not know."),
        };
        string handBeam = mother.SpawnedTimeline("hand_beam", MotherBrainHandBeamAnimations.Segments,
            MotherBrainHandBeamAnimations.StartingAt[MotherBrainHandBeamSegment.Stage], HandBeamCue);
        foreach ((string name, RoomEnemyProjectileKind kind) in new[]
                 {
                     ("hand_beam_charge", RoomEnemyProjectileKind.MotherBrainHandBeamCharging), ("hand_beam", RoomEnemyProjectileKind.MotherBrainHandBeamFired),
                 })
        {
            mother.Shot(name, kind, (_, shot, projectile) =>
            {
                shot.Speed = EngineNames.Distance(MotherBrainHandBeamDefinitions.Speed);
                shot.Scene = scenes + "mother_brain_hand_beam.tscn";
                projectile.Timeline = handBeam;
                projectile.PictureOffset = EngineEnemy.NoOffset();
                projectile.MeetingTerrain = ProjectileTerrain.PassesThrough;
            });
        }

        // ---- What her fight and her death do to her room ----
        const string fakeDeath = AssetFamilyNames.RoomObjectMotherBrainFakeDeathVisualDirectoryName;
        static (string Frame, RoomBlockShape Shape) Drawn(RoomObjectDraw draw) => draw switch
        {
            RoomObjectFrameDraw<MotherBrainFakeDeathDraw> change => (
                MotherBrainFakeDeathDrawKeys.Written.Of(change.Frame), MotherBrainFakeDeathObjectDrawDefinitions.Shapes[change.Frame]),
            RoomObjectFrameDraw<MotherBrainFakeDeathDraws.MuralRowDraw> row => (
                $"mural-row-{row.Frame.Row + 1}",
                row.Frame.Shape == MotherBrainMuralRowShape.Border
                    ? MotherBrainFakeDeathObjectDrawDefinitions.MuralBorderRow
                    : MotherBrainFakeDeathObjectDrawDefinitions.MuralInteriorRow),
            _ => throw new InvalidDataException("Mother Brain's room is changed by something that is not one of her own frames."),
        };
        string Change(string name, RoomObjectSpawnRequest<MotherBrainRoomMutation> change)
        {
            TerrainChangeAt(states, name, change.Block, MotherBrainRoomMutationDefinitions.Changes[change.RoomObject], fakeDeath, Drawn, leaves: name);
            return name;
        }

        var sealedWall = new List<string>();
        for (int wall = 0; wall < MotherBrainFightDefinitions.SealedWall.Count; wall++)
            sealedWall.Add(Change($"sealed_wall_{wall + 1}", MotherBrainFightDefinitions.SealedWall[wall]));
        string ceiling = Change("ceiling_clear", MotherBrainTubeCollapseDefinitions.CeilingBlock);
        var mural = new List<string>();
        foreach (MotherBrainMuralRow row in MotherBrainMuralRow.All)
        {
            string name = $"mural_row_{mural.Count + 1}";
            TerrainChangeAt(states, name, row.Block, row.Reveal, fakeDeath, Drawn, leaves: name);
            mural.Add(name);
        }

        string escapeDoor = Change("escape_door", new(MotherBrainDeathDefinitions.EscapeDoorBlock, MotherBrainRoomMutation.EscapeDoor));

        WriteObjectiveBarriers(states);

        // The pipes of her tank, which fall in turn: those that stand about it are the old game's falling pieces, and
        // those that hang above it the old game's thrown things.
        EngineSheetPictures tubes = _sheets.Cut(_tree, family, $"{folder}/tubes",
            _sheets.EnemySheet(EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.MotherBrainTubes)));
        string Piece(MotherBrainTubePiece piece)
        {
            string path = $"{folder}/tube_{EngineSheets.FileName(piece.ToString())}.json";
            TimelineData timeline = EngineTimelines.Of(MotherBrainTubeAnimations.Segments, MotherBrainTubeAnimations.StartingAt[piece],
                frame => tubes.Of(EnemySheetDefinitions.FrameName(frame)), static (NoAnimationCue _) => null);
            timeline.Offset = new() { X = tubes.OffsetX, Y = tubes.OffsetY };
            _tree.WriteData(path, timeline.Serialize());
            return path;
        }

        var drops = new List<TubeDropData>();
        for (int index = 0; index < MotherBrainTubeCollapseDefinitions.Drops.Count; index++)
        {
            MotherBrainTubeDrop drop = MotherBrainTubeCollapseDefinitions.Drops[index];
            var listed = new TubeDropData
            {
                Patch = Change($"tube_gone_{index + 1}", drop.Clears),
                Wait = drop is MotherBrainFollowedTubeDrop followed ? followed.WaitAfterUpdates : 0,
            };
            switch (drop)
            {
                case MotherBrainTopTubeDrop top:
                {
                    // A pipe from the top is one of her shots: it falls itself through everything to its floor, ends
                    // there in smoke that holds a place, and its touch knocks Samus back for the damage its kind gives.
                    string name = $"tube_{EngineSheets.FileName(top.Segment.ToString())}";
                    string timeline = mother.SpawnedTimeline(name, MotherBrainTopTubeAnimations.Segments,
                        MotherBrainTopTubeAnimations.StartingAt[top.Segment], static (NoAnimationCue _) => null);
                    mother.Shot(name, top.Kind, (_, shot, projectile) =>
                    {
                        shot.Scene = "res://game/bosses/mother_brain/mother_brain_ceiling_pipe.tscn";
                        projectile.Timeline = timeline;
                        projectile.PictureOffset = EngineEnemy.NoOffset();
                        projectile.MeetingTerrain = ProjectileTerrain.PassesThrough;
                        projectile.EndingEffect = DustFile(DustExplosionAnimation.Smoke);
                        projectile.EndingEffectHoldsPlace = true;
                        projectile.EndingEffectStaysWithin = EnemyView.Extent;
                    });
                    listed.Shot = name;
                    (listed.X, listed.Y) = (top.Start.X, top.Start.Y);
                    break;
                }

                case MotherBrainBottomTubeDrop bottom:
                    Fallen(listed, bottom.Piece);
                    break;
                case MotherBrainMainTubeDrop:
                    Fallen(listed, MotherBrainTubePiece.Main);
                    listed.Main = true;
                    break;
                default:
                    throw new InvalidDataException("A pipe of Mother Brain's tank falls in a way this does not know.");
            }

            drops.Add(listed);
        }

        mother.ProjectileData("bosses/mother_brain_ceiling_pipe.json", new MotherBrainCeilingPipeValues
            {
                Gravity = EngineNames.Number(MotherBrainTubeCollapseDefinitions.TubeGravity),
                Floor = MotherBrainTubeCollapseDefinitions.CeilingTubeFloorY,
            }.Serialize());

        void Fallen(TubeDropData listed, MotherBrainTubePiece piece)
        {
            Position16<RoomPixels> at = MotherBrainFallingTubePopulationDefinitions.Positions[piece];
            MotherBrainFallingTubeDefinition body = MotherBrainFallingTubePopulationDefinitions.Bodies[piece];
            listed.Effect = Piece(piece);
            (listed.X, listed.Y) = (at.X, at.Y);
            listed.Floor = body.Floor;

            // A pipe that falls as one of her enemies is solid to Samus as it falls, by its radius.
            (listed.HalfWidth, listed.HalfHeight) = (body.Radius.X, body.Radius.Y);
            if (body.FallWaitUpdates is { } wait)
                listed.Delay = wait;
        }

        static List<Point> Places(IEnumerable<Position16<RoomPixels>> places) =>
            EngineNames.List(places.Select(place => new Point { X = place.X, Y = place.Y }));
        static List<Point> Offsets(IEnumerable<Offset16<RoomPixels>> places) =>
            EngineNames.List(places.Select(place => new Point { X = place.X, Y = place.Y }));
        static List<EdgesData> Rects(IReadOnlyList<EnemyHitboxRectangle> rects) => EngineNames.List(rects.Select(rect => new EdgesData
        {
            Left = rect.Left, Top = rect.Top, Right = rect.Right, Bottom = rect.Bottom,
        }));

        EnemyCollisionHitbox brain = MotherBrainCollisionDefinitions.BrainHitboxes.Single();
        mother.BodyColliders("Body")
            // Her brain's hurtbox, written as a shot meets the old box: a pixel more at its left and top.
            .Collider("Brain", brain.Left - 1, brain.Top - 1, brain.Right - brain.Left + 1, brain.Bottom - brain.Top + 1)
            .With(v => v.FirstPhaseHealth = MotherBrainFightDefinitions.FirstPhaseHealth)
            .With(v => v.SecondPhaseHealth = MotherBrainFightDefinitions.SecondPhaseHealth)
            .With(v => v.ThirdPhaseHealth = MotherBrainFightDefinitions.ThirdPhaseHealth)
            .With(v => v.FullStrengthHealth = MotherBrainFightDefinitions.FullStrengthHealth)
            .With(v => v.HurtSound = EngineNames.Sound(EnemySound.ShotMotherBrain))
            .With(v => v.ExplosionSound = explosionSound)
            .With(v => v.DustEffect = DustFile(DustExplosionAnimation.SmallDustCloud))
            .With(v => v.BigDustEffect = DustFile(DustExplosionAnimation.ShortBigDustCloud))
            .With(v => v.ExplosionEffect = DustFile(DustExplosionAnimation.SmallExplosion))
            .With(v => v.SmokeEffect = DustFile(DustExplosionAnimation.Smoke))
            .With(v => v.BigExplosionEffect = DustFile(DustExplosionAnimation.BigExplosion))
            .With(v => v.FakeDeathGreyStepUpdates = MotherBrainWaitDefinitions.FakeDeathGreyStepUpdates)
            .With(v => v.FromGreyStepUpdates = MotherBrainWaitDefinitions.FromGreyStepUpdates)
            .With(v => v.DrainedGreyStepUpdates = MotherBrainFightDefinitions.GreyStepUpdates)
            .With(v => v.AscentDustSound = EngineNames.Sound(MotherBrainSoundDefinitions.AscentDust))
            .With(v => v.FootstepSound = EngineNames.Sound(RoomSound.MotherBrainFootstep))
            .With(v => v.HandBeamSound = EngineNames.Sound(MotherBrainSoundDefinitions.HandBeam))
            .With(v => v.LaserSound = EngineNames.Sound(EnemySoundEffectDefinitions.PirateMotherBrainLaserSound))
            .With(v => v.ChargeSound = EngineNames.Sound(MotherBrainSoundDefinitions.RainbowBeamCharge))
            .With(v => v.ChargeStopSound = EngineNames.SoundOrStop(EnemySoundStop.Any))
            .With(v => v.RainbowBeamSound = EngineNames.Sound(MotherBrainSoundDefinitions.StartRainbowDrain))
            .With(v => v.RainbowBeamStopSound = EngineNames.SoundOrStop(MotherBrainSoundDefinitions.StopRainbowDrain))
            .With(v => v.AttackCrySound = EngineNames.Sound(MotherBrainSoundDefinitions.AttackCry))
            .With(v => v.SmallBreathEffect = Effect("breath_small", MotherBrainEffectSegment.PurpleBreathSmall, BreathCue))
            .With(v => v.BigBreathEffect = Effect("breath_big", MotherBrainEffectSegment.PurpleBreathBig, BreathCue))
            .With(v => v.SamusStandsEnergy = MotherBrainLateFightDefinitions.SamusStandsInBeamHealth)
            .With(v => v.FinishOffEnergy = MotherBrainLateFightDefinitions.FinishOffSamusHealth)
            .With(v => v.CorpseDustEffect = DustFile(DustExplosionAnimation.CorpseDustCloud))
            // The dust of her rotting corpse joins only a queue holding at most two.
            .With(v => v.CorpseDustSound = EngineNames.Sound(EnemySound.LiquidDamage, SoundRequestPriority.Low))
            .With(v => v.DoorFragmentEffect = Effect("door_fragment", MotherBrainEffectSegment.EscapeDoorParticle, NoEffectCue))
            .With(v => v.Shapes = shapes)
            .With(v => v.Contacts = new(StringComparer.Ordinal)
            {
                ["body"] = Rects(MotherBrainContactHitboxDefinitions.Parts[MotherBrainContactPart.Body]),
                ["brain"] = Rects(MotherBrainContactHitboxDefinitions.Parts[MotherBrainContactPart.Brain]),
                ["neck"] = Rects(MotherBrainContactHitboxDefinitions.Parts[MotherBrainContactPart.Neck]),
            })
            .With(v => v.TubeDrops = drops)
            .With(v => v.FakeDeathExplosions = Places(MotherBrainTubeCollapseDefinitions.FakeDeathExplosionPositions))
            .With(v => v.AscentDust = Places(MotherBrainAscentDustDefinitions.DustPositions))
            .With(v => v.SealedWallDust = Places(MotherBrainFightDefinitions.SealedWallDust))
            .With(v => v.SealedWallPatches = sealedWall)
            .With(v => v.MuralPatches = mural)
            .With(v => v.CeilingPatch = ceiling)
            .With(v => v.RainbowExplosions = Offsets(MotherBrainBeamDefinitions.ExplosionOffsets))
            .With(v => v.DeathExplosions = EngineNames.List(MotherBrainDeathExplosionDefinitions.Groups.Select(group => Offsets(group.Mixed))))
            .With(v => v.EscapeDoorDust = Places(MotherBrainDeathDefinitions.EscapeDoorDustPositions))
            .With(v => v.EscapeDoorFragments = EngineNames.List(MotherBrainDoorFragmentDefinitions.Fragments.Select(piece => new DoorFragmentData
            {
                Down = piece.Offset.Y,
                Rise = EngineNames.Distance(piece.Velocity.Y),
            })))
            // The way out opens at the terrain's own turn of the update she blows it up on, after Samus's move: the
            // cartridge's escape door is a room object her step asks for.
            .With(v => v.EscapeDoorChange = new() { Steps = [new() { Patch = escapeDoor }] })

            // Her room's acid: up as her body is set up, and drained as her false death starts the room's flash. Her
            // fight gives it where to go, how fast and after how long; her room's own effect only has it at rest.
            .With(v => v.Liquid = new()
            {
                Rise = AcidMotion(MotherBrainRoomFxDefinitions.AcidRises),
                Drain = AcidMotion(MotherBrainRoomFxDefinitions.AcidDrains),
            })

            // Her room's flash as her false death starts: its colours at each image, each shown so many updates and over
            // again, until her brain lands and the room keeps its steady grey. The changes are of her room's own pictures.
            .With(v => v.RoomFlash = new()
            {
                Images = EngineNames.List(MotherBrainRoomFlashImage.All.Select(
                    image => ShadeChange(MotherBrainShades.Flash(image).Key, RoomPlacesOf(EnemyDefinitionId.MotherBrainBody)))),
                ImageUpdates = MotherBrainRoomFlashDefinitions.FlashImageTicks,
                Grey = ShadeChange(MotherBrainShades.FinalRoom.Key, RoomPlacesOf(EnemyDefinitionId.MotherBrainBody)),
            })

            // Her room's lights: out as the giant Metroid is struck its last, and each step of their coming back,
            // the last of which stays. The changes are of her room's own pictures, its blocks and what lies behind.
            .With(v => v.RoomLights = new()
            {
                Out = ShadeChange(MotherBrainShades.LightsOut.Key, RoomPlacesOf(EnemyDefinitionId.MotherBrainBody)),
                Back = EngineNames.List(MotherBrainFadeDefinitions.RecoveryLights.Images.Select(
                    image => ShadeChange(MotherBrainShades.Fade(image).Key, RoomPlacesOf(EnemyDefinitionId.MotherBrainBody)))),
            })
            .Write();
    }

    /// <summary>
    /// Mother Brain's colours as her fight changes them, each a change of the colours of her pictures: those of her
    /// brain and neck, under <paramref name="folder"/>'s "head", and those of her body, under its "body", whose
    /// pictures are her body drawn as the room's background with the legs the cartridge draws as sprites over it.
    /// Each shade the cartridge loads into the rows of her sprites alone changes only what the sprites' sheets draw;
    /// one it loads into her body as well changes what her body's sheet draws too. Each writes every colour it sets,
    /// even as pictured, as her fight lays them one over another.
    /// </summary>
    /// <exception cref="InvalidDataException">A shade changes a colour of one region of her body, whose pictures have no map of regions.</exception>
    private MotherBrainColoursData MotherBrainColours(string folder, string headSheet)
    {
        const string sprites = AssetFamilyNames.EnemySheetDirectoryName, bodyLayer = AssetFamilyNames.BossBodySheetDirectoryName;
        string head = $"{folder}/head", body = $"{folder}/body";
        IReadOnlyList<(string Family, string Sheet)> headSheets = [(sprites, headSheet)],
            bodySprites = [(sprites, _sheets.EnemySheet(EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.MotherBrainBody)))],
            bodySheets = [.. bodySprites, (bodyLayer, _sheets.SheetNamed(bodyLayer, "BossBody.MotherBrain"))];
        // Her body's pictures lay its sprites and the room's layer it is drawn in together; a shade the old game shows in
        // the sprites' colours alone leaves the layer's as they are.
        var ofSprites = new Dictionary<string, (IReadOnlyList<(string Family, string Sheet)> Laid, IReadOnlyList<(string Family, string Sheet)> Shaded)>(StringComparer.Ordinal)
        {
            [head] = (headSheets, headSheets),
            [body] = (bodySheets, bodySprites),
        };
        var ofAll = new Dictionary<string, (IReadOnlyList<(string Family, string Sheet)> Laid, IReadOnlyList<(string Family, string Sheet)> Shaded)>(StringComparer.Ordinal)
        {
            [head] = (headSheets, headSheets),
            [body] = (bodySheets, bodySheets),
        };

        ColourChangeData Colours(SuperMetroid.Core.Assets.PictureShade shade,
            IReadOnlyDictionary<string, (IReadOnlyList<(string Family, string Sheet)> Laid, IReadOnlyList<(string Family, string Sheet)> Shaded)> places) =>
            LaidTogetherShadeChange(shade.Key, places, keepsUnchanged: true);

        List<ColourChangeData> Fade(MotherBrainFade fade,
            IReadOnlyDictionary<string, (IReadOnlyList<(string Family, string Sheet)> Laid, IReadOnlyList<(string Family, string Sheet)> Shaded)> places) =>
            EngineNames.List(fade.Images.Select(image => Colours(MotherBrainShades.Fade(image), places)));

        return new MotherBrainColoursData
        {
            PhaseTwo = Colours(MotherBrainShades.PhaseTwo, ofSprites),
            FakeDeathToGrey = Fade(MotherBrainFadeDefinitions.FakeDeathToGrey, ofSprites),
            FakeDeathFromGrey = Fade(MotherBrainFadeDefinitions.FakeDeathFromGrey, ofSprites),
            Rainbow = EngineNames.List(MotherBrainRainbowImage.All.Select(image => Colours(MotherBrainShades.Rainbow(image), ofAll))),
            DrainedRainbow = MotherBrainRainbowImage.Drained.Step,
            Restored = Colours(MotherBrainShades.Restored, ofAll),
            ToGrey = Fade(MotherBrainFadeDefinitions.DrainToGrey, ofAll),
            FromGrey = Fade(MotherBrainFadeDefinitions.RevivalFromGrey, ofAll),
            Health = EngineNames.List(MotherBrainHealthBandDefinitions.HighestFirst.Select(band => new MotherBrainHealthColoursData
            {
                Least = band.MinimumHealth,
                Colours = Colours(MotherBrainShades.Health(band), ofAll),
            })),
            Death = Fade(MotherBrainFadeDefinitions.DeathBody, ofAll),
            Corpse = Fade(MotherBrainFadeDefinitions.CorpseFade, ofSprites),
        };
    }

    /// <summary>
    /// Gives every step of one of the timelines of Mother Brain's body that shows a picture the cue that puts the
    /// rectangles of her body where that picture has them, ahead of the step's other cues.
    /// </summary>
    private static TimelineData WithShapeCues(TimelineData timeline)
    {
        foreach (TimelineStepData step in timeline.Steps)
        {
            string picture = step.Picture ?? "";
            if (picture.Length == 0)
                continue;
            string name = picture[(picture.LastIndexOf('/') + 1)..picture.LastIndexOf('.')];
            step.Cues = Prepended("shape:" + name, step.Cues);
        }

        return timeline;
    }

    /// <summary>Writes the giant Metroid that comes to Samus's aid against Mother Brain.</summary>
    private void WriteMotherBrainBaby()
    {
        var baby = Enemy<MotherBrainBabyValues>("bosses/mother_brain_baby.json", EnemyDefinitionId.BabyMetroidCutscene);
        string Picture(BabyMetroidFrame frame) => baby.Picture(BabyMetroidVisualDefinitions.ShownFrames.Of(frame));
        foreach ((MotherBrainBabySegment segment, Animation<MotherBrainBabySegment> animation) in MotherBrainBabyAnimations.StartingAt)
        {
            baby.Timeline(EngineSheets.FileName(segment.ToString()),
                EngineTimelines.Of(MotherBrainBabyAnimations.Segments, animation, Picture, static (NoAnimationCue _) => null));
        }

        // It is as big, for what Mother Brain's rings and Samus meet, as the old one's own measure of it.
        int across = BabyMetroidCutsceneState.XHitboxRadius, down = BabyMetroidCutsceneState.YHitboxRadius;
        baby.Collider("Body", -across, -down, across * 2, down * 2)
            .Collider("Hurtbox", -across, -down, across * 2, down * 2)
            .With(v => v.CrySound = EngineNames.Sound(BabyMetroidSoundDefinitions.DrainCry))
            .With(v => v.RemorseCrySound = EngineNames.Sound(BabyMetroidSoundDefinitions.RemorseCry))
            .With(v => v.DeathSound = EngineNames.Sound(RoomSound.BabyMetroidDeath))
            .With(v => v.HealSound = EngineNames.Sound(RoomSound.IncrementalEnergy))
            .With(v => v.ExplosionSound = EngineNames.Sound(MotherBrainSoundDefinitions.Explosion))
            .With(v => v.DustEffect = DustFile(DustExplosionAnimation.SmallDustCloud))
            .With(v => v.ExplosionEffect = DustFile(DustExplosionAnimation.SmallExplosion))
            .With(v => v.ShieldingHealth = BabyMetroidCutsceneDefinitions.ArrivalHealth)
            // Its colours as it arrives, and each step of its fade to black over them, each setting every colour it
            // sets, even as pictured, as the fade is laid over the arrival's.
            .With(v => v.Colours = new()
            {
                Arrived = ShadeChange(MotherBrainShades.BabyArrives.Key, AssetFamilyNames.EnemySheetDirectoryName, baby.Places, keepsUnchanged: true),
                Fade = EngineNames.List(MotherBrainFadeDefinitions.BabyFade.Images.Select(image => ShadeChange(
                    MotherBrainShades.Fade(image).Key, AssetFamilyNames.EnemySheetDirectoryName, baby.Places, keepsUnchanged: true))),
            })
            .Write();
    }
}
