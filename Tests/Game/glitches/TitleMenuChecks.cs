using Engine.Configuration;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Tests;
using Game.Data;
using Game.Menus;
using Game.Settings;
using Game.Tools;

namespace Game.Tests.Glitches;

/// <summary>Checks of what the title offers at rest.</summary>
public sealed class TitleMenuChecks
{
    /// <summary>The most updates any one step of the check may take before it is taken to have failed: the lit entrance, and room to spare.</summary>
    private const int Most = TitleEntrance.Updates + 400;

    /// <summary>With TAS SYNC on, as without it, the title offers MODS and SETTINGS by the game's own L and X, and a press begins (#5099).</summary>
    [Check]
    public void TheTitleOffersModsAndSettingsWithTasSyncOnToo()
    {
        foreach (bool tasSync in (bool[])[true, false])
        {
            Expect.Equal(typeof(OptionsMenuMode), LeftFor(ProjectDefinition.Loaded, tasSync, button: Controls.X));
            Expect.Equal(typeof(ModsMode), LeftFor(ProjectDefinition.Loaded, tasSync, button: Controls.L));
            Expect.Equal(typeof(FileSelectMode), LeftFor(ProjectDefinition.Loaded, tasSync, button: null));
        }
    }

    /// <summary>In a movie the title offers nothing, the player's TAS SYNC off: the game's own X does nothing, and a press goes to the choice of saved game, as on the cartridge (#5102).</summary>
    [Check]
    public void TheTitleOffersNothingInAMovie()
    {
        using AttractMovieGame movie = AttractMovieGame.Of(ProjectDefinition.Loaded, int.MaxValue);
        Expect.Equal(typeof(FileSelectMode), LeftFor(movie, tasSync: false, button: Controls.X, thenConfirm: true));
    }

    /// <summary>
    /// What <paramref name="definition"/>'s title, its opening cut short, is left for at its rest by the button bound to the
    /// game's own <paramref name="button"/>, or by confirm where there is none or <paramref name="thenConfirm"/>; the player's
    /// TAS SYNC as <paramref name="tasSync"/> has it.
    /// </summary>
    private static Type LeftFor(GameDefinition definition, bool tasSync, string? button, bool thenConfirm = false)
    {
        string saves = Path.Combine(Path.GetTempPath(), "title-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(saves);
        Options options = Options.Load(Path.Combine(saves, "options.json"), definition.StandardBindings);
        options.ConfigurationOf(Game.Settings.SettingNames.Now).Update<Game.Settings.PlaySettings>(play => play with { TasSync = tasSync });
        var loop = new GameLoop { Name = "TitleLoop" };
        loop.Start(definition, new NothingPressed(), ContentLibrary.ForProject(), InstalledMods.None, new SaveFile(saves, definition.SaveSlots), options);
        TestRunner.Stage.AddChild(loop);
        loop.SetPhysicsProcess(false);
        GameSession session = loop.Session;

        session.Step(new GameInput([], []));
        Press(session, GameAction.Confirm);
        StepUntil(session, () => session.Mode is TitleMode { IsAtRest: true }, "the title comes to rest");
        if (button is not null)
        {
            session.Step(new GameInput([], [], options.ButtonsOf(button)));
            session.Step(new GameInput([], []));
        }

        if (button is null || thenConfirm)
        {
            Expect.True(session.Mode is TitleMode { IsAtRest: true }, "the title is still at rest");
            Press(session, GameAction.Confirm);
        }

        StepUntil(session, () => session.Mode is not TitleMode, "the title is left");
        Type left = session.Mode.GetType();

        TestRunner.Stage.RemoveChild(loop);
        loop.Free();
        Directory.Delete(saves, recursive: true);
        return left;
    }

    /// <summary>Presses <paramref name="action"/> for one update, and lets go of it for one.</summary>
    private static void Press(GameSession session, GameAction action)
    {
        session.Step(new GameInput([action], [action]));
        session.Step(new GameInput([], []));
    }

    /// <summary>Plays updates with nothing held until <paramref name="done"/>.</summary>
    private static void StepUntil(GameSession session, Func<bool> done, string what)
    {
        for (int update = 0; update < Most && !done(); update++)
            session.Step(new GameInput([], []));
        Expect.True(done(), what);
    }
}
