namespace Engine.World;

/// <summary>The moments of any room (<see cref="Moment"/>).</summary>
[Engine.Mods.ModNames("Moments")]
public static class RoomMoments
{
    /// <summary>The room has been set up and the player stands in it; by the entry point they came in by, or the room's own path.</summary>
    public static Moment RoomEntered { get; } = new("room_entered");

    /// <summary>An enemy has died; by its name in the room, or its definition.</summary>
    public static Moment EnemyDied { get; } = new("enemy_died");

    /// <summary>An item has been taken; by the name its place is remembered by, or its definition.</summary>
    public static Moment ItemCollected { get; } = new("item_collected");

    /// <summary>The player has been hurt; by the name of what hurt them.</summary>
    public static Moment PlayerHurt { get; } = new("player_hurt");

    /// <summary>An enemy's timeline has reached a cue; by the cue, or the enemy's name in the room.</summary>
    public static Moment CueReached { get; } = new("cue_reached");

    /// <summary>Every one of them.</summary>
    public static IReadOnlyList<Moment> All { get; } = [RoomEntered, EnemyDied, ItemCollected, PlayerHurt, CueReached];
}
