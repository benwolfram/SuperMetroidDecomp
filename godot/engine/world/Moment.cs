namespace Engine.World;

/// <summary>
/// A named point of a room's update at which something has just happened, which rules answer (<see cref="MomentRule"/>,
/// #4978). Each is called where it happens, at once, and its rules act before anything else is played.
/// </summary>
[Engine.Mods.ModNames("Moments")]
public enum Moment
{
    /// <summary>The room has been set up and the player stands in it; by the entry point they came in by, or the room's own path.</summary>
    RoomEntered,

    /// <summary>An enemy has died; by its name in the room, or its definition.</summary>
    EnemyDied,

    /// <summary>An item has been taken; by the name its place is remembered by, or its definition.</summary>
    ItemCollected,

    /// <summary>The player has been hurt; by the name of what hurt them.</summary>
    PlayerHurt,

    /// <summary>An enemy's timeline has reached a cue; by the cue, or the enemy's name in the room.</summary>
    CueReached,
}
