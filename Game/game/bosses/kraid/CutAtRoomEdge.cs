using Engine.Actors.Components;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// Draws its parent's pictures only within the room, each cut off at the room's top and bottom edges as its rock is shown
/// (thrown by a shake), as nothing of a room is drawn past them. Kraid and the pieces he throws wait below the room's floor and past its bottom edge before
/// he rises, and his body stands there after, where a display taller than the camera's view shows below the view.
/// Presentation alone: nothing of play reads it.
/// </summary>
public partial class CutAtRoomEdge : Node
{
    /// <summary>The rows of each picture last shown: from which row of it to which, the rest left out.</summary>
    private readonly Dictionary<ActorVisual, (int From, int To)> _shown = [];

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        if (GetParent() is not Node2D actor || RoomOf(actor) is not { } room)
            return;
        Transform2D toRoom = room.GetGlobalTransform().AffineInverse();
        foreach (ActorVisual part in actor.GetChildren().OfType<ActorVisual>())
        {
            if (part.ShownPicture is not { } picture)
                continue;
            int height = (int)picture.GetSize().Y;
            float top = (toRoom * part.GetGlobalTransform() * (part.ShownMiddle - picture.GetSize() / 2)).Y;
            // The edges as the room's rock is shown: a shake throws the rock and not the enemies.
            int thrown = room.Terrain.Thrown.Y;
            int from = Math.Clamp((int)Math.Round(thrown - top), 0, height);
            int to = Math.Clamp((int)Math.Round(room.Terrain.HeightInPixels + thrown - top), from, height);
            if (_shown.TryGetValue(part, out (int From, int To) last) && last == (from, to))
                continue;
            _shown[part] = (from, to);
            part.ShowRows(from == 0 && to == height ? null : [.. Enumerable.Range(0, height).Select(row => row >= from && row < to ? row : (int?)null)]);
        }
    }

    /// <summary>The room <paramref name="actor"/> is in: the nearest above it.</summary>
    private static Room? RoomOf(Node actor)
    {
        for (Node? node = actor.GetParent(); node is not null; node = node.GetParent())
        {
            if (node is Room room)
                return room;
        }

        return null;
    }
}
