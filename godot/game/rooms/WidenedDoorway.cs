using Engine.World;
using Godot;

namespace Game.Rooms;

/// <summary>
/// A way out too low to stand in, made as high as a doorway from the room's setting up on, in a world that leads Samus in
/// by it on foot: either end of the ball tunnel between Main Street and Mt. Everest, where she would come to stand in the
/// rock (#5065). Map Rando's rooms have both so (sm-json-data's <c>h_EverestMorphTunnelExpanded</c>).
/// </summary>
public partial class WidenedDoorway : RoomSequence
{
    /// <summary>The way out.</summary>
    [Export]
    public NodePath Exit { get; set; } = new();

    /// <summary>The rock above it that is cleared, in the room's blocks: as high as the way out grows.</summary>
    [Export]
    public Rect2I Cleared { get; set; }

    /// <inheritdoc/>
    protected override void OnStarted()
    {
        Room.Terrain.ClearToAir(Cleared);
        RoomExit exit = GetNode<RoomExit>(Exit);
        int higher = Cleared.Size.Y * Room.Terrain.TileSize;
        (exit.Position, exit.Size) = (exit.Position - new Vector2(0, higher), exit.Size + new Vector2I(0, higher));
    }

    /// <inheritdoc/>
    protected override bool Play(Room room, int elapsed) => true;
}
