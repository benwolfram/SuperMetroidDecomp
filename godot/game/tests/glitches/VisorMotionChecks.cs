using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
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
    public void TheCountdownsFiguresDecodeLeftToRightAndThenShowTheTime()
    {
        // 1 minute 23.45 seconds left.
        int[] time = [0, 1, 2, 3, 4, 5];
        Expect.True(Enumerable.Range(0, 14).Any(shown => !VisorLook.CountdownFigures(8345, shown).SequenceEqual(time)));
        int[] partway = VisorLook.CountdownFigures(8345, 20);
        Expect.True(partway.Take(3).SequenceEqual(time.Take(3)));
        Expect.False(Enumerable.Range(20, 10).All(shown => VisorLook.CountdownFigures(8345, shown)[5] == 5));
        for (int shown = 29; shown < 60; shown++)
            Expect.True(VisorLook.CountdownFigures(8345, shown).SequenceEqual(time));
        Expect.True(VisorLook.CountdownFigures(8345, int.MaxValue).SequenceEqual(time));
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
        Expect.True(parts.Count <= VisorLook.MostParts);
    }

    [Check]
    public void AnAreaThatIsNotThereLightsNothingOnTheVisor()
    {
        Vector4[] parts = VisorLook.ScreenParts([new Rect2I(20, 20, 40, 10), default], Transform2D.Identity, new Vector2(426, 240));
        Expect.Equal(VisorLook.MostParts, parts.Length);
        Expect.True(parts[0].X < 20 / 426f && parts[0].Z > 60 / 426f);
        Expect.Equal(Vector4.Zero, parts[1]);
    }

    [Check]
    public void AreasPastTheMostTheVisorLightsAreLeftDark()
    {
        Rect2I[] areas = [.. Enumerable.Range(0, VisorLook.MostParts + 2).Select(part => new Rect2I(20, 20 + 12 * part, 40, 10))];
        Vector4[] parts = VisorLook.ScreenParts(areas, Transform2D.Identity, new Vector2(426, 240));
        Expect.Equal(VisorLook.MostParts, parts.Length);
        Expect.True(parts[^1] != Vector4.Zero, "the last part the visor lights is lit");
    }

    [Check]
    public void TheGameOverPageShowsNothingOnTheVisorUntilItsLinesBeginToPowerOn()
    {
        using var play = new GlitchPlay("rooms/crateria/landing_site.room", PixelPosition.FromWhole(1152, 900), Rebirth.Shared.Facing.Right,
            first: static () => new VisorGameOver());
        bool shown = false;
        for (int update = 0; update < 120 && !shown; update++)
        {
            play.Step();
            if (play.Session.Mode is not Menus.GameOverMode over)
                continue;
            var visor = (CanvasGroup)over.FindChild("Visor", recursive: true, owned: false);
            Expect.True(visor is not null, "the game over page is lit through the visor");
            shown = visor!.IsVisibleInTree();
            // While it shows, the visor has had its lines: the page is never drawn whole and unlit.
            if (shown)
                Expect.True((int)((ShaderMaterial)visor.Material).GetShaderParameter("part_count") > 0,
                    $"update {update}: the page shows with its lines lit through the visor");
        }

        Expect.True(shown, "the page powers on within two seconds");
    }

    [Check]
    public void TheGameOverPageTakesNoAnswerUntilItsLastLineHasLit()
    {
        // Its lines power on 0.09 s apart, each taking 0.4 s to open and settle: six take over a second, past its fade.
        Expect.Equal(51, Menus.GameOverMode.VisorLitUpdates(6));
        Expect.True(Menus.GameOverMode.VisorLitUpdates(7) > Menus.GameOverMode.VisorLitUpdates(6));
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

/// <summary>The game over page with the VISOR HUD.</summary>
public partial class VisorGameOver : GameMode
{
    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        Game.Settings.PlayerSettings.HudStyle.Set(Session.Options.Settings, Game.Settings.PlayerSettings.VisorHud);
        return new Menus.GameOverMode();
    }
}
