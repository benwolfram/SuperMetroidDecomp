using Engine.Actors;
using Engine.Core;
using Engine.Input;
using Engine.Tests;
using Engine.Tests.Content;
using Engine.Tests.Input;
using Godot;

namespace Game.Tests.MenuWalk;

/// <summary>
/// Play of the game, Samus herself in the stand-in room of <see cref="StandInDeathAssets"/>, for a check to let her die
/// there and press its way through what follows, reading it as the player does: no ROM and no extracted assets.
/// </summary>
public sealed class DeathWalk : IDisposable
{
    private readonly TempAssets _assets = StandInDeathAssets.Write(new TempAssets());
    private readonly GameLoop _loop = new() { Name = "DeathWalk" };

    /// <summary>Begins play, and gives Samus what <paramref name="gives"/> does through her inventory before she lands.</summary>
    public DeathWalk(Action<Inventory> gives)
    {
        ArgumentNullException.ThrowIfNull(gives);
        try
        {
            DeathGame game = DeathGame.Of();
            var options = new Options();
            options.AddMissingControls(game.StandardControls);
            _loop.Start(game, new SteeredInputSource(), _assets.Library, Engine.Content.InstalledMods.None,
                new SaveFile(System.IO.Path.Combine(_assets.Folder, "saves"), 3), options);
            TestRunner.Stage.AddChild(_loop);
            _loop.SetPhysicsProcess(false);
            WaitUntil(() => Session.Mode is PlayingMode, 240, "Play did not begin");
            gives(Session.Player.Inventory);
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

    /// <summary>
    /// Plays one update, and takes out of the tree what it let go, as the frame's end would: no frame ends during a check
    /// (<see cref="OptionsWalk"/>).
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
