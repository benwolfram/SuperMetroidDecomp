using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Tests;
using Game.Menus;
using Game.Settings;

namespace Game.Tests.Glitches;

/// <summary>Checks of the menu the title offers at rest.</summary>
public sealed class TitleMenuChecks
{
    /// <summary>The most updates any one step of the check may take before it is taken to have failed.</summary>
    private const int Most = 400;

    /// <summary>With TAS SYNC on the title offers its menu as without it: the options are reached from it, and PLAY is the choice it rests on.</summary>
    [Check]
    public void TheTitleOffersItsMenuWithTasSyncOn()
    {
        Expect.Equal(typeof(OptionsMenuMode), LeftFor(GameAction.MenuDown, GameAction.Confirm));
        Expect.Equal(typeof(FileSelectMode), LeftFor(GameAction.Confirm));
    }

    /// <summary>What the title, its opening cut short, is left for by <paramref name="presses"/> in turn at its rest, with TAS SYNC on.</summary>
    private static Type LeftFor(params GameAction[] presses)
    {
        string saves = Path.Combine(Path.GetTempPath(), "title-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(saves);
        GameDefinition definition = ProjectDefinition.Loaded;
        Options options = Options.Load(Path.Combine(saves, "options.json"), definition.StandardBindings);
        PlayerSettings.TasSync.Set(options.Settings, true);
        var loop = new GameLoop { Name = "TitleLoop" };
        loop.Start(definition, new NothingPressed(), ContentLibrary.ForProject(), InstalledMods.None, new SaveFile(saves, definition.SaveSlots), options);
        TestRunner.Stage.AddChild(loop);
        loop.SetPhysicsProcess(false);
        GameSession session = loop.Session;

        session.Step(new GameInput([], []));
        Press(session, GameAction.Confirm);
        StepUntil(session, () => session.Mode is TitleMode { IsAtRest: true }, "the title comes to rest");
        foreach (GameAction press in presses)
            Press(session, press);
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
