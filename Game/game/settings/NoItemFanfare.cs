using Engine.Configuration;
using Engine.Core;
using Engine.World.Objects;
using Game.Data;

namespace Game.Settings;

/// <summary>
/// VARIA's NO ITEM FANFARE (#3026; Sadiztyk Fish's <c>itemsounds.asm</c>), where it is allowed
/// (<see cref="CartridgePlay.Allows"/>): an item's collection plays one short sound in place of the fanfare, its
/// message can be dismissed after 32 updates in place of 360, the room's music plays on, and no message box cuts off
/// the sounds playing as it opens. Without it every item is announced as its own type has it.
/// </summary>
public static class NoItemFanfare
{
    /// <summary>How many updates an item's message holds with the option: the patch's <c>$85:8491</c>.</summary>
    public const int MessageHoldUpdates = 32;

    /// <summary>The channel the sounds in place of the fanfare are heard on, the item's own.</summary>
    private const string Channel = "objects";

    /// <summary>
    /// The sound each item type plays in place of the fanfare, by the patch's table: the same for an item in the
    /// open, in a Chozo ball and hidden in scenery. The Varia Suit and the Morph Ball play the sound that stops
    /// Samus's sounds, which is what the patch's "none" asks for (library 1's sound 2).
    /// </summary>
    private static readonly Dictionary<string, (string Sound, string Channel)> Sounds = new(StringComparer.Ordinal)
    {
        ["energy_tank"] = ("enemy_small_energy_pickup", Channel),
        ["reserve_tank"] = ("enemy_small_energy_pickup", Channel),
        ["missile_tank"] = (Data.Sounds.MenuMove, Channel),
        ["super_missile_tank"] = (Data.Sounds.MenuMove, Channel),
        ["power_bomb_tank"] = (Data.Sounds.MenuMove, Channel),
        ["xray_scope"] = (Data.Sounds.MenuMove, Channel),
        ["grapple_beam"] = (Data.Sounds.MenuMove, Channel),
        ["bombs"] = ("enemy_weapon_explosion", Channel),
        ["charge_beam"] = ("samus_charged_power_beam", Channel),
        ["ice_beam"] = (Data.Sounds.EnemyFrozen, Channel),
        ["hi_jump_boots"] = ("samus_file_selected", Channel),
        ["speed_booster"] = (Data.Sounds.Shinespark, Channel),
        ["wave_beam"] = ("samus_uncharged_wave_beam", Channel),
        ["spazer_beam"] = ("samus_uncharged_spazer", Channel),
        ["plasma_beam"] = ("samus_uncharged_plasma", Channel),
        ["spring_ball"] = (Data.Sounds.HardLand, Channel),
        ["gravity_suit"] = ("enemy_low_bubbles", Channel),
        ["space_jump"] = (Data.Sounds.SpaceJump, Channel),
        ["screw_attack"] = (Data.Sounds.EnemyContactKill, Channel),
        ["varia_suit"] = (Data.Sounds.SamusStop, "samus"),
        ["morph_ball"] = (Data.Sounds.SamusStop, "samus"),
    };

    /// <summary>Whether the option holds for <paramref name="session"/> now.</summary>
    private static bool Holds(GameSession session) => CartridgePlay.Allows(session, session.Configuration.Get<Game.Settings.PlaySettings>().NoItemFanfare);

    /// <summary>How <paramref name="type"/>'s collection is announced in <paramref name="session"/>.</summary>
    public static ItemAnnouncement Announces(GameSession session, ItemType type)
    {
        if (!Holds(session))
            return ItemAnnouncement.Of(type);
        if (!Sounds.TryGetValue(type.Name, out (string Sound, string Channel) sound))
            throw new InvalidOperationException($"NO ITEM FANFARE has no sound for the item \"{type.Name}\".");
        return new ItemAnnouncement(sound.Sound, sound.Channel, "", MessageHoldUpdates);
    }

    /// <summary>Whether a message box cuts off the sounds playing as it opens: not with the option (the patch's <c>$85:8089</c>).</summary>
    public static bool MessagesCutSoundsOff(GameSession session) => !Holds(session);
}
