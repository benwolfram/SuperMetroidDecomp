using Engine.Core;
using Engine.Input;
using Engine.Tests;
using Engine.Tests.Content;
using Engine.Tests.Input;
using Game.Menus;
using Godot;

namespace Game.Tests.MenuWalk;

/// <summary>
/// The game's own options menu, the real one, opened over a stand-in screen on the stand-in assets of
/// <see cref="StandInMenuAssets"/>, for a check to press its way through and read as the player does: no ROM and no
/// extracted assets.
/// </summary>
public sealed class OptionsWalk : IDisposable
{
    /// <summary>The most updates the menu may take to open and come into use.</summary>
    private const int Most = 120;

    private readonly TempAssets _assets = StandInMenuAssets.Write(new TempAssets());
    private readonly GameLoop _loop = new() { Name = "OptionsWalk" };

    /// <summary>Opens the options over a stand-in screen made by <paramref name="beneath"/>.</summary>
    public OptionsWalk(Func<GameMode> beneath)
    {
        _loop.Start(MenuGame.Of(beneath), new SteeredInputSource(), _assets.Library, Engine.Content.InstalledMods.None,
            new SaveFile(System.IO.Path.Combine(_assets.Folder, "saves"), 3), new Options());
        TestRunner.Stage.AddChild(_loop);
        _loop.SetPhysicsProcess(false);
        for (int update = 0; Session.Mode is not OptionsMenuMode; update++)
        {
            if (update == Most)
                throw new CheckFailedException($"The options did not open within {Most} updates.");
            Step(new GameInput([], []));
        }

        // Its fade in plays out: nothing pressed while it fades does anything.
        for (int update = 0; update < Most; update++)
            Step(new GameInput([], []));
    }

    /// <summary>The game.</summary>
    public GameSession Session => _loop.Session;

    /// <summary>What the menu shows now.</summary>
    public ShownMenu Shown => ShownMenu.Of(Session.Mode as OptionsMenuMode
        ?? throw new CheckFailedException($"The options are no longer shown: {Session.Mode.GetType().Name} is."));

    /// <summary>Presses <paramref name="action"/> for one update, after an update with nothing held.</summary>
    public void Press(GameAction action)
    {
        Step(new GameInput([], []));
        Step(new GameInput([action], [action]));
    }

    /// <summary>
    /// Plays one update, and takes out of the tree what it let go, as the frame's end would: no frame ends during a check,
    /// and what was let go would otherwise keep its name, the menu's new parts drawn in its place being named afresh.
    /// </summary>
    private void Step(GameInput input)
    {
        Session.Step(input);
        TakeOutGoing(_loop);
    }

    private static void TakeOutGoing(Node node)
    {
        foreach (Node child in node.GetChildren())
        {
            if (child.IsQueuedForDeletion())
                node.RemoveChild(child);
            else
                TakeOutGoing(child);
        }
    }

    /// <summary>Frees the game's nodes and deletes the stand-in assets.</summary>
    public void Dispose()
    {
        _loop.Free();
        _assets.Dispose();
    }
}
