using Engine.Actors;
using Engine.Actors.Components;
using Engine.World;
using Engine.World.Objects;
using Godot;

namespace Game.Objects;

/// <summary>
/// The downward gate: a barrier its switches open and shut, which holds one of the room's places for what its enemies
/// launch while its column stands, as the cartridge's column is one of its enemies' shots. Shut as the room is set up,
/// it takes a place, unless the player holds still what enemies launch then, as in indirect G-Mode, when the
/// cartridge drops the column's shot; opening, it gives it back once its column has risen out of sight; shutting, it
/// takes one as its column starts down after the open gate's wait. With no place free it holds none, and goes on as it
/// would. It shows itself on its first turn (<see cref="Barrier.ShownOnFirstTurn"/>).
/// </summary>
public partial class Gate : Barrier
{
    /// <summary>
    /// The updates from the one it opens on to the one its column has risen out of sight: four blocks at a pixel an
    /// update.
    /// </summary>
    [Export]
    public int RiseUpdates { get; set; } = 64;

    /// <summary>The updates from the one it starts to shut on to the one its column starts down: the open gate's wait.</summary>
    [Export]
    public int LowerDelay { get; set; } = 16;

    /// <summary>The place its column holds, or null while it holds none.</summary>
    private Effect? _place;

    /// <summary>Whether it was open as its last turn ended.</summary>
    private bool _wasOpen;

    /// <summary>The updates since it began to open or to shut, counting that one as nought; null once neither is under way.</summary>
    private int? _moving;

    /// <summary>The picture it showed as its last turn ended, and whether that turn moved it on to another.</summary>
    private (string Picture, bool Moved) _shown = ("", false);

    /// <summary>
    /// Its lamps, red and yellow, light the room only while its column moves (#4628): on a turn that showed it at
    /// another place than the turn before, not while it rests open or shut, nor through the open gate's wait.
    /// </summary>
    public override bool IsDark => base.IsDark || !_shown.Moved;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        base.OnEnterRoom();
        (_place, _wasOpen, _moving, _shown) = (null, IsOpen, null, ("", false));
        if (!IsOpen && !Room.Player.Stops.HasFlag(Stopped.Launched))
            TakePlace();
    }

    /// <inheritdoc/>
    protected override void OnStep()
    {
        base.OnStep();
        string picture = EntityNode.ChildrenOf<ActorVisual>(this).FirstOrDefault()?.Picture ?? "";
        _shown = (picture, _shown.Picture.Length > 0 && picture != _shown.Picture);
        if (IsOpen != _wasOpen)
            _moving = 0;
        else if (_moving is { } since)
            _moving = since + 1;
        _wasOpen = IsOpen;

        if (IsOpen && _moving == RiseUpdates)
        {
            GiveBackPlace();
            _moving = null;
        }
        else if (!IsOpen && _moving == LowerDelay)
        {
            TakePlace();
            _moving = null;
        }
    }

    /// <summary>Takes one of the room's places for its column, if one is free.</summary>
    private void TakePlace()
    {
        Effect place = Effect.HoldingPlace(Position);
        _place = Room.Spawn(place) ? place : null;
    }

    /// <summary>Gives back the place its column held, if it held one.</summary>
    private void GiveBackPlace()
    {
        if (_place is { } place)
            Room.Remove(place);
        _place = null;
    }
}
