using Engine.Configuration;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Game.Menus;
using Game.Settings;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>The window's ASPECT RATIO, RESOLUTION and FULL SCREEN on the options' Graphics page (#4446, #4469).</summary>
public sealed class OptionsWindowChecks
{
    /// <summary>The most updates any one step of the check may take before it is taken to have failed.</summary>
    private const int Most = 400;

    /// <summary>
    /// How many presses down reach RESOLUTION on the GRAPHICS tab from its first row, FILTER: past HUD, MODERN WEAPON
    /// SELECTOR, WEAPON, MODERN BANNERS, REDUCED MOTION, FLASHING, the LIGHTING group's four rows and ASPECT RATIO.
    /// </summary>
    private const int ResolutionRow = 12;

    /// <summary>
    /// Over play, RESOLUTION steps the window's size and FULL SCREEN fills the screen, both set in the home layer, as the
    /// machine's, never the game's; RESOLUTION is held while the game fills the screen; the game asks for the window
    /// they name.
    /// </summary>
    [Check]
    public void TheWindowIsSetOnTheGraphicsPageAsTheMachinesAndHeldWhileFullScreen()
    {
        GlitchRoom room = GlitchRoom.Open("options_window", 16, 16, (_, row) => row == 12);
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right);
        Expect.Equal((new Vector2I(1280, 720), false), play.Session.Definition.DisplayWindow(play.Session));

        play.Step(GameAction.Pause);
        StepUntil(play, () => play.Session.Mode is PauseScreen { Doing: PauseScreen.Phase.InUse }, "the pause screen comes into use");
        int fadeIn = ((PauseScreen)play.Session.Mode).PageFade.InUpdates;
        // The options are turned to as a page, past the map, over several updates (#4553), and fade in as one before
        // they take input.
        StepUntil(play, () => play.Session.Mode is OptionsMenuMode, "L held turns to the options", Actions.MenuPageLeft);
        play.Steps(fadeIn);

        // GRAPHICS is the first tab of the pause screen's CONFIGURATION page, which opens on the row of tabs; its window
        // rows are its DISPLAY group, ASPECT RATIO first.
        Press(play, GameAction.MenuDown);
        for (int row = 0; row < ResolutionRow; row++)
            Press(play, GameAction.MenuDown);
        Press(play, GameAction.MenuRight);
        Expect.Equal(900, play.Session.Configuration.Get<DisplaySettings>().Resolution);

        Press(play, GameAction.MenuDown);
        Press(play, GameAction.MenuRight);
        Expect.True(play.Session.Configuration.Get<DisplaySettings>().FullScreen, "FULL SCREEN is not on");

        // Filling the screen, the resolution is held.
        Press(play, GameAction.MenuUp);
        Press(play, GameAction.MenuRight);
        Expect.Equal(900, play.Session.Configuration.Get<DisplaySettings>().Resolution);

        Expect.Equal("900", play.Session.Options.Settings["DisplaySettings:Resolution"]);
        Expect.Equal("true", play.Session.Options.Settings["DisplaySettings:FullScreen"]);
        Expect.True(play.Session.Definition.DisplayWindow(play.Session).FullScreen, "the game does not ask to fill the screen");
    }

    /// <summary>
    /// Filling the screen, the game asks at 16X9 for the whole screen, whatever its shape (a 16:10 screen was left with
    /// the 16:9 window's black bars, #4717), and at 8X7 for the standard screen at the largest whole scale the screen
    /// holds, so it shows the standard screen alone, as its windows do (#4718).
    /// </summary>
    [Check]
    public void FullScreenIsTheWholeScreenAt16X9AndTheStandardScreenAt8X7()
    {
        var wide = new DisplaySettings();
        Expect.Equal(new Vector2I(1280, 800), wide.FullScreenSize(new Vector2I(1280, 800)));
        Expect.Equal(new Vector2I(2560, 1440), wide.FullScreenSize(new Vector2I(2560, 1440)));
        var standard = new DisplaySettings { AspectRatio = DisplaySettings.CartridgeShape };
        Expect.Equal(new Vector2I(1024, 896), standard.FullScreenSize(new Vector2I(1920, 1080)));
        Expect.Equal(new Vector2I(1536, 1344), standard.FullScreenSize(new Vector2I(2560, 1440)));
        Expect.Equal(new Vector2I(768, 672), standard.FullScreenSize(new Vector2I(1280, 800)));
        Expect.Equal(new Vector2I(256, 224), GameLoop.ScreenFor(new Vector2I(1024, 896), GameSession.StandardScreen));
    }

    /// <summary>
    /// Every resolution is as wide as the aspect ratio makes it, sixteen for every nine high (#4469), or the cartridge's
    /// own picture whole at each whole scale from three to nine, 8X7, each shape with a list of its own (#4643), which a
    /// 4X3 written before is read as (#4540); and the first, at the first ratio, the default, is the window the game opens in (#4445).
    /// </summary>
    [Check]
    public void EveryResolutionTakesTheAspectRatioAndTheDefaultIsTheWindowTheGameOpensIn()
    {
        var layer = new Dictionary<string, string>();
        var settings = new Engine.Configuration.ConfigurationRoot(layer, SettingNames.Now);
        var opens = new Vector2I(
            ProjectSettings.GetSetting("display/window/size/window_width_override").AsInt32(),
            ProjectSettings.GetSetting("display/window/size/window_height_override").AsInt32());
        Expect.Equal(opens, settings.Get<DisplaySettings>().WindowSize);
        Expect.False(settings.Get<DisplaySettings>().FullScreen, "the game fills the screen by default");

        Vector2I[] Sizes(string ratio)
        {
            var display = new DisplaySettings { AspectRatio = ratio };
            return [.. (display.CartridgeShaped ? DisplaySettings.CartridgeResolutions : DisplaySettings.Resolutions).Select(choice => display.WithResolution(choice).WindowSize)];
        }

        Expect.True(DisplaySettings.AspectRatios.SequenceEqual(["16X9", "8X7"]), $"the ratios are {string.Join(", ", DisplaySettings.AspectRatios)}");
        Vector2I[] wide = Sizes("16X9"), standard = Sizes("8X7");
        Expect.True(wide.SequenceEqual([new(1280, 720), new(1600, 900), new(1920, 1080), new(2560, 1440), new(3840, 2160)]),
            $"the 16:9 sizes are {string.Join(", ", wide)}");
        Expect.True(standard.SequenceEqual([new(768, 672), new(1024, 896), new(1280, 1120), new(1536, 1344), new(1792, 1568), new(2048, 1792), new(2304, 2016)]),
            $"the 8:7 sizes are {string.Join(", ", standard)}");
        Expect.Equal("8X7", new Engine.Configuration.ConfigurationRoot(new() { ["aspect_ratio"] = "4X3" }, SettingNames.Now).Get<DisplaySettings>().AspectRatio);
    }

    /// <summary>Presses <paramref name="action"/> for one update, after an update with nothing held.</summary>
    private static void Press(GlitchPlay play, GameAction action)
    {
        play.Step();
        play.Step(action);
    }

    /// <summary>Plays updates with <paramref name="held"/> held, nothing for none, until <paramref name="done"/>.</summary>
    private static void StepUntil(GlitchPlay play, Func<bool> done, string what, params GameAction[] held)
    {
        for (int update = 1; update <= Most; update++)
        {
            play.Step(held);
            if (done())
                return;
        }

        throw new CheckFailedException($"Not seen within {Most} updates: {what}.");
    }
}
