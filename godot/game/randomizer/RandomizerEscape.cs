using Engine.Core;
using Game.Data;

namespace Game.Randomizer;

/// <summary>
/// The escape from Zebes in a randomizer game, which may lead through any room of the planet, as Map Rando's
/// <c>escape.asm</c> has it: what is so of the world from its beginning on, the hyper beam opening what else takes a
/// super missile, a power bomb or a bomb, and no station saving through it.
/// </summary>
public static class RandomizerEscape
{
    /// <summary>
    /// What is so of the world once the escape has begun (<c>escape_setup</c>): every boss is beaten, Zebes is awake, the way
    /// into Maridia broken open, Lower Norfair's acid lowered, Shaktool's path dug and the Metal Pirates' doors unlocked,
    /// so that no room the way to the ship leads through is held shut.
    /// </summary>
    private static readonly string[] SoFromItsBeginning =
    [
        "bomb_torizo_defeated", "spore_spawn_defeated", "kraid_defeated", "phantoon_defeated", "botwoon_defeated", "draygon_defeated",
        "crocomire_defeated", "golden_torizo_defeated", "ridley_defeated",
        "metal_pirates_grey_door_facing_right", "metal_pirates_grey_door_facing_left",
        StoryEvents.ZebesAwake, StoryEvents.MaridiaTubeBroken, StoryEvents.LowerNorfairAcidLowered, StoryEvents.ShaktoolClearedPath,
    ];

    /// <summary>Whether <paramref name="session"/>'s game is a randomizer's whose escape has begun.</summary>
    public static bool IsUnderWay(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        return session.Progress.Has(StoryEvents.AllItemsSpawn) && session.Progress.Has(StoryEvents.EscapeStarted);
    }

    /// <summary>Records what is so of the world as the escape begins in a randomizer game; in any other game it records nothing.</summary>
    public static void Begin(GameSession session)
    {
        if (!IsUnderWay(session))
            return;
        foreach (string fact in SoFromItsBeginning)
            session.Progress.Record(fact);
    }
}
