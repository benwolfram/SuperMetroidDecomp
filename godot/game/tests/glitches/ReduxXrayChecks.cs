using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;

namespace Game.Tests.Glitches;

/// <summary>
/// Super Metroid Redux's X-ray scope as an option of the project's mod <c>redux</c>, X-RAY SCOPE: its cone opens to 26
/// 256ths of a turn each side ($88:8799) the first update it widens ($88:8788), and swings two a turn's 256ths an
/// update ($88:87F7, $88:8819, $88:884F, $88:887A), all given in her data.
/// </summary>
public sealed class ReduxXrayChecks
{
    /// <summary>The project's mod of Super Metroid Redux, with its X-ray scope on and its other options off.</summary>
    private static readonly ProjectMod Scope = new("redux", "xray_scope");

    /// <summary>The project's mod of Super Metroid Redux, with its X-ray scope off.</summary>
    private static readonly ProjectMod Without = new("redux", "weapon_cooldown");

    /// <summary>
    /// With the option the cone opens to 26 the update after it is first looked through, swings two an update, and
    /// stops with its edge straight up; without it, the cartridge's: it opens to 10 over many updates and swings one.
    /// </summary>
    [Check]
    public void ReduxsConeOpensWiderAtOnceAndSwingsFaster()
    {
        Expect.Equal("26 after 1, swings 2, stops at -38", Cone(Scope));
        Expect.Equal("10 after 25, swings 1, stops at -54", Cone(Without));
    }

    /// <summary>
    /// How wide the cone opens with <paramref name="mod"/> laid, after how many updates of widening, how far one update
    /// held up swings it, and where held up it stops.
    /// </summary>
    private static string Cone(ProjectMod mod)
    {
        using var play = ReduxPhysicsChecks.Play("redux_xray_scope", mod);
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.XrayScope);
        samus.Select(Equipment.XrayScope);
        play.Step();
        play.Step();
        SamusXray xray = samus.Xray ?? throw new CheckFailedException("Samus has no X-ray scope.");

        // Held until it is looked through: that update it is a ray, and it widens from the next.
        for (int update = 0; update < 30 && !xray.IsLooking; update++)
            play.Step(Actions.Run);
        Expect.True(xray.IsLooking, "the scope is looked through");
        Expect.Equal(0, xray.HalfWidth, "the ray the scope is first looked through as");

        // Held on, it widens: the update its width last grows is counted, and well past it the cone is fully open.
        int widening = 0;
        for (int update = 1; update <= 60; update++)
        {
            int was = xray.HalfWidth;
            play.Step(Actions.Run);
            if (xray.HalfWidth != was)
                widening = update;
        }

        int widest = xray.HalfWidth;
        int before = xray.Swing;
        play.Step(Actions.Run, GameAction.Up);
        int swing = before - xray.Swing;
        for (int update = 0; update < 100; update++)
            play.Step(Actions.Run, GameAction.Up);
        return $"{widest} after {widening}, swings {swing}, stops at {xray.Swing}";
    }
}
