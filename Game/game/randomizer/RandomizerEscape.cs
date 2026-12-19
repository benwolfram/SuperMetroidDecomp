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

    /// <summary>
    /// The escape a randomizer game lays (<see cref="Engine.World.WorldLayout.Escape"/>): what is so from its beginning,
    /// no station saving through it, the hyper beam opening what else takes a super missile, a power bomb or a bomb
    /// (<see cref="HitKinds.EscapeBeam"/>), and lasting <paramref name="time"/> hundredths of a second, or the game's own
    /// time where none is given (a world not of MAP).
    /// </summary>
    public static Engine.World.LayoutEscape Laid(int? time) => new(SoFromItsBeginning, StationsSave: false, [HitKinds.EscapeBeam], time);
}
