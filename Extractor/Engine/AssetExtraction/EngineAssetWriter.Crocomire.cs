using SuperMetroid.AssetExtraction.Bosses;
using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.Core.Audio;
using SuperMetroid.Core.Bosses.Crocomire;
using SuperMetroid.Core.Bosses.Crocomire.Artwork;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Enemies.EffectActors;
using SuperMetroid.Core.Enemies.Projectiles;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Rooms.Scrolling;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>Crocomire: its body and tongue, its fire, the bridge and walls of its room, and its long death.</summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>Writes Crocomire and the patches of its room.</summary>
    private void WriteCrocomire()
    {
        const string file = "bosses/crocomire.json", folder = "bosses/crocomire";
        const string pieceScene = "res://game/bosses/crocomire/crocomire_spike_piece.tscn";
        const string bridgeWall = "bridge_wall", skeletonWall = "skeleton_wall", wallBreaking = "spike_wall_breaking", breakThrough = "break_through_bridge";

        // A frame of it is the old game's sprites with the frame of its body of the same name, the body over the sprites
        // but under those drawn in front of every tile, as its arm is. Its skeleton draws its arm in the arm's own row,
        // whose colours are its bones' (#3752); the rest of its sprites lie in no region that shade changes.
        EngineSheetPictures pictures = _sheets.CutWithBossBody(_tree, folder, "Crocomire", CrocomireShades.SkeletonArm.Key,
            _sheets.EnemySheet(EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.Crocomire)),
            _sheets.EnemySheet(EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.CrocomireTongue)));
        var crocomire = new EngineEnemy<CrocomireValues>(_tree, _sheets, file, EnemyDefinitionId.Crocomire, pictures, EngineEnemy.NoPlaces);
        // What a shot that does it no harm leaves is its own class's, part by part.
        crocomire.Data.Dud = null;

        // What it does to its room. The Godot project's room asks for the bridge's crumbling and collapse and the
        // opened spike wall by name; the walls that hold Samus in while it dies are named by its data.
        List<(RoomDefinition Room, RoomStateSettings State)> states = StatesHolding(EnemyDefinitionId.Crocomire);
        void Patch(string name, params ReadOnlySpan<(Position16<RoomBlocks> Block, CrocomireArenaMutation Change)> changes)
        {
            Position16<RoomBlocks> origin = changes[0].Block;
            var cells = new List<EngineLayouts.PatchCell>();
            foreach ((Position16<RoomBlocks> block, CrocomireArenaMutation change) in changes)
            {
                foreach (EngineLayouts.PatchCell cell in Layouts.PatchCells(AssetFamilyNames.RoomObjectCrocomireVisualDirectoryName,
                             (CrocomireArenaDrawKeys.Written.Of(change), CrocomireArenaDraws.Family.Shape(change))))
                {
                    cells.Add(cell with { Across = cell.Across + block.X - origin.X, Down = cell.Down + block.Y - origin.Y });
                }
            }

            foreach ((RoomDefinition room, RoomStateSettings state) in states)
                Layouts.Patch(room, state, name, origin, cells);
        }

        IReadOnlyList<CrocomireBridgeApproachStage> approach = CrocomireBridgeCollapseDefinitions.ApproachStages;
        if (approach[0].CrumblingBlocks.Count != 0)
            throw new InvalidDataException("Crocomire's first step onto the bridge crumbles a block, which the Godot Crocomire's first stage does not.");
        for (int stage = 1; stage < approach.Count; stage++)
            Patch($"bridge_crumbles_{stage}", [.. approach[stage].CrumblingBlocks.Select(block => (block, CrocomireArenaMutation.CrumbleBridgeBlock))]);
        Patch("bridge_collapsed", (CrocomireArenaDefinitions.BridgeFirstBlock, CrocomireArenaMutation.ClearBridge));
        Patch(bridgeWall, (CrocomireArenaDefinitions.BridgeWallBlock, CrocomireArenaMutation.CreateInvisibleWall));
        Patch(skeletonWall, (CrocomireArenaDefinitions.SkeletonWallBlock, CrocomireArenaMutation.CreateInvisibleWall));
        // As its skeleton breaks through, the wall of the fight is cleared and the one before the spike wall raised.
        Patch(wallBreaking, (CrocomireArenaDefinitions.FightWallBlock, CrocomireArenaMutation.ClearInvisibleWall),
            (CrocomireArenaDefinitions.SpikeWallBlock, CrocomireArenaMutation.CreateInvisibleWall));
        Patch(breakThrough, (CrocomireArenaDefinitions.BreakThroughBridgeBlock, CrocomireArenaMutation.ClearBridge));
        Patch("spike_wall_open", (CrocomireArenaDefinitions.FightWallBlock, CrocomireArenaMutation.ClearInvisibleWall),
            (CrocomireArenaDefinitions.SpikeWallBlock, CrocomireArenaMutation.ClearInvisibleWall));

        // Its timelines, each named as the old animation is.
        static string? BodyCue(CrocomireBodyCue cue) => cue switch
        {
            CrocomireBodyCue.Step step => $"step:{step.Move.HorizontalPixels}:" + step.Move.Condition switch
            {
                CrocomireStepCondition.Always => "always",
                CrocomireStepCondition.UnlessHitPending => "unless_hit",
                CrocomireStepCondition.WhileOnScreen => "on_screen",
                var condition => throw new InvalidDataException($"Crocomire steps {condition}, which this does not know."),
            } + (step.Move.RaisesFootDust ? ":dust" : ""),
            CrocomireBodyCue.Dust dust => $"dust:{dust.Offset}",
            CrocomireBodyCue.Signal { Kind: CrocomireBodyCueKind.FightAi } => "fight",
            CrocomireBodyCue.Signal { Kind: CrocomireBodyCueKind.MaybeStartProjectileAttack } => "maybe_projectile",
            CrocomireBodyCue.Signal { Kind: CrocomireBodyCueKind.Cry } => EngineNames.SoundCue(CrocomireSoundDefinitions.Cry),
            CrocomireBodyCue.Signal { Kind: CrocomireBodyCueKind.BigExplosionSound } => EngineNames.SoundCue(CrocomireSoundDefinitions.BigExplosion),
            CrocomireBodyCue.Signal { Kind: CrocomireBodyCueKind.SkeletonCollapseSound } => EngineNames.SoundCue(CrocomireSoundDefinitions.SkeletonCollapse),
            CrocomireBodyCue.Signal { Kind: CrocomireBodyCueKind.ShakeScreen } => "shake",
            CrocomireBodyCue.Signal { Kind: CrocomireBodyCueKind.StepTowardSpikeWall } => "toward_spike_wall",
            CrocomireBodyCue.Signal { Kind: CrocomireBodyCueKind.SkeletonCollapsed } => "skeleton_collapsed",
            _ => throw new InvalidDataException($"Crocomire's animation raises {cue}, which this does not know."),
        };
        Dictionary<string, CrocomirePoseData> poses = CrocomirePoses();
        foreach ((CrocomireBodyAnimation animation, SuperMetroid.Core.Animation.Animation<CrocomireBodySegment> played) in CrocomireBodyAnimations.StartingAt)
        {
            TimelineData timeline = EngineEnemy.WithPoseCues(EngineTimelines.Of(CrocomireBodyAnimations.Segments, played, crocomire.Picture, BodyCue));
            foreach (TimelineStepData step in timeline.Steps)
            {
                string? pose = step.Cues?.FirstOrDefault(cue => cue.StartsWith(EngineEnemy.PoseCue, StringComparison.Ordinal));
                if (pose is not null && !poses.ContainsKey(pose[EngineEnemy.PoseCue.Length..]))
                    throw new InvalidDataException($"Crocomire's animation {animation} shows a frame the old game gives no hitboxes: {pose}.");
            }

            crocomire.Timeline(EngineSheets.FileName(animation.ToString()), timeline);
        }

        crocomire.Timeline("tongue", CrocomireAnimations.TongueSegments, CrocomireAnimations.TongueStartingWith(CrocomireTongueSegment.Fight))
            .Timeline("tongue_melting", CrocomireAnimations.TongueSegments, CrocomireAnimations.TongueStartingWith(CrocomireTongueSegment.Melting));

        // What it does in the acid, a thing at a time, from the old course of its death.
        var acid = new List<string>();
        int waited = 0;
        string body = EngineSheets.FileName(CrocomireBodyInAcid.Whole.ToString());
        CrocomireMeltingIllustration pass = CrocomireMeltingIllustration.Flesh;
        void Flush()
        {
            if (waited > 0)
                acid.Add($"wait:{waited}");
            waited = 0;
        }

        void Shows(CrocomireBodyInAcid shown)
        {
            string name = EngineSheets.FileName(shown.ToString());
            if (name == body)
                return;
            Flush();
            acid.Add("body:" + name);
            body = name;
        }

        void Does(string what)
        {
            Flush();
            acid.Add(what);
        }

        bool inAcid = false, carriedOff = false;
        foreach (CrocomireDeathStage stage in CrocomireDeathStageDefinitions.Stages)
        {
            if (stage is CrocomireDeathStage.Fighting)
                continue;
            if (stage is CrocomireDeathStage.FlowDownRiver)
            {
                carriedOff = true;
                break;
            }

            inAcid = true;
            switch (stage)
            {
                case CrocomireDeathStage.SinkThroughBridge:
                    Does("sink");
                    break;
                case CrocomireDeathStage.Sink sink:
                    Shows(sink.Body);
                    Does("sink");
                    break;
                case CrocomireDeathStage.SubmergedPause pause:
                    Shows(pause.Body);
                    Does("pause");
                    break;
                case CrocomireDeathStage.Rise rise:
                    Shows(rise.Body);
                    Does("rise");
                    break;
                case CrocomireDeathStage.ShowMeltImage image:
                    pass = image.Picture;
                    waited++;
                    break;
                case CrocomireDeathStage.BeginMeltPass or CrocomireDeathStage.PauseOneUpdate or CrocomireDeathStage.ClearMeltImage:
                    waited++;
                    break;
                case CrocomireDeathStage.ShowMeltBands:
                    // One band an update, and done on the update after the last.
                    waited += CrocomireMelting.BandRound(pass) + 1;
                    break;
                case CrocomireDeathStage.StartDissolve dissolve:
                    Does("sound:" + EngineNames.SoundOrStop(dissolve.Cry));
                    waited++;
                    break;
                case CrocomireDeathStage.Dissolve:
                    Does($"melt:{CrocomireMeltingDefinitions.ShakeOffset}:{CrocomireMeltingDefinitions.ShakeHalfPeriod}");
                    break;
                case CrocomireDeathStage.FinalSink:
                    Does("sink");
                    break;
                default:
                    throw new InvalidDataException($"Crocomire's death goes through {stage} in the acid, which this does not know.");
            }
        }

        Flush();
        if (!inAcid || !carriedOff)
            throw new InvalidDataException("Crocomire's death never sinks into the acid, or is never carried off down the river.");

        static List<CrocomireMeltLookData> MeltLooks(params ReadOnlySpan<(int FromY, CrocomireBodyAnimation Shown)> looks)
        {
            var listed = new List<CrocomireMeltLookData>();
            foreach ((int fromY, CrocomireBodyAnimation shown) in looks)
                listed.Add(new CrocomireMeltLookData { FromY = fromY, Timeline = EngineSheets.FileName(shown.ToString()) });
            return listed;
        }

        // Its fire: aimed on a slant, gone on the first wall, and bursting in place and perhaps leaving something when shot.
        static string? ShotCue(CrocomireProjectileCue cue) => cue is CrocomireProjectileCue.SpawnDrops or CrocomireProjectileCue.Delete
            ? null
            : throw new InvalidDataException($"Something Crocomire launches raises {cue}, which this does not know.");
        IReadOnlyList<CrocomireSpikeWallPiece> wallPieces = CrocomireSpikeMotionDefinitions.Pieces;
        crocomire.Shot("fire", RoomEnemyProjectileKind.CrocomireProjectile, static (croc, shot, projectile) =>
            {
                shot.Speed = Pixels.FromWhole(CrocomireProjectileDefinitions.VolleySpeed);
                shot.Scene = "res://game/bosses/crocomire/crocomire_fire.tscn";
                // It shows the colours his fight loads into the projectiles' row (#3750).
                projectile.Timeline = croc.SpawnedTimeline("fire", CrocomireAnimations.ProjectileSegments,
                    CrocomireAnimations.ProjectileStartingWith(CrocomireProjectileSegment.Mouth), ShotCue, CrocomireShades.Projectiles.Key);
                projectile.PictureOffset = EngineEnemy.NoOffset();
                // It moves itself and meets terrain its own way, carrying on past a block on its first move.
                projectile.MeetingTerrain = ProjectileTerrain.PassesThrough;
                // Shot down, it bursts where it is, harming to the touch, and leaves its drop as the burst ends; on a
                // wall or on Samus it is gone without one.
                projectile.ShotTimeline = croc.SpawnedTimeline("fire_burst", CrocomireAnimations.ProjectileSegments,
                    CrocomireAnimations.ProjectileStartingWith(CrocomireProjectileSegment.Shot), ShotCue);
                if (Drops(croc.Definition.Drops) is { } drops)
                    projectile.Drops = drops;
            })
            .Shot("bridge_fragment", RoomEnemyProjectileKind.CrocomireBridgeCrumbling, static (croc, _, projectile) =>
            {
                projectile.Timeline = croc.SpawnedTimeline("bridge_fragment", CrocomireAnimations.ProjectileSegments,
                    CrocomireAnimations.ProjectileStartingWith(CrocomireProjectileSegment.BridgeFragment), ShotCue);
                projectile.PictureOffset = EngineEnemy.NoOffset();
                projectile.Motion = ProjectileMoves.Falling;
                projectile.Acceleration = EngineNames.Distance(CrocomireBridgeFragmentDefinitions.Gravity);
            })
            .Shot("spike_piece", RoomEnemyProjectileKind.CrocomireSpikeWallPieces, static (croc, shot, projectile) =>
            {
                shot.Scene = pieceScene;
                projectile.Timeline = croc.SpawnedTimeline("spike_piece", CrocomireAnimations.ProjectileSegments,
                    CrocomireAnimations.ProjectileStartingWith(CrocomireProjectileSegment.SpikeWallPiece), ShotCue);
                projectile.PictureOffset = EngineEnemy.NoOffset();
                // It moves itself and lands at a height of its own; a thing of no size harms nothing.
                projectile.MeetingTerrain = ProjectileTerrain.PassesThrough;
                projectile.DeliversHit = false;
            });

        if (CrocomireProjectileDefinitions.AuthoredGradients.Length + 1 != CrocomireProjectileDefinitions.VolleyShotCount)
            throw new InvalidDataException("Crocomire's volley is not its authored shots and one more.");
        // The room places it solid to Samus, by its definition's size, and the bridge's collapse leaves it solid by
        // less of its height. Her grapple's line takes hold of it, which makes it flash its definition's own count.
        crocomire.BodyColliders("Body", "Solid")
            .With(v => v.SinkingHalfHeight = CrocomireBridgeCollapseDefinitions.SinkingReachY)
            .With(v => v.LatchedFlashUpdates = crocomire.Definition.HurtFlashFrames)
            .With(v => v.WakeDistance = CrocomireFightDefinitions.WakeDistance)
            .With(v => v.SpikeWallChargeX = CrocomireFightDefinitions.SpikeWallChargeX)
            .With(v => v.BridgeApproachX = CrocomireBridgeCollapseDefinitions.ApproachStartX)
            .With(v => v.BridgeCollapseX = CrocomireBridgeCollapseDefinitions.CollapseStartX)
            .With(v => v.SunkenY = CrocomireBridgeCollapseDefinitions.SunkenY)
            .With(v => v.RisenY = CrocomireBridgeCollapseDefinitions.RisenY)
            .With(v => v.SubmergedPause = CrocomireBridgeCollapseDefinitions.SubmergedPauseUpdates)
            .With(v => v.MeltUpdates = CrocomireMeltUpdates())
            .With(v => v.AcidSoundUpdates = CrocomireBridgeCollapseDefinitions.AcidSoundInterval)
            .With(v => v.AcidSmokeUpdates = CrocomireBridgeCollapseDefinitions.AcidSmokeInterval)
            .With(v => v.AcidSmokeDepth = CrocomireBridgeCollapseDefinitions.AcidSmokeDepth)
            .With(v => v.WallApproachX = CrocomireSkeletonDefinitions.WallApproachX)
            .With(v => v.SpikedWallUpdates = CrocomireSkeletonDefinitions.SpikedWallUpdates)
            .With(v => v.FallDelay = CrocomireSkeletonDefinitions.FallDelay)
            .With(v => v.DeathDrops = CrocomireSkeletonDefinitions.DropCount)
            // Where it keeps Samus in the view, by the way she faces: the boss's place through its fight, the right
            // edge's as its skeleton breaks out.
            .With(v => v.SamusInViewFacingRight = HorizontalCameraTargets.Offset(CameraDistanceMode.BossTracking, HorizontalDirection.Right))
            .With(v => v.SamusInViewFacingLeft = HorizontalCameraTargets.Offset(CameraDistanceMode.BossTracking, HorizontalDirection.Left))
            .With(v => v.SamusInViewAtBreakOut = HorizontalCameraTargets.Offset(CameraDistanceMode.RightEdge, HorizontalDirection.Right))
            .With(v => v.StepBackScreenReach = CrocomireFightDefinitions.StepBackScreenReach)
            .With(v => v.MouthShotScreenReach = CrocomireFightDefinitions.MouthShotScreenReach)
            .With(v => v.MouthShotHold = CrocomireFightDefinitions.MouthShotReactionHoldFrames)
            .With(v => v.MouthShotFlash = CrocomireFightDefinitions.MouthShotFlash)
            .With(v => v.PowerBombFlash = CrocomireFightDefinitions.PowerBombFlash)
            .With(v => v.ChargedBeamSteps = CrocomireFightDefinitions.ChargedBeamSteps)
            .With(v => v.MissileSteps = CrocomireFightDefinitions.MissileSteps)
            .With(v => v.SuperMissileSteps = CrocomireFightDefinitions.SuperMissileSteps)
            .With(v => v.PowerBombSteps = CrocomireFightDefinitions.PowerBombSteps)
            .With(v => v.ClawPush = CrocomireFightDefinitions.ClawPush)
            .With(v => v.TongueAcross = CrocomireFightDefinitions.TongueBodyXOffset)
            .With(v => v.DustEffect = DustFile(DustExplosionAnimation.BigDustCloud))
            .With(v => v.AcidSmokeEffect = EffectFile(RoomEffectActorKind.BigDustCloud))
            .With(v => v.DudEffect = DustFile(DustExplosionAnimation.DudShotTinyExplosion))
            .With(v => v.BigDudEffect = DustFile(DustExplosionAnimation.BigExplosion))
            .With(v => v.SpitSound = EngineNames.Sound(CrocomireSoundDefinitions.ProjectileSpit))
            .With(v => v.ShakeSound = EngineNames.Sound(CrocomireSoundDefinitions.ScreenShake))
            .With(v => v.BridgeSound = EngineNames.Sound(CrocomireSoundDefinitions.BridgeCollapse))
            .With(v => v.AcidSound = EngineNames.Sound(CrocomireSoundDefinitions.AcidBurn))
            .With(v => v.RumbleSound = EngineNames.Sound(CrocomireSoundDefinitions.WallRumble))
            .With(v => v.ExplosionSound = EngineNames.Sound(CrocomireSoundDefinitions.BigExplosion))
            .With(v => v.CrumbleSound = EngineNames.Sound(CrocomireSoundDefinitions.Crumble))
            .With(v => v.WallBreakSound = EngineNames.Sound(CrocomireSoundDefinitions.SpikeWallBreak))
            .With(v => v.BridgeWallPatch = bridgeWall)
            .With(v => v.SkeletonWallPatch = skeletonWall)
            .With(v => v.SpikeWallBreakingPatch = wallBreaking)
            .With(v => v.BreakThroughPatch = breakThrough)
            .With(v => v.Poses = poses)
            // The screens of its room its fight and its death shut and open.
            .With(v => v.Screens = new()
            {
                BehindWall = EngineNames.List(CrocomireCameraDefinitions.BehindWallScreens.Select(screen => At(screen.X, screen.Y))),
                Arena = EngineNames.List(CrocomireCameraDefinitions.ArenaScreens.Select(screen => At(screen.X, screen.Y))),
                HiddenWall = At(CrocomireCameraDefinitions.HiddenWallScreen.X, CrocomireCameraDefinitions.HiddenWallScreen.Y),
                BridgeLeft = At(CrocomireCameraDefinitions.BridgeLeftScreen.X, CrocomireCameraDefinitions.BridgeLeftScreen.Y),
                Bridge = At(CrocomireCameraDefinitions.BridgeScreen.X, CrocomireCameraDefinitions.BridgeScreen.Y),
                BridgeLeftShutFromX = CrocomireCameraDefinitions.BridgeVisibleSamusX,
            })
            .With(v => v.Volley = new()
            {
                Reach = CrocomireProjectileDefinitions.AimReachLeft,
                // Its last shot is aimed as the assets say the old one read past its list.
                Gradients = EngineNames.List(CrocomireProjectileDefinitions.AuthoredGradients
                    .Append(BossAndIntroOverreadDecoding.Decode(_cartridge.Cartridge).CrocomireLastShotGradient.Gradient)),
            })
            .With(v => v.Spit = new()
            {
                X = CrocomireFightDefinitions.SpitOffset.X, Y = CrocomireFightDefinitions.SpitOffset.Y,
                // Its fire moves across by its first speed once, before it takes the speed it is aimed at.
                FirstStep = CrocomireFightDefinitions.SpitVelocity.X.FractionSubpixels == 0
                    ? CrocomireFightDefinitions.SpitVelocity.X.WholePixels
                    : throw new InvalidDataException("Crocomire's fire first moves by part of a pixel, which its data's whole first step cannot say."),
            })
            .With(v => v.Rumbles = EngineNames.List(CrocomireRumbleDefinitions.Oscillations.Select(rumble => new CrocomireRumbleData
            {
                Return = rumble.ReturnOffset,
                Extreme = rumble.ExtremeOffset,
                Repeats = rumble.Repeats,
                Speed = rumble.Speed,
            })))
            .With(v => v.AcidScript = acid)
            .With(v => v.MeltLooks = new(StringComparer.Ordinal)
            {
                // Lowest first: the deeper it lies, the fewer of its rows stand above the acid.
                [EngineSheets.FileName(CrocomireBodyInAcid.MeltingFlesh.ToString())] = MeltLooks(
                    (CrocomireMeltingDefinitions.TopRowAboveAcidY, CrocomireBodyAnimation.MeltingFleshTopRow),
                    (CrocomireMeltingDefinitions.TopTwoRowsAboveAcidY, CrocomireBodyAnimation.MeltingFleshTopTwoRows),
                    (CrocomireMeltingDefinitions.TopThreeRowsAboveAcidY, CrocomireBodyAnimation.MeltingFleshTopThreeRows),
                    (short.MinValue, CrocomireBodyAnimation.MeltingFleshTopFourRows)),
                [EngineSheets.FileName(CrocomireBodyInAcid.MeltingBareSkull.ToString())] = MeltLooks(
                    (CrocomireMeltingDefinitions.TopRowAboveAcidY, CrocomireBodyAnimation.MeltingBareSkullTopRow),
                    (CrocomireMeltingDefinitions.TopTwoRowsAboveAcidY, CrocomireBodyAnimation.MeltingBareSkullTopTwoRows),
                    (CrocomireMeltingDefinitions.TopThreeRowsAboveAcidY, CrocomireBodyAnimation.MeltingBareSkullTopThreeRows),
                    (short.MinValue, CrocomireBodyAnimation.MeltingBareSkullTopFourRows)),
            })
            .With(v => v.BridgeFragments = new()
            {
                Y = CrocomireBridgeFragmentDefinitions.Y,
                SlowestFall = EngineNames.Distance(CrocomireBridgeFragmentDefinitions.SlowestFall),
                Xs = EngineNames.List(Enumerable.Range(0, CrocomireBridgeFragmentDefinitions.FragmentCount).Select(CrocomireBridgeFragmentDefinitions.XPosition)),
            })
            .With(v => v.SpikePieces = new CrocomireSpikePiecesData
            {
                X = CrocomireSkeletonDefinitions.SpikeWallTop.X,
                Y = CrocomireSkeletonDefinitions.SpikeWallTop.Y,
                LaunchSpeed = EngineNames.Distance(CrocomireSpikeMotionDefinitions.WallPieceLaunchSpeed),
                Gravity = EngineNames.Distance(CrocomireSpikeMotionDefinitions.PieceGravity),
                LandingY = CrocomireSpikeMotionDefinitions.LandingY,
                Pieces = EngineNames.List(wallPieces.Select(piece => new CrocomireSpikePieceData
                {
                    Depth = piece.Depth,
                    Growth = EngineNames.Distance(piece.AccelerationGrowth),
                    Most = EngineNames.Distance(piece.MaximumAcceleration),
                    Fastest = piece.FastestSpeed,
                    Sound = piece.CrumbleSound is { } sound ? EngineNames.SoundOrStop(sound) : "",
                })),
            })
            .Write();
    }

    /// <summary>
    /// How many updates one of Crocomire's meltings lasts: the old melt's stretch climbs its source row and steepens
    /// each update, and is done on the update that finds it at its top and steepest.
    /// </summary>
    private static int CrocomireMeltUpdates()
    {
        int row = CrocomireMeltingDefinitions.LowestDistortionSourceRow;
        UnsignedSixteenSixteen slope = CrocomireMeltingDefinitions.FirstDistortionSlope;
        for (int updates = 1; updates < 4096; updates++)
        {
            int next = row - CrocomireMeltingDefinitions.DistortionSourceClimb;
            if (row < CrocomireMeltingDefinitions.DistortionSourceTop + CrocomireMeltingDefinitions.DistortionSourceClimb)
            {
                if (!slope.IsSlowerThan(CrocomireMeltingDefinitions.SteepestDistortionSlope))
                    return updates;
                next = CrocomireMeltingDefinitions.DistortionSourceTop;
            }

            row = next;
            UnsignedSixteenSixteen steeper = slope + CrocomireMeltingDefinitions.DistortionSlopeGrowth;
            slope = steeper.IsSlowerThan(CrocomireMeltingDefinitions.SteepestDistortionSlope) ? steeper : CrocomireMeltingDefinitions.SteepestDistortionSlope;
        }

        throw new InvalidDataException("Crocomire's melt never ends.");
    }

    /// <summary>
    /// Where the pieces of Crocomire that a shot or Samus meets are for each of its frames, in the order they are met,
    /// with what each does and how far its mouth is open.
    /// </summary>
    private static Dictionary<string, CrocomirePoseData> CrocomirePoses()
    {
        static string Shot(EnemyReaction reaction) =>
            reaction == CrocomireReactions.MouthShot ? "mouth"
            : reaction == CrocomireReactions.DustShot ? "dust"
            : reaction == CrocomireReactions.AbsorbedShot ? "absorbed"
            : reaction == EnemyReaction.OrdinaryShot ? "plain"
            : throw new InvalidDataException($"A piece of Crocomire meets a shot with {reaction}, which this does not know.");
        static string Touch(EnemyReaction reaction) =>
            reaction == CrocomireReactions.ClawTouch ? "claw"
            : reaction == EnemyReaction.OrdinaryTouch ? "plain"
            : reaction == EnemyReaction.Ignore ? "none"
            : throw new InvalidDataException($"A piece of Crocomire meets Samus with {reaction}, which this does not know.");

        var poses = new Dictionary<string, CrocomirePoseData>(StringComparer.Ordinal);
        IEnumerable<KeyValuePair<EnemyFrameId, EnemyCollisionComponent[]>> frames =
            CrocomireBodyCollisionDefinitions.Frames.Concat(CrocomireCorpseCollisionDefinitions.Frames);
        foreach ((EnemyFrameId frame, EnemyCollisionComponent[] components) in frames)
        {
            var colliders = new Dictionary<string, Box>(StringComparer.Ordinal);
            var shots = new Dictionary<string, string>(StringComparer.Ordinal);
            var touches = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (EnemyCollisionComponent component in components)
            {
                foreach (EnemyCollisionHitbox hitbox in component.Hitboxes)
                {
                    // Each piece is a hurtbox for a shot and a hitbox for Samus's touch, which the old probe meets on
                    // different edges of its box.
                    string part = $"Part{colliders.Count / 2 + 1}";
                    (int left, int top) = (component.Offset.X + hitbox.Left, component.Offset.Y + hitbox.Top);
                    (int right, int bottom) = (component.Offset.X + hitbox.Right, component.Offset.Y + hitbox.Bottom);
                    colliders[part] = EngineEnemy.ShotRect(left, top, right, bottom);
                    colliders[part + "Touch"] = EngineEnemy.TouchRect(left, top, right, bottom);
                    shots[part] = Shot(hitbox.Shot);
                    touches[part] = Touch(hitbox.Touch);
                }
            }

            // How far its mouth is open picks how it answers a power bomb; a frame with no mouth answers as shut.
            CrocomireBodyAnimation answer = CrocomireMouthDefinitions.Mouths.ContainsKey(frame)
                ? CrocomirePowerBombReactions.ForFrame(frame)
                : CrocomireBodyAnimation.PowerBombReactionMouthNotOpen;
            string reaction = EngineSheets.FileName(answer.ToString());
            const string before = "power_bomb_reaction_mouth_";
            if (!reaction.StartsWith(before, StringComparison.Ordinal))
                throw new InvalidDataException($"Crocomire answers a power bomb with {answer}, which is not named for its mouth.");
            poses[EngineEnemy.PoseName(frame)] = new CrocomirePoseData
            {
                Mouth = reaction[before.Length..],
                Colliders = colliders,
                Shots = shots,
                Touches = touches,
            };
        }

        return poses;
    }
}
