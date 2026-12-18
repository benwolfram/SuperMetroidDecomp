using Godot;

namespace Engine.World;

/// <summary>
/// One of a room's layers of tiles, each drawn at its own depth and lit as its kind is (the experiment of #3999), from
/// the back: the mid-ground, the room's open tiles with pictures, walls the player walks in front of
/// (<see cref="RoomDepth.MidGround"/>); the wall, what is solid, slopes and blocks (<see cref="RoomDepth.Tiles"/>);
/// and the foreground, the part of a tile's picture drawn in front of what stands in the room, grass she walks behind,
/// the near side of a pipe (<see cref="RoomDepth.TilesInFront"/>). In front of the mid-ground and the wall lies the room's
/// air, where a lamp's beam shows (<see cref="AirLight"/>), glowing only where there is no rock. Its terrain makes the three, draws its tiles on each as they
/// are now, in pieces beneath it (<see cref="TileChunks"/>), colours them as it is coloured, and makes the lights that fall on them.
/// </summary>
[Tool]
public partial class TerrainLayer : Node2D
{
    /// <summary>Which of a room's layers of tiles it is.</summary>
    public enum Kind
    {
        /// <summary>Open tiles with pictures: walls the player walks in front of.</summary>
        MidGround,

        /// <summary>What is solid, slopes and blocks.</summary>
        Wall,

        /// <summary>The part of a tile's picture drawn in front of what stands in the room.</summary>
        Foreground,
    }

    /// <summary>Which layer it is.</summary>
    internal Kind Is { get; init; }
}
