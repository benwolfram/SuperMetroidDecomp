using SuperMetroid.AssetExtraction.Bosses;
using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Audio;
using SuperMetroid.Core.Bosses.Kraid;
using SuperMetroid.Core.Bosses.Kraid.Artwork;
using SuperMetroid.Core.Compatibility;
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

/// <summary>Kraid: its body, head, arm and foot, the spikes of its belly, its nails and rocks, and what it does to its room.</summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The names of the patches a room where Kraid has been beaten begins with: its ceiling and its spikes gone.</summary>
    private const string KraidCeilingClearPatch = "ceiling_clear", KraidSpikesClearPatch = "spikes_clear";

    /// <summary>
    /// The colours a shade of Kraid's shows changed on the pictures of the places given, each with the sheets its
    /// pictures were cut from, as one change.
    /// </summary>
    /// <exception cref="InvalidDataException">The change holds in one region of the pictures only, and the pictures cut from the sheets have no map of regions.</exception>
    private ColourChangeData KraidShadeChange(string shade, string family, IReadOnlyDictionary<string, IReadOnlyList<string>> places)
    {
        ColourChangeData change = ShadeChange(shade, family, places);
        foreach (KeyValuePair<string, Dictionary<string, string>> place in change)
        {
            foreach (KeyValuePair<string, string> colour in place.Value)
            {
                if (colour.Key.Contains('/', StringComparison.Ordinal))
                    throw new InvalidDataException($"The shade {shade} changes the colour {colour.Key} of Kraid's pictures in {place.Key} in one region of them only, and its pictures have no map of regions.");
            }
        }

        return change;
    }

    /// <summary>The extracted frame, and the kinds of block it makes, of something the old Kraid draws into its room.</summary>
    private static (string Frame, RoomBlockShape Shape) KraidDrawn(RoomObjectDraw draw) => draw switch
    {
        RoomObjectFrameDraw<KraidRoomDraw> framed => (RoomObjectKraidFrames.VisualId(framed.Frame), KraidRoomObjectDraws.Family.Shape(framed.Frame)),
        RoomObjectFrameDraw<KraidRoomObjectDraws.CrumbleDraw> crumbling => (crumbling.Frame.Stage switch
        {
            BlockBreakupStage.Rock => "crumble-rock",
            BlockBreakupStage.Pieces => "crumble-pieces",
            BlockBreakupStage.Dust => "crumble-dust",
            var stage => throw new InvalidDataException($"A block of Kraid's room crumbles through {stage}, which is not drawn."),
        }, KraidRoomObjectDraws.CrumbleFamily.Shape(crumbling.Frame)),
        _ => throw new InvalidDataException("Kraid draws something into its room that is not one of its room's frames."),
    };

    /// <summary>The row of Kraid's ceiling strip, and the columns of the gap the cartridge leaves in it, before its right wall.</summary>
    private const int KraidCeilingRow = 18, KraidCeilingGapLeft = 17, KraidCeilingGapRight = 29;

    /// <summary>The patch that takes the filled pieces of Kraid's ceiling away in a room where it has been beaten, as its own ceiling's are.</summary>
    private const string KraidCeilingFillClearPatch = "ceiling_fill_clear";

    /// <summary>
    /// Fills the gap in Kraid's ceiling strip and has the filled pieces break as the rest do (the owner's, #4390: "I want
    /// it filled in during extraction so that it looks whole, and then have those pieces break like the rest of them
    /// when he rises so that it syncs up"). The strip of the cartridge's level ends short of the right wall, open above
    /// where Kraid stands; each block of that gap is the strip's last block, solid as it is: the cartridge's player
    /// cannot get up there, and a hole in the ceiling would let them (the owner's, #4390). Each filled piece crumbles as
    /// the strip's own blocks do, into nothing and air, on the update
    /// one of the nine ceiling rocks breaks its block: the gap is split in two halves, taken in turn, each from its right
    /// then its left remaining edge inward, as the cartridge takes its own two gaps (<see cref="KraidCeilingRockDefinitions"/>),
    /// and the first nine go with the nine rocks, the rest with the first rocks again. A room where Kraid has been beaten
    /// takes them away with its own ceiling (<see cref="KraidCeilingFillClearPatch"/>).
    /// </summary>
    private void FillKraidCeiling(List<(RoomDefinition Room, RoomStateSettings State)> states, List<KraidRockData> ceilingRocks, string directory)
    {
        List<Position16<RoomBlocks>> gap = [.. Enumerable.Range(KraidCeilingGapLeft, KraidCeilingGapRight - KraidCeilingGapLeft + 1)
            .Select(column => new Position16<RoomBlocks>(column, KraidCeilingRow))];
        foreach ((RoomDefinition room, RoomStateSettings state) in states)
            Layouts.FillLike(room, state, new Position16<RoomBlocks>(KraidCeilingGapLeft - 1, KraidCeilingRow), gap);

        // The halves' columns, each from its right then its left remaining edge inward, the halves taken in turn.
        static IEnumerable<int> Inward(int left, int right)
        {
            for (bool fromRight = true; left <= right; fromRight = !fromRight)
                yield return fromRight ? right-- : left++;
        }

        int middle = (KraidCeilingGapLeft + KraidCeilingGapRight) / 2;
        int[] first = [.. Inward(KraidCeilingGapLeft, middle)], second = [.. Inward(middle + 1, KraidCeilingGapRight)];
        List<int> order = [];
        for (int index = 0; index < Math.Max(first.Length, second.Length); index++)
        {
            if (index < first.Length)
                order.Add(first[index]);
            if (index < second.Length)
                order.Add(second[index]);
        }

        for (int index = 0; index < order.Count; index++)
        {
            int column = order[index];
            KraidRoomMutation mutation = column % 2 == 0 ? KraidRoomMutation.CrumbleCeilingInEvenColumn : KraidRoomMutation.CrumbleCeilingInOddColumn;
            PatchSequenceData crumble = TerrainChangeAt(states, $"ceiling_fill_{index + 1}", new Position16<RoomBlocks>(column, KraidCeilingRow),
                KraidRoomMutationDefinitions.Changes[mutation], directory, KraidDrawn);
            KraidRockData rock = ceilingRocks[index % ceilingRocks.Count];
            (rock.Also ??= []).Add(crumble);
        }

        foreach ((RoomDefinition room, RoomStateSettings state) in states)
        {
            Layouts.Patch(room, state, KraidCeilingFillClearPatch, gap[0],
                gap.Select(cell => new EngineLayouts.PatchCell(cell.X - gap[0].X, 0, RoomCollisionType.Air, Block: null, BlockMirroring.None)));
        }
    }

    /// <summary>Writes Kraid, its spikes, nails and rocks, and the patches of its room.</summary>
    private void WriteKraid()
    {
        const string rockScene = "res://game/bosses/kraid/kraid_rock.tscn", ceilingRockScene = "res://game/bosses/kraid/kraid_ceiling_rock.tscn";
        const string directory = AssetFamilyNames.RoomObjectKraidVisualDirectoryName;
        string armKey = EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.KraidArm), footKey = EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.KraidFoot);
        var kraid = Enemy<KraidValues>("bosses/kraid.json", EnemyDefinitionId.Kraid, armKey, footKey);
        // What a shot that does it no harm leaves is its own class's, part by part.
        kraid.Data.Dud = null;
        // Its body and each of its parts take their own depths in its class as the fight goes; it says nothing of lying
        // in front of the room's tiles as a whole.
        kraid.Data.InFrontOfTiles = null;
        // It leaves nothing of its own as it goes: what it scatters when it has sunk is all (#4626).
        kraid.Data.Drops = null;
        kraid.Data.Death = null;
        // Its body is never solid to Samus where she can reach it. The old game marks it solid as it starts to sink,
        // but it takes no part in what her moves are tried against until it has sunk, and it lies under the floor
        // by then: it is given no solid.
        List<(RoomDefinition Room, RoomStateSettings State)> states = StatesHolding(EnemyDefinitionId.Kraid);

        // What it does to its room: the ceiling's blocks it breaks as it grows, each with the rock that falls from
        // it; the platforms that crumble as it sinks; the spikes that crumble as it dies; and the room as it is left.
        List<KraidRockData> ceilingRocks = [];
        foreach (KraidCeilingRock rock in KraidCeilingRockDefinitions.Rocks)
        {
            ceilingRocks.Add(new KraidRockData
            {
                X = rock.X,
                Crumble = TerrainChangeAt(states, $"ceiling_{ceilingRocks.Count + 1}", rock.Crumble.Block,
                    KraidRoomMutationDefinitions.Changes[rock.Crumble.RoomObject], directory, KraidDrawn),
            });
        }

        FillKraidCeiling(states, ceilingRocks, directory);

        List<KraidSinkCrumbleData> sinkCrumbles = [];
        foreach ((int height, KraidSinkStep step) in KraidArenaDefinitions.SinkCrumbles.OrderBy(crumble => crumble.Key))
        {
            RoomObjectSpawnRequest<KraidRoomMutation> request = KraidObjects.ForSinkStep(step);
            sinkCrumbles.Add(new KraidSinkCrumbleData
            {
                Y = height,
                X = request.Block.ToRoomPixels().X,
                Crumble = TerrainChangeAt(states, $"platform_{sinkCrumbles.Count + 1}", request.Block,
                    KraidRoomMutationDefinitions.Changes[request.RoomObject], directory, KraidDrawn),
            });
        }

        RoomObjectSpawnRequest<KraidRoomMutation> spikes = KraidObjectDefinitions.LiveDeathSpikes;
        PatchSequenceData deathSpikes = TerrainChangeAt(states, "death_spikes", spikes.Block, KraidRoomMutationDefinitions.Changes[spikes.RoomObject], directory, KraidDrawn);
        foreach (RoomObjectSpawnRequest<KraidRoomMutation> cleared in KraidObjectDefinitions.DefeatedRoom)
        {
            string name = cleared.RoomObject switch
            {
                KraidRoomMutation.ClearCeiling => KraidCeilingClearPatch,
                KraidRoomMutation.ClearSpikes => KraidSpikesClearPatch,
                var other => throw new InvalidDataException($"A room where Kraid has been beaten is given {other}, which this does not know."),
            };
            TerrainChangeAt(states, name, cleared.Block, KraidRoomMutationDefinitions.Changes[cleared.RoomObject], directory, KraidDrawn, leaves: name);
        }

        // The spikes of its belly and its nails. Both nails are drawn from the first one's sheet.
        string lintKey = EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.KraidLintTop);
        string nailKey = EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.KraidFirstNail);
        var lint = Enemy<KraidLintValues>("bosses/kraid_lint.json", EnemyDefinitionId.KraidLintTop);
        (string File, EnemyDefinitionId Id)[] nailFiles =
        [
            ("bosses/kraid_nail.json", EnemyDefinitionId.KraidFirstNail), ("bosses/kraid_second_nail.json", EnemyDefinitionId.KraidSecondNail),
        ];
        (EngineEnemy<KraidNailValues> Nail, EnemyDefinitionId Id)[] nails = [.. nailFiles.Select(file => (Enemy<KraidNailValues>(file.File, file.Id, nailKey), file.Id))];

        // Its body and head, from the sheet of its body.
        const string bodyFolder = "body";
        IReadOnlyDictionary<string, EngineBodyFrame> body = _sheets.CutBossBody(_tree, $"{kraid.Folder}/{bodyFolder}", "Kraid");
        Point Offset(EngineBodyFrame frame) => new() { X = frame.OffsetX - kraid.Pictures.OffsetX, Y = frame.OffsetY - kraid.Pictures.OffsetY };

        EngineBodyFrame trunk = body[KraidBodyFrameNames.Body];
        kraid.Timeline("body", new TimelineData
        {
            Steps = [new() { Picture = trunk.Picture, Updates = 1 }],
            LoopsTo = 0,
            Offset = Offset(trunk),
        });

        // Its head: how far its mouth is open goes with each picture, and with it where it can be hurt.
        (string Name, KraidHeadFrame Frame)[] mouths =
        [
            ("closed", KraidHeadFrame.Closed), ("opening", KraidHeadFrame.Opening), ("wider", KraidHeadFrame.Wider), ("open", KraidHeadFrame.Open),
        ];
        foreach ((string name, KraidHeadSegment segment) in new[]
                 {
                     ("head_roar", KraidHeadSegment.Roar), ("head_eye_glow", KraidHeadSegment.EyeGlow), ("head_death", KraidHeadSegment.Death),
                 })
        {
            TimelineData timeline = EngineTimelines.Of(KraidHeadAnimations.Segments, KraidHeadAnimations.StartingWith(segment),
                frame => body[frame.FrameName].Picture,
                static (KraidHeadCue cue) => cue switch
                {
                    KraidHeadCue.Roar => EngineNames.SoundCue(KraidSoundDefinitions.HeadRoar),
                    KraidHeadCue.DyingCry => EngineNames.SoundCue(KraidSoundDefinitions.HeadDyingCry),
                    _ => throw new InvalidDataException($"Kraid's head raises {cue}, which this does not know."),
                });
            foreach (TimelineStepData step in timeline.Steps)
            {
                string? picture = step.Picture;
                string mouth = mouths.Single(candidate => body[candidate.Frame.FrameName].Picture == picture).Name;
                step.Cues = Prepended("mouth:" + mouth, step.Cues);
            }

            EngineBodyFrame[] shown = [.. mouths.Select(mouth => body[mouth.Frame.FrameName])];
            if (shown.Any(frame => frame.OffsetX != shown[0].OffsetX || frame.OffsetY != shown[0].OffsetY))
                throw new InvalidDataException("The pictures of Kraid's head do not all lie in one place, which a timeline's one offset cannot say.");
            timeline.Offset = Offset(shown[0]);
            kraid.Timeline(name, timeline);
        }

        // Its arm and its foot. The foot's pictures move about as it walks, which its timelines say with a cue.
        static string? PartCue(KraidPartCue cue) => cue switch
        {
            KraidPartCue.RaiseBody => "raise_body",
            KraidPartCue.LowerBodyAndShake => "lower_body",
            KraidPartCue.StepSound => EngineNames.SoundCue(KraidSoundDefinitions.Footstep),
            KraidPartCue.StepLeft => "step_left",
            KraidPartCue.StepRight => "step_right",
            KraidPartCue.SlowArmBelowHalfHealth => "slow_check",
            KraidPartCue.ArmSwingBegins => "swing_begins",
            KraidPartCue.ArmReachesPause => "reaches_pause",
            KraidPartCue.WalkReachesEnd => "walk_end",
            KraidPartCue.WalkPlaysOn => "walk_on",
            _ => throw new InvalidDataException($"A part of Kraid raises {cue}, which this does not know."),
        };
        foreach ((string name, KraidPartSegment segment) in new[]
                 {
                     ("arm_normal", KraidPartSegment.ArmNormal), ("arm_slow", KraidPartSegment.ArmSlow),
                     ("arm_rising_or_sinking", KraidPartSegment.ArmRisingOrSinking),
                     ("arm_dying_or_preparing_to_lunge", KraidPartSegment.ArmDyingOrPreparingToLunge),
                 })
        {
            kraid.Timeline(name, EngineEnemy.WithPoseCues(EngineTimelines.Of(
                KraidAnimations.Segments, KraidAnimations.StartingWith(segment), pose => ArmPicture(kraid, pose), PartCue)));
        }

        // A step's picture carries where the foot is drawn until the step is given the cue that says it, ahead of the
        // cue of the pose its picture has, whose pieces move with it.
        const char placed = '#';
        foreach ((string name, KraidPartSegment segment) in new[]
                 {
                     ("foot_initial", KraidPartSegment.FootInitial), ("foot_neutral", KraidPartSegment.FootNeutral),
                     ("foot_walking_forward", KraidPartSegment.FootWalkingForward), ("foot_lunge_forward", KraidPartSegment.FootLungeForward),
                     ("foot_walking_backward", KraidPartSegment.FootWalkingBackward),
                 })
        {
            TimelineData timeline = EngineTimelines.Of(KraidAnimations.Segments, KraidAnimations.StartingWith(segment),
                pose => $"{kraid.Picture(pose.Picture)}{placed}{pose.Placement.X}:{pose.Placement.Y}", PartCue);
            var placements = new List<string>();
            foreach (TimelineStepData step in timeline.Steps)
            {
                string[] parts = (step.Picture ?? "").Split(placed);
                step.Picture = parts[0];
                placements.Add(parts[1]);
            }

            EngineEnemy.WithPoseCues(timeline);
            List<TimelineStepData> steps = timeline.Steps;
            for (int step = 0; step < steps.Count; step++)
                steps[step].Cues = Prepended("place:" + placements[step], steps[step].Cues);

            kraid.Timeline(name, timeline);
        }

        // Its rocks. One from its mouth breaks up where a shot meets it; the others are only taken away.
        static string? RockCue(KraidRockCue cue) => cue == KraidRockCue.StopFlyingFromNextPass
            ? null
            : throw new InvalidDataException($"A rock of Kraid's raises {cue}, which this does not know.");
        // The rocks show the colours his setup loads into their row, as his rocks' own setup draws them there (#3705).
        string largeRock = kraid.SpawnedTimeline("rock", KraidRockAnimations.Segments, KraidRockAnimations.StartingWith(KraidRockSegment.SharedPose), RockCue,
            KraidShades.Rocks.Key);
        string smallRock = kraid.SpawnedTimeline("rock_small", KraidRockAnimations.Segments, KraidRockAnimations.StartingWith(KraidRockSegment.RisingRightPose), RockCue,
            KraidShades.Rocks.Key);
        // A shot one stops where it is and breaks up, harming to the touch while it does; on a wall or on Samus it is
        // only taken away.
        string rockBurst = kraid.SpawnedTimeline("rock_burst", KraidRockAnimations.Segments, KraidRockAnimations.StartingWith(KraidRockSegment.SpitRockShot), RockCue);
        void Rock(ShotData shot, ProjectileData projectile, string scene, string timeline)
        {
            shot.Scene = scene;
            projectile.Timeline = timeline;
            projectile.PictureOffset = EngineEnemy.NoOffset();
            // It meets terrain its own way, as it moves itself.
            projectile.MeetingTerrain = ProjectileTerrain.PassesThrough;
        }

        kraid.Shot("spit_rock", RoomEnemyProjectileKind.KraidSpitRock, (_, shot, projectile) =>
            {
                // Its sound is Kraid's to ask for ("rock_sound"), heard whether or not the rock is made.
                Rock(shot, projectile, rockScene, largeRock);
                projectile.ShotTimeline = rockBurst;
            })
            .Shot("rising_rock", RoomEnemyProjectileKind.KraidRisingRock, (_, shot, projectile) => Rock(shot, projectile, rockScene, largeRock))
            .Shot("rising_rock_small", RoomEnemyProjectileKind.KraidRisingRock, (_, shot, projectile) => Rock(shot, projectile, rockScene, smallRock))
            .Shot("ceiling_rock", RoomEnemyProjectileKind.KraidCeilingRock, (_, shot, projectile) => Rock(shot, projectile, ceilingRockScene, largeRock));

        // Only what goes into its mouth hurts it: of the beams, only a charged one, which the Godot Kraid sees to itself.
        RoomEnemyDefinition hurtInMouth = kraid.Definition with { Shot = EnemyReaction.OrdinaryShot };
        KraidEyeColours eyes = _cartridge.EnemyArtwork.Bosses.KraidColors.Eyes();
        if (KraidCadenceDefinitions.MouthSpitRock.Phase != 0)
            throw new InvalidDataException("Kraid's rocks do not leave its mouth from the update it opens, as its data's one cadence says.");

        // The values a channel of a colour moves through as its eyes glow and dim, a step an update, darkest first.
        var channelSteps = new List<int>();
        for (int step = 0; step <= FadeLevelColour.FullLevel; step++)
            channelSteps.Add(FadeLevelColour.Grey(step).ToColour().Red);

        // Its other colours, how hurt it is, the flash of a hit in its mouth and its dying, are changes of the colours
        // of its one set of pictures: of its body and head, cut from the sheet of its body, and of its parts, its arm,
        // its foot, its spikes and its nails, each cut from sheets of their own.
        const string bodyFamily = AssetFamilyNames.BossBodySheetDirectoryName, partFamily = AssetFamilyNames.EnemySheetDirectoryName;
        var bodyPlaces = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
        {
            [$"{kraid.Folder}/{bodyFolder}"] = [_sheets.SheetNamed(bodyFamily, BossBodySheetPrefix + "Kraid")],
        };
        var partPlaces = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
        {
            [kraid.Folder] = [_sheets.EnemySheet(armKey), _sheets.EnemySheet(footKey)],
            [lint.Folder] = [_sheets.EnemySheet(lintKey)],
        };
        foreach ((EngineEnemy<KraidNailValues> nail, EnemyDefinitionId _) in nails)
            partPlaces[nail.Folder] = [_sheets.EnemySheet(nailKey)];
        ColourChangeData BodyColours(string shade) => KraidShadeChange(shade, bodyFamily, bodyPlaces);
        ColourChangeData PartColours(string shade) => KraidShadeChange(shade, partFamily, partPlaces);

        // His room's colours at each step of a fade of its backdrop, as the old fades blend them: so far from what the
        // room showed as the fade began toward what it ends on, by the fade's own steps, the first showing it unmoved
        // and the last the whole way, which it keeps once the fade is done.
        SortedDictionary<string, string> room = RoomPlacesOf(EnemyDefinitionId.Kraid);
        ColourChangeData roomOwn = [], kraidBackdrop = ShadeChange(KraidShades.Backdrop.Key, room), black = ShadeChange(KraidShades.BackdropBlack.Key, room);
        List<ColourChangeData> BackdropFade(ColourChangeData from, ColourChangeData to) => EngineNames.List(Enumerable.Range(0, KraidBackgroundDefinitions.BackdropFadeLastStep + 1)
            .Select(step => ChangeBetween(from, to, new SuperMetroid.Core.Assets.FadeLevel(step, KraidBackgroundDefinitions.BackdropFadeLastStep))));

        kraid.With(v => v.Reactions = EngineReactions.Of(hurtInMouth))
            .With(v => v.RiseWaitUpdates = KraidArenaDefinitions.RiseWaitUpdates)
            .With(v => v.LungeDelayUpdates = KraidArenaDefinitions.LungeDelayUpdates)
            .With(v => v.ThinkingStepUpdates = KraidArenaDefinitions.ThinkingDelayStepUpdates)
            .With(v => v.SpitCadenceUpdates = KraidCadenceDefinitions.MouthSpitRock.Period)
            // Its backdrop's fade takes a step an update while its count stands at or below its last step, and is done on the update after.
            .With(v => v.BackdropFadeSteps = KraidBackgroundDefinitions.BackdropFadeLastStep + 1)
            .With(v => v.DeathDrops = KraidArenaDefinitions.DeathDropCount)
            .With(v => v.ScatteredDrops = Drops(kraid.Definition.Drops) ?? throw new InvalidDataException("Kraid scatters nothing when he has sunk."))
            // Where its fight keeps Samus in the view, by the way she faces: the boss's place.
            .With(v => v.SamusInViewFacingRight = HorizontalCameraTargets.Offset(CameraDistanceMode.BossTracking, HorizontalDirection.Right))
            .With(v => v.SamusInViewFacingLeft = HorizontalCameraTargets.Offset(CameraDistanceMode.BossTracking, HorizontalDirection.Left))
            .With(v => v.DudEffect = DustFile(DustExplosionAnimation.DudShotTinyExplosion))
            .With(v => v.BigDudEffect = DustFile(DustExplosionAnimation.BigExplosion))
            .With(v => v.MouthDudEffect = EffectFile(RoomEffectActorKind.DudShot))
            .With(v => v.DudSound = EngineNames.Sound(SamusSound.DudShot))
            .With(v => v.RockSound = EngineNames.Sound(KraidSoundDefinitions.RockSpit))
            .With(v => v.HeadPoses = KraidHeadPoses(mouths, kraid.Definition.Radius))
            .With(v => v.ArmPoses = KraidArmPoses())
            .With(v => v.FootPoses = KraidFootPoses())
            .With(v => v.BodyEdge = EngineNames.List(KraidBodyLedges(kraid.Definition.Radius.Y).AsEnumerable().Reverse().Select(ledge => new KraidEdgeData
            {
                From = ledge.Top,
                Left = ledge.Left,
            })))
            .With(v => v.CeilingRocks = ceilingRocks)
            .With(v => v.SinkCrumbles = sinkCrumbles)
            .With(v => v.DeathSpikes = deathSpikes)
            .With(v => v.Walks = EngineNames.List(KraidMovementDefinitions.Rows.Select(row => new KraidWalksData
            {
                From = row.X,
                // Each of the roll's eight numbers, in turn, is one walk.
                To = EngineNames.List(EngineNames.Each(row.Walks).Select(walk => new KraidWalkData
                {
                    Weight = 1,
                    To = walk.TargetX,
                    Updates = walk.ThinkUpdates,
                })),
            })))
            .With(v => v.Spit = new()
            {
                X = KraidArenaDefinitions.SpitRockOffset.X,
                Y = KraidArenaDefinitions.SpitRockOffset.Y,
                Rise = EngineNames.Distance(KraidArenaDefinitions.SpitRockRise),
                Speeds = EngineNames.List(EngineNames.Each(KraidRockLaunchDefinitions.SpitLaunch).Select(speed => EngineNames.Distance(speed))),
            })
            .With(v => v.HealthShades = EngineNames.List(KraidHealthBandDefinitions.HighestFirst.Select(band => new KraidShadeData
            {
                Health = band.MinimumEighths is { } eighths ? KraidHealthThresholds.Eighths(kraid.Definition.Health, eighths) : 0,
                Body = BodyColours(KraidShades.Health(band).Key),
                Parts = PartColours(KraidShades.Health(band).Key),
                Eyes = KraidEyes(eyes.Of(band)),
            })))
            // Not "hurt_colours": every enemy's group of that name is one change of colours, which the engine reads.
            .With(v => v.MouthHitColours = new()
            {
                Body = BodyColours(KraidShades.HurtFlash.Key),
                Parts = PartColours(KraidShades.HurtFlash.Key),
            })
            .With(v => v.DeathColours = BodyColours(KraidShades.DeathArm.Key))
            // Its room fades into its colours as it grows, to black as it dies, from its colours or, killed before its
            // room has faded into them, from the room's own, and back into its colours once it has sunk.
            .With(v => v.BackdropFades = new()
            {
                Growing = BackdropFade(roomOwn, kraidBackdrop),
                Dying = BackdropFade(kraidBackdrop, black),
                DyingBeforeGrown = BackdropFade(roomOwn, black),
                Sunk = BackdropFade(black, kraidBackdrop),
            })
            // Every shade of its body shows its eyes in the colours of its most hurt band; its eyes' colours are shown
            // in their place.
            .With(v => v.EyeColours = new()
            {
                Pictured = KraidEyes(eyes.Shaded),
                Hurt = KraidEyes(eyes.Hurt),
                Steps = channelSteps,
            })
            .With(v => v.HurtFlash = new()
            {
                Wait = KraidArenaDefinitions.HurtFlashStepUpdates,
                Steps = EngineNames.List(KraidHurtFlashAnimations.Segments.Beats(KraidHurtFlashSegment.Flashing)
                    .OfType<AnimationBeat<KraidHurtFlashShade, NoAnimationCue>.Frame>()
                    .Select(shown => new KraidFlashStepData { Hurt = shown.Shown == KraidHurtFlashShade.HurtColours, Updates = shown.Duration })),
            })
            .Write();

        // Its rocks: those from its mouth and the floor drift across as they fall, and those from the ceiling fall straight.
        static string RockData(SignedEightEight gravity, SignedEightEight drift, SignedEightEight driftLimit) => new KraidRockValues
        {
            Gravity = EngineNames.Number(gravity),
            Drift = EngineNames.Number(drift),
            DriftLimit = EngineNames.Number(driftLimit),
        }.Serialize();

        _tree.WriteData("bosses/kraid_rock.json", RockData(KraidRockLaunchDefinitions.RockGravity, KraidRockLaunchDefinitions.RockDrift, KraidRockLaunchDefinitions.RockDriftRestart));
        _tree.WriteData("bosses/kraid_ceiling_rock.json", RockData(KraidRockLaunchDefinitions.CeilingRockGravity, SignedEightEight.Zero, KraidRockLaunchDefinitions.RockDriftRestart));

        // The spikes of its belly, which show the colours of its parts.
        lint.BodyColliders("Body", "Solid", "Hurtbox")
            .With(v => v.EmergePixels = KraidArenaDefinitions.LintEmergePixels)
            .With(v => v.ChargeUpdates = KraidArenaDefinitions.LintChargeUpdates)
            .With(v => v.FireSpeed = EngineNames.Number(-KraidPlatformMovement.FiringDisplacement))
            .With(v => v.HarmlessX = KraidArenaDefinitions.LintIntangibleX)
            .With(v => v.ReturnX = KraidArenaDefinitions.LintReturnX)
            .With(v => v.ReloadUpdates = KraidArenaDefinitions.LintReloadUpdates)
            .With(v => v.FireSound = EngineNames.Sound(KraidSoundDefinitions.LintFire))
            .With(v => v.PointX = KraidContactDefinitions.LintLeadingEdge);
        lint.Timeline("budding", EngineTimelines.Of(KraidAnimations.Segments, KraidAnimations.StartingWith(KraidPartSegment.LintInitial), pose => lint.Picture(pose.Picture), PartCue))
            .Timeline("grown", EngineTimelines.Of(KraidAnimations.Segments, KraidAnimations.StartingWith(KraidPartSegment.LintPostGrowth), pose => lint.Picture(pose.Picture), PartCue));
        lint.Write();

        // Its nails, which show the colours of its parts; only the first leaves anything when it is shot.
        int pastLedges = BossAndIntroOverreadDecoding.Decode(_cartridge.Cartridge).KraidNailPastLedges.LeftOffset;
        foreach ((EngineEnemy<KraidNailValues> nail, EnemyDefinitionId id) in nails)
        {
            nail.BodyColliders("Body", "Hurtbox")
                // The second death its touch runs on a place her body's blow already emptied names the small explosion.
                .With(v => v.SecondDeathEffect = DeathFile(EnemyDeathExplosion.Small))
                .With(v => v.LaunchDelay = KraidArenaDefinitions.NailLaunchDelayUpdates)
                .With(v => v.BelowArm = KraidArenaDefinitions.NailLaunchBelowArm)
                // It sets off as far left of Kraid's place as Kraid's half-width and its own.
                .With(v => v.LaunchReach = kraid.Definition.Radius.X + RoomEnemyDefinitionCatalog.ById[id].Radius.X)
                .With(v => v.PastLedgesLeft = pastLedges)
                .With(v => v.Ledges = EngineNames.List(KraidNailContourDefinitions.Ledges.Select(ledge => new KraidLedgeData
                {
                    Top = ledge.Top,
                    Left = ledge.Left,
                })));
            nail.Timeline("spinning", EngineTimelines.Of(KraidAnimations.Segments, KraidAnimations.StartingWith(KraidPartSegment.NailLoop), pose => nail.Picture(pose.Picture), PartCue));
            nail.Write();
        }
    }

    /// <summary>A step's cues with one more put ahead of them.</summary>
    private static List<string> Prepended(string cue, List<string>? cues) => [cue, .. cues ?? []];

    /// <summary>The picture of a pose of Kraid's arm, which no step of its timelines moves about.</summary>
    private static string ArmPicture(EngineEnemy<KraidValues> kraid, KraidPartPose pose) => pose.Placement == Offset16<RoomPixels>.Zero
        ? kraid.Picture(pose.Picture)
        : throw new InvalidDataException("A pose of Kraid's arm is drawn away from its place, which its timelines do not say.");

    /// <summary>
    /// The ledges of Kraid's body: the left edge it has, from its place, from each height down to the next, found by
    /// asking the old game's outline at every height as far above and below its place as it is tall. Top first.
    /// </summary>
    private static List<(int Top, int Bottom, int Left)> KraidBodyLedges(int reach)
    {
        var ledges = new List<(int Top, int Bottom, int Left)>();
        for (int height = -reach; height < reach; height++)
        {
            int left = KraidBodyContour.LeftEdge(height);
            if (ledges.Count > 0 && ledges[^1].Left == left)
                ledges[^1] = (ledges[^1].Top, height + 1, left);
            else
                ledges.Add((height, height + 1, left));
        }

        return ledges;
    }

    /// <summary>
    /// Where the pieces of Kraid that shots meet are for each way its mouth is open. A shot is hurt by the inner shape
    /// of its mouth alone, which reaches back to its right side, as the old mouth test has no right edge. Above the
    /// bottom of the mouth's outer shape its body is that shape, reaching back to its right side; below it, its body is
    /// its ledges, from the row past that bottom, as the old body test reads the ledges only for a shot whose top lies
    /// below it.
    /// </summary>
    private static Dictionary<string, ColliderPoseData> KraidHeadPoses((string Name, KraidHeadFrame Frame)[] mouths, Extent16<RoomPixels> radius)
    {
        List<(int Top, int Bottom, int Left)> ledges = KraidBodyLedges(radius.Y);
        var poses = new Dictionary<string, ColliderPoseData>(StringComparer.Ordinal);
        foreach ((string name, KraidHeadFrame frame) in mouths)
        {
            var colliders = new Dictionary<string, Box>(StringComparer.Ordinal);
            if (frame.InvulnerableShape is { } innerShape)
            {
                EnemyHitboxRectangle inner = KraidMouthHitboxes.Resolve(innerShape);
                colliders["Mouth"] = MouthPassRect(inner.Left, inner.Top, radius.X, inner.Bottom);
            }

            EnemyHitboxRectangle outer = KraidMouthHitboxes.Resolve(frame.VulnerableShape);
            colliders["HeadShell"] = MouthPassRect(outer.Left, outer.Top, radius.X, outer.Bottom);
            for (int ledge = 0; ledge < ledges.Count; ledge++)
            {
                int top = Math.Max(ledges[ledge].Top, outer.Bottom + 1);
                if (top < ledges[ledge].Bottom)
                    colliders[$"Body{ledge + 1}"] = Rect(ledges[ledge].Left, top, radius.X, ledges[ledge].Bottom);
            }

            poses[name] = new ColliderPoseData { Colliders = colliders };
        }

        return poses;
    }

    /// <summary>
    /// Where the pieces of Kraid's arm are for each of its pictures, from Kraid's place, in the order Samus's touch
    /// meets them: "Arm" and a number for her touch, and "ArmShield" and the same number for her shots, which every
    /// piece stops with the arm's explosion.
    /// </summary>
    private static Dictionary<string, ColliderPoseData> KraidArmPoses()
    {
        var poses = new Dictionary<string, ColliderPoseData>(StringComparer.Ordinal);
        foreach ((EnemyFrameId frame, KraidArmComponentDefinition[] components) in KraidArmCollisionDefinitions.FrameComponents)
        {
            var colliders = new Dictionary<string, Box>(StringComparer.Ordinal);
            int pieces = 0;
            foreach (KraidArmComponentDefinition component in components)
            {
                Offset16<RoomPixels> from = KraidArenaDefinitions.ArmOffset + component.Offset;
                foreach (EnemyCollisionHitbox piece in KraidArmCollision.HitboxesAt(component.Hitboxes))
                {
                    if (piece.Shot != KraidReactions.ArmShot)
                        throw new InvalidDataException($"A piece of Kraid's arm in its frame {frame} meets shots otherwise than with the arm's explosion, which its poses do not say.");
                    pieces++;
                    // The arm's piece touches Samus and its shield takes shots: the old probe meets the two on different
                    // edges of the one box, a pixel apart.
                    colliders[$"Arm{pieces}"] = EngineEnemy.TouchRect(from.X + piece.Left, from.Y + piece.Top, from.X + piece.Right, from.Y + piece.Bottom);
                    colliders[$"ArmShield{pieces}"] = EngineEnemy.ShotRect(from.X + piece.Left, from.Y + piece.Top, from.X + piece.Right, from.Y + piece.Bottom);
                }
            }

            poses[EngineEnemy.PoseName(frame)] = new ColliderPoseData { Colliders = colliders };
        }

        return poses;
    }

    /// <summary>
    /// Where the pieces of Kraid's foot are for each of its pictures, from Kraid's place where its walk first shows the
    /// picture: "FootShield" and a number, in the order shots meet them. Every piece stops shots and does nothing else.
    /// </summary>
    private static Dictionary<string, ColliderPoseData> KraidFootPoses()
    {
        var poses = new Dictionary<string, ColliderPoseData>(StringComparer.Ordinal);
        foreach ((EnemyFrameId frame, Offset16<RoomPixels>[] offsets) in KraidFootCollisionDefinitions.ComponentOffsets)
        {
            var colliders = new Dictionary<string, Box>(StringComparer.Ordinal);
            int pieces = 0;
            foreach (Offset16<RoomPixels> offset in offsets)
            {
                Offset16<RoomPixels> from = KraidArenaDefinitions.FootOffset + offset;
                foreach (EnemyCollisionHitbox piece in KraidFootCollisionDefinitions.SharedHitboxes)
                {
                    if (piece.Shot != EnemyReaction.Ignore)
                        throw new InvalidDataException($"A piece of Kraid's foot in its frame {frame} meets shots otherwise than by stopping them, which its poses do not say.");
                    pieces++;
                    colliders[$"FootShield{pieces}"] = EngineEnemy.ShotRect(from.X + piece.Left, from.Y + piece.Top, from.X + piece.Right, from.Y + piece.Bottom);
                }
            }

            poses[EngineEnemy.PoseName(frame)] = new ColliderPoseData { Colliders = colliders };
        }

        return poses;
    }

    /// <summary>
    /// A collider's rectangle from its edges. One the old game gives no width or no height is a line a shot or Samus
    /// still crosses: it is a pixel across.
    /// </summary>
    private static Box Rect(int left, int top, int right, int bottom) => new()
    {
        Left = left, Top = top, Width = Math.Max(1, right - left), Height = Math.Max(1, bottom - top),
    };

    /// <summary>
    /// The hurtbox a shot meets on the pixels Kraid's old mouth and body passes meet it within a mouth shape: a shot
    /// whose right edge lies at or right of the shape's left, whose bottom lies at or below its top and whose top lies
    /// at or above its bottom (KraidPassBounds). The Godot rectangle is met where a shot's edge lies past it, so it is
    /// a pixel more at the left and at the top, and at the bottom too, where the old passes meet a shot on the
    /// shape's own bottom row. Its right side is where it is given.
    /// </summary>
    private static Box MouthPassRect(int left, int top, int right, int bottom) => new()
    {
        Left = left - 1, Top = top - 1, Width = right - (left - 1), Height = bottom + 1 - (top - 1),
    };

    /// <summary>The colours of Kraid's eyes, one for each eye, each written as six hexadecimal digits.</summary>
    private static List<string> KraidEyes(ReadOnlySpan<SuperMetroid.Core.Assets.RgbColor> colours)
    {
        var written = new List<string>();
        foreach (SuperMetroid.Core.Assets.RgbColor colour in colours)
            written.Add($"{colour.Red:x2}{colour.Green:x2}{colour.Blue:x2}");
        return written;
    }
}
