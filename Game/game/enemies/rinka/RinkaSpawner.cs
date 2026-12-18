using Engine.Actors;
using Engine.Shared;
using Engine.World;
using Engine.World.Objects;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A source of Rinkas that shares a set of places with the other sources in its room, as those in Mother Brain's room
/// do. Each Rinka forms at one of the places: the source's own if it is in view and no other source is using it,
/// otherwise the first in view that is free, otherwise the first that is free at all; the place it takes is its own
/// from then on. Its first is chosen by the view as the room was set up, as the cartridge's door loader reserves it,
/// and a Rinka of its that leaves its window is placed anew at once, by the view then (<see cref="PlaceAnew"/>). Told
/// to "stop", it puts its Rinka out and makes no more. The view is the part of the room play goes by: the cartridge's,
/// and the display too without TAS SYNC (<see cref="Engine.Core.GameSession.PlayView"/>, #4568).
/// </summary>
public partial class RinkaSpawner : Spawner, ITriggerTarget
{
    /// <summary>The places Rinkas may form at, in the room's pixels, in the order they are looked through.</summary>
    [Export]
    public Godot.Collections.Array<Vector2I> Places { get; set; } = [];

    /// <summary>Which of the places is this source's own.</summary>
    [Export]
    public int OwnPlace { get; set; }

    private Rinka? _rinka;
    private bool _stopped;

    /// <summary>The place it looks at first: its own as placed, then the last it took.</summary>
    private int _own;

    /// <summary>The view as the room was set up, which its first Rinka's place is chosen by; null once that is made.</summary>
    private PixelRect? _viewAtSetUp;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        // What its first Rinka's place is chosen by is taken before the spawner makes it, as the room is set up.
        _own = OwnPlace;
        _viewAtSetUp = Room.Session.PlayView;
        base.OnEnterRoom();
    }

    /// <summary>The place its Rinka formed at and still holds; below nothing when it holds none.</summary>
    public int HeldPlace { get; private set; } = -1;

    /// <inheritdoc/>
    public void Triggered(string what)
    {
        if (what != "stop")
            throw new ArgumentException($"A Rinka source can be told to \"stop\", not \"{what}\".", nameof(what));
        _stopped = true;
        if (_rinka is { } rinka && IsInstanceValid(rinka))
            rinka.End();
        HeldPlace = -1;
    }

    /// <inheritdoc/>
    protected override void OnStep()
    {
        if (_stopped)
            return;
        base.OnStep();
        if (AliveCount == 0)
            HeldPlace = -1;
    }

    /// <inheritdoc/>
    protected override Enemy CreateEnemy()
    {
        PixelRect view = _viewAtSetUp ?? Room.Session.PlayView;
        _viewAtSetUp = null;
        Vector2I place = TakePlace(view);
        Position = PixelPosition.FromWhole(place.X, place.Y);
        var rinka = base.CreateEnemy() as Rinka
            ?? throw new InvalidOperationException($"The Rinka source \"{Name}\" makes something that is not a Rinka.");
        rinka.Source = this;
        _rinka = rinka;
        return rinka;
    }

    /// <summary>Gives up the place its Rinka held, for one of its killed and waiting to form again.</summary>
    public void GiveUpPlace() => HeldPlace = -1;

    /// <summary>
    /// Holds again the place it last took, for a Rinka of its killed that now forms again there, as the cartridge's
    /// takes back the spawn point it last reserved: the place, in the room's pixels.
    /// </summary>
    public Vector2I HoldPlaceAgain()
    {
        HeldPlace = _own;
        return Places[_own];
    }

    /// <summary>
    /// Gives up the place its Rinka held and takes one again by the view as it stands, for a Rinka of its that has
    /// left its window and forms again: the place it is to form at, in the room's pixels.
    /// </summary>
    public Vector2I PlaceAnew()
    {
        HeldPlace = -1;
        return TakePlace(Room.Session.PlayView);
    }

    /// <summary>Chooses and holds the place its next Rinka forms at, by <paramref name="view"/>, as the type says.</summary>
    private Vector2I TakePlace(PixelRect view)
    {
        if (Places.Count == 0)
            throw new InvalidOperationException($"The Rinka source \"{Name}\" has no places for its Rinkas to form at.");
        HashSet<int> taken = [.. Room.GetChildren().OfType<RinkaSpawner>().Where(other => other != this).Select(other => other.HeldPlace)];
        bool InView(int place) => view.Contains(Places[place].X, Places[place].Y);
        int chosen = _own >= 0 && _own < Places.Count && InView(_own) && !taken.Contains(_own) ? _own : -1;
        if (chosen < 0)
            chosen = Enumerable.Range(0, Places.Count).Where(place => InView(place) && !taken.Contains(place)).DefaultIfEmpty(-1).First();
        if (chosen < 0)
            chosen = Enumerable.Range(0, Places.Count).Where(place => !taken.Contains(place)).DefaultIfEmpty(-1).First();
        if (chosen < 0)
            throw new InvalidOperationException($"The Rinka source \"{Name}\" found every place taken; the room has more sources than places.");
        (HeldPlace, _own) = (chosen, chosen);
        return Places[chosen];
    }
}
