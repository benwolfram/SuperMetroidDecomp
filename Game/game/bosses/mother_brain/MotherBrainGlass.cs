using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <summary>
/// The glass of Mother Brain's tank. Missiles and super missiles that strike it count against it, and so do shots
/// that land on Mother Brain's head inside it. As the count rises it cracks, and at some counts a pane bursts and
/// throws shards; with the last burst it is gone for good, and Mother Brain is open to the room.
/// </summary>
/// <remarks>
/// It stands at the block of the tank that shots strike, and is that block and those that carry on from it while it
/// lasts: solid, and struck there. The rest of the tank is the room's own blocks, which it changes as it breaks: its
/// data lists its "stages" in order, each with the terrain "patch" that shows it, the "cells" of the glass it then is,
/// in blocks from its own place, the count of "hits" at which it gives way to the next, and, for a stage that bursts,
/// the shards thrown as it bursts ("first") and a few updates after ("second"), each a list of the places shards fly
/// from, across from its own place. Its shots are "shard_0" and on, one for each arc of the turn a shard may be thrown
/// into, counted clockwise from straight up.
/// </remarks>
public partial class MotherBrainGlass : Enemy
{
    /// <inheritdoc/>
    public override MotherBrainGlassValues Values => (MotherBrainGlassValues)base.Values;

    /// <inheritdoc/>
    protected override MotherBrainGlassValues NewValues() => new();

    /// <summary>What is recorded once it is gone for good, so that the room is without it from then on.</summary>
    [Export]
    public string RecordsFact { get; set; } = "";

    private sealed record GlassStage(string Patch, IReadOnlyList<Vector2I> Cells, int Hits, IReadOnlyList<int> First, IReadOnlyList<int> Second);

    /// <summary>The colliders it stands and is struck by, a solid and a hurtbox for each cell it may be: those of its scene for the first.</summary>
    private readonly List<(Collider Solid, Collider Hurtbox)> _cells = [];

    private readonly List<GlassStage> _stages = [];
    private int _stage;
    private int _hits;
    private int _hold;
    private bool _bursting;
    private bool _shattering;

    /// <summary>Counts a shot that landed on Mother Brain's head inside the tank.</summary>
    public void CountHeadShot() => _hits++;

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _stages.Clear();
        foreach (GlassStageData stage in Values.Stages)
        {
            IReadOnlyList<Vector2I> cells = [.. stage.Cells.Select(cell => new Vector2I(cell.X, cell.Y))];
            _stages.Add(new GlassStage(stage.Patch, cells, stage.Hits, stage.First ?? [], stage.Second ?? []));
        }

        if (_stages.Count == 0)
            throw new InvalidDataException("Mother Brain's glass must be given at least one stage.");
        if (_stages[^1].First.Count == 0 && _stages[^1].Second.Count == 0)
            throw new InvalidDataException("Mother Brain's glass must end with a stage that bursts.");
    }

    /// <inheritdoc/>
    public override HitResult TakeHit(Hit hit, Collider part)
    {
        if (hit.CarriesAny([new HitKind(HitKinds.Missile), new HitKind(HitKinds.SuperMissile)]))
            _hits++;
        return HitResult.Absorbed;
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        AlwaysActive = true;
        (_stage, _hits, _hold, _bursting, _shattering) = (0, 0, 0, false, false);
        Show(_stages[0]);
    }

    /// <summary>Shows <paramref name="stage"/>: the room's blocks as its patch has them, and the glass over its cells.</summary>
    private void Show(GlassStage stage)
    {
        Room.Terrain.ApplyPatch(stage.Patch);
        StandOver(stage.Cells);
    }

    /// <summary>
    /// Has the glass solid and struck over <paramref name="cells"/>, in blocks from its place, and over the room's
    /// open tiles that continue them, and nowhere else. Its solids stand as the room's own blocks do, as the
    /// cartridge's glass is blocks of the room: its first pane is one block, and the rest of the pane, below it and
    /// behind it, the room's extension cells that continue that block, met as it is.
    /// </summary>
    private void StandOver(IReadOnlyList<Vector2I> cells)
    {
        int block = Room.Terrain.TileSize;
        PixelRect[] standing = [.. cells
            .Select(cell => new PixelRect(Position.X.Whole + cell.X * block, Position.Y.Whole + cell.Y * block, block, block))
            .SelectMany(rect => Room.Terrain.ContinuingInto(rect).Prepend(rect))
            .Distinct()];
        if (_cells.Count == 0)
        {
            Collider own = EntityNode.ColliderOf(this, ColliderRole.Solid) ?? throw new InvalidOperationException("Mother Brain's glass has no solid collider.");
            own.StandsAsTerrain = true;
            _cells.Add((own, EntityNode.ColliderOf(this, ColliderRole.Hurtbox) ?? throw new InvalidOperationException("Mother Brain's glass has no hurtbox.")));
        }

        while (_cells.Count < standing.Length)
        {
            var solid = new Collider { Name = $"Solid{_cells.Count}", Role = ColliderRole.Solid, StandsAsTerrain = true };
            var hurtbox = new Collider { Name = $"Hurtbox{_cells.Count}", Role = ColliderRole.Hurtbox };
            AddChild(solid);
            AddChild(hurtbox);
            Room.Collision.Register(solid);
            Room.Collision.Register(hurtbox);
            _cells.Add((solid, hurtbox));
        }

        for (int index = 0; index < _cells.Count; index++)
        {
            (Collider solid, Collider hurtbox) = _cells[index];
            bool used = index < standing.Length;
            (solid.Enabled, hurtbox.Enabled) = (used, used);
            if (used)
                solid.Rect = hurtbox.Rect = standing[index].MovedBy(-Position.X.Whole, -Position.Y.Whole);
        }
    }

    /// <inheritdoc/>
    /// <remarks>
    /// The cartridge's glass is one of the room's objects: it takes its step after the enemies and what they launched,
    /// so the shards a burst throws first move on the next update.
    /// </remarks>
    public override bool ActsWithObjects => true;

    /// <inheritdoc/>
    protected override void Touch(Collider part)
    {
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        if (_hold > 0 && --_hold > 0)
            return;
        GlassStage stage = _stages[_stage];
        if (_shattering)
        {
            if (RecordsFact.Length > 0)
                Room.Session.Progress.Record(RecordsFact);
            Vanish();
            return;
        }

        if (_bursting)
        {
            // A few updates after a pane bursts, more of it follows.
            _bursting = false;
            Throw(stage.Second);
            if (++_stage < _stages.Count)
                return;
            _stage = _stages.Count - 1;
            (_shattering, _hold) = (true, Values.ShatterUpdates);
            return;
        }

        if (_hits < stage.Hits)
            return;
        if (stage.First.Count == 0 && stage.Second.Count == 0)
        {
            Show(_stages[++_stage]);
            return;
        }

        // The pane bursts: what is left of it shows at once, between the two throws of its shards. With the last, the
        // block it is goes with it, as the cartridge draws its shattered rim over that block: nothing stands or is
        // struck there from then on.
        Throw(stage.First);
        (_bursting, _hold) = (true, Values.BurstUpdates);
        if (_stage + 1 < _stages.Count)
        {
            Show(_stages[_stage + 1]);
        }
        else
        {
            Room.Terrain.ApplyPatch(Values.ShatteredPatch);
            StandOver([]);
        }
    }

    /// <summary>Throws shards from the places given, each a chance way: mostly up or down, a little across.</summary>
    private void Throw(IReadOnlyList<int> places)
    {
        Sound(Values.ShatterSound);
        foreach (int across in places)
        {
            // A shard with no place free in the room is lost, and no number is drawn for it.
            if (!Room.HasFreePlace)
                continue;
            int angle = Random.Draw().Part(0, 8);
            // A pixel an update across by the angle's coarse sine, and four down by its sine a quarter turn back, in
            // 256ths of a pixel.
            var velocity = new PixelVelocity(
                From256ths(CartridgeAngles.SpeedAlong(256, angle)),
                From256ths(CartridgeAngles.SpeedAlong(4 * 256, angle - Turns.PerTurn / 4)));
            int right = Random.Draw().Part(0, 4) - 8, down = Random.Draw().Part(0, 4) - 8;
            Fire($"shard_{angle * Values.ShardArcs / Turns.PerTurn}", Position + PixelOffset.FromWhole(across + right, Values.ShardDrop + down), velocity);
        }
    }

    /// <summary>A distance from a count of 256ths of a pixel.</summary>
    private static Pixels From256ths(int count) => Pixels.FromParts(count >> 8, (count & 255) * 256);
}
