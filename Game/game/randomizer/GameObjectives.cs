using Engine.World;
using Game.Data;
using Godot;

namespace Game.Randomizer;

/// <summary>
/// The objectives a randomizer game lays (<see cref="Objective"/>, #5068): each as the layout holds it
/// (<see cref="LayoutObjective"/>), done once play has recorded the fact of the thing it asks for.
/// </summary>
public static class GameObjectives
{
    /// <summary><paramref name="objectives"/> as a layout holds them, in their order.</summary>
    public static IReadOnlyList<LayoutObjective> Laid(IReadOnlyList<Objective> objectives)
    {
        ArgumentNullException.ThrowIfNull(objectives);
        return [.. objectives.Select(objective =>
        {
            (string room, IReadOnlyList<Vector2I> cells) = MarkedFor(objective);
            return new LayoutObjective(FactOf(objective), WordsOf(objective), KindOf(objective), room, cells);
        })];
    }

    /// <summary>The fact play records as what <paramref name="objective"/> asks for is done.</summary>
    public static string FactOf(Objective objective) => objective switch
    {
        Objective.Kraid => "kraid_defeated",
        Objective.Phantoon => "phantoon_defeated",
        Objective.Draygon => "draygon_defeated",
        Objective.Ridley => "ridley_defeated",
        Objective.SporeSpawn => "spore_spawn_defeated",
        Objective.Crocomire => "crocomire_defeated",
        Objective.Botwoon => "botwoon_defeated",
        Objective.GoldenTorizo => "golden_torizo_defeated",
        Objective.BombTorizo => "bomb_torizo_defeated",
        Objective.BowlingStatue => StoryEvents.BowlingStatueUsed,
        Objective.AcidStatue => StoryEvents.LowerNorfairAcidLowered,
        Objective.PitRoom => "pit_cleared",
        Objective.MiniKraidRoom => "mini_kraid_cleared",
        Objective.PlasmaRoom => "plasma_cleared",
        Objective.MetalPiratesRoom => "metal_pirates_cleared",
        Objective.MetroidRoom1 => StoryEvents.FirstMetroidHallCleared,
        Objective.MetroidRoom2 => StoryEvents.FirstMetroidShaftCleared,
        Objective.MetroidRoom3 => StoryEvents.SecondMetroidHallCleared,
        Objective.MetroidRoom4 => StoryEvents.SecondMetroidShaftCleared,
        _ => throw new ArgumentOutOfRangeException(nameof(objective), objective, "Undefined objective."),
    };

    /// <summary>The words that name <paramref name="objective"/> on the page that lists them.</summary>
    public static string WordsOf(Objective objective) => objective switch
    {
        Objective.Kraid => "objective_kraid",
        Objective.Phantoon => "objective_phantoon",
        Objective.Draygon => "objective_draygon",
        Objective.Ridley => "objective_ridley",
        Objective.SporeSpawn => "objective_spore_spawn",
        Objective.Crocomire => "objective_crocomire",
        Objective.Botwoon => "objective_botwoon",
        Objective.GoldenTorizo => "objective_golden_torizo",
        Objective.BombTorizo => "objective_bomb_torizo",
        Objective.BowlingStatue => "objective_bowling_statue",
        Objective.AcidStatue => "objective_acid_statue",
        Objective.PitRoom => "objective_pit_room",
        Objective.MiniKraidRoom => "objective_mini_kraid_room",
        Objective.PlasmaRoom => "objective_plasma_room",
        Objective.MetalPiratesRoom => "objective_metal_pirates_room",
        Objective.MetroidRoom1 => "objective_metroid_room_1",
        Objective.MetroidRoom2 => "objective_metroid_room_2",
        Objective.MetroidRoom3 => "objective_metroid_room_3",
        Objective.MetroidRoom4 => "objective_metroid_room_4",
        _ => throw new ArgumentOutOfRangeException(nameof(objective), objective, "Undefined objective."),
    };

    /// <summary>The words that name the kind of <paramref name="objective"/>, beneath which the page lists it.</summary>
    public static string KindOf(Objective objective) => objective switch
    {
        <= Objective.Ridley => "objectives_bosses",
        <= Objective.GoldenTorizo => "objectives_minibosses",
        <= Objective.AcidStatue => "objectives_chozos",
        <= Objective.MetalPiratesRoom => "objectives_pirates",
        _ => "objectives_metroids",
    };

    /// <summary>The room whose map an X marks for <paramref name="objective"/>, and the cells of it so marked (<c>get_objective_tiles</c> of Map Rando's <c>map_tiles.rs</c>).</summary>
    public static (string Room, IReadOnlyList<Vector2I> Cells) MarkedFor(Objective objective) => objective switch
    {
        Objective.Kraid => Cells("brinstar/kraid", 0, 0, 2, 2),
        Objective.Phantoon => Cells("wrecked_ship/phantoon", 0, 0, 1, 1),
        Objective.Draygon => Cells("maridia/draygon", 0, 0, 2, 2),
        Objective.Ridley => Cells("norfair/ridley", 0, 0, 1, 2),
        Objective.SporeSpawn => Cells("brinstar/spore_spawn", 0, 0, 1, 3),
        // Its last cell, and Golden Torizo's upper ones, are left for their items to be seen on.
        Objective.Crocomire => Cells("norfair/crocomire", 0, 0, 7, 1),
        Objective.Botwoon => Cells("maridia/botwoon", 0, 0, 2, 1),
        Objective.GoldenTorizo => Cells("norfair/golden_torizo", 0, 1, 2, 1),
        Objective.BombTorizo => Cells("crateria/bomb_torizo", 0, 0, 1, 1),
        Objective.BowlingStatue => Cells("wrecked_ship/bowling_alley", 4, 1, 1, 1),
        Objective.AcidStatue => Cells("norfair/acid_statue", 0, 0, 1, 1),
        Objective.PitRoom => Cells("crateria/pit", 0, 0, 3, 1),
        Objective.MiniKraidRoom => Cells("brinstar/mini_kraid", 0, 0, 6, 1),
        Objective.PlasmaRoom => Cells("maridia/plasma", 0, 0, 2, 1),
        Objective.MetalPiratesRoom => Cells("norfair/metal_pirates", 0, 0, 3, 1),
        Objective.MetroidRoom1 => Cells("tourian/metroids1", 0, 0, 6, 1),
        Objective.MetroidRoom2 => Cells("tourian/metroids2", 0, 0, 1, 2),
        Objective.MetroidRoom3 => Cells("tourian/metroids3", 0, 0, 6, 1),
        Objective.MetroidRoom4 => Cells("tourian/metroids4", 0, 0, 1, 2),
        _ => throw new ArgumentOutOfRangeException(nameof(objective), objective, "Undefined objective."),
    };

    private static (string Room, IReadOnlyList<Vector2I> Cells) Cells(string room, int left, int top, int across, int down) =>
        (PoolMap.SceneOf(room), [.. from row in Enumerable.Range(top, down) from column in Enumerable.Range(left, across) select new Vector2I(column, row)]);

}
