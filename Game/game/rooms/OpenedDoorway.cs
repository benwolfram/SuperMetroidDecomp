using Engine.World;
using Godot;

namespace Game.Rooms;

/// <summary>
/// A doorway the cartridge has walled up, standing open from the room's setting up on, in a world that leads Samus through
/// it: Mother Brain's way out before her death has opened it, and the first escape room's way back to her. Map Rando
/// opens both (its <c>mb_left_entrance.asm</c> and <c>patch.rs</c>).
/// </summary>
public partial class OpenedDoorway : RoomSequence
{
    /// <summary>The patch of the room's terrain that opens the doorway.</summary>
    [Export]
    public string Patch { get; set; } = "";

    /// <inheritdoc/>
    protected override void OnStarted() => Room.Terrain.ApplyPatch(Patch);

    /// <inheritdoc/>
    protected override bool Play(Room room, int elapsed) => true;
}
