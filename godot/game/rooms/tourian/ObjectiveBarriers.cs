using Engine.World;
using Game.Randomizer;
using Godot;

namespace Game.Rooms;

/// <summary>
/// What bars the way to Mother Brain in a randomizer game with objectives (#5068): columns of wall in a frame inside her room's
/// right door, one for each objective not done as the room is set up, the first one's nearest the door; with more objectives
/// than columns all of them, until every objective is done. Map Rando's, of its room and its <c>mb_barrier_clear.asm</c>.
/// </summary>
public partial class ObjectiveBarriers : RoomSequence
{
    /// <summary>The patch of the room's terrain that is the frame the columns stand in, there whether or not any does.</summary>
    [Export]
    public string Frame { get; set; } = "";

    /// <summary>The patches of the columns, the one nearest the door first.</summary>
    [Export]
    public string[] Columns { get; set; } = [];

    /// <inheritdoc/>
    protected override void OnStarted()
    {
        Room.Terrain.ApplyPatch(Frame);
        IReadOnlyList<Objective> objectives = GameObjectives.Of(Room.Session);
        bool together = objectives.Count > Columns.Length;
        for (int column = 0; column < Columns.Length; column++)
        {
            if (together ? !GameObjectives.AllDone(Room.Session) : column < objectives.Count && !GameObjectives.IsDone(Room.Session, objectives[column]))
                Room.Terrain.ApplyPatch(Columns[column]);
        }
    }

    /// <inheritdoc/>
    protected override bool Play(Room room, int elapsed) => true;
}
