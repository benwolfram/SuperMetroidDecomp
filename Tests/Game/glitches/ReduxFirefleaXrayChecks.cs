using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Data;
using Game.Effects;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// Super Metroid Redux's X-ray scope in a Fireflea room, as an option of the project's mod <c>redux</c>, FIREFLEA X-RAY:
/// the cartridge's scope sees no blocks where the room's effect is the Firefleas' ($91:D143) and shows nothing of the
/// room's second layer in its cone; Redux's builds its X-ray layer from the second layer wherever that scrolls with the
/// first ($91:CB8E, $091B = 0), so its cone shows the rock a room draws behind itself in any room whose blocks it sees,
/// and sees through a Fireflea room as any other, given in her data.
/// </summary>
public sealed class ReduxFirefleaXrayChecks
{
    /// <summary>The project's mod of Super Metroid Redux, with its Fireflea X-ray on and its other options off.</summary>
    private static readonly ProjectMod Fireflea = new("redux", "fireflea_xray");

    /// <summary>The project's mod of Super Metroid Redux, with its Fireflea X-ray off.</summary>
    private static readonly ProjectMod Without = new("redux", "weapon_cooldown");

    /// <summary>
    /// In a Fireflea room, with the option the scope sees the room's blocks, shows the room's rock in its cone and
    /// nowhere else, lifts the Firefleas' dark from the whole room while it looks and lays it again once put away, and
    /// washes the room; without it, the cartridge's: no blocks, the backdrop kept, the dark lifted inside the cone only.
    /// </summary>
    [Check]
    public void ReduxsScopeSeesThroughAFirefleaRoom()
    {
        Expect.Equal("sees blocks True, washes True, rock in the cone True, outside it False, backdrop shown False, "
            + "dark 0 in the cone, 0 outside, 6 after", Look(Fireflea, fireflea: true));
        Expect.Equal("sees blocks False, washes False, rock in the cone False, outside it False, backdrop shown True, "
            + "dark 0 in the cone, 6 outside, 6 after", Look(Without, fireflea: true));
    }

    /// <summary>
    /// In a room no Firefleas darken, whose rock is drawn on a backdrop that scrolls with it, with the option the scope
    /// shows the rock in its cone and nowhere else; without it, nothing of the backdrop while it looks, as the cartridge.
    /// </summary>
    [Check]
    public void ReduxsScopeShowsTheRockBehindAnyRoom()
    {
        Expect.Equal("sees blocks True, washes True, rock in the cone True, outside it False, backdrop shown False, "
            + "dark 0 in the cone, 0 outside, 0 after", Look(Fireflea, fireflea: false));
        Expect.Equal("sees blocks True, washes True, rock in the cone False, outside it False, backdrop shown False, "
            + "dark 0 in the cone, 0 outside, 0 after", Look(Without, fireflea: false));
    }

    /// <summary>
    /// What the scope does looking level through a room whose rock is drawn on a backdrop that scrolls with it, darkened
    /// by its Firefleas, one of them gone, where <paramref name="fireflea"/>, with <paramref name="mod"/> laid: whether
    /// it sees the room's blocks and washes it; whether it shows the rock ahead of her in its cone, and outside the cone,
    /// above her within its reach or behind her; whether the backdrop itself is shown; and how dark the room is, out of
    /// thirty-one, in the cone and outside it while it looks, and once it is put away.
    /// </summary>
    private static string Look(ProjectMod mod, bool fireflea)
    {
        GlitchRoom room = GlitchRoom.Open("redux_fireflea_xray", 16, 16, (_, row) => row == 12) with
        {
            Furnishing = () => fireflea ? [Rock(), new FirefleaDarkness { Name = "Darkness" }] : [Rock()],
        };
        using var play = ReduxPhysicsChecks.Play(room, PixelPosition.FromWhole(128, 171), mod);
        play.Room.GetChildren().OfType<FirefleaDarkness>().SingleOrDefault()?.Triggered("darken");
        Backdrop backdrop = play.Room.GetChildren().OfType<Backdrop>().Single();
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.XrayScope);
        samus.Select(Equipment.XrayScope);
        play.Step();
        play.Step();
        SamusXray xray = samus.Xray ?? throw new CheckFailedException("Samus has no X-ray scope.");

        for (int update = 0; update < 30 && !xray.IsLooking; update++)
            play.Step(Actions.Run);
        // The first update it is looked through it is a ray; it opens from the next.
        for (int update = 0; update < 8; update++)
            play.Step(Actions.Run);
        Expect.True(xray.IsLooking && xray.HalfWidth > 0, "the scope is looked through, open");

        // She faces right, the scope's eye 3 pixels ahead of her middle and 16 above, and the cone level.
        bool inCone = xray.ShowsRockAt(xray.ToGlobal(new Vector2(63, -16)));
        bool outside = xray.ShowsRockAt(xray.ToGlobal(new Vector2(23, -116))) || xray.ShowsRockAt(xray.ToGlobal(new Vector2(-60, -16)));
        float inside = play.Session.Light.RoomDark, beyond = 1 - (1 - inside) * (1 - xray.DarkOutsideCone);
        string looking = $"sees blocks {xray.SeesBlocks}, washes {xray.Washes}, rock in the cone {inCone}, outside it {outside}, "
            + $"backdrop shown {backdrop.Visible}, dark {Of31(inside)} in the cone, {Of31(beyond)} outside";

        for (int update = 0; update < 30 && xray.IsOpen; update++)
            play.Step();
        Expect.False(xray.IsOpen, "the scope is put away");
        return $"{looking}, {Of31(play.Session.Light.RoomDark)} after";
    }

    /// <summary>The room's rock: a backdrop that scrolls with it.</summary>
    private static Backdrop Rock() => new() { Name = "Backdrop", Picture = "backdrops/{graphics}/crateria_brick_room.png" };

    /// <summary>A share of a colour taken as many of thirty-one levels.</summary>
    private static int Of31(float share) => (int)Math.Round(share * 31);
}
