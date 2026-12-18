using Engine.World;
using Godot;

namespace Game.Rooms;

/// <summary>
/// The watch kept on Shaktool's room until its path has been cleared. From its second update on, on every update:
/// while a power bomb of Samus's explodes it opens every screen of the room to the view, each held to its top, so
/// that she can follow what the blast has dug out; and once her place is past the far end of the path it is done,
/// which records that the path was cleared, and the room is as cleared from her next visit. In a randomizer game she may
/// come in at the far end, and it is done once she has come as far as the path's beginning, as Map Rando has it
/// (its <c>shaktool.asm</c>): the cartridge would have it done where she stands, with nothing dug (#5064).
/// </summary>
public partial class ShaktoolPath : RoomSequence
{
    /// <summary>How far across the room Samus's place must have passed for the path to count as cleared, in pixels.</summary>
    [Export]
    public int ClearedPast { get; set; }

    /// <summary>The entry point at the path's far end.</summary>
    [Export]
    public string FarEntry { get; set; } = "";

    /// <summary>How far back across the room her place must have come, from the far end in a randomizer game, for the path to count as cleared, in pixels.</summary>
    [Export]
    public int ClearedBackTo { get; set; }

    /// <inheritdoc/>
    protected override bool Play(Room room, int elapsed)
    {
        // Its first update only begins the watch.
        if (elapsed == 0)
            return false;
        if (room.Projectiles.OfType<PowerBomb>().Any(bomb => bomb.IsExploding))
        {
            int columns = Math.Max(1, (room.Terrain.WidthInPixels + Camera.Screen - 1) / Camera.Screen);
            int rows = Math.Max(1, (room.Terrain.HeightInPixels + Camera.Screen - 1) / Camera.Screen);
            for (int row = 0; row < rows; row++)
            {
                for (int column = 0; column < columns; column++)
                    room.Session.ScrollCells.Write(column, row, ScreenScroll.OpenAlignedToTop);
            }
        }

        int at = room.Player.Position.X.Whole;
        return room.Entry?.EntryPoint == FarEntry && room.Session.Progress.Has(Data.StoryEvents.AllItemsSpawn) ? at <= ClearedBackTo : at > ClearedPast;
    }
}
