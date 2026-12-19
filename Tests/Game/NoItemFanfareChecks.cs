using Engine.Configuration;
using Engine.Core;
using Engine.Shared;
using Engine.Tests;
using Engine.World.Objects;
using Game.Settings;
using Game.Tests.Glitches;

namespace Game.Tests;

/// <summary>VARIA's NO ITEM FANFARE (#3026): each item's sound in place of the fanfare, the message's hold, and the sounds kept.</summary>
public sealed class NoItemFanfareChecks
{
    /// <summary>The patch's table, as the ticket gives it.</summary>
    private static readonly (string Item, string Sound)[] Table =
    [
        ("energy_tank", "enemy_small_energy_pickup"), ("reserve_tank", "enemy_small_energy_pickup"),
        ("missile_tank", "samus_menu_cursor"), ("super_missile_tank", "samus_menu_cursor"), ("power_bomb_tank", "samus_menu_cursor"),
        ("xray_scope", "samus_menu_cursor"), ("grapple_beam", "samus_menu_cursor"), ("bombs", "enemy_weapon_explosion"),
        ("charge_beam", "samus_charged_power_beam"), ("ice_beam", "room_enemy_frozen"), ("hi_jump_boots", "samus_file_selected"),
        ("speed_booster", "room_shinespark"), ("wave_beam", "samus_uncharged_wave_beam"), ("spazer_beam", "samus_uncharged_spazer"),
        ("plasma_beam", "samus_uncharged_plasma"), ("spring_ball", "room_hard_landing"), ("gravity_suit", "enemy_low_bubbles"),
        ("space_jump", "samus_space_jump"), ("screw_attack", "enemy_contact_kill"), ("varia_suit", "samus_stop"),
        ("morph_ball", "samus_stop"),
    ];

    [Check]
    public void WithItEveryItemPlaysItsSoundInPlaceOfTheFanfareAndHolds32Updates()
    {
        using var play = new GlitchPlay("rooms/norfair/main_hall.room", PixelPosition.FromWhole(8, 648), Facing.Right);
        GameSession session = play.Session;
        session.Configuration.Update<PlaySettings>(group => group with { TasSync = false });
        foreach ((string item, string sound) in Table)
        {
            ItemType type = ItemType.Read(session.Content, $"items/{item}.json");
            session.Configuration.Update<PlaySettings>(group => group with { NoItemFanfare = false });
            ItemAnnouncement own = session.Definition.AnnouncesItem(session, type);
            Expect.Equal("item_fanfare", own.Fanfare);
            Expect.Equal(360, own.MessageHoldUpdates);

            session.Configuration.Update<PlaySettings>(group => group with { NoItemFanfare = true });
            ItemAnnouncement quick = session.Definition.AnnouncesItem(session, type);
            Expect.Equal(sound, quick.Sound);
            Expect.Equal("", quick.Fanfare);
            Expect.Equal(32, quick.MessageHoldUpdates);
            Expect.True(session.Content.Has($"sounds/{sound}.ogg"), $"the sound \"{sound}\" for {item} is installed");
        }

        Expect.False(session.Definition.MessagesCutSoundsOff(session), "with it, a message box keeps the sounds playing");
        session.Configuration.Update<PlaySettings>(group => group with { TasSync = true });
        Expect.True(session.Definition.MessagesCutSoundsOff(session), "under TAS SYNC a message box cuts them off");
        Expect.Equal("item_fanfare", session.Definition.AnnouncesItem(session, ItemType.Read(session.Content, "items/bombs.json")).Fanfare);
    }
}
