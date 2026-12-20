using Engine.World;

namespace Game.Data;

/// <summary>
/// The moments that are this game's own (<see cref="Moment"/>), beside those of any room (<see cref="RoomMoments"/>): points
/// its enemies and bosses come to in its story. A mod's rules may follow them, and a room's own: Kraid's room shows what lies
/// above its false roof as Kraid grows (#5321).
/// </summary>
[Engine.Mods.ModNames("Moments")]
public static class StoryMoments
{
    /// <summary>The baby Metroid has drained Samus almost to nothing and lets her go, as her energy falls below 2 ($A9:F29A); by its name in the room, or its definition.</summary>
    public static Moment BabyMetroidLetGo { get; } = new("baby_metroid_let_go");

    /// <summary>Kraid, an eighth of its health gone, begins to rise to its full height through the room's false roof; by its name in the room, or its definition.</summary>
    public static Moment KraidGrows { get; } = new("kraid_grows");

    /// <summary>Every one of them.</summary>
    public static IReadOnlyList<Moment> All { get; } = [BabyMetroidLetGo, KraidGrows];
}
