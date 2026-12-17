using Engine.Core;
using Engine.Tests;
using Game.Settings;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// The visor's own effects (PlayerSettings.ShowsVisorEffects): when they show and their timings (<see cref="VisorCues"/>).
/// </summary>
public sealed class VisorEffectsChecks
{
    private static SettingValues Settings(params (string Name, string Value)[] set)
    {
        var home = new Dictionary<string, string>();
        foreach ((string name, string value) in set)
            home[name] = value;
        return new SettingValues(home);
    }

    [Check]
    public void TheEffectsShowWithTheHudOnTheVisorAlone()
    {
        Expect.False(PlayerSettings.ShowsVisorEffects(Settings()));
        Expect.False(PlayerSettings.ShowsVisorEffects(Settings(("hud_style", PlayerSettings.FloatingHud))));
        Expect.False(PlayerSettings.ShowsVisorEffects(Settings(("hud_style", PlayerSettings.ClassicHud))));
        Expect.True(PlayerSettings.ShowsVisorEffects(Settings(("hud_style", PlayerSettings.VisorHud))));
    }

    [Check]
    public void TheAlarmBeatsStrongThenWeakOncePerBeat()
    {
        float strong = VisorCues.Beat(0), weak = VisorCues.Beat((long)(VisorCues.BeatUpdates * 0.2f)), rest = VisorCues.Beat(VisorCues.BeatUpdates / 2);
        Expect.True(strong > 0.99f && weak > 0.5f && weak < 0.65f && rest < 0.01f);
        Expect.Equal(VisorCues.Beat(5), VisorCues.Beat(5 + VisorCues.BeatUpdates));
    }

    [Check]
    public void ARollGoesThroughTheValuesBetweenAndEndsOnTheNewOne()
    {
        int lasts = VisorCues.RollUpdates(-20);
        Expect.Equal(VisorCues.RollMost, lasts);
        Expect.Equal(VisorCues.RollLeast, VisorCues.RollUpdates(1));
        float half = VisorCues.Rolled(99, 79, lasts / 2, lasts);
        Expect.True(half < 95 && half > 83);
        Expect.Equal(79f, VisorCues.Rolled(99, 79, lasts, lasts));
    }

    [Check]
    public void ARollRunsByTheUpdateAndASmallChangeTurnsItWithoutStartingOver()
    {
        var roll = new VisorCues.EnergyRoll();
        Expect.Equal(99f, roll.Step(99, 100));
        float first = roll.Step(79, 101);
        Expect.Equal(first, roll.Step(79, 101), "a second refresh in the same update shows the same");
        float later = roll.Step(79, 110);
        Expect.True(later < first && later > 79, "the roll goes on by the update");
        // Heat drains a point: the roll turns to it and goes on from where it was, rather than starting over.
        float turned = roll.Step(78, 111);
        Expect.True(turned < later, "a small change during a roll does not start it over");
        Expect.Equal(78f, roll.Step(78, 111 + VisorCues.RollMost));
        Expect.Equal(77f, roll.Step(77, 200), "a small change at rest shows at once");
        roll.Forget();
        Expect.Equal(40f, roll.Step(40, 201), "once forgotten, the next value shows at once");
    }

    [Check]
    public void AFigureTurningShowsTheOneGoingRisenOutOfItsPlaceOverTheOneComing()
    {
        Texture2D Figure() => ImageTexture.CreateFromImage(Image.CreateEmpty(7, 10, false, Image.Format.Rgba8));
        Texture2D going = Figure(), coming = Figure();
        var drawing = new HudDrawing();
        drawing.Turning(going, coming, 0.25f, new Vector2I(20, 30), Colors.White);
        // Eight rows lie within the edge: a quarter of the way the one going has risen two of them, and the one coming shows its top two.
        HudDrawing.Drawn up = drawing.All[0], into = drawing.All[1];
        Expect.True(up.Picture == going && into.Picture == coming);
        Expect.Equal<(int, int)?>((3, 10), up.Rows);
        Expect.Equal(new Vector2I(19, 30 - 3), up.Area.Position, "the one going's third row lies where its first did");
        Expect.Equal<(int, int)?>((0, 3), into.Rows);
        Expect.Equal(new Vector2I(19, 30 + 6 - 1), into.Area.Position, "the one coming's top two rows lie where the last two did");

        var still = new HudDrawing();
        still.Turning(going, coming, 0, new Vector2I(20, 30), Colors.White);
        Expect.True(still.All.Count == 1 && still.All[0].Rows is null, "not turning, the figure is drawn whole");
    }
}
