using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Tests;
using Engine.Tests.Content;
using Engine.Tests.Input;
using Game.Menus;
using Godot;

namespace Game.Tests.MenuWalk;

/// <summary>
/// The game begun straight on its page of mods, the real one, as MODS on the title opens it, on the stand-in assets of
/// <see cref="StandInMenuAssets"/> and <see cref="StandInMods"/>, for a check to press its way through and read as the
/// player does: no ROM, no extracted assets and no network.
/// </summary>
public sealed class ModsWalk : IDisposable
{
    /// <summary>The most updates a page may take to open, or to fade out and give way to the next, and come into use.</summary>
    private const int Most = 120;

    private readonly TempAssets _assets = StandInTitleAssets.WriteTitle(StandInMenuAssets.Write(new TempAssets()));
    private readonly GameLoop _loop = new() { Name = "ModsWalk" };

    /// <summary>
    /// Opens the page of mods, with the mods <paramref name="install"/> installs in the game's folder of mods, or none,
    /// and those <paramref name="offered"/> as the repositories offering them.
    /// </summary>
    public ModsWalk(Func<string, InstalledMods>? install = null, IReadOnlyList<RepositoryMod>? offered = null)
    {
        InstalledMods mods = install is null ? new InstalledMods(Path.Combine(_assets.Folder, InstalledMods.Folder), _ => true) : install(Path.Combine(_assets.Folder, InstalledMods.Folder));
        MenuGame game = MenuGame.Of(() => new BeforeMods());
        game.ModsOffered = offered ?? [];
        _loop.Start(game, new SteeredInputSource(), _assets.Library, mods, new SaveFile(Path.Combine(_assets.Folder, "saves"), 3), new Options());
        TestRunner.Stage.AddChild(_loop);
        _loop.SetPhysicsProcess(false);
        for (int update = 0; Session.Mode is not ModsMode; update++)
        {
            if (update == Most)
                throw new CheckFailedException($"The page of mods did not open within {Most} updates.");
            Step(new GameInput([], []));
        }

        // Its fade in plays out: nothing pressed while it fades does anything.
        for (int update = 0; update < Most; update++)
            Step(new GameInput([], []));
    }

    /// <summary>The game.</summary>
    public GameSession Session => _loop.Session;

    /// <summary>What the page of mods shows now.</summary>
    public ShownModsPage Shown => ShownModsPage.Of(Session.Mode as ModsMode
        ?? throw new CheckFailedException($"The page of mods is no longer shown: {Session.Mode.GetType().Name} is."));

    /// <summary>Presses <paramref name="action"/> for one update, after an update with nothing held.</summary>
    public void Press(GameAction action)
    {
        Step(new GameInput([], []));
        Step(new GameInput([action], [action]));
    }

    /// <summary>
    /// Lets the page fade out and the title come in, then reads the title's menu as it rests: its choices, top to
    /// bottom, and the one the cursor is on, or fails where the page of mods gives way to no title, or the title does not
    /// come to rest with its menu shown.
    /// </summary>
    public (IReadOnlyList<string> Choices, string Chosen) TitleAtRest()
    {
        for (int update = 0; Session.Mode is ModsMode; update++)
        {
            if (update == Most)
                throw new CheckFailedException($"The page of mods did not give way within {Most} updates of being left.");
            Step(new GameInput([], []));
        }

        if (Session.Mode is not TitleMode title)
            throw new CheckFailedException($"The page of mods gave way to {Session.Mode.GetType().Name}, not the title.");
        for (int update = 0; update < Most; update++)
            Step(new GameInput([], []));
        if (Session.Mode != title)
            throw new CheckFailedException($"The title gave way to {Session.Mode.GetType().Name} as it came in.");
        MenuRows menu = ShownModsPage.Live<MenuRows>(title).SingleOrDefault()
            ?? throw new CheckFailedException("The title shows no menu.");
        Node2D cursor = ShownModsPage.Live<Node2D>(title).Single(node => node.Name == "Cursor");
        (Label[] names, int row, bool drawn) = ShownModsPage.Listed(menu, cursor, float.MaxValue);
        if (!drawn)
            throw new CheckFailedException("The title's menu, or its cursor, is not shown: the title is not at rest.");
        return ([.. names.Select(name => name.Text)], names[row].Text);
    }

    /// <summary>
    /// Plays one update, and takes out of the tree what it let go, as the frame's end would: no frame ends during a check,
    /// and what was let go would otherwise keep its name, the page's new parts drawn in its place being named afresh.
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

    /// <summary>Frees the game's nodes and deletes the stand-in assets and mods.</summary>
    public void Dispose()
    {
        _loop.Free();
        _assets.Dispose();
    }
}
