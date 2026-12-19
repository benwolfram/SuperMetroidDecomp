using Engine.Configuration;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Settings;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// How the visor's HUD moves with Samus (<see cref="VisorMotion"/>): still while she keeps on as she is, nudged by a
/// change in her movement and settled after it, sunk by a landing, shaken by a hit, and not moved by a door.
/// </summary>
public sealed class VisorMotionChecks
{
    [Check]
    public void StandingStillLeavesTheHudAtRest()
    {
        var motion = new VisorMotion();
        for (int update = 0; update < 120; update++)
            Expect.Equal(Vector2I.Zero, motion.Step(new Vector2(100, 100), true, false));
    }

    [Check]
    public void SettingOffNudgesTheHudBackAndItSettlesWhileSheRunsOn()
    {
        var motion = new VisorMotion();
        motion.Step(new Vector2(100, 100), true, false);
        var offsets = new List<Vector2I>();
        for (int update = 1; update <= 90; update++)
            offsets.Add(motion.Step(new Vector2(100 + update * 3, 100), true, false));
        Expect.True(offsets.Take(20).Any(offset => offset.X < 0));
        Expect.True(offsets.All(offset => Math.Abs(offset.X) <= 2 && Math.Abs(offset.Y) <= 2));
        Expect.Equal(Vector2I.Zero, offsets[^1]);
    }

    [Check]
    public void LandingSinksTheHudAndItSettles()
    {
        var motion = new VisorMotion();
        motion.Step(new Vector2(100, 100), true, false);
        for (int update = 1; update <= 60; update++)
            motion.Step(new Vector2(100, 100), true, false);
        // She falls for a while, fast, and lands.
        float y = 100;
        for (int update = 0; update < 30; update++)
            motion.Step(new Vector2(100, y += 5), false, false);
        var after = new List<Vector2I>();
        for (int update = 0; update < 60; update++)
            after.Add(motion.Step(new Vector2(100, y), true, false));
        Expect.True(after.Take(10).Any(offset => offset.Y > 0));
        Expect.Equal(Vector2I.Zero, after[^1]);
    }

    [Check]
    public void AHitShakesTheHudAndItSettles()
    {
        var motion = new VisorMotion();
        for (int update = 0; update < 30; update++)
            motion.Step(new Vector2(100, 100), true, false);
        var after = new List<Vector2I>();
        for (int update = 0; update < 40; update++)
            after.Add(motion.Step(new Vector2(100, 100), true, update == 0));
        Expect.True(after.Take(12).Any(offset => offset.X > 0) && after.Take(12).Any(offset => offset.X < 0));
        Expect.Equal(Vector2I.Zero, after[^1]);
    }

    [Check]
    public void ADoorsJumpDoesNotMoveTheHud()
    {
        var motion = new VisorMotion();
        for (int update = 0; update < 30; update++)
            motion.Step(new Vector2(100, 100), true, false);
        Expect.Equal(Vector2I.Zero, motion.Step(new Vector2(900, 400), true, false));
        for (int update = 0; update < 30; update++)
            Expect.Equal(Vector2I.Zero, motion.Step(new Vector2(900, 400), true, false));
    }

    [Check]
    public void TheGameOverPageLightsByRowsWithTheEggAndCursorsInPlace()
    {
        // The cartridge's page: title, find the larva, try again, yes and its words, no and its words.
        Rect2I title = new(88, 40, 70, 16), find = new(40, 112, 180, 8), tryAgain = new(80, 128, 90, 8);
        Rect2I yes = new(56, 152, 22, 16), toGame = new(88, 160, 120, 8), no = new(56, 184, 22, 16), toTitle = new(88, 192, 100, 8);
        Rect2I egg = new(114, 70, 20, 40), yesCursor = new(30, 150, 20, 20), noCursor = new(30, 182, 20, 20);
        List<Rect2I> parts = Menus.GameOverMode.VisorLines([no, toTitle, title, yes, find, toGame, tryAgain], egg, [yesCursor, noCursor]);
        Expect.Equal(6, parts.Count);
        Expect.Equal(title, parts[0]);
        Expect.Equal(egg, parts[1]);
        Expect.Equal(find, parts[2]);
        Expect.Equal(tryAgain, parts[3]);
        Expect.Equal(yes.Merge(toGame).Merge(yesCursor), parts[4]);
        Expect.Equal(no.Merge(toTitle).Merge(noCursor), parts[5]);
        Expect.True(parts.Count <= VisorGlass.MostParts);
    }

    [Check]
    public void TheGameOverPageShowsNothingOnTheVisorUntilItsLinesBeginToPowerOn()
    {
        using var play = new GlitchPlay("rooms/crateria/landing_site.room", PixelPosition.FromWhole(1152, 900), Rebirth.Shared.Facing.Right,
            first: static () => new GameOverWithHud { Style = HudStyle.Visor });
        bool shown = false;
        for (int update = 0; update < 120 && !shown; update++)
        {
            play.Step();
            if (play.Session.Mode is not Menus.GameOverMode over)
                continue;
            var visor = (VisorGlass)over.FindChild("Visor", recursive: true, owned: false);
            Expect.True(visor is not null, "the game over page is lit through the visor");
            shown = visor!.IsVisibleInTree();
            // While it shows, the visor has had its lines: the page is never drawn whole and unlit.
            if (shown)
                Expect.True((int)((ShaderMaterial)visor.Material).GetShaderParameter("part_count") > 0,
                    $"update {update}: the page shows with its lines lit through the visor");
        }

        Expect.True(shown, "the page powers on within two seconds");
    }

    /// <summary>
    /// While play is held to the cartridge's, by TAS SYNC or as a movie's game (#5156), the game over page takes its answer on
    /// the same update with every HUD; else on the visor it waits until its last line has lit, unless the player asked for less
    /// motion. Down is pressed on every other update, beginning with the first and then with the second, so that a style an
    /// update slower than another is seen whichever update the cartridge takes it on (#5164).
    /// </summary>
    [Check]
    public void TheGameOverPageTakesItsAnswerWhenTheCartridgesDoesInHeldPlay()
    {
        foreach (bool odd in new[] { false, true })
        {
            string pressed = odd ? "pressed on odd updates" : "pressed on even updates";
            int classic = Answered(HudStyle.Classic, Held.TasSync, odd);
            foreach (Held held in new[] { Held.TasSync, Held.Movie })
            {
                foreach (HudStyle style in new[] { HudStyle.Classic, HudStyle.Floating, HudStyle.Visor })
                    Expect.Equal(classic, Answered(style, held, odd), $"with the {style} HUD, held by {held}, {pressed}");
            }

            Expect.True(Answered(HudStyle.Visor, Held.No, odd) > Answered(HudStyle.Classic, Held.No, odd), $"the visor's page lights at its own pace in play of its own, {pressed}");
            Expect.Equal(Answered(HudStyle.Classic, Held.No, odd), Answered(HudStyle.Visor, Held.No, odd, reducedMotion: true),
                $"with REDUCED MOTION it fades in as the cartridge's does, {pressed}");
        }
    }

    /// <summary>What holds play to the cartridge's: nothing, the player's TAS SYNC, or a movie being played.</summary>
    private enum Held { No, TasSync, Movie }

    /// <summary>On which update of the page its cursor first moves, down pressed on every other one, the first or the second.</summary>
    private static int Answered(HudStyle style, Held held, bool odd, bool reducedMotion = false)
    {
        using var play = new GlitchPlay("rooms/crateria/landing_site.room", PixelPosition.FromWhole(1152, 900), Rebirth.Shared.Facing.Right,
            tasSync: held == Held.TasSync, configured: configuration => configuration.Update<DisplaySettings>(display => display with { ReducedMotion = reducedMotion }),
            first: () => new GameOverWithHud { Style = style });
        ((GlitchGame)play.Session.Definition).Movie = held == Held.Movie;
        play.Step();
        var over = play.Session.Mode as Menus.GameOverMode ?? throw new CheckFailedException("The game is not over.");
        int? at = null;
        for (int update = 1; update < 600; update++)
        {
            if (update % 2 == (odd ? 1 : 0))
                play.Step(GameAction.MenuDown);
            else
                play.Step();
            int y = (int)over.FindChild("Page", recursive: true, owned: false).GetParent().GetChildren().OfType<Node2D>().Last().Position.Y;
            if (at is { } before && before != y)
                return update;
            at = y;
        }

        throw new CheckFailedException($"The page with the {style} HUD takes no answer.");
    }

    /// <summary>
    /// Changing the HUD's style while the Ceres warning is up, in a language whose warning has a second line, moves that line
    /// with the rest (#5161): onto the visor and off it, before it has come up and after, and it comes up and stays.
    /// </summary>
    [Check]
    public void TheCeresWarningsSecondLineFollowsTheHudStyle()
    {
        foreach (bool afterItShows in new[] { true, false })
        {
            using var play = new GlitchPlay("rooms/ceres/ceres_ridley.room", PixelPosition.FromWhole(60, 171), Rebirth.Shared.Facing.Right);
            play.Session.Configuration.Update<TextSettings>(text => text with { Language = "japanese" });
            play.Session.Configuration.Update<DisplaySettings>(group => group with { HudStyle = HudStyle.Visor });
            play.Step();
            (play.Room.FindChild("Getaway", true, false) as Engine.World.RoomSequence ?? throw new CheckFailedException("The room has no getaway.")).Start();
            Node? subtitle = null;
            Until(() => afterItShows ? (subtitle = play.Room.FindChild("Subtitle", true, false)) is Node2D { Visible: true } : play.Room.FindChild("Heading", true, false) is not null);
            play.Session.Configuration.Update<DisplaySettings>(group => group with { HudStyle = HudStyle.Classic });
            Until(() => (subtitle = play.Room.FindChild("Subtitle", true, false)) is Node2D { Visible: true });
            play.Steps(5);
            Expect.True(GodotObject.IsInstanceValid(subtitle) && subtitle!.IsInsideTree() && OnVisor(subtitle) is false, $"the second line is off the visor with CLASSIC, changed {(afterItShows ? "after" : "before")} it showed");
            play.Session.Configuration.Update<DisplaySettings>(group => group with { HudStyle = HudStyle.Visor });
            play.Steps(5);
            Expect.True(GodotObject.IsInstanceValid(subtitle) && subtitle!.IsInsideTree() && OnVisor(subtitle) is true, "the second line is back on the visor with VISOR");

            void Until(Func<bool> reached)
            {
                for (int update = 0; !reached(); update++)
                {
                    if (update == 3000)
                        throw new CheckFailedException("What was waited for in the getaway did not come within 3000 updates.");
                    play.Samus.Inventory.Fill(Engine.Actors.Inventory.Energy);
                    play.Step();
                }
            }
        }

        static bool OnVisor(Node line)
        {
            for (Node? up = line.GetParent(); up is not null; up = up.GetParent())
            {
                if (up is VisorGlass)
                    return true;
            }

            return false;
        }
    }

    [Check]
    public void TheCeresWarningLightsItsHeadingThenItsWordsWithTheirSubtitle()
    {
        Rect2I heading = new(96, 40, 64, 8), words = new(16, 56, 224, 24), subtitle = new(32, 88, 160, 8);
        List<Rect2I> parts = Game.Rooms.Ceres.CeresGetaway.VisorParts([heading, words], [subtitle]);
        Expect.Equal(2, parts.Count);
        Expect.Equal(heading, parts[0]);
        Expect.Equal(new Rect2I(16, 56, 224, 40), parts[1]);
        // With no subtitle, as in most languages, the words are lit as they are.
        Expect.Equal(words, Game.Rooms.Ceres.CeresGetaway.VisorParts([heading, words], [])[1]);
        Expect.Equal(0, Game.Rooms.Ceres.CeresGetaway.VisorParts([], [subtitle]).Count);
    }
}

/// <summary>The game over page, come to with a style of the HUD.</summary>
public partial class GameOverWithHud : GameMode
{
    /// <summary>The HUD's style.</summary>
    public required HudStyle Style { get; init; }

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        Session.Configuration.Update<DisplaySettings>(group => group with { HudStyle = Style });
        return new Menus.GameOverMode();
    }
}
