using Engine.Actors;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Rooms;

/// <summary>
/// The wall of the old Tourian shaft that gives way in the escape. Told to "open", it leaves a small blast at the wall's
/// middle, which its own timeline throws a little way by chance and sounds, and opens the wall's blocks. A trigger tells
/// it as Samus passes the point the cartridge watches for.
/// </summary>
/// <remarks>
/// The blast is one of the enemies' shots and holds one of the room's places, as the cartridge's does. With none free it
/// is not made: nothing is then drawn of chance and nothing is heard, and the wall opens all the same.
/// </remarks>
public partial class EscapeShaftWall : Node, ITriggerTarget, IPlaced
{
    /// <inheritdoc/>
    [Export]
    public Condition? PresentWhen { get; set; }

    /// <summary>The patch of the room's terrain that opens the wall.</summary>
    [Export]
    public string Patch { get; set; } = "";

    /// <summary>The middle of the wall, where the blast is left before its timeline throws it.</summary>
    [Export]
    public Vector2I BlastAt { get; set; }

    /// <summary>The data file of its blast: one of the enemies' shots, whose own timeline throws it by chance and sounds it as it first plays.</summary>
    [Export(PropertyHint.File)]
    public string BlastShot { get; set; } = "";

    /// <inheritdoc/>
    public void Triggered(string what)
    {
        if (what != "open")
            throw new ArgumentException($"The escape shaft's wall can be told to \"open\", not \"{what}\".", nameof(what));
        Room room = GetParent() as Room ?? throw new InvalidOperationException($"The escape shaft's wall \"{Name}\" is not in a room.");

        // The blast first, as the cartridge makes it before it opens the wall: one of the enemies' shots, made once what
        // the enemies launch have had their turns, since the wall is one of the room's objects, whose turn comes after
        // theirs. It takes its first turn on the next update, and takes a free place or is not made.
        ShotType shot = ShotType.Read(room.Content, BlastShot);
        room.SpawnLater(shot.Launch(PixelPosition.FromWhole(BlastAt.X, BlastAt.Y), PixelVelocity.Zero, HitSide.Enemies, null, this), [], 0);
        room.Terrain.ApplyPatch(Patch);
    }
}
