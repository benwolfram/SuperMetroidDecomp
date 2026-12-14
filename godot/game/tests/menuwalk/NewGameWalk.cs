using Engine.Core;
using Engine.Input;
using Engine.Tests;
using Engine.Tests.Content;
using Engine.Tests.Input;
using Engine.Ui;
using Game.Menus;
using Godot;

namespace Game.Tests.MenuWalk;

/// <summary>
/// The game begun on its choice of saved game, the real one, on the stand-in assets of
/// <see cref="StandInFileSelectAssets"/> and with saved games written into its slots as the game writes them, for a check
/// to press its way through it and the pages a new game opens on and read them as the player does: no ROM and no
/// extracted assets. Each press is followed by the updates the screen takes to settle: its fades played out and the
/// screen it goes to, if any, faded in.
/// </summary>
public sealed class NewGameWalk : IDisposable
{
    /// <summary>The most updates a screen may take to settle once something is pressed.</summary>
    private const int Most = 600;

    /// <summary>How many updates in a row a screen shows uncovered before it is taken to have settled.</summary>
    private const int Settled = 8;

    private readonly TempAssets _assets;
    private readonly GameLoop _loop = new() { Name = "NewGameWalk" };

    /// <summary>Godot's map of keys as the walk found it, put back as it ends: binding a key writes into it.</summary>
    private readonly KeptInputMap _inputMap = new();

    /// <summary>
    /// Begins the game on the choice of saved game, its slots as <paramref name="saved"/> writes them; with
    /// <paramref name="randomizer"/>, with a mod's settings of the randomizer among its assets; with
    /// <paramref name="tasSync"/>, the player's TAS SYNC on, which holds play to the cartridge's.
    /// </summary>
    public NewGameWalk(Action<SaveFile>? saved = null, bool randomizer = false, bool tasSync = false)
    {
        _assets = StandInFileSelectAssets.Write(new TempAssets(), randomizer);
        try
        {
            var saves = new SaveFile(System.IO.Path.Combine(_assets.Folder, "saves"), 3);
            saved?.Invoke(saves);
            // The options as the game reads them where none are kept yet: every control on its standard buttons.
            Options options = Options.Load(System.IO.Path.Combine(_assets.Folder, "options.json"), ProjectDefinition.Loaded.StandardBindings);
            Settings.PlayerSettings.TasSync.Set(options.Settings, tasSync);
            _loop.Start(MenuGame.Of(() => new FileSelectMode()), new SteeredInputSource(), _assets.Library, Engine.Content.InstalledMods.None, saves, options);
            TestRunner.Stage.AddChild(_loop);
            _loop.SetPhysicsProcess(false);
            Settle();
            Expect.Equal(nameof(FileSelectMode), Session.Mode.GetType().Name, "the screen the game begins on");
        }
        catch
        {
            Dispose();
            throw;
        }
    }

    /// <summary>The game.</summary>
    public GameSession Session => _loop.Session;

    /// <summary>The screen shown, by the kind of screen it is.</summary>
    public string Screen => Session.Mode.GetType().Name;

    /// <summary>What the choice of saved game shows now.</summary>
    public ShownCartridgePage FileSelect => ShownCartridgePage.Of(Session.Mode as FileSelectMode
        ?? throw new CheckFailedException($"The choice of saved game is not shown: {Screen} is."));

    /// <summary>What the cartridge's options show now.</summary>
    public ShownCartridgePage CartridgeOptions => ShownCartridgePage.Of(Session.Mode as OptionsMode
        ?? throw new CheckFailedException($"The cartridge's options are not shown: {Screen} is."));

    /// <summary>What the page of difficulties or of the randomizer shows now.</summary>
    public ShownPage Page => Session.Mode is DifficultyMode or RandomizerMode
        ? ShownPage.Of(Session.Mode)
        : throw new CheckFailedException($"No page of a new game is shown: {Screen} is.");

    /// <summary>
    /// Presses <paramref name="action"/> for one update, by the first button it is bound to, after an update with nothing
    /// held, and lets the screen settle.
    /// </summary>
    /// <exception cref="CheckFailedException">The press goes to a screen that cannot be shown on the stand-in assets.</exception>
    public void Press(GameAction action)
    {
        string from = Screen;
        try
        {
            Step(new GameInput([], []));
            Step(new GameInput([action], [action], Session.Options.ButtonsOf(action.Name).Take(1)));
            Settle();
        }
        catch (Exception missing) when (missing is not CheckFailedException && Screen != from)
        {
            throw new CheckFailedException($"{action} on {from} went to {Screen}, which needs what the stand-in assets lack: {missing.Message}");
        }
    }

    /// <summary>
    /// Presses the key or controller button <paramref name="button"/>, as a binding writes it, for one update, after an
    /// update with nothing held, with the actions the device gives for it as the bindings stand (<see cref="DevicePress"/>),
    /// and lets the screen settle.
    /// </summary>
    public void PressButton(string button)
    {
        Step(new GameInput([], []));
        Step(DevicePress.Of(Session, button));
        Settle();
    }

    /// <summary>Where the game keeps the player's options, the buttons bound among them, as it next starts reads them.</summary>
    public string OptionsFile => System.IO.Path.Combine(_assets.Folder, "options.json");

    /// <summary>
    /// Presses <paramref name="action"/>, which leaves for <typeparamref name="T"/>, a screen that needs the cartridge's
    /// assets to be shown: it is gone to, and as it is shown finds them missing, which ends the walk.
    /// </summary>
    public void PressLeavingFor<T>(GameAction action, string what) where T : GameMode
    {
        GameMode from = Session.Mode;
        try
        {
            Press(action);
        }
        catch (CheckFailedException missing) when (Session.Mode is T && !ReferenceEquals(Session.Mode, from))
        {
            GD.Print($"{what}: {missing.Message}");
            return;
        }

        if (Session.Mode is not T)
            throw new CheckFailedException($"{what}: expected {typeof(T).Name}, got {Screen}.");
    }

    /// <summary>Plays updates with nothing pressed until the screen has shown uncovered for a while.</summary>
    private void Settle()
    {
        for (int update = 0, clear = 0; clear < Settled; update++)
        {
            if (update == Most)
                throw new CheckFailedException($"{Screen} did not settle within {Most} updates.");
            Step(new GameInput([], []));
            clear = Session.Mode.GetNodeOrNull<ScreenFade>("Fade") is { Covering: 0 } ? clear + 1 : 0;
        }
    }

    /// <summary>
    /// Plays one update, and takes out of the tree what it let go, as the frame's end would: no frame ends during a check,
    /// and what was let go would otherwise keep its name, the screen's new parts drawn in its place being named afresh.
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

    /// <summary>Frees the game's nodes, deletes the stand-in assets and puts Godot's map of keys back as it was.</summary>
    public void Dispose()
    {
        _loop.Free();
        _assets.Dispose();
        _inputMap.PutBack();
    }
}
