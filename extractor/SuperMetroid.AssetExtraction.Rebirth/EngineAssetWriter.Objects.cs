using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Areas.Ceres;
using SuperMetroid.Core.Audio;
using SuperMetroid.Core.Compatibility;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Enemies.Elevator;
using SuperMetroid.Core.Enemies.FaceBlocks;
using SuperMetroid.Core.Enemies.Gunship;
using SuperMetroid.Core.Enemies.MorphBallEye;
using SuperMetroid.Core.Enemies.Projectiles;
using SuperMetroid.Core.Hud;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The things of the Godot game that are not enemies there but were enemies of the old game: their pictures are on
/// the old enemies' sheets, and their data is begun as a room object's.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>
    /// Cuts the pictures of old enemies' sheets into <paramref name="folder"/>, for a thing that is not an enemy of
    /// the Godot game. Each sheet is named as the old enemy is.
    /// </summary>
    private EngineSheetPictures EnemyPictures(string folder, params ReadOnlySpan<string> enemies)
    {
        var named = new List<string>();
        foreach (string enemy in enemies)
            named.Add(_sheets.EnemySheet(enemy));
        return _sheets.Cut(_tree, AssetFamilyNames.EnemySheetDirectoryName, folder, [.. named]);
    }

    /// <summary>
    /// The colours one shade of an old enemy's sheet shows changed, as the engine reads one place's change of colours:
    /// every colour the shade changes as the sheet's pictures have it, with the colour the shade shows for it, each as
    /// six hexadecimal digits.
    /// </summary>
    /// <exception cref="InvalidDataException">
    /// The shade changes more colours than a thing shows changed at once, or changes a colour in one region of the
    /// pictures only, which pictures cut from an enemy's sheet have no map of.
    /// </exception>
    private Dictionary<string, string> EnemySheetSwaps(string sheet, string shade)
    {
        static string Written(int colour) => colour.ToString("x6", System.Globalization.CultureInfo.InvariantCulture);
        IReadOnlyList<ShadeSwap> swaps = _sheets.ShadeSwaps(AssetFamilyNames.EnemySheetDirectoryName, sheet, shade);
        if (swaps.Count > MostSwapsShown)
            throw new InvalidDataException($"The shade {shade} changes {swaps.Count} colours of {sheet}; a thing shows at most {MostSwapsShown} changed at once.");
        var written = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (ShadeSwap swap in swaps)
        {
            if (swap.Region != ShadeSwap.Everywhere)
                throw new InvalidDataException($"The shade {shade} changes a colour of {sheet} in one region of its pictures only, and pictures cut from an enemy's sheet have no map of regions.");
            written[Written(swap.From)] = Written(swap.To);
        }

        return written;
    }

    /// <summary>The picture of one frame among pictures cut from old enemies' sheets; none for the frame that shows nothing.</summary>
    private static string PictureOf(EngineSheetPictures pictures, EnemyFrameId frame) =>
        frame == EnemyFrameId.PointAtOrigin ? "" : pictures.Of(EnemySheetDefinitions.FrameName(frame));

    /// <summary>A timeline of frames shown one after another, each for its updates, played once or over and over.</summary>
    private static TimelineData FramesTimeline(EngineSheetPictures pictures, IEnumerable<(EnemyFrameId Frame, int Updates)> frames, bool loops)
    {
        var steps = new List<TimelineStepData>();
        foreach ((EnemyFrameId frame, int updates) in frames)
            steps.Add(new TimelineStepData { Picture = PictureOf(pictures, frame), Updates = updates });
        var timeline = new TimelineData { Steps = steps };
        if (loops)
            timeline.LoopsTo = 0;
        return timeline;
    }

    /// <summary>A timeline that shows nothing for so many updates, and then is over.</summary>
    private static TimelineData NothingShownFor(int updates) =>
        new() { Steps = [new TimelineStepData { Picture = "", Updates = updates }] };

    /// <summary>A timeline that shows nothing.</summary>
    private static TimelineData NothingShown() =>
        new() { Steps = [new TimelineStepData { Picture = "", Updates = 1 }], LoopsTo = 0 };

    /// <summary>The frames a run of beats shows, each with how long it shows.</summary>
    private static List<(EnemyFrameId Frame, int Updates)> FramesOf<TEvent>(IEnumerable<IAnimationBeat<EnemyFrameId, TEvent>> beats)
        where TEvent : notnull =>
        [.. beats.OfType<AnimationBeat<EnemyFrameId, TEvent>.Frame>().Select(frame => (frame.Shown, frame.Duration))];

    /// <summary>Writes the things that were enemies of the old game and are room objects of the Godot game.</summary>
    private void WriteObjects()
    {
        // The elevator's pad blinks whether it is at rest or carrying her.
        EngineSheetPictures pad = EnemyPictures("objects/elevator", EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.Elevator));
        new EngineObjectFile<ElevatorValues>(_tree, "objects/elevator.json")
            .PictureOffset(pad)
            .Timeline("rest", EngineTimelines.Of(
                ElevatorAnimations.Segments, ElevatorAnimations.StartingWith(ElevatorSegment.Idle), frame => PictureOf(pad, frame), static (NoAnimationCue _) => null))
            .With(v => v.LeavingUpSpeed = ElevatorMotionDefinitions.Speed)
            .With(v => v.LeavingDownSpeed = ElevatorMotionDefinitions.Speed)
            .With(v => v.LeavingDownSpeedIntoDoor = ElevatorMotionDefinitions.Speed)
            .With(v => v.ArrivingSpeed = ElevatorMotionDefinitions.Speed)
            .Write();

        WriteCeresDoors();
        WriteCeresSteam();
        WriteMorphBallEye();
        WriteGunship();
    }

    /// <summary>The gunship: its two halves, its hatch opening and closing, and the dust its engines raise.</summary>
    private void WriteGunship()
    {
        const string folder = "objects/gunship";
        EngineSheetPictures pictures = EnemyPictures(
            folder, EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.ShipTop), EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.ShipBottomEntrance));
        string Pad(string name, GunshipSegment segment)
        {
            string file = $"{folder}/{name}.json";
            _tree.WriteData(file, EngineTimelines.Of(
                GunshipAnimations.Segments, GunshipAnimations.StartingWith(segment), frame => PictureOf(pictures, frame), static (NoAnimationCue _) => null).Serialize());
            return file;
        }

        static EnemyFrameId Held(GunshipSegment segment) =>
            GunshipAnimations.Segments.Beats(segment).Select(beat => beat.ShownFrame).FirstOrDefault(frame => frame.HasValue)
            ?? throw new InvalidDataException($"The gunship's {segment} shows nothing.");

        // The dust clouds, in the order of the places they rise from.
        var dust = new List<string>();
        foreach (GunshipDustPlacement cloud in GunshipDustDefinitions.LiftoffClouds)
        {
            (List<IAnimationBeat<EnemyProjectileFrameId, GunshipDustCue>> lead, List<IAnimationBeat<EnemyProjectileFrameId, GunshipDustCue>>? cycle) =
                EngineTimelines.Played(GunshipDustAnimations.Segments, GunshipDustAnimations.StartingWith(cloud.Animation));
            string file = $"{folder}/dust_{EngineSheets.FileName(cloud.Animation.ToString())}.json";
            IEnumerable<string> frames = lead.Concat(cycle ?? []).Select(beat => beat.ShownFrame).Where(frame => frame.HasValue)
                .Select(frame => EnemySheetDefinitions.ProjectileFrameName(frame!.Value));
            EngineSheetPictures clouds = _sheets.CutSpawned(_tree, file[..file.LastIndexOf('.')], EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.ShipTop), frames);
            TimelineData timeline = EngineTimelines.Of(lead, cycle, frame => clouds.Of(EnemySheetDefinitions.ProjectileFrameName(frame)), static (GunshipDustCue _) => null);
            timeline.Offset = new() { X = clouds.OffsetX, Y = clouds.OffsetY };
            _tree.WriteData(file, timeline.Serialize());
            dust.Add(file);
        }

        // Its lights' glow: one of the room's changes of colours, on the pictures of both its sheets.
        string glow = $"{folder}/glow.json";
        IReadOnlyList<string> glowSheets =
        [
            _sheets.EnemySheet(EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.ShipTop)),
            _sheets.EnemySheet(EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.ShipBottomEntrance)),
        ];
        ColourStepsData glowing = ColourSteps(GunshipLightDefinitions.Glow, shade => ShadeChange(
            shade, AssetFamilyNames.EnemySheetDirectoryName, new Dictionary<string, IReadOnlyList<string>> { [folder] = glowSheets }));
        // Its band of lights pulses black to red, as the owner sees the cartridge's (2026-11-30): its reds lean to pink by
        // their blue, which is mostly taken out (the experiment of #3999).
        foreach (ColourStepData step in glowing.Steps)
        {
            foreach ((string _, Dictionary<string, string> changed) in step.Colours)
            {
                foreach (string from in changed.Select(swap => swap.Key).ToList())
                {
                    int colour = Convert.ToInt32(changed[from], 16);
                    changed[from] = $"{colour >> 16 & 0xff:x2}{colour >> 8 & 0xff:x2}{(colour & 0xff) / 5:x2}";
                }
            }
        }

        _tree.WriteData(glow, glowing.Serialize());

        new EngineObjectFile<GunshipValues>(_tree, "objects/gunship.json")
            .PictureOffset(pictures)
            .With(v => v.GlowFile = glow)
            .With(v => v.TopPicture = PictureOf(pictures, Held(GunshipSegment.TopHull)))
            .With(v => v.BottomPicture = PictureOf(pictures, Held(GunshipSegment.BottomHull)))
            .With(v => v.BottomBelowTop = GunshipMotionDefinitions.TopHullAboveSamus + GunshipMotionDefinitions.BottomHullBelowSamus)
            .With(v => v.PadAboveTop = GunshipMotionDefinitions.PadAboveTopHull)
            .With(v => v.DescentSlowsAbove = GunshipMotionDefinitions.LandingRestY - GunshipMotionDefinitions.LandingSlowsFromY)
            .With(v => v.PadClosed = Pad("pad_closed", GunshipSegment.BottomEntrancePad))
            .With(v => v.PadOpening = Pad("pad_opening", GunshipSegment.EntrancePadOpening))
            .With(v => v.PadClosing = Pad("pad_closing", GunshipSegment.EntrancePadClosing))
            .With(v => v.HoverSound = EngineNames.SoundOrStop(EnemySound.GunshipHover))
            .With(v => v.PadOpeningSound = EngineNames.SoundOrStop(RoomSound.GunshipPadOpening))
            .With(v => v.PadClosingSound = EngineNames.SoundOrStop(RoomSound.GunshipPadClosing))
            .With(v => v.SavingSound = EngineNames.Sound(SamusSound.Saving))
            .With(v => v.SavingUpdates = MessageBoxPauses.UpdatesBeforeGunshipSavingWait + GameplayMessageBoxDefinitions.Timing.GunshipSavingSoundFrames)
            .With(v => v.SavedMessageHoldUpdates = MessageHold(GameplayMessageId.SaveCompleted))
            .With(v => v.SavedMessageBeforeOpeningUpdates = UpdatesOf(pauses => pauses.BeginBeforeCompletionNotice()))
            .With(v => v.DustEffects = dust)
            .Write();
    }

    /// <summary>
    /// The eye in the wall by the Morph Ball: shut, opening and closing for each way it faces, its looks round the
    /// turn, and its sockets. The cartridge draws it in one room's colours in some rooms and another's in others, so a
    /// set of its pictures is cut for each look, its data names them by <see cref="LookPlaceholder"/>, and the room
    /// places it with the look it is drawn in there.
    /// </summary>
    private void WriteMorphBallEye()
    {
        const string folder = "objects/morph_ball_eye";
        string eye = EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.MorphBallEye);
        IReadOnlyList<EngineEnemyLook> drawnIn = _sheets.EnemyLooks(eye);
        string firstSet = $"{folder}_{drawnIn[0].Word}";
        EngineSheetPictures pictures = _sheets.Cut(_tree, AssetFamilyNames.EnemySheetDirectoryName, firstSet, drawnIn[0].Sheet);
        CutLooks(folder, eye, drawnIn, pictures);
        string Shown(EnemyFrameId frame)
        {
            string picture = PictureOf(pictures, frame);
            return picture.Length == 0 ? picture : folder + LookPlaceholder + picture[firstSet.Length..];
        }

        TimelineData Look(MorphBallEyeSegment segment) => EngineTimelines.Of(
            MorphBallEyeAnimations.Segments, MorphBallEyeAnimations.StartingWith(segment), Shown, static (NoAnimationCue _) => null);

        // The old game's looks go round from straight up, clockwise; the Godot game's from the right.
        IReadOnlyList<EnemyFrameId> looks = MorphBallEyeAnimations.AimFrames.InTurnOrder;
        if (looks.Count % 4 != 0)
            throw new InvalidDataException("The Morph Ball eye's looks do not divide a quarter turn evenly.");
        var aims = new List<string>();
        for (int index = 0; index < looks.Count; index++)
            aims.Add(Shown(looks[(index + looks.Count / 4) % looks.Count]));

        var mounts = new Dictionary<string, MorphBallEyeMountData>(StringComparer.Ordinal);
        foreach ((string side, MorphBallEyeMountSide mounted) in new[]
                 {
                     ("left", MorphBallEyeMountSide.Left), ("right", MorphBallEyeMountSide.Right),
                     ("above", MorphBallEyeMountSide.Above), ("below", MorphBallEyeMountSide.Below),
                 })
        {
            MorphBallEyeMountDefinition mount = MorphBallEyeGeometry.Mount(mounted);
            EnemyFrameId socket = MorphBallEyeAnimations.Segments.Beats(mount.Animation).Select(beat => beat.ShownFrame).FirstOrDefault(frame => frame.HasValue)
                ?? throw new InvalidDataException($"The Morph Ball eye's socket on its {side} side shows nothing.");
            mounts[side] = new MorphBallEyeMountData { Picture = Shown(socket), X = mount.Offset.X, Y = mount.Offset.Y };
        }

        // Where its look shares the face blocks' colours, as the Morph Ball rooms' look does, the cartridge's eye changes
        // with their glow; here it glows by a glow of its own, counted as theirs is, for the looks whose sheets have the
        // glow's shades. Another look is named by none of its levels and shows no change.
        const string glowFamily = AssetFamilyNames.EnemySheetDirectoryName;
        var glow = new List<ColourChangeData>();
        foreach (FaceBlockGlowLevel level in FaceBlockGlowAnimations.Cycle)
        {
            string shade = $"face-block-glow-{level}/0";
            Dictionary<string, IReadOnlyList<string>> places = drawnIn
                .Where(look => _sheets.HasShade(glowFamily, look.Sheet, shade))
                .ToDictionary(look => $"{folder}_{look.Word}", look => (IReadOnlyList<string>)[look.Sheet], StringComparer.Ordinal);
            if (places.Count == 0)
                throw new InvalidDataException($"None of the Morph Ball eye's looks has the face blocks' shade {shade}.");
            glow.Add(ShadeChange(shade, glowFamily, places));
        }

        new EngineObjectFile<MorphBallEyeValues>(_tree, "objects/morph_ball_eye.json")
            .PictureOffset(pictures)
            .With(v => v.TransitionUpdates = MorphBallEyeWatchDefinitions.TransitionDuration)
            .With(v => v.GlowUpdates = FaceBlockGlowDefinitions.FrameDuration)
            .With(v => v.Glow = glow)
            .With(v => v.ActivationSound = EngineNames.SoundOrStop(EnemySoundEffectDefinitions.EyeActivationSound))
            .With(v => v.BeamStopSound = EngineNames.SoundOrStop(EnemySoundEffectDefinitions.EyeRaySoundStop))
            .With(v => v.Aims = aims)
            .With(v => v.Mounts = mounts)
            .Timeline("closed_left", Look(MorphBallEyeSegment.FacingLeftClosed))
            .Timeline("closed_right", Look(MorphBallEyeSegment.FacingRightClosed))
            .Timeline("opening_left", Look(MorphBallEyeSegment.FacingLeftActivating))
            .Timeline("opening_right", Look(MorphBallEyeSegment.FacingRightActivating))
            .Timeline("closing_left", Look(MorphBallEyeSegment.FacingLeftDeactivating))
            .Timeline("closing_right", Look(MorphBallEyeSegment.FacingRightDeactivating))
            .Write();
    }

    /// <summary>
    /// The doors of the Ceres station, which slide open as Samus comes near and shut behind her, and the door of
    /// Ridley's room, which shuts as she comes in and is an ordinary door once he has gone.
    /// </summary>
    private void WriteCeresDoors()
    {
        RoomEnemyDefinition definition = RoomEnemyDefinitionCatalog.ById[EnemyDefinitionId.CeresDoor];
        (int halfWidth, int halfHeight) = (definition.Radius.X, definition.Radius.Y);

        EngineObjectFile<BarrierValues> Door(string file, EngineSheetPictures pictures, HorizontalDirection facing)
        {
            AnimationSegments<CeresDoorSegment, EnemyFrameId, CeresDoorCue> segments = CeresDoorAnimations.Segments(facing);
            // It slides shut a picture at a time, and open the same way backwards; shut, it shows its last picture.
            List<(EnemyFrameId Frame, int Updates)> closing = FramesOf(segments.Beats(CeresDoorSegment.Close));
            List<(EnemyFrameId Frame, int Updates)> shut = FramesOf(segments.Beats(CeresDoorSegment.ClosedWait));
            if (closing.Count == 0 || shut.Count == 0)
                throw new InvalidDataException("A Ceres door has no pictures of itself shutting, or of itself shut.");

            // Open, and as its room is set up, it waits unseen the same while before it looks how near she is.
            int[] waits = [.. new[] { CeresDoorSegment.Open, CeresDoorSegment.Door }.Select(segment =>
                segments.Beats(segment).OfType<AnimationBeat<EnemyFrameId, CeresDoorCue>.Pause>().Single().Duration)];
            if (waits[0] != waits[1])
                throw new InvalidDataException("A Ceres door waits one while open and another as its room is set up, and the Godot door rests in one look for both.");
            int open = waits[0];
            return new EngineObjectFile<BarrierValues>(_tree, file)
                .PictureOffset(pictures)
                // Nothing wears it down: it opens only by itself.
                .With(v => v.MaxHealth = 1)
                .With(v => v.AnyHit = 0)
                .With(v => v.OpenSound = EngineNames.Sound(RoomSound.CeresDoorOpening))
                .Collider("Solid", -halfWidth, -halfHeight, 2 * halfWidth, 2 * halfHeight)
                // It was an enemy that ignores shots, solid to Samus alone: shut, a shot is spent on its size unseen
                // and a plasma beam flies on, by the reactions its old definition comes to.
                .Collider("Hurtbox", -halfWidth, -halfHeight, 2 * halfWidth, 2 * halfHeight)
                .With(v => v.Reactions = EngineReactions.Of(RoomEnemyDefinitionCatalog.CeresDoorAndWall))
                // Shut or open it rests the cartridge's wait between two looks at how near Samus is, and looks again
                // each time that has played through.
                .Timeline("closed", FramesTimeline(pictures, [shut[0]], loops: false))
                .Timeline("opening", FramesTimeline(pictures, Enumerable.Reverse(closing), loops: false))
                .Timeline("open", NothingShownFor(open))
                .Timeline("closing", FramesTimeline(pictures, closing, loops: false));
        }

        EngineSheetPictures door = EnemyPictures("objects/ceres_door", EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.CeresDoor));
        foreach (HorizontalDirection facing in new[] { HorizontalDirection.Left, HorizontalDirection.Right })
            Door($"objects/ceres_door_{EngineNames.Side(facing)}.json", door, facing).Write();

        // The door of Ridley's room faces right. Held shut, it first shows itself sliding shut and then stays so.
        EngineSheetPictures ridleys = EnemyPictures("objects/ceres_ridley_room_door", EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.CeresRidleyRoomDoor));
        List<(EnemyFrameId Frame, int Updates)> sealing =
            FramesOf(CeresDoorAnimations.Segments(HorizontalDirection.Right).Beats(CeresDoorSegment.RidleyRoomDoor));
        if (sealing.Count == 0)
            throw new InvalidDataException("The door of Ridley's room has no pictures of itself shutting.");
        Door("objects/ceres_ridley_room_door.json", ridleys, HorizontalDirection.Right)
            .Timeline("sealing", FramesTimeline(ridleys, sealing, loops: false))
            // Held shut, it looks whether Ridley has gone each time the cartridge's wait has played through.
            .Timeline("sealed", FramesTimeline(ridleys, [(sealing[^1].Frame, CeresDoorAnimations.Segments(HorizontalDirection.Right)
                .Beats(CeresDoorSegment.RidleyRoomDoorWait).OfType<AnimationBeat<EnemyFrameId, CeresDoorCue>.Pause>().Single().Duration)], loops: false))
            .Write();

        // The blocked way to the elevator, which the station's self-destruct blows apart.
        EngineSheetPictures blocked = EnemyPictures("objects/ceres_elevator_door", EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.CeresElevatorDoor));
        new EngineObjectFile<CeresElevatorDoorValues>(_tree, "objects/ceres_elevator_door.json")
            .PictureOffset(blocked)
            .With(v => v.BlockedPicture = PictureOf(blocked, EnemyFrameId.CeresElevatorDoorBlocked))
            .With(v => v.ExplosionEffect = DustFile(DustExplosionAnimation.SmallExplosion))
            .With(v => v.SmokeEffect = DustFile(DustExplosionAnimation.Smoke))
            .With(v => v.ExplosionSound = EngineNames.Sound(EnemySound.BigExplosion))
            .With(v => v.Glow = CeresElevatorRoomGlow())
            .Write();

        // Once Ridley has escaped the old game draws the station's doors in other colours. The pictures are written
        // once, in their sheets' own; the change of colours is written beside them, place by place, and the rooms'
        // doors are shown it where they are drawn.
        var doorSheets = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
        {
            ["objects/ceres_door"] = [_sheets.EnemySheet(EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.CeresDoor))],
            ["objects/ceres_ridley_room_door"] = [_sheets.EnemySheet(EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.CeresRidleyRoomDoor))],
            ["objects/ceres_elevator_door"] = [_sheets.EnemySheet(EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.CeresElevatorDoor))],
        };
        _tree.WriteData("objects/ceres_doors_escaping.json", new DoorColoursData
        {
            Colours = ShadeChange(SuperMetroid.Core.Areas.Ceres.Artwork.CeresDoorShades.Escaping.Key, AssetFamilyNames.EnemySheetDirectoryName, doorSheets),
        }.Serialize());
    }

    /// <summary>
    /// The steam of the Ceres station: a vent puffs, its plume reaching farther with each picture, and then rests.
    /// What it covers follows the plume; touching it is a hit that does no damage.
    /// </summary>
    private void WriteCeresSteam()
    {
        EngineSheetPictures pictures = EnemyPictures("objects/ceres_steam", EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.SteamVent));
        RoomEnemyDefinition definition = RoomEnemyDefinitionCatalog.ById[EnemyDefinitionId.SteamVent];
        foreach ((string name, CeresSteamWay way) in new[]
                 {
                     ("up", CeresSteamWay.Up), ("down", CeresSteamWay.Down), ("left", CeresSteamWay.Left), ("right", CeresSteamWay.Right),
                 })
        {
            var steps = new List<TimelineStepData>();
            foreach (IAnimationBeat<EnemyFrameId, CeresSteamCueKind> beat in way.Segments.Beats(CeresSteamSegment.Puffing))
            {
                if (beat is not AnimationBeat<EnemyFrameId, CeresSteamCueKind>.Frame frame)
                    throw new InvalidDataException("A puff of Ceres steam has a beat that is not a picture.");
                if (!CeresSteamCollisionDefinitions.Plumes.TryGetValue(frame.Shown, out EnemyHitboxRectangle? plume))
                    throw new InvalidDataException($"The steam picture {frame.Shown} has no plume given for it.");
                // The old rectangle names its last column and row; the Godot game's region is a width and a height.
                string reach = plume is { } covers
                    ? $"area:{covers.Left}:{covers.Top}:{covers.Right - covers.Left + 1}:{covers.Bottom - covers.Top + 1}"
                    : "safe";
                steps.Add(new TimelineStepData { Picture = PictureOf(pictures, frame.Shown), Updates = frame.Duration, Cues = [reach] });
            }

            // Between puffs it shows nothing and covers nothing.
            steps.Add(new TimelineStepData { Picture = "", Updates = CeresSteamAnimations.RestUpdates, Cues = ["safe"] });
            var steam = new EngineObjectFile<HazardValues>(_tree, $"objects/ceres_steam_{name}.json")
                .PictureOffset(pictures)
                .With(v => v.HitDamage = definition.Damage)
                .Timeline("rest", new TimelineData { Steps = steps, LoopsTo = 0 });
            if (definition.Damage == 0)
                steam.With(v => v.HitsWithoutDamage = true);
            steam.Write();
        }
    }
}
