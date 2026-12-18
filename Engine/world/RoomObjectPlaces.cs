namespace Engine.World;

/// <summary>
/// The places a room's objects share (#4108): each reaction that raises a room object, a block's reaction among them,
/// takes one, and none is raised when all are held. A place is freed only on the room's objects' own turn: what lives
/// for one turn is gone at the next, and what a block holds is given back as its reaction ends. While the room's
/// objects are held still, as under this game's G-Mode, nothing frees them, and they fill.
/// </summary>
public sealed class RoomObjectPlaces
{
    /// <summary>Places held by what lasts only until the room's objects next take their turn.</summary>
    private int _forOneTurn;

    /// <summary>Places held by what keeps one until it gives it back, each holder once.</summary>
    private readonly HashSet<object> _held = [];

    /// <summary>A room's pool of <paramref name="count"/> places; none keeps no count, and every reaction finds one.</summary>
    public RoomObjectPlaces(int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        Count = count;
    }

    /// <summary>How many places there are; none when the room keeps no count.</summary>
    public int Count { get; }

    /// <summary>How many places are held.</summary>
    public int Taken => _forOneTurn + _held.Count;

    /// <summary>Whether every place is held, so that nothing more is raised.</summary>
    public bool IsFull => Count > 0 && Taken >= Count;

    /// <summary>Takes a place until the room's objects next take their turn. Returns false, taking none, when all are held.</summary>
    public bool TakeForOneTurn()
    {
        if (IsFull)
            return false;
        _forOneTurn++;
        return true;
    }

    /// <summary>
    /// Takes a place for <paramref name="holder"/> until it is given back (<see cref="Free"/>). One holder holds one place
    /// at most: asked again it keeps the one it has. Returns whether it holds one; false when it held none and all are held.
    /// </summary>
    public bool TakeFor(object holder)
    {
        ArgumentNullException.ThrowIfNull(holder);
        if (_held.Contains(holder))
            return true;
        if (IsFull)
            return false;
        _held.Add(holder);
        return true;
    }

    /// <summary>Whether <paramref name="holder"/> holds a place.</summary>
    public bool Holds(object holder) => _held.Contains(holder);

    /// <summary>Gives back the place <paramref name="holder"/> holds, if it holds one.</summary>
    public void Free(object holder) => _held.Remove(holder);

    /// <summary>The room's objects take their turn: what held a place for one turn is gone.</summary>
    internal void TakeTurn() => _forOneTurn = 0;
}
