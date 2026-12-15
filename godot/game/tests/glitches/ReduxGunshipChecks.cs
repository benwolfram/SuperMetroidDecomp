using Engine.Shared;
using Engine.Tests;
using Game.Objects;

namespace Game.Tests.Glitches;

/// <summary>
/// Super Metroid Redux's gunship landing (#4806) as an option of the project's mod <c>redux</c>, GUNSHIP LANDING: the
/// ship coming down to land on Zebes slows sooner, nothing of it but the gunship's data.
/// </summary>
public sealed class ReduxGunshipChecks
{
    /// <summary>
    /// The ship coming down with Samus aboard moves 4.5 pixels an update until it is 373 pixels above where it rests, and
    /// 2.5 from there, with Gunship Landing on, as Redux's compare at <c>$A2:A80F</c> is <c>CMP #$02EA</c>; without it, 351
    /// pixels above, as the cartridge's is <c>CMP #$0300</c>.
    /// </summary>
    [Check]
    public void TheGunshipSlowsSoonerAsItLandsWithGunshipLandingOn()
    {
        ExpectSlowsAbove(373, new ProjectMod("redux", "gunship_landing"), "with Gunship Landing on");
        ExpectSlowsAbove(351, new ProjectMod("redux", "physics"), "with Gunship Landing off");
    }

    /// <summary>
    /// Expects the gunship, told to land with Samus where she arrives high over the landing site, to move 4.5 pixels in
    /// each update it begins more than <paramref name="pixels"/> above where it rests and 2.5 in each it begins no
    /// higher, with <paramref name="mod"/> laid.
    /// </summary>
    private static void ExpectSlowsAbove(int pixels, ProjectMod mod, string what)
    {
        // Where she arrives on Zebes (the landing site's AtZebesArrival).
        using var play = new GlitchPlay("res://game/rooms/crateria/landing_site.tscn", PixelPosition.FromWhole(1152, 128), Facing.Right,
            projectMods: [mod], tasSync: false);
        Gunship ship = play.Room.GetNode<Gunship>("Gunship");
        int rest = ship.Position.Y.Whole;
        ship.Triggered("land");

        int fastUpdates = 0, slowUpdates = 0;
        for (int update = 0; update < 600 && ship.Position.Y.Whole < rest; update++)
        {
            int above = rest - ship.Position.Y.Whole;
            Pixels before = ship.Position.Y;
            play.Step();
            if (ship.Position.Y.Whole >= rest)
                break;
            bool fast = above > pixels;
            Expect.Equal(Pixels.FromNumber(fast ? 4.5 : 2.5), ship.Position.Y - before, $"{what}: the ship's move in an update begun {above} pixels above its rest");
            if (fast)
                fastUpdates++;
            else
                slowUpdates++;
        }

        Expect.True(ship.Position.Y.Whole >= rest, $"{what}: the ship came down to its rest");
        Expect.True(fastUpdates > 0 && slowUpdates > 0, $"{what}: the ship came down both quickly and slowly");
    }
}
