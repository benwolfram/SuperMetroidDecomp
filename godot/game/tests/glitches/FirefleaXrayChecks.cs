using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Data;
using Game.Effects;

namespace Game.Tests.Glitches;

/// <summary>
/// The X-ray scope in a room its Firefleas darken: the cartridge's sees no blocks where the room's effect is the
/// Firefleas' ($91:D143), and its blending there ($88:81DB) does the colour math that is their dark only outside the
/// beam's window (WOBJSEL $80, CGWSEL $20), so the room is shown as it is, undarkened inside the cone.
/// </summary>
public sealed class FirefleaXrayChecks
{
    /// <summary>
    /// Looking through a Fireflea room, one of its Firefleas gone, the scope sees no blocks, keeps the room's backdrop,
    /// where such a room draws its rock, does not wash it, and lifts the dark inside its cone, keeping it outside; put
    /// away, it leaves the dark over the whole room again.
    /// </summary>
    [Check]
    public void TheScopeLeavesAFirefleaRoomAsItIs()
    {
        GlitchRoom room = GlitchRoom.Open("fireflea_xray", 16, 16, (_, row) => row == 12) with
        {
            Furnishing = () => [new Backdrop { Name = "Backdrop" }, new FirefleaDarkness { Name = "Darkness" }],
        };
        using var play = ReduxPhysicsChecks.Play(room, PixelPosition.FromWhole(128, 171));
        play.Room.GetChildren().OfType<FirefleaDarkness>().Single().Triggered("darken");
        Backdrop backdrop = play.Room.GetChildren().OfType<Backdrop>().Single();
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.XrayScope);
        samus.Select(Equipment.XrayScope);
        play.Step();
        play.Step();
        SamusXray xray = samus.Xray ?? throw new CheckFailedException("Samus has no X-ray scope.");

        for (int update = 0; update < 30 && !xray.IsLooking; update++)
            play.Step(Actions.Run);
        play.Step(Actions.Run);
        Expect.True(xray.IsLooking, "the scope is looked through");
        // Inside the cone only the room's own dark lies; outside it, the scope's laid over that.
        float inside = play.Session.Light.RoomDark, outside = 1 - (1 - inside) * (1 - xray.DarkOutsideCone);
        string looking = $"sees blocks {xray.SeesBlocks}, washes {xray.Washes}, backdrop shown {backdrop.Visible}, "
            + $"dark {Of31(inside)} inside the cone, {Of31(outside)} outside";

        for (int update = 0; update < 30 && xray.IsOpen; update++)
            play.Step();
        Expect.False(xray.IsOpen, "the scope is put away");
        Expect.Equal("sees blocks False, washes False, backdrop shown True, dark 0 inside the cone, 6 outside; 6 after",
            $"{looking}; {Of31(play.Session.Light.RoomDark)} after");
    }

    /// <summary>A share of a colour taken as many of thirty-one levels.</summary>
    private static int Of31(float share) => (int)Math.Round(share * 31);
}
