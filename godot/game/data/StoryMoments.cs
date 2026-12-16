using Engine.World;

namespace Game.Data;

/// <summary>
/// The moments that are this game's own (<see cref="Moment"/>), beside those of any room (<see cref="RoomMoments"/>): points
/// its enemies and bosses come to in its story. Nothing of the game's own follows them; a mod's rules may.
/// </summary>
[Engine.Mods.ModNames("Moments")]
public static class StoryMoments
{
    /// <summary>The baby Metroid has drained Samus almost to nothing and lets her go, as her energy falls below 2 ($A9:F29A); by its name in the room, or its definition.</summary>
    public static Moment BabyMetroidLetGo { get; } = new("baby_metroid_let_go");

    /// <summary>Every one of them.</summary>
    public static IReadOnlyList<Moment> All { get; } = [BabyMetroidLetGo];
}
