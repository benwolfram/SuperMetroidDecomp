using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.Core.Bosses.SporeSpawn;
using SuperMetroid.Core.Bosses.SporeSpawn.Artwork;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Enemies.Deaths;
using SuperMetroid.Core.Enemies.EffectActors;
using SuperMetroid.Core.Enemies.Projectiles;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.World.RoomStates;
using SoundRequestPriority = SuperMetroid.Core.Compatibility.SoundRequestPriority;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>Spore Spawn: the pod, its stalk, the places its spores come from, the spores, and the ceiling it brings down.</summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The name of the patch that is Spore Spawn's ceiling open.</summary>
    private const string SporeSpawnCeilingOpenPatch = "ceiling_open";

    /// <summary>Writes Spore Spawn, its spore and the patches of its ceiling.</summary>
    private void WriteSporeSpawn()
    {
        const string sporeScene = "res://game/bosses/spore_spawn/spore_spawn_spore.tscn", sporeFile = "bosses/spore_spawn_spore.json";
        var boss = Enemy<SporeSpawnValues>("bosses/spore_spawn.json", EnemyDefinitionId.SporeSpawn);
        SortedDictionary<string, string> roomPlaces = RoomPlacesOf(EnemyDefinitionId.SporeSpawn);

        // Its other colours, how hurt it is and each step of its hardening, are changes of the colours of its body's
        // pictures and of its stalk's, each cut from sheets of its own.
        const string enemyFamily = AssetFamilyNames.EnemySheetDirectoryName;
        string sporeSpawnKey = EnemyDefinitionIdKeys.Written.Of(EnemyDefinitionId.SporeSpawn);
        IReadOnlyList<string> bodySheets = [_sheets.EnemySheet(sporeSpawnKey)];
        IReadOnlyList<string> stalkSheets = [_sheets.SheetHolding(sporeSpawnKey, EnemySheetDefinitions.ProjectileFrameName(EnemyProjectileFrameId.SporeSpawnStalk))];
        ColourChangeData BodyColours(string shade) =>
            ShadeChange(shade, enemyFamily, new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { [boss.Folder] = bodySheets });
        ColourChangeData StalkColours(string shade) =>
            ShadeChange(shade, enemyFamily, new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { [$"{boss.Folder}/stalk"] = stalkSheets });

        // The ceiling crumbles through each frame of the old change and is left as its last, the patch a room where
        // it has been beaten begins with.
        PatchSequenceData ceiling = TerrainChangeAt(
            StatesHolding(EnemyDefinitionId.SporeSpawn), "ceiling_crumbles", SporeSpawnCeilingMutationDefinitions.Block,
            SporeSpawnCeilingMutationDefinitions.Changes[SporeSpawnCeilingMutation.Crumble],
            AssetFamilyNames.RoomObjectSporeSpawnCeilingVisualDirectoryName,
            static draw => draw is RoomObjectFrameDraw<SporeSpawnCeilingDraw> framed
                ? (SporeSpawnCeilingDrawKeys.Written.Of(framed.Frame), SporeSpawnCeilingDraws.Family.Shape(framed.Frame))
                : throw new InvalidDataException("Spore Spawn's ceiling shows something that is not one of its own frames."),
            leaves: SporeSpawnCeilingOpenPatch);

        // The spores: where each emitter is from where Spore Spawn hangs, and how far below it a spore is gone.
        int[] emitterHeights = [.. SporeSpawnProjectileDefinitions.Emitters.Select(emitter => emitter.Place.Y).Distinct()];
        if (emitterHeights.Length != 1)
            throw new InvalidDataException("Spore Spawn's emitters are at different heights, which the one fall its spores are given cannot say.");

        static string Movement(SporeSpawnMovement movement) => movement switch
        {
            SporeSpawnMovement.Idle => "idle",
            SporeSpawnMovement.Descending => "descending",
            SporeSpawnMovement.Moving => "moving",
            SporeSpawnMovement.SetupDeath => "setup_death",
            SporeSpawnMovement.Dying => "dying",
            _ => throw new InvalidDataException($"Spore Spawn moves as {movement}, which this does not know."),
        };
        static string? Cue(SporeSpawnCue cue) => cue switch
        {
            SporeSpawnCue.ShowDeathShade shown => "shade:" + HardeningSet(shown.DeathShadeStep),
            SporeSpawnCue.QueueSound queued => EngineNames.SoundCue(queued.Sound),
            SporeSpawnCue.SetMovement set => "movement:" + Movement(set.Movement),
            // A swing the old game turns counterclockwise goes forward through its angles.
            SporeSpawnCue.SetSway sway => $"sway:{sway.Radius.Pixels}:{SwayTurn(sway.Step)}",
            SporeSpawnCue.SetSporeGeneration spores => spores.SporeGenerationSuppressed ? "spores:off" : "spores:on",
            SporeSpawnCue.Signal { Kind: SporeSpawnCueKind.WidenSway } => "widen",
            SporeSpawnCue.Signal { Kind: SporeSpawnCueKind.ReopenToHits } => "reopen",
            SporeSpawnCue.Signal { Kind: SporeSpawnCueKind.Harden } => "harden",
            SporeSpawnCue.Signal { Kind: SporeSpawnCueKind.RequestDeathDrops } => "drops",
            SporeSpawnCue.Signal { Kind: SporeSpawnCueKind.SpawnHardeningDust } => "hardening_dust",
            SporeSpawnCue.Signal { Kind: SporeSpawnCueKind.SpawnDyingExplosion } => "dying_explosion",
            _ => throw new InvalidDataException($"Spore Spawn's animation raises {cue}, which this does not know."),
        };

        // The core takes no beam that is not charged, whatever the table says of it; a charged one does the charged
        // damage, and whether one with ice in it freezes the boss in place of killing it is still as the table says
        // of the beam it is.
        static EnemyWeaponVulnerability Unharmed(EnemyWeaponVulnerability beam) => beam with { Multiplier = WeaponDamageFactor.None };
        static EnemyBeamFamilyVulnerability NoBeam(EnemyBeamFamilyVulnerability beams) =>
            new(Unharmed(beams.Plain), Unharmed(beams.Wave), Unharmed(beams.Ice), Unharmed(beams.IceWave));
        EnemyVulnerabilities table = boss.Definition.Vulnerability;
        RoomEnemyDefinition core = boss.Definition with
        {
            Vulnerability = table with { Power = NoBeam(table.Power), Spazer = NoBeam(table.Spazer), Plasma = NoBeam(table.Plasma) },
        };

        boss.BodyColliders("Solid")
            .With(v => v.Reactions = EngineReactions.Of(core))
            .With(v => v.StartRise = SporeSpawnArenaDefinitions.FightStartRise)
            .With(v => v.DescentSpeed = SporeSpawnArenaDefinitions.DescentSpeed)
            .With(v => v.CeilingAbove = SporeSpawnArenaDefinitions.CentreY - SporeSpawnArenaDefinitions.CeilingY)
            .With(v => v.StalkAnchorAbove = -SporeSpawnArenaDefinitions.StalkAnchorAboveBody.Y)
            .With(v => v.StalkBodyGap = SporeSpawnArenaDefinitions.StalkBodyGap)
            .With(v => v.VerticalSwayNarrowing = SporeSpawnArenaDefinitions.VerticalSwayNarrowing)
            .With(v => v.WidenedSwayLimit = SporeSpawnArenaDefinitions.WidenedSwayLimit)
            .With(v => v.SwayWidening = SporeSpawnArenaDefinitions.SwayWidening)
            .With(v => v.FastSwingBelow = SporeSpawnHealthBandDefinitions.FastSwingBelow)
            .With(v => v.FastSwayStep = SporeSpawnArenaDefinitions.FastSwayStep.ToTrigonometryAngle().RawValue)
            .With(v => v.DeathDrops = SporeSpawnArenaDefinitions.DeathDrops)
            .With(v => v.DustEffect = DustFile(DustExplosionAnimation.BigDustCloud))
            .With(v => v.CeilingDustEffect = EffectFile(RoomEffectActorKind.BigDustCloud))
            .With(v => v.ExplosionEffect = EffectFile(RoomEffectActorKind.SmallExplosion))
            .With(v => v.HardeningSound = EngineNames.Sound(SporeSpawnSoundDefinitions.HardeningDust))
            .With(v => v.ExplosionSound = EngineNames.Sound(SporeSpawnSoundDefinitions.DyingExplosion))
            .With(v => v.CeilingCrumble = ceiling)
            .With(v => v.Emitters = EngineNames.List(SporeSpawnProjectileDefinitions.Emitters.Select(emitter => new SporeEmitterData
            {
                X = emitter.Place.X - SporeSpawnArenaDefinitions.CentreX,
                Y = emitter.Place.Y - SporeSpawnArenaDefinitions.CentreY,
                Drift = EngineNames.Side(emitter.Drift),
            })))
            .With(v => v.Poses = SporeSpawnPoses())
            .With(v => v.HealthShades = EngineNames.List(SporeSpawnHealthBandDefinitions.HighestFirst.Select(band => new SporeSpawnShadeData
            {
                Health = band.MinimumHealth,
                Body = BodyColours(SporeSpawnShades.Health(band).Key),
                Stalk = StalkColours(SporeSpawnShades.Health(band).Key),
            })))
            .With(v => v.HardeningColours = EngineNames.List(SporeSpawnDeathFadeStep.All.Select(step => new SporeSpawnHardeningData
            {
                Shade = HardeningSet(step),
                Body = BodyColours(SporeSpawnShades.DeathSprite(step).Key),
                Stalk = StalkColours(SporeSpawnShades.DeathSprite(step).Key),
                // Each step of its hardening lays the room's level and then its background in the husk's colours.
                Room = ShadeChange($"{SporeSpawnShades.DeathLevel(step).Key}+{SporeSpawnShades.DeathBackground(step).Key}", roomPlaces),
            })));

        foreach ((string name, SporeSpawnBodySegment segment) in new[]
                 {
                     ("husk", SporeSpawnBodySegment.Husk), ("awaiting_descent", SporeSpawnBodySegment.AwaitingDescent),
                     ("fight_started", SporeSpawnBodySegment.FightStarted), ("open_and_stop", SporeSpawnBodySegment.OpenAndStop),
                     ("close_and_move", SporeSpawnBodySegment.CloseAndMove), ("death", SporeSpawnBodySegment.Death),
                 })
        {
            boss.Timeline(name, EngineEnemy.WithPoseCues(
                EngineTimelines.Of(SporeSpawnAnimations.Segments, SporeSpawnAnimations.StartingWith(segment), boss.Picture, Cue)));
        }

        // The stalk and the emitters, which the old game drew as things Spore Spawn launched and kept by it.
        static string? Release(SporeSpawnCeilingCue cue) => cue == SporeSpawnCeilingCue.SpawnSpore
            ? "spore"
            : throw new InvalidDataException($"Spore Spawn's ceiling raises {cue}, which this does not know.");
        boss.SpawnedLook("stalk", SporeSpawnProjectileAnimations.CeilingSegments, SporeSpawnProjectileAnimations.StartingWith(SporeSpawnCeilingSegment.Stalk), Release)
            .SpawnedLook("emitter_closed", SporeSpawnProjectileAnimations.CeilingSegments, SporeSpawnProjectileAnimations.StartingWith(SporeSpawnCeilingSegment.SpawnerClosed), Release)
            .SpawnedLook("emitter_release", SporeSpawnProjectileAnimations.CeilingSegments, SporeSpawnProjectileAnimations.StartingWith(SporeSpawnCeilingSegment.SpawnerRelease), Release);

        // A spore drifts through everything and is taken away at the floor; shot, it bursts and may leave something.
        static string? Burst(SporeSpawnSporeCue cue) => cue switch
        {
            SporeSpawnSporeCue.SetImpactProperties => "harmless",
            // The cry of a death, which joins only an empty queue.
            SporeSpawnSporeCue.QueueKilledSound => EngineNames.SoundCue(EnemyDeathsAndDrops.EnemyKilledSound, SoundRequestPriority.WhenIdle),
            SporeSpawnSporeCue.RequestDrop => "drop",
            // It takes itself away, which a timeline does by ending.
            SporeSpawnSporeCue.Delete => null,
            _ => throw new InvalidDataException($"A spore's animation raises {cue}, which this does not know."),
        };
        string burst = boss.SpawnedTimeline("spore_burst", SporeSpawnProjectileAnimations.SporeSegments,
            SporeSpawnProjectileAnimations.StartingWith(SporeSpawnSporeSegment.SporeShot), Burst);
        boss.Shot("spore", RoomEnemyProjectileKind.SporeSpawnSpore, static (spawn, shot, projectile) =>
            {
                shot.Scene = sporeScene;
                projectile.Timeline = spawn.SpawnedTimeline("spore", SporeSpawnProjectileAnimations.SporeSegments,
                    SporeSpawnProjectileAnimations.StartingWith(SporeSpawnSporeSegment.Spore), Burst);
                projectile.PictureOffset = EngineEnemy.NoOffset();
                projectile.MeetingTerrain = ProjectileTerrain.PassesThrough;
                projectile.Drops = Drops(EnemyDrops.Rolling(SporeSpawnProjectileDefinitions.SporeDropChances))
                    ?? throw new InvalidDataException("A spore drops nothing.");
            })
            .Write();

        _tree.WriteData(sporeFile, new SporeSpawnSporeValues
        {
            FallDistance = SporeSpawnArenaDefinitions.SporeFloorY - emitterHeights[0],
            BurstTimeline = burst,
            Drift = [.. SporeSpawnProjectileDefinitions.Drift.Select(step => At(step.X, step.Y))],
        }.Serialize());
    }

    /// <summary>The name of one step of Spore Spawn's hardening.</summary>
    private static string HardeningSet(SporeSpawnDeathFadeStep step) => $"hardening_{step.Step}";

    /// <summary>How many angle steps a swing of Spore Spawn's turns each update: forward for one the old game turns counterclockwise.</summary>
    private static int SwayTurn(TurnStep step)
    {
        int steps = step.PerUpdate.ToTrigonometryAngle().RawValue;
        return step.Direction == RotationDirection.Counterclockwise ? steps : -steps;
    }

    /// <summary>
    /// Where Spore Spawn's parts are for each of its frames. The old game strikes the first of a frame's hitboxes a
    /// shot overlaps, so one that lies wholly inside an earlier one is never struck and is left out. What is left is
    /// the shell's pieces, which turn shots away, and at most one piece that takes them: the core.
    /// </summary>
    private static Dictionary<string, SporeSpawnPoseData> SporeSpawnPoses()
    {
        var poses = new Dictionary<string, SporeSpawnPoseData>(StringComparer.Ordinal);
        foreach ((EnemyFrameId frame, EnemyCollisionComponent[] components) in SporeSpawnCollisionDefinitions.FrameComponents)
        {
            var struck = new List<EnemyCollisionHitbox>();
            foreach (EnemyCollisionComponent component in components)
            {
                if (component.Offset != Offset16<RoomPixels>.Zero)
                    throw new InvalidDataException($"A piece of Spore Spawn's frame {frame} lies away from its place, which its poses do not say.");
                foreach (EnemyCollisionHitbox hitbox in component.Hitboxes)
                {
                    if (!struck.Any(over => over.Left <= hitbox.Left && over.Top <= hitbox.Top && over.Right >= hitbox.Right && over.Bottom >= hitbox.Bottom))
                        struck.Add(hitbox);
                }
            }

            // In the order a shot meets them: the shell above and below, the core, the crown.
            List<EnemyCollisionHitbox> shell = [.. struck.Where(hitbox => hitbox.Shot == SporeSpawnCollisionDefinitions.Dud)];
            List<EnemyCollisionHitbox> cores = [.. struck.Where(hitbox => hitbox.Shot == SporeSpawnCollisionDefinitions.Shot)];
            if (shell.Count + cores.Count != struck.Count || shell.Count is < 2 or > 3 || cores.Count > 1)
                throw new InvalidDataException($"Spore Spawn's frame {frame} has pieces its poses cannot say.");
            string[] names = shell.Count == 2 ? ["UpperShell", "Crown"] : ["UpperShell", "LowerShell", "Crown"];
            var ordered = new List<(string Part, EnemyCollisionHitbox Hitbox)>();
            for (int piece = 0; piece < shell.Count - 1; piece++)
                ordered.Add((names[piece], shell[piece]));
            if (cores.Count == 1)
                ordered.Add(("Core", cores[0]));
            ordered.Add((names[^1], shell[^1]));
            if (!ordered.Select(piece => piece.Hitbox).SequenceEqual(struck))
                throw new InvalidDataException($"A shot meets the pieces of Spore Spawn's frame {frame} in an order its parts do not have.");

            // Each piece is a hurtbox for a shot and a hitbox for Samus's touch, which the old probe meets on
            // different edges of its box.
            var colliders = new Dictionary<string, Box>(StringComparer.Ordinal);
            foreach ((string part, EnemyCollisionHitbox hitbox) in ordered)
            {
                colliders[part] = EngineEnemy.ShotRect(hitbox);
                colliders[part + "Touch"] = EngineEnemy.TouchRect(hitbox);
            }
            poses[EngineEnemy.PoseName(frame)] = new SporeSpawnPoseData { CoreTakesShots = cores.Count == 1, Colliders = colliders };
        }

        return poses;
    }
}
