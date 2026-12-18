using Engine.Shared;
using Godot;

namespace Engine.World;

/// <summary>
/// A region that tells one thing to do one thing when the player enters it, optionally only while a condition holds.
/// One can instead fire as the room is entered at a named entry point. It holds no logic of its own.
/// </summary>
[Tool]
public partial class Trigger : Node2D, IPlaced
{
    /// <summary>The region's width and height, in pixels; its top-left is where this node stands.</summary>
    [Export]
    public Vector2I Size { get; set; } = new(16, 16);

    /// <summary>The thing told.</summary>
    [Export]
    public NodePath Target { get; set; } = new();

    /// <summary>What it is told to do.</summary>
    [Export]
    public string What { get; set; } = "";

    /// <summary>
    /// Whether it is the player's own place, their middle, that must come inside the region, and not any part of their
    /// body: for something the cartridge sets off by where the player is.
    /// </summary>
    [Export]
    public bool MeetsMiddle { get; set; }

    /// <summary>The condition that must hold for the trigger to fire; null when it always may.</summary>
    [Export]
    public Condition? OnlyWhen { get; set; }

    /// <summary>
    /// Whether it fires on every update the player touches it, and not once, the first time they come into it: for
    /// what must go on holding while the player stays, as a change of the view's limits that another may undo. Such a
    /// one is touched by a move of the player's body tried into it (<see cref="Actors.Player.MovesReached"/>), by the
    /// player's own place lying in it, or by the reach of a state that has one of its own.
    /// </summary>
    [Export]
    public bool WhileTouched { get; set; }

    /// <summary>
    /// Whether what it tells, on each update it fires, is done by a room object it raises then, which takes one of the
    /// room's object places for one turn (<see cref="RoomObjectPlaces"/>): with none free it tells nothing on that
    /// update, and while the room's objects are held still what it tells waits until they are let go. The triggers of
    /// one region that do raise one between them on an update, as one room object of the cartridge tells every screen
    /// its region changes: this game's scroll triggers, which players see fill the places in G-Mode and not move the
    /// view (#4108).
    /// </summary>
    [Export]
    public bool ActsByRoomObject { get; set; }

    /// <summary>
    /// The entry point of the room whose use fires it, once, as the room is set up: when everything of the room is
    /// in it and before its first view is settled, so that what it tells holds from the room's first picture, as what
    /// a door of the cartridge does to the room it leads into does. Empty for a trigger the player walks into.
    /// </summary>
    [Export]
    public string AtEntry { get; set; } = "";

    /// <inheritdoc/>
    [Export]
    public Condition? PresentWhen { get; set; }

    /// <summary>Whether the player was inside the region in the update before.</summary>
    private bool _playerWasInside;

    /// <summary>Whether it has fired since the room was set up.</summary>
    private bool _fired;

    /// <summary>Whether it fired while the room's objects were held still, so that what it tells waits for them.</summary>
    private bool _firedWhileHeld;

    /// <summary>The region of the room the trigger covers.</summary>
    public PixelRect Area => Region.Of(this, Size);

    /// <summary>Puts the trigger in its starting state.</summary>
    internal void Setup()
    {
        _playerWasInside = false;
        _fired = false;
        _firedWhileHeld = false;
    }

    /// <summary>
    /// Fires for the entry point the room was entered by, if it is one that does and it may. Returns whether it fired.
    /// </summary>
    internal bool FireOnArrival(Room room)
    {
        if (AtEntry.Length == 0 || room.Entry?.EntryPoint != AtEntry || (OnlyWhen is not null && !OnlyWhen.IsTrue(room)))
            return false;
        Fire();
        return true;
    }

    /// <summary>
    /// Fires if the trigger may and the player has come into the region for the first time; or, for one that fires
    /// while touched, if the player touches it on this update. <paramref name="raised"/> holds, for this update's pass
    /// over the room's triggers, whether each region whose triggers act by a room object found a place for it.
    /// </summary>
    internal void Step(Room room, PixelRect playerBody, Dictionary<PixelRect, bool> raised)
    {
        ArgumentNullException.ThrowIfNull(room);
        ArgumentNullException.ThrowIfNull(raised);

        // One that fires for an entry point has fired, or not, as the room was set up.
        if (AtEntry.Length > 0)
            return;

        // What it told while the room's objects were held still is done once they are let go.
        if (_firedWhileHeld && !room.HoldsStill(Stopped.Objects))
        {
            _firedWhileHeld = false;
            Fire();
        }

        Actors.Player player = room.Player;
        bool middleInside = Area.Contains(player.Position.X.Whole, player.Position.Y.Whole);
        if (WhileTouched)
        {
            // A state that gives the triggers a reach of its own, not the body, touches by that reach alone; in any
            // other the player touches by their own place and by the moves of their body.
            // Open tiles that continue a tile of its area are met as that tile (the cartridge's extension cells).
            bool touched = playerBody != player.BodyRect
                ? Area.Overlaps(playerBody) || room.Terrain.ContinuingInto(Area).Any(cell => cell.Overlaps(playerBody))
                : middleInside || player.MovesReached(Area) || room.Terrain.ContinuingInto(Area).Any(cell
                    => cell.Contains(player.Position.X.Whole, player.Position.Y.Whole) || player.MovesReached(cell));
            if (touched && (OnlyWhen is null || OnlyWhen.IsTrue(room)))
                FireByRoomObject(room, raised);
            return;
        }

        bool inside = MeetsMiddle ? middleInside : Area.Overlaps(playerBody);
        bool entered = inside && !_playerWasInside;
        _playerWasInside = inside;
        if (!entered || _fired || (OnlyWhen is not null && !OnlyWhen.IsTrue(room)))
            return;
        FireByRoomObject(room, raised);
    }

    /// <summary>
    /// Fires, by the room object its region raises on this update if it acts by one (<see cref="ActsByRoomObject"/>):
    /// not at all when that found no place, and only once the room's objects are let go while they are held still.
    /// </summary>
    private void FireByRoomObject(Room room, Dictionary<PixelRect, bool> raised)
    {
        if (ActsByRoomObject)
        {
            if (!raised.TryGetValue(Area, out bool placed))
            {
                placed = room.ObjectPlaces.TakeForOneTurn();
                raised[Area] = placed;
            }

            if (!placed)
                return;
            if (room.HoldsStill(Stopped.Objects))
            {
                _firedWhileHeld = true;
                return;
            }
        }

        Fire();
    }

    /// <summary>Tells its target what it has to tell.</summary>
    private void Fire()
    {
        _fired = true;
        Node target = GetNodeOrNull(Target)
            ?? throw new InvalidOperationException($"The trigger \"{Name}\" names no target that exists.");
        if (target is not ITriggerTarget told)
            throw new InvalidOperationException($"The trigger \"{Name}\" targets \"{target.Name}\", which cannot be told to do anything.");
        told.Triggered(What);
    }

    /// <inheritdoc/>
    public override void _Draw() => Region.DrawInEditor(this, Size, Colors.Cyan);
}
