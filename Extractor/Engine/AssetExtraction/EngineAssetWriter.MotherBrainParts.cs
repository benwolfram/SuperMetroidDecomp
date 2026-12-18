using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.Core.Audio;
using SuperMetroid.Core.Bosses.MotherBrain;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Projectiles;
using SuperMetroid.Core.Rooms;
using SuperMetroid.Core.Rooms.LevelData;
using SuperMetroid.Core.Rooms.RoomObjects;
using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.World.RoomStates;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>What stands in Mother Brain's room besides her: the turrets in its ceiling and the glass of her tank.</summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The name the assets keep the pieces of her tank's glass under.</summary>
    private const string TankGlassSpawner = "MotherBrainTankGlass";

    /// <summary>
    /// Starts the data file of something the old game drew as a thing one of its enemies launched and the Godot game
    /// keeps as an enemy of its own. It has no pictures of its own: what it shows is cut from the sheets of what the
    /// old enemy spawns.
    /// </summary>
    private EngineEnemy<TValues> PartOf<TValues>(string file, EnemyDefinitionId owner)
        where TValues : EnemyValues, new() =>
        new(_tree, _sheets, file, owner, new EngineSheetPictures(0, 0, 1, 1, new Dictionary<string, string>(StringComparer.Ordinal)), EngineEnemy.NoPlaces);

    /// <summary>The name of the patch that is one of the pictures her tank's glass draws into the room.</summary>
    private static string GlassPatch(MotherBrainGlassDraw draw) => "glass_" + EngineSheets.FileName(draw.ToString());

    /// <summary>Writes the turrets of Mother Brain's room.</summary>
    private void WriteMotherBrainTurret()
    {
        var turret = PartOf<MotherBrainTurretValues>("bosses/mother_brain_turret.json", EnemyDefinitionId.MotherBrainBody);
        // The ways it points, in the order it turns through them, which is the order the Godot turret numbers them in.
        IReadOnlyList<MotherBrainTurretDirection> ways = MotherBrainTurretDefinitions.Ring.Members;
        static string? Cue(MotherBrainTurretCue cue) => cue switch
        {
            // A turret and a flying bullet hold their one picture, and raise neither.
            MotherBrainTurretCue.StopMoving or MotherBrainTurretCue.Delete => null,
            _ => throw new InvalidDataException($"A turret of Mother Brain's raises {cue}, which this does not know."),
        };
        // A bullet that is shot, or that touches Samus, becomes its smoke as itself: it holds still, still harms Samus,
        // and takes itself away as the smoke ends.
        static string? SmokeCue(MotherBrainTurretCue cue) => cue switch
        {
            MotherBrainTurretCue.StopMoving => null,
            MotherBrainTurretCue.Delete => "end",
            _ => throw new InvalidDataException($"A turret's bullet that is shot raises {cue}, which this does not know."),
        };
        turret.ProjectileData("bosses/mother_brain_turret_bullet.json", new MotherBrainTurretBulletValues
            {
                SmokeTimeline = turret.SpawnedTimeline("bullet_smoke", MotherBrainTurretAnimations.Segments,
                MotherBrainTurretAnimations.StartingAt[MotherBrainTurretPose.BulletImpact], SmokeCue),
            }.Serialize());
        var muzzles = new List<Point>();
        for (int way = 0; way < ways.Count; way++)
        {
            MotherBrainTurretDirection direction = ways[way];
            MotherBrainTurretDirectionDefinition launch = MotherBrainTurrets.ForDirection(direction);
            turret.SpawnedLook($"pointing_{way}", MotherBrainTurretAnimations.Segments,
                MotherBrainTurretAnimations.StartingAt[MotherBrainTurretPose.Turret(direction)], Cue);
            muzzles.Add(new Point { X = launch.BulletOffset.X, Y = launch.BulletOffset.Y });
            string name = $"bullet_{way}";
            turret.Shot(name, RoomEnemyProjectileKind.MotherBrainRoomTurretBullet, (owner, shot, projectile) =>
            {
                // The Godot turret gives a bullet this speed along each of the ways across and down it goes.
                decimal across = Math.Abs(launch.BulletVelocity.X.Pixels), down = Math.Abs(launch.BulletVelocity.Y.Pixels);
                if (across != 0 && down != 0 && across != down)
                    throw new InvalidDataException($"A turret's bullet flying {direction} goes at one speed across and another down.");
                shot.Speed = Pixels.FromNumber((double)Math.Max(across, down));
                // It moves itself and is gone silently where its middle meets a block; it stops shots every other update,
                // and shot, or touching Samus, it becomes its smoke. It lives on after touching her, as the old one does.
                shot.Scene = "res://game/bosses/mother_brain/mother_brain_turret_bullet.tscn";
                projectile.Timeline = owner.SpawnedTimeline(name, MotherBrainTurretAnimations.Segments,
                    MotherBrainTurretAnimations.StartingAt[MotherBrainTurretPose.Bullet(direction)], Cue);
                projectile.PictureOffset = EngineEnemy.NoOffset();
                projectile.MeetingTerrain = ProjectileTerrain.PassesThrough;
                projectile.MetByShot = ProjectileMetBy.Destroyed;
            });
        }

        turret.With(v => v.LeastTurnWait = MotherBrainTurretDefinitions.MinimumRotationDelay)
            .With(v => v.LeastFireWait = MotherBrainTurretDefinitions.MinimumFiringCooldown)
            .With(v => v.SmokeEffect = DustFile(DustExplosionAnimation.Smoke))
            .With(v => v.ViewAcross = MotherBrainTurretDefinitions.ViewOffset.X)
            .With(v => v.ViewDown = MotherBrainTurretDefinitions.ViewOffset.Y)
            .With(v => v.ViewWidth = MotherBrainTurretDefinitions.ViewWidth)
            .With(v => v.ViewHeight = EnemyView.Extent)
            .With(v => v.Muzzles = muzzles)
            .Write();
    }

    /// <summary>The block the glass of her tank is placed at in one state of her room.</summary>
    /// <exception cref="InvalidDataException">The state does not place it just once.</exception>
    private static Position16<RoomBlocks> MotherBrainGlassBlock(RoomStateSettings state)
    {
        RoomObjectPlacement[] placed = [.. state.ObjectPopulation.Placements.ToArray().Where(placement => placement.Setup is MotherBrainGlassSetup)];
        return placed.Length == 1
            ? placed[0].Block
            : throw new InvalidDataException($"The state {state.Name} of Mother Brain's room places the glass of her tank {placed.Length} times.");
    }

    /// <summary>
    /// Writes the glass of Mother Brain's tank, and gives the layouts of her room a patch for each picture the glass
    /// draws into it as it breaks.
    /// </summary>
    private void WriteMotherBrainGlass(IReadOnlyList<(RoomDefinition Room, RoomStateSettings State)> states)
    {
        // The glass's stages, in the order it breaks through them.
        static IEnumerable<MotherBrainGlassStage> Stages()
        {
            for (MotherBrainGlassStage? stage = MotherBrainGlassStageDefinitions.First; stage is not null;)
            {
                yield return stage;
                stage = stage switch
                {
                    MotherBrainGlassStage.Cracks cracks => cracks.Next,
                    MotherBrainGlassStage.Bursts.Into into => into.Next,
                    MotherBrainGlassStage.Bursts.Last => null,
                    _ => throw new InvalidDataException("The glass of Mother Brain's tank has a stage this does not know."),
                };
            }
        }

        var glass = PartOf<MotherBrainGlassValues>("bosses/mother_brain_glass.json", EnemyDefinitionId.MotherBrainBody);

        // What it draws into the room. The block it stands at and the blocks that carry on from it, beside or below,
        // are the glass itself, which the Godot glass is while it lasts, so the room has nothing there: a shot that
        // strikes one of them strikes the glass, as the cartridge passes a strike on an extension to the block it
        // carries on from. The cartridge draws each picture into the room's blocks over the pictures before it, and
        // nothing puts back what they drew, so each patch is its picture laid over those of the stages before it: the
        // pane broken out on the right stays broken while the left one cracks, as the cartridge has it. The picture of
        // the glass already gone is drawn into a room just entered, over nothing of the glass, and so is its own patch.
        const string directory = AssetFamilyNames.RoomObjectMotherBrainGlassVisualDirectoryName;
        MotherBrainGlassDraw[][] drawOrders =
        [
            [.. Stages().Select(stage => stage.Image), MotherBrainGlassStageDefinitions.ShatteredImage],
            [MotherBrainGlassStageDefinitions.ClearedImage],
        ];
        if (drawOrders.SelectMany(order => order).Order().SequenceEqual(Enum.GetValues<MotherBrainGlassDraw>()) is false)
            throw new InvalidDataException("The pictures of the glass of Mother Brain's tank are not each drawn once, in its stages or as the glass already gone.");
        foreach ((RoomDefinition room, RoomStateSettings state) in states)
        {
            Position16<RoomBlocks> block = MotherBrainGlassBlock(state);
            foreach (MotherBrainGlassDraw[] drawOrder in drawOrders)
            {
                var drawnBefore = new List<EngineLayouts.PatchCell>();
                foreach (MotherBrainGlassDraw draw in drawOrder)
                {
                    drawnBefore.AddRange(Layouts
                        .PatchCells(directory, (MotherBrainGlassDrawKeys.Written.Of(draw), MotherBrainGlassObjectDrawDefinitions.Shapes[draw]))
                        .Select(cell => cell with
                        {
                            Collision = cell.Collision switch
                            {
                                RoomCollisionType.ShootableBlock when cell is { Across: 0, Down: 0 } => RoomCollisionType.Air,
                                RoomCollisionType.VerticalExtension or RoomCollisionType.HorizontalExtension => RoomCollisionType.Air,
                                RoomCollisionType.SolidBlock or RoomCollisionType.Air => cell.Collision,
                                var other => throw new InvalidDataException($"The glass of Mother Brain's tank draws a block that is {other}, which this does not know."),
                            },
                        }));
                    Layouts.Patch(room, state, GlassPatch(draw), block, drawnBefore);
                }
            }
        }

        // Its stages, each with the count of hits it gives way at, the cells of the glass it then is, in blocks from
        // the one it stands at, and the shards it throws as it gives way. Each picture draws only the cells it covers,
        // so a cell of the glass that a later picture leaves alone is still the glass.
        var drawn = new Dictionary<Offset16<RoomBlocks>, RoomCollisionType>();
        List<Point> GlassCells(MotherBrainGlassDraw draw)
        {
            foreach (RoomBlockShapeCell cell in MotherBrainGlassObjectDrawDefinitions.Shapes[draw].Cells)
                drawn[cell.Cell] = cell.Collision;
            return [.. drawn.Where(cell => cell.Value is RoomCollisionType.ShootableBlock or RoomCollisionType.VerticalExtension or RoomCollisionType.HorizontalExtension)
                .Select(cell => new Point { X = cell.Key.X, Y = cell.Key.Y })];
        }

        var stages = new List<GlassStageData>();
        foreach (MotherBrainGlassStage stage in Stages())
        {
            var listed = new GlassStageData { Patch = GlassPatch(stage.Image), Hits = stage.BreaksAtHits, Cells = GlassCells(stage.Image) };
            if (stage is MotherBrainGlassStage.Bursts bursts)
            {
                static List<int> Places(IReadOnlyList<MotherBrainGlassShard> shards) =>
                    EngineNames.List(shards.Select(shard => MotherBrainGlassShardDefinitions.EmitterXs[shard]));
                listed.First = Places(bursts.Burst.First);
                listed.Second = Places(bursts.Burst.Second);
            }

            stages.Add(listed);
        }

        // Its shards: one shot for each sixteenth of the turn a shard may be thrown into, shown by the spin the old
        // game gives a shard thrown that way.
        static string? ShardCue(MotherBrainGlassCue cue) =>
            throw new InvalidDataException($"A shard of Mother Brain's glass raises {cue}, which this does not know.");
        var spins = new Dictionary<MotherBrainGlassSegment, string>();
        const int arcs = 16;
        for (int arc = 0; arc < arcs; arc++)
        {
            MotherBrainGlassSegment spin = MotherBrainGlassAnimations.ShardAnimations.At(new TrigonometryAngle(arc * (256 / arcs)));
            if (!spins.TryGetValue(spin, out string? timeline))
            {
                spins[spin] = timeline = glass.SpawnedTimelineFrom(TankGlassSpawner, EngineSheets.FileName(spin.ToString()),
                    MotherBrainGlassAnimations.Segments, MotherBrainGlassAnimations.StartingAt[spin], ShardCue);
            }

            glass.Shot($"shard_{arc}", RoomEnemyProjectileKind.MotherBrainGlassShard, (_, shot, projectile) =>
            {
                // It moves and falls itself, is gone once it has fallen out of the room's top screen, wherever the view
                // is, and sheds sparkles as it goes.
                shot.Scene = "res://game/bosses/mother_brain/mother_brain_glass_shard.tscn";
                projectile.Timeline = timeline;
                projectile.PictureOffset = EngineEnemy.NoOffset();
                projectile.MeetingTerrain = ProjectileTerrain.PassesThrough;
                projectile.ViewMargin = -1;
            });
        }

        // The sparkles a shard sheds, which play out where they appear.
        static string? SparkleCue(MotherBrainGlassCue cue) => cue == MotherBrainGlassCue.Delete
            ? null
            : throw new InvalidDataException($"A sparkle of Mother Brain's glass raises {cue}, which this does not know.");
        string sparkle = glass.SpawnedTimelineFrom(TankGlassSpawner, "sparkle", MotherBrainGlassAnimations.Segments,
            MotherBrainGlassAnimations.StartingAt[MotherBrainGlassSegment.Sparkle], SparkleCue);
        if (MotherBrainGlassShardDefinitions.SparkleOffset.Shift != 0)
            throw new InvalidDataException("A sparkle's place is read from digits of the number that do not start at its lowest, which its data cannot say.");
        glass.ProjectileData("bosses/mother_brain_glass_shard.json", new MotherBrainGlassShardValues
            {
                Gravity = EngineNames.Number(MotherBrainGlassShardDefinitions.ShardGravity),
                Bottom = MotherBrainGlassShardDefinitions.TopScreenBottomY,
                SparkleEffect = sparkle,
                SparkleSpread = MotherBrainGlassShardDefinitions.SparkleOffset.Outcomes,
                SparkleCentre = MotherBrainGlassShardDefinitions.SparkleOffsetCentre,
            }.Serialize());

        glass.Collider("Hurtbox", 0, 0, RoomGridConversions.BlockPixels, RoomGridConversions.BlockPixels)
            .Collider("Solid", 0, 0, RoomGridConversions.BlockPixels, RoomGridConversions.BlockPixels)
            .With(v => v.ShardDrop = MotherBrainGlassShardDefinitions.EmitterY)
            .With(v => v.ShatterSound = EngineNames.Sound(RoomSound.MotherBrainGlassShatter, MotherBrainGlassObjects.ShatterSoundPriority))
            .With(v => v.BurstUpdates = MotherBrainGlassStageDefinitions.BurstFrameDuration)
            .With(v => v.ShatterUpdates = MotherBrainGlassStageDefinitions.FinalShatterDuration)
            .With(v => v.ShatteredPatch = GlassPatch(MotherBrainGlassStageDefinitions.ShatteredImage))
            .With(v => v.ShardArcs = arcs)
            .With(v => v.Stages = stages)
            .Write();
    }
}
