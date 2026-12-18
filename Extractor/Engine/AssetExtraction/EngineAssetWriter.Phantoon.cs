using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.Core;
using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Bosses.Phantoon;
using SuperMetroid.Core.Bosses.Phantoon.Artwork;
using SuperMetroid.Core.Compatibility;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Enemies.Projectiles;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>Phantoon and its flames.</summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The scene of one of Phantoon's flames.</summary>
    private const string PhantoonFlameScene = "res://game/bosses/phantoon/phantoon_flame.tscn";

    /// <summary>Writes Phantoon: its body's and parts' timelines, where it can be hit, its path, its rains, its sounds and its flames.</summary>
    private void WritePhantoon()
    {
        const string file = "bosses/phantoon.json";
        BossBody body = CutBossBody("Phantoon", file[..file.LastIndexOf('.')]);
        var phantoon = BossWithBody<PhantoonValues>(file, EnemyDefinitionId.PhantoonBody, body, EnemyFrameId.PhantoonBody);
        (int X, int Y) origin = body.Anchor(EnemyFrameId.PhantoonBody);

        static string? Cue(PhantoonPartCue cue) => cue switch
        {
            PhantoonPartCue.PlayMaterializationSound => "appear_sound",
            PhantoonPartCue.BeginEyeTracking => "begin_tracking",
            PhantoonPartCue.PickNewPattern => "pick_pattern",
            PhantoonPartCue.SpawnCasualFlame => "flame",
            _ => throw new InvalidDataException($"Phantoon's animation raises {cue}, which this does not know."),
        };

        void Part(string name, PhantoonPartSegment segment) =>
            phantoon.Timeline(name, BossBodyTimeline(body, PhantoonAnimations.Segments, PhantoonAnimations.StartingWith(segment), origin, Cue));

        Part("body", PhantoonPartSegment.Body);
        Part("eye_open", PhantoonPartSegment.EyeOpen);
        Part("eye_close", PhantoonPartSegment.EyeClose);
        Part("eye_close_and_pick", PhantoonPartSegment.EyeCloseAndPickNewPattern);
        Part("eyeball_centred", PhantoonPartSegment.EyeballCentered);
        Part("mouth_idle", PhantoonPartSegment.MouthInitial);
        Part("mouth_spawn_flame", PhantoonPartSegment.MouthSpawnFlame);
        Part("tentacles", PhantoonPartSegment.Tentacles);
        foreach (KeyValuePair<CompassDirection, PhantoonPartSegment> gaze in PhantoonPatternDefinitions.EyeGazeAnimations)
            Part("eye_looking_" + EngineSheets.FileName(gaze.Key.ToString()), gaze.Value);

        // Where it can be touched and shot: its body, its eye and its three tentacles, each from its place. The old
        // probe meets a shot and Samus's touch on different edges of a box, a pixel apart, so each is written twice.
        void Sized(string name, Box rect) => phantoon.Collider(
            name, rect.Left, rect.Top, rect.Width, rect.Height);
        void Area(string name, EnemyCollisionHitbox box)
        {
            Sized(name, EngineEnemy.ShotRect(box));
            Sized(name == "EyeHurt" ? "EyeTouch" : name + "Touch", EngineEnemy.TouchRect(box));
        }

        Area("Body", PhantoonCollisionDefinitions.Body);
        Area("EyeHurt", PhantoonCollisionDefinitions.Eye);
        Area("LeftTentacle", PhantoonCollisionDefinitions.LeftTentacle);
        Area("RightTentacle", PhantoonCollisionDefinitions.RightTentacle);
        Area("CentreTentacle", PhantoonCollisionDefinitions.CenterTentacle);

        // The point at its middle, which alone takes shots on the update its body turns solid: a box of no size in
        // the old game, which a shot meets as it meets any box's left and top edge.
        Sized("Centre", EngineEnemy.ShotRect(
            PhantoonSolidifyingCentre.Centre.X, PhantoonSolidifyingCentre.Centre.Y, PhantoonSolidifyingCentre.Centre.X, PhantoonSolidifyingCentre.Centre.Y));

        // Its path: a digit a step, as on a number pad, which is how the Godot Phantoon reads it.
        (char Digit, int X, int Y)[] pad = [('1', -1, 1), ('2', 0, 1), ('3', 1, 1), ('4', -1, 0), ('6', 1, 0), ('7', -1, -1), ('8', 0, -1), ('9', 1, -1)];
        if (PhantoonPathDefinitions.Steps.Count != pad.Length
            || pad.Any(key => !PhantoonPathDefinitions.Steps.TryGetValue(key.Digit, out Offset16<RoomPixels> step) || step.X != key.X || step.Y != key.Y))
            throw new InvalidDataException("Phantoon's path is not written a digit a step as on a number pad.");

        // Its rains, in the order a number rolled picks them; the first rain falls from the first or the third.
        IReadOnlyList<PhantoonRainPattern> rains = [.. EngineNames.Each(PhantoonRainPatternDefinitions.LaterRain)];
        if (rains.Count != 8 || rains[0] != PhantoonRainPatternDefinitions.FirstRainFromLeftHalf || rains[2] != PhantoonRainPatternDefinitions.FirstRainFromRightHalf)
            throw new InvalidDataException("Phantoon's rains are not eight, with its first rain's two places first and third, as the Godot Phantoon takes them.");

        const string family = AssetFamilyNames.BossBodySheetDirectoryName;
        string sheet = _sheets.SheetNamed(family, BossBodySheetPrefix + body.Boss);
        // Its pictures of each band of its health, as that band colours them.
        IReadOnlyList<PhantoonHealthBand> bands = PhantoonHealthBandDefinitions.HighestFirst;
        for (int band = 0; band < bands.Count; band++)
        {
            _sheets.CutShade(_tree, family, file[..file.LastIndexOf('.')] + "_health_" + band.ToString(System.Globalization.CultureInfo.InvariantCulture), sheet,
                PhantoonShades.Body(PhantoonBodyLook.Health(bands[band])).Key);
        }

        static DigitFieldData Field(RandomSampleField field) => new() { From = field.Shift, Digits = field.Width };

        if (PhantoonSoundDefinitions.StartingFlame != PhantoonSoundDefinitions.CasualFlame)
            throw new InvalidDataException("Phantoon's opening flames and the flames of its mouth sound different, where the Godot Phantoon has one sound for both.");
        phantoon
            .With(v => v.FadeSteps = PhantoonColorDefinitions.BodyFadeSteps)
            .With(v => v.RoundDamage = PhantoonPatternDefinitions.RoundDamageThreshold)
            .With(v => v.DeathDrops = PhantoonArenaDefinitions.DeathDropCount)
            // Where the cartridge puts his body as what is left of him is cleared away, by its whole pixels: read off
            // the 13% movie's trace, as the old code does not keep it.
            .With(v => v.ClearedPlace = At(384, 128))
            .With(v => v.BigExplosionEffect = DustFile(DustExplosionAnimation.BigExplosion))
            .With(v => v.SmallExplosionEffect = DustFile(DustExplosionAnimation.SmallExplosion))
            .With(v => v.FlameSound = EngineNames.Sound(PhantoonSoundDefinitions.CasualFlame))
            .With(v => v.SpiralSound = EngineNames.Sound(PhantoonSoundDefinitions.FlameSpiral))
            .With(v => v.ShotCry = EngineNames.Sound(PhantoonSoundDefinitions.ShotCry))
            .With(v => v.DyingCry = EngineNames.Sound(PhantoonSoundDefinitions.DyingCry))
            .With(v => v.RageSound = EngineNames.Sound(PhantoonRageDefinitions.WaveSound))
            .With(v => v.BigExplosionSound = EngineNames.Sound(PhantoonSoundDefinitions.DeathExplosionSounds[DustExplosionAnimation.BigExplosion]))
            .With(v => v.SmallExplosionSound = EngineNames.Sound(PhantoonSoundDefinitions.DeathExplosionSound))
            // His door's changes: the top block of its column is held solid from his turn (PhantoonDoorObjects), and
            // the door is drawn, for the fight or as it was, on the change's first update, as the room's objects take theirs.
            .With(v => v.FightDoor = new PhantoonDoorData
            {
                Held = FightDoorHeldPatch,
                Closes = new PatchSequenceData { Steps = [new PatchStepData { Reverts = FightDoorHeldPatch, Patch = FightDoorPatch }] },
                Opens = new PatchSequenceData { Steps = [new PatchStepData { Reverts = FightDoorPatch }] },
            })
            .With(v => v.Path = PhantoonPathDefinitions.Directions)
            .With(v => v.RainPatterns = EngineNames.List(rains.Select(rain => new PhantoonRainData
            {
                PathPlace = rain.PathPlace,
                X = (int)rain.BodyPosition.X,
                Y = (int)rain.BodyPosition.Y,
            })))
            .With(v => v.AppearSounds = [.. PhantoonSoundDefinitions.MaterializationSounds.Select(sound => EngineNames.SoundOrStop(sound))])
            // Its colours change as it is worn down: its pictures are kept once for each band of its health.
            .With(v => v.HealthBands = EngineNames.List(bands.Select(band => band.MinimumHealth)))
            .PictureSets("{health}")
            .With(v => v.ScatteredDrops = Drops(phantoon.Definition.Drops) ?? throw new InvalidDataException("Phantoon scatters nothing when it is gone."))

            // The ship's power coming back over its room once it is gone: the room's own pictures at each step of
            // the way to their powered colours, the last of which stays.
            .With(v => v.PowerOn = EngineNames.List(Enumerable.Range(1, PhantoonColorDefinitions.PowerOnSteps).Select(step => ChangePartWay(
                ShadeChange(PhantoonShades.Powered.Key, RoomPlacesOf(EnemyDefinitionId.PhantoonBody)),
                new SuperMetroid.Core.Assets.FadeLevel(step, PhantoonColorDefinitions.PowerOnSteps)))))
            .With(v => v.DropScatter = new ScatterData
            {
                X = (int)PhantoonArenaDefinitions.DeathDropOrigin.X,
                Y = (int)PhantoonArenaDefinitions.DeathDropOrigin.Y,
                Across = Field(EnemyDropScatterDefinitions.NarrowArenaHorizontalScatter),
                Down = Field(EnemyDropScatterDefinitions.ArenaBandVerticalScatter),
            });
        // It leaves nothing of its own as it goes: what it scatters is all.
        phantoon.Data.Drops = null;
        phantoon.Data.Death = null;

        // Its flames. Each is a projectile of a class of its own, which Phantoon tells what to do.
        static string? FlameCue(PhantoonFlameCue cue) => cue switch
        {
            PhantoonFlameCue.Delete => "end",
            // What a flame put out leaves is in its shot.
            PhantoonFlameCue.SpawnDrop => null,
            _ => throw new InvalidDataException($"A flame of Phantoon's raises {cue}, which this does not know."),
        };
        string Flame(string name, PhantoonFlameSegment segment) =>
            phantoon.SpawnedTimeline(name, PhantoonFlameAnimations.Segments, PhantoonFlameAnimations.StartingWith(segment), FlameCue);

        // A dropped flame that hits the ground shows its splash and rests on it: the old game's list holds that one
        // picture until the flame's own routine sets it leaping. The Godot timeline rests on it too and never ends,
        // for a flame whose timeline ended would be gone with it.
        string Landing()
        {
            Animation<PhantoonFlameSegment> hitGround = PhantoonFlameAnimations.StartingWith(PhantoonFlameSegment.CasualHitGround);
            (List<IAnimationBeat<EnemyProjectileFrameId, PhantoonFlameCue>> shown, List<IAnimationBeat<EnemyProjectileFrameId, PhantoonFlameCue>>? round) =
                EngineTimelines.Played(PhantoonFlameAnimations.Segments, hitGround);
            if (hitGround.End != AnimationEnd.Holds || round is not null || shown.Count != 1 || shown[0].ShownFrame is not { } splash)
                throw new InvalidDataException("A dropped flame of Phantoon's that hits the ground does not hold one picture, as the Godot flame's landing does.");
            return phantoon.SpawnedPicture("flame_landing", splash);
        }

        string burning = Flame("flame_burning", PhantoonFlameSegment.Burning);
        phantoon.ProjectileData("bosses/phantoon_flame.json", new PhantoonFlameValues
            {
                Gravity = EngineNames.Number(PhantoonFlameMotionDefinitions.FlameGravity),
                RingRadius = PhantoonFlameMotionDefinitions.IntroCircleRadius,
                RingHoldUpdates = PhantoonFlameMotionDefinitions.IntroCircleHoldUpdates,
                LandingDrop = PhantoonArenaDefinitions.FlameLandingDrop,
                // The old game keeps the pause in a flame's own state, which starts it at its whole length.
                LandingPause = new PhantoonCasualFlameState().LandingPause.UpdatesLeft,
                LeapSpeed = (int)-PhantoonArenaDefinitions.CasualRiseSpeed.Pixels,
                DriftSpeed = EngineNames.Number(PhantoonArenaDefinitions.CasualDriftSpeed),
                FallingTimeline = Flame("flame_falling", PhantoonFlameSegment.CasualFallingKindling),
                LandingTimeline = Landing(),
                BurningTimeline = burning,
                RestingTimeline = Flame("flame_resting", PhantoonFlameSegment.CasualResting),
                RainImpactTimeline = Flame("flame_rain_impact", PhantoonFlameSegment.RainImpact),
                RainSound = EngineNames.Sound(PhantoonFlameMotionDefinitions.RainFallSound),
            }.Serialize());
        // The Godot flame leaps a pixel slower at each of its two bounces after the first.
        if (PhantoonArenaDefinitions.CasualFirstBounceSpeed != PhantoonArenaDefinitions.CasualRiseSpeed + SignedEightEight.FromPixels(1)
            || PhantoonArenaDefinitions.CasualLaterBounceSpeed != PhantoonArenaDefinitions.CasualRiseSpeed + SignedEightEight.FromPixels(2))
            throw new InvalidDataException("A flame of Phantoon's does not bounce a pixel slower each time, as the Godot flame does.");

        // A flame Samus's shot puts out dies down where it is, still a flame to the touch, and may leave something once
        // it has died down.
        (List<IAnimationBeat<EnemyProjectileFrameId, PhantoonFlameCue>> dying, List<IAnimationBeat<EnemyProjectileFrameId, PhantoonFlameCue>>? dyingCycle) =
            EngineTimelines.Played(PhantoonFlameAnimations.Segments, PhantoonFlameAnimations.StartingWith(PhantoonFlameSegment.Dying));
        string putOut = phantoon.SpawnedTimelineAt($"{phantoon.Folder}/flame_put_out.json", dying, dyingCycle, EnemySheetDefinitions.ProjectileFrameName,
            static (PhantoonFlameCue _) => null);
        phantoon.Shot("flame", RoomEnemyProjectileKind.PhantoonDestroyableFlame, (_, shot, projectile) =>
            {
                shot.Scene = PhantoonFlameScene;
                projectile.Timeline = burning;
                projectile.PictureOffset = EngineEnemy.NoOffset();
                projectile.MeetingTerrain = ProjectileTerrain.PassesThrough;
                projectile.ShotTimeline = putOut;
                if (Drops(EnemyDrops.Rolling(PhantoonFlameSpawnDefinitions.ShotFlameDropChances)) is { } drops)
                    projectile.Drops = drops;
            })
            .Shot("starting_flame", RoomEnemyProjectileKind.PhantoonStartingFlame, (flames, shot, projectile) =>
            {
                shot.Scene = PhantoonFlameScene;
                projectile.Timeline = flames.SpawnedTimeline("flame_starting", PhantoonFlameAnimations.Segments,
                    PhantoonFlameAnimations.StartingWith(PhantoonFlameSegment.StartingFlame), FlameCue);
                projectile.PictureOffset = EngineEnemy.NoOffset();
                projectile.MeetingTerrain = ProjectileTerrain.PassesThrough;
            })
            .Write();
    }
}
