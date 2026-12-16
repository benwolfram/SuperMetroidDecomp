namespace Game.Randomizer;

/// <summary>
/// A thing that must be done before the way to Mother Brain opens, one of Map Rando's (<c>Objective</c> of its
/// <c>settings.rs</c>, #5068), in the order its pause screen lists them.
/// </summary>
public enum Objective
{
    /// <summary>Kraid beaten.</summary>
    Kraid,

    /// <summary>Phantoon beaten.</summary>
    Phantoon,

    /// <summary>Draygon beaten.</summary>
    Draygon,

    /// <summary>Ridley beaten.</summary>
    Ridley,

    /// <summary>Spore Spawn beaten.</summary>
    SporeSpawn,

    /// <summary>Crocomire beaten.</summary>
    Crocomire,

    /// <summary>Botwoon beaten.</summary>
    Botwoon,

    /// <summary>Golden Torizo beaten.</summary>
    GoldenTorizo,

    /// <summary>Bomb Torizo beaten.</summary>
    BombTorizo,

    /// <summary>The Bowling Alley's statue used.</summary>
    BowlingStatue,

    /// <summary>The statue that lowers Lower Norfair's acid used.</summary>
    AcidStatue,

    /// <summary>The Pit Room's pirates killed.</summary>
    PitRoom,

    /// <summary>Mini-Kraid's room cleared.</summary>
    MiniKraidRoom,

    /// <summary>The Plasma Room's pirates killed.</summary>
    PlasmaRoom,

    /// <summary>The Metal Pirates killed.</summary>
    MetalPiratesRoom,

    /// <summary>The Metroids of the first hall killed.</summary>
    MetroidRoom1,

    /// <summary>The Metroids of the first shaft killed.</summary>
    MetroidRoom2,

    /// <summary>The Metroids of the second hall killed.</summary>
    MetroidRoom3,

    /// <summary>The Metroids of the second shaft killed.</summary>
    MetroidRoom4,
}

/// <summary>What the page of features has for OBJECTIVES: Map Rando's presets of them (<c>data/presets/objectives</c>).</summary>
public enum ObjectiveChoice
{
    /// <summary>None: the way to Mother Brain is open from the start.</summary>
    None,

    /// <summary>The four bosses, Map Rando's default.</summary>
    Bosses,

    /// <summary>The four minibosses.</summary>
    Minibosses,

    /// <summary>The four rooms of Metroids.</summary>
    Metroids,

    /// <summary>The two Torizos and the two statues.</summary>
    Chozos,

    /// <summary>The four rooms pirates and their like hold shut.</summary>
    Pirates,

    /// <summary>Four of them all.</summary>
    Random,
}

/// <summary>The objectives each choice gives, and what the logic knows of each.</summary>
public static class Objectives
{
    /// <summary>How many objectives a game has whose choice gives any.</summary>
    private const int InAGame = 4;

    /// <summary>The objectives a game of <paramref name="choice"/> has, in the order they are listed; RANDOM's drawn by <paramref name="random"/>.</summary>
    public static IReadOnlyList<Objective> Of(ObjectiveChoice choice, Random random)
    {
        ArgumentNullException.ThrowIfNull(random);
        return choice switch
        {
            ObjectiveChoice.None => [],
            ObjectiveChoice.Bosses => [Objective.Kraid, Objective.Phantoon, Objective.Draygon, Objective.Ridley],
            ObjectiveChoice.Minibosses => [Objective.SporeSpawn, Objective.Crocomire, Objective.Botwoon, Objective.GoldenTorizo],
            ObjectiveChoice.Metroids => [Objective.MetroidRoom1, Objective.MetroidRoom2, Objective.MetroidRoom3, Objective.MetroidRoom4],
            ObjectiveChoice.Chozos => [Objective.GoldenTorizo, Objective.BombTorizo, Objective.BowlingStatue, Objective.AcidStatue],
            ObjectiveChoice.Pirates => [Objective.PitRoom, Objective.MiniKraidRoom, Objective.PlasmaRoom, Objective.MetalPiratesRoom],
            ObjectiveChoice.Random => Drawn(random),
            _ => throw new ArgumentOutOfRangeException(nameof(choice), choice, "Undefined choice of objectives."),
        };
    }

    /// <summary>The flag of the world the logic raises as <paramref name="objective"/> is done (<c>get_flag_name</c>).</summary>
    public static string FlagOf(Objective objective) => objective switch
    {
        Objective.Kraid => "f_DefeatedKraid",
        Objective.Phantoon => "f_DefeatedPhantoon",
        Objective.Draygon => "f_DefeatedDraygon",
        Objective.Ridley => "f_DefeatedRidley",
        Objective.SporeSpawn => "f_DefeatedSporeSpawn",
        Objective.Crocomire => "f_DefeatedCrocomire",
        Objective.Botwoon => "f_DefeatedBotwoon",
        Objective.GoldenTorizo => "f_DefeatedGoldenTorizo",
        Objective.BombTorizo => "f_DefeatedBombTorizo",
        Objective.BowlingStatue => "f_UsedBowlingStatue",
        Objective.AcidStatue => "f_UsedAcidChozoStatue",
        Objective.PitRoom => "f_ClearedPitRoom",
        Objective.MiniKraidRoom => "f_ClearedBabyKraidRoom",
        Objective.PlasmaRoom => "f_ClearedPlasmaRoom",
        Objective.MetalPiratesRoom => "f_ClearedMetalPiratesRoom",
        Objective.MetroidRoom1 => "f_KilledMetroidRoom1",
        Objective.MetroidRoom2 => "f_KilledMetroidRoom2",
        Objective.MetroidRoom3 => "f_KilledMetroidRoom3",
        Objective.MetroidRoom4 => "f_KilledMetroidRoom4",
        _ => throw new ArgumentOutOfRangeException(nameof(objective), objective, "Undefined objective."),
    };

    /// <summary>
    /// The room whose doors are dealt no colour where <paramref name="objective"/> is one of the game's, its cells marked on
    /// the map (<c>get_randomizable_doors</c>); null where Map Rando deals its doors as any other's.
    /// </summary>
    internal static string? UndealtRoomOf(Objective objective) => objective switch
    {
        Objective.SporeSpawn => "brinstar/spore_spawn",
        Objective.Crocomire => "norfair/crocomire",
        Objective.Botwoon => "maridia/botwoon",
        Objective.GoldenTorizo => "norfair/golden_torizo",
        Objective.MetroidRoom1 => "tourian/metroids1",
        Objective.MetroidRoom2 => "tourian/metroids2",
        Objective.MetroidRoom3 => "tourian/metroids3",
        Objective.MetroidRoom4 => "tourian/metroids4",
        _ => null,
    };

    private static List<Objective> Drawn(Random random)
    {
        Objective[] all = Enum.GetValues<Objective>();
        random.Shuffle(all);
        return [.. all.Take(InAGame).Order()];
    }
}
