namespace Engine.World;

/// <summary>
/// A room sequence with a part the game plays as the room's animated blocks are played: stepped with them wherever
/// the room's terrain is stepped outside play, as through a door's passage (<see cref="Room.StepForTransition"/>), while
/// the sequence is running. In play the sequence plays that part itself, in its own update.
/// </summary>
public interface IStepsWithBlocks
{
    /// <summary>Plays its part of one step of <paramref name="room"/>'s animated blocks outside play.</summary>
    void StepWithBlocks(Room room);
}
