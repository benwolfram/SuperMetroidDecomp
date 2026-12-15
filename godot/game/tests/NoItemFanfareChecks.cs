using Engine.Shared;
using Engine.Tests;
using Engine.Ui;
using Engine.World.Objects;
using Game.Tests.Glitches;

namespace Game.Tests;

/// <summary>
/// VARIA's NO ITEM FANFARE (#3026), the VARIA Tweaks mod's option of it: each item's sound in place of the fanfare,
/// the message's hold, and the sounds kept, all of it the items' and the message box's data the option lays.
/// </summary>
public sealed class NoItemFanfareChecks
{
    /// <summary>The patch's table, as the ticket gives it: each item's sound and the channel it is heard on.</summary>
    private static readonly (string Item, string Sound, string Channel)[] Table =
    [
        ("energy_tank", "enemy_small_energy_pickup", "objects"), ("reserve_tank", "enemy_small_energy_pickup", "objects"),
        ("missile_tank", "samus_menu_cursor", "objects"), ("super_missile_tank", "samus_menu_cursor", "objects"),
        ("power_bomb_tank", "samus_menu_cursor", "objects"), ("xray_scope", "samus_menu_cursor", "objects"),
        ("grapple_beam", "samus_menu_cursor", "objects"), ("bombs", "enemy_weapon_explosion", "objects"),
        ("charge_beam", "samus_charged_power_beam", "objects"), ("ice_beam", "room_enemy_frozen", "objects"),
        ("hi_jump_boots", "samus_file_selected", "objects"), ("speed_booster", "room_shinespark", "objects"),
        ("wave_beam", "samus_uncharged_wave_beam", "objects"), ("spazer_beam", "samus_uncharged_spazer", "objects"),
        ("plasma_beam", "samus_uncharged_plasma", "objects"), ("spring_ball", "room_hard_landing", "objects"),
        ("gravity_suit", "enemy_low_bubbles", "objects"), ("space_jump", "samus_space_jump", "objects"),
        ("screw_attack", "enemy_contact_kill", "objects"), ("varia_suit", "samus_stop", "samus"),
        ("morph_ball", "samus_stop", "samus"),
    ];

    /// <summary>A small room to play in.</summary>
    private static GlitchRoom Floor() => GlitchRoom.Open("no_item_fanfare", 16, 16, (_, row) => row >= 14);

    [Check]
    public void WithoutItEveryItemHasItsFanfareAndAMessageBoxCutsTheSoundsOff()
    {
        using var play = new GlitchPlay(Floor(), PixelPosition.FromWhole(64, 176), Facing.Right, tasSync: false);
        foreach ((string item, _, _) in Table)
        {
            ItemAnnouncement own = ItemAnnouncement.Of(ItemType.Read(play.Session.Content, $"items/{item}.json"));
            Expect.Equal("item_fanfare", own.Fanfare);
            Expect.Equal(360, own.MessageHoldUpdates);
        }

        Expect.True(MessageBoxStyle.Read(play.Session.Content, play.Session.Definition.MessageBoxFile).SilencesSounds,
            "without it, a message box cuts the sounds off");
    }

    [Check]
    public void WithItEveryItemPlaysItsSoundInPlaceOfTheFanfareAndHolds32Updates()
    {
        using var play = new GlitchPlay(Floor(), PixelPosition.FromWhole(64, 176), Facing.Right,
            projectMods: [new ProjectMod("varia_tweaks", "no_item_fanfare")], tasSync: false);
        foreach ((string item, string sound, string channel) in Table)
        {
            ItemAnnouncement quick = ItemAnnouncement.Of(ItemType.Read(play.Session.Content, $"items/{item}.json"));
            Expect.Equal(sound, quick.Sound);
            Expect.Equal(channel, quick.SoundChannel);
            Expect.Equal("", quick.Fanfare);
            Expect.Equal(32, quick.MessageHoldUpdates);
            Expect.True(play.Session.Content.Has($"sounds/{sound}.ogg"), $"the sound \"{sound}\" for {item} is installed");
        }

        Expect.False(MessageBoxStyle.Read(play.Session.Content, play.Session.Definition.MessageBoxFile).SilencesSounds,
            "with it, a message box keeps the sounds playing");
    }

    [Check]
    public void UnderTasSyncItIsNotLaid()
    {
        using var play = new GlitchPlay(Floor(), PixelPosition.FromWhole(64, 176), Facing.Right,
            projectMods: [new ProjectMod("varia_tweaks", "no_item_fanfare")], tasSync: true);
        Expect.Equal("item_fanfare", ItemAnnouncement.Of(ItemType.Read(play.Session.Content, "items/bombs.json")).Fanfare);
        Expect.True(MessageBoxStyle.Read(play.Session.Content, play.Session.Definition.MessageBoxFile).SilencesSounds,
            "under TAS SYNC a message box cuts the sounds off");
    }
}
