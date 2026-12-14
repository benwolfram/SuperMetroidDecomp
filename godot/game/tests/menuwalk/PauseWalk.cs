using Engine.Actors;
using Engine.Core;
using Engine.Input;
using Engine.Tests;
using Engine.Tests.Content;
using Engine.Tests.Input;
using Godot;

namespace Game.Tests.MenuWalk;

/// <summary>
/// The game's own pause screen, the real one, over play in the stand-in room of <see cref="StandInPauseAssets"/>, for a
/// check to press its way through and read as the player does: no ROM and no extracted assets.
/// </summary>
public sealed class PauseWalk : IDisposable
{
    /// <summary>The most updates anything the walk waits for may take.</summary>
    private const int Most = 240;

    /// <summary>The updates a page is given to come into use once it is turned to: its fades and slides play out.</summary>
    private const int Settling = 90;

    private readonly TempAssets _assets = new();
    private readonly GameLoop _loop = new() { Name = "PauseWalk" };

    /// <summary>
    /// Begins play on the stand-in assets, and on what <paramref name="writes"/> writes over them; gives Samus what
    /// <paramref name="gives"/> does through her inventory, and has explored what <paramref name="explores"/> marks; and pauses.
    /// </summary>
    public PauseWalk(Action<Inventory> gives, Action<TempAssets>? writes = null, Action<Progress>? explores = null)
    {
        ArgumentNullException.ThrowIfNull(gives);
        try
        {
            StandInPauseAssets.Write(_assets);
            writes?.Invoke(_assets);
            PauseGame game = PauseGame.Of();
            // The game's own controls, as a player's options begin with them: the pages are turned by the cartridge's L and R.
            var options = new Options();
            options.AddMissingControls(game.StandardControls);
            _loop.Start(game, new SteeredInputSource(), _assets.Library, Engine.Content.InstalledMods.None,
                new SaveFile(System.IO.Path.Combine(_assets.Folder, "saves"), 3), options);
            TestRunner.Stage.AddChild(_loop);
            _loop.SetPhysicsProcess(false);
            Until(() => Session.Mode is PlayingMode, [], "play begins");
            Settle();
            Play = (PlayingMode)Session.Mode;
            gives(Session.Player.Inventory);
            explores?.Invoke(Session.Progress);
            Pause();
        }
        catch
        {
            Dispose();
            throw;
        }
    }

    /// <summary>The game.</summary>
    public GameSession Session => _loop.Session;

    /// <summary>The play the pause is laid over.</summary>
    public PlayingMode Play { get; }

    /// <summary>What the screen shows now.</summary>
    public ShownPause Shown => ShownPause.Of(Session.Mode);

    /// <summary>Pauses from play, and waits until the pause screen is in use on its first page.</summary>
    public void Pause()
    {
        Press(GameAction.Pause);
        Until(() => Shown.Page is "map" or "equipment", [], "the pause screen opens");
        Settle();
    }

    /// <summary>Presses <paramref name="actions"/> together for one update, after an update with nothing held.</summary>
    public void Press(params GameAction[] actions)
    {
        Step(new GameInput([], []));
        Step(new GameInput(actions, actions));
        Step(new GameInput([], []));
    }

    /// <summary>Plays <paramref name="updates"/> updates with <paramref name="held"/> held, none of it newly pressed.</summary>
    public void Wait(int updates, params GameAction[] held)
    {
        for (int update = 0; update < updates; update++)
            Step(new GameInput(held, []));
    }

    /// <summary>
    /// Holds <paramref name="action"/>, as the pause screen's buttons are held to turn a page, until the page shown is no
    /// longer the one it was held on, lets go, and gives the page it came to the updates to come into use.
    /// </summary>
    public ShownPause Hold(GameAction action, string what)
    {
        string from = Shown.Page;
        Step(new GameInput([], []));
        Step(new GameInput([action], [action]));
        Until(() => Shown.Page != from, [action], what);
        Step(new GameInput([], []));
        Settle();
        return Shown;
    }

    /// <summary>
    /// Holds <paramref name="action"/>, as the map page's A is held to switch areas, until <paramref name="done"/>, lets
    /// go, and gives what it came to the updates to come into use.
    /// </summary>
    public ShownPause Hold(GameAction action, Func<bool> done, string what)
    {
        Step(new GameInput([], []));
        Step(new GameInput([action], [action]));
        Until(done, [action], what);
        Step(new GameInput([], []));
        Settle();
        return Shown;
    }

    /// <summary>
    /// Presses <paramref name="action"/>, and holds it if <paramref name="held"/>, as pause is held to leave the pause
    /// screen's own pages and pressed to leave its CONFIGURATION page, until the screen is play's again; and lets go.
    /// </summary>
    public void LeaveForPlay(GameAction action, bool held, string what)
    {
        Step(new GameInput([], []));
        Step(new GameInput([action], [action]));
        Until(() => Session.Mode is PlayingMode, held ? [action] : [], what);
        Step(new GameInput([], []));
    }

    /// <summary>Presses <paramref name="action"/>, and gives what the screen comes to the updates to come into use.</summary>
    public ShownPause PressAndSettle(GameAction action)
    {
        Press(action);
        Settle();
        return Shown;
    }

    /// <summary>Plays the updates a page is given to come into use, nothing held.</summary>
    public void Settle()
    {
        for (int update = 0; update < Settling; update++)
            Step(new GameInput([], []));
    }

    private void Until(Func<bool> done, GameAction[] held, string what)
    {
        for (int update = 0; !done(); update++)
        {
            if (update == Most)
                throw new CheckFailedException($"{what}: not within {Most} updates; the screen shows {Shown}.");
            Step(new GameInput(held, []));
        }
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
