using Engine.Core;
using Engine.Input;
using Engine.Tests;
using Engine.Tests.Content;
using Engine.Tests.Input;
using Game.Menus;
using Godot;

namespace Game.Tests.MenuWalk;

/// <summary>
/// The game, the real one, begun on a screen of the check's choosing on the stand-in assets of
/// <see cref="StandInMenuAssets"/>, and any more the screen reads, for a check to press its way through and read as the
/// player does: no ROM and no extracted assets.
/// </summary>
public class GameWalk : IDisposable
{
    /// <summary>The most updates a screen may take to come or go.</summary>
    protected const int Most = 120;

    private readonly TempAssets _assets = StandInMenuAssets.Write(new TempAssets());
    private readonly GameLoop _loop = new() { Name = "GameWalk" };

    /// <summary>Godot's map of keys as the walk found it, put back as it ends: binding a key writes into it.</summary>
    private readonly KeptInputMap _inputMap = new();

    /// <summary>
    /// Begins the game on the screen <paramref name="first"/> makes, with the stand-in assets <paramref name="more"/>
    /// writes beside the menus', the mods <paramref name="install"/> installs in the game's folder of mods, or none, and
    /// the game made ready as <paramref name="ready"/> has it. What fails to begin leaves nothing behind.
    /// </summary>
    public GameWalk(Func<GameMode> first, Action<TempAssets>? more = null, Func<string, Engine.Content.InstalledMods>? install = null,
        Action<MenuGame>? ready = null)
    {
        try
        {
            more?.Invoke(_assets);
            MenuGame game = MenuGame.Of(first);
            ready?.Invoke(game);
            _loop.Start(game, new SteeredInputSource(), _assets.Library,
                install?.Invoke(System.IO.Path.Combine(_assets.Folder, Engine.Content.InstalledMods.Folder)) ?? Engine.Content.InstalledMods.None,
                new SaveFile(System.IO.Path.Combine(_assets.Folder, "saves"), 3),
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

    /// <summary>Runs <paramref name="opening"/>, the rest of a walk's beginning, freeing everything where it fails.</summary>
    protected void Opening(Action opening)
    {
        try
        {
            opening();
        }
        catch
        {
            Dispose();
            throw;
        }
    }

    /// <summary>The game.</summary>
    public GameSession Session => _loop.Session;

    /// <summary>What the title shows now.</summary>
    public ShownTitle Title => ShownTitle.Of(Session.Mode as TitleMode
        ?? throw new CheckFailedException($"The title is not shown: {Session.Mode.GetType().Name} is."));

    /// <summary>Moves the title's cursor down onto the choice shown as <paramref name="choice"/>.</summary>
    public void Choose(string choice)
    {
        for (int press = 0; Title.Chosen != choice; press++)
        {
            if (press > Title.Choices.Count)
                throw new CheckFailedException($"Down never comes to {choice} on the title: it offers {string.Join(", ", Title.Choices)}.");
            Press(GameAction.MenuDown);
        }
    }

    /// <summary>Presses <paramref name="action"/> for one update, after an update with nothing held.</summary>
    public void Press(GameAction action)
    {
        Wait();
        Step(new GameInput([action], [action]));
    }

    /// <summary>
    /// Presses the key or controller button <paramref name="button"/>, as a binding writes it, for one update, after an
    /// update with nothing held: with the actions the device gives for it as the bindings stand (<see cref="DevicePress"/>).
    /// </summary>
    public void PressButton(string button)
    {
        Wait();
        Step(DevicePress.Of(Session, button));
    }

    /// <summary>Plays one update with nothing pressed.</summary>
    public void Wait() => Step(new GameInput([], []));

    /// <summary>Plays updates with nothing pressed until <paramref name="done"/>, failing as <paramref name="what"/> did not happen within <see cref="Most"/>.</summary>
    public void Until(Func<bool> done, string what)
    {
        for (int update = 0; !done(); update++)
        {
            if (update == Most)
                throw new CheckFailedException($"{what} did not happen within {Most} updates; {Session.Mode.GetType().Name} is shown.");
            Wait();
        }
    }

    /// <summary>What comes between the updates the walk plays, as the system's answers to the game do: nothing, but where a walk says.</summary>
    protected virtual void BeforeUpdate()
    {
    }

    /// <summary>
    /// Plays one update, and takes out of the tree what it let go, as the frame's end would: no frame ends during a check,
    /// and what was let go would otherwise keep its name, the menu's new parts drawn in its place being named afresh.
    /// </summary>
    protected void Step(GameInput input)
    {
        BeforeUpdate();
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

    /// <summary>Frees the game's nodes, deletes the stand-in assets and puts Godot's map of keys back as it was.</summary>
    public void Dispose()
    {
        _loop.Free();
        _assets.Dispose();
        _inputMap.PutBack();
        GC.SuppressFinalize(this);
    }
}
