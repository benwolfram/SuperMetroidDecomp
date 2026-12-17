using Engine.Shared;
using Godot;

namespace Engine.World;

/// <summary>
/// A way out of a room: a region at its edge. When the player enters it, the room transition to the room and exit it
/// leads to begins. It has no body and no look, and knows nothing of what may stand in front of it. One with no region
/// and leading nowhere is a way in alone: the place a passage from another room arrives at.
/// </summary>
/// <remarks>
/// Where it leads is authored here, and read only as the world's index is made (<see cref="WorldIndex"/>): play asks
/// the session's layout (<see cref="WorldLayout.LeadsTo"/>), which may join the exits otherwise.
/// </remarks>
[Tool]
public partial class RoomExit : Node2D
{
    /// <summary>The size of one whose room's file says nothing of it.</summary>
    private static readonly Vector2I StandardSize = new(16, 64);

    /// <summary>The region's width and height, in pixels; its top-left is where this node stands.</summary>
    [Export]
    public Vector2I Size { get; set; } = StandardSize;

    /// <summary>The scene of the room this exit leads to as authored; empty for a way in alone.</summary>
    [Export]
    public string LeadsToRoom { get; set; } = "";

    /// <summary>The name of the exit in that room the player arrives at, as authored.</summary>
    [Export]
    public string LeadsToExit { get; set; } = "";

    /// <summary>Where a player arriving by this exit appears, in pixels from this node.</summary>
    [Export]
    public Vector2I ArrivalOffset { get; set; }

    /// <summary>The region of the room the exit covers.</summary>
    public PixelRect Area => Region.Of(this, Size);

    /// <summary>Where a player arriving by this exit appears.</summary>
    public PixelPosition ArrivalPoint => ArrivalAt(Area, ArrivalOffset);

    private static PixelPosition ArrivalAt(PixelRect area, Vector2I offset) => PixelPosition.FromWhole(area.Left + offset.X, area.Top + offset.Y);

    /// <summary>
    /// The barriers of <paramref name="barriers"/> that stand at the exit: those that close behind whoever comes in by it, or,
    /// where none does, those whose corner lies within a tile of <paramref name="tileSize"/> pixels of its doorway across it.
    /// </summary>
    public List<Objects.Barrier> HeadsOf(IEnumerable<Objects.Barrier> barriers, int tileSize) =>
        HeadsOf(Name, Area, barriers, PlacedBarrier.Of, tileSize);

    /// <summary>
    /// Those of <paramref name="barriers"/>, each standing as <paramref name="placed"/> says, that stand at the exit named
    /// <paramref name="exit"/> whose doorway is <paramref name="doorway"/>, as <see cref="HeadsOf(IEnumerable{Objects.Barrier}, int)"/> says.
    /// </summary>
    protected static List<T> HeadsOf<T>(string exit, PixelRect doorway, IEnumerable<T> barriers, Func<T, PlacedBarrier> placed, int tileSize)
    {
        ArgumentNullException.ThrowIfNull(placed);
        List<T> all = [.. barriers];
        List<T> closing = [.. all.Where(barrier => placed(barrier).ClosesBehindEntry == exit)];
        return closing.Count > 0 ? closing : [.. all.Where(barrier => StandsAt(doorway, placed(barrier), tileSize))];
    }

    /// <summary>Whether <paramref name="barrier"/>'s corner lies within a tile of <paramref name="tileSize"/> pixels of <paramref name="doorway"/> across it.</summary>
    internal static bool StandsAt(PixelRect doorway, PlacedBarrier barrier, int tileSize)
    {
        PixelRect head = doorway.Height > doorway.Width
            ? new PixelRect(doorway.Left - tileSize, doorway.Top, doorway.Width + 2 * tileSize, doorway.Height)
            : new PixelRect(doorway.Left, doorway.Top - tileSize, doorway.Width, doorway.Height + 2 * tileSize);
        return head.Contains(Mathf.RoundToInt(barrier.Corner.X), Mathf.RoundToInt(barrier.Corner.Y));
    }

    /// <summary>Puts <paramref name="barrier"/>'s corner a tile of <paramref name="tileSize"/> pixels from the doorway, on the side of it that the barrier is on.</summary>
    public void PutBeside(Objects.Barrier barrier, int tileSize)
    {
        ArgumentNullException.ThrowIfNull(barrier);
        PixelRect doorway = Area;
        Vector2 at = ((Node2D)barrier).Position;
        ((Node2D)barrier).Position = doorway.Height > doorway.Width
            ? new Vector2(at.X < doorway.Left ? doorway.Left - tileSize : doorway.Left + doorway.Width, doorway.Top)
            : new Vector2(doorway.Left, at.Y < doorway.Top ? doorway.Top - tileSize : doorway.Top + doorway.Height);
    }

    /// <summary>The region of one whose room's file gives it <paramref name="values"/>.</summary>
    protected static PixelRect AreaOf(PlacedValues values)
    {
        ArgumentNullException.ThrowIfNull(values);
        return Region.Of(values.Place, values.Cell("size", StandardSize));
    }

    /// <summary>The exit <paramref name="exit"/> as authored, apart from its room, whose file gives it <paramref name="values"/>.</summary>
    /// <exception cref="InvalidOperationException">It names a room to lead to and no exit there, or an exit and no room.</exception>
    protected static AuthoredExit Authored(ExitRef exit, PlacedValues values)
    {
        ArgumentNullException.ThrowIfNull(values);
        string room = values.Text("leads_to_room"), there = values.Text("leads_to_exit");
        if ((room.Length == 0) != (there.Length == 0))
            throw new InvalidOperationException($"The exit \"{exit.Exit}\" in the room \"{exit.Room}\" says only half of where it leads: room \"{room}\", exit \"{there}\".");
        return new AuthoredExit(exit, room.Length == 0 ? null : new ExitRef(room, there), ArrivalAt(AreaOf(values), values.Cell("arrival_offset", Vector2I.Zero)));
    }

    /// <inheritdoc/>
    public override void _Draw() => Region.DrawInEditor(this, Size, Colors.Magenta);
}
