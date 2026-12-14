using Engine.Core;
using Engine.Input;
using Engine.Tests;
using Engine.Tests.Content;
using Engine.Tests.Input;
using Godot;

namespace Game.Tests.MenuWalk;

/// <summary>
/// The game begun on a screen a game is continued from, the game over screen or the map of where a game was saved, on
/// the stand-in assets of <see cref="StandInContinueAssets"/>, for a check to press its way through and read as the
/// player does: no ROM and no extracted assets.
/// </summary>
public sealed class ContinueWalk : IDisposable
{
    private readonly TempAssets _assets = StandInContinueAssets.Write(new TempAssets());
    private readonly GameLoop _loop = new() { Name = "ContinueWalk" };

    /// <summary>Begins the game on the screen <paramref name="first"/> makes.</summary>
    public ContinueWalk(Func<GameMode> first)
    {
        try
        {
            _loop.Start(MenuGame.Of(first), new SteeredInputSource(), _assets.Library, Engine.Content.InstalledMods.None,
                new SaveFile(System.IO.Path.Combine(_assets.Folder, "saves"), 3),
                // Kept in a file, as the player's are: the map saves them as it leaves for the game.
                Options.Load(System.IO.Path.Combine(_assets.Folder, "options.json"), Data.Actions.StandardBindings));
            TestRunner.Stage.AddChild(_loop);
            _loop.SetPhysicsProcess(false);
        }
        catch
        {
            Dispose();
            throw;
        }
    }

    /// <summary>The game.</summary>
    public GameSession Session => _loop.Session;

    /// <summary>The screen shown now.</summary>
    public GameMode Mode => Session.Mode;

    /// <summary>The screen shown now, as a <typeparamref name="T"/>, which it must be.</summary>
    public T Shown<T>(string what) where T : GameMode => Mode as T
        ?? throw new CheckFailedException($"{what}: {typeof(T).Name} is not shown; {Mode.GetType().Name} is.");

    /// <summary>Plays updates with nothing pressed until <paramref name="done"/> says, at most <paramref name="most"/> of them.</summary>
    public void WaitUntil(Func<bool> done, int most, string what)
    {
        for (int update = 0; !done(); update++)
        {
            if (update == most)
                throw new CheckFailedException($"{what} within {most} updates; {Mode.GetType().Name} is shown.");
            Step(new GameInput([], []));
        }
    }

    /// <summary>Plays <paramref name="updates"/> updates with nothing pressed.</summary>
    public void Wait(int updates)
    {
        for (int update = 0; update < updates; update++)
            Step(new GameInput([], []));
    }

    /// <summary>Presses <paramref name="action"/> for one update, after an update with nothing held.</summary>
    public void Press(GameAction action)
    {
        Step(new GameInput([], []));
        Step(new GameInput([action], [action]));
    }

    /// <summary>Holds <paramref name="action"/> down for <paramref name="updates"/> updates, pressed on the first, then lets it go.</summary>
    public void Hold(GameAction action, int updates)
    {
        Step(new GameInput([action], [action]));
        for (int update = 1; update < updates; update++)
            Step(new GameInput([action], []));
        Step(new GameInput([], []));
    }

    /// <summary>
    /// Plays one update, and takes out of the tree what it let go, as the frame's end would: no frame ends during a check,
    /// and what was let go would otherwise still be read as shown.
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
