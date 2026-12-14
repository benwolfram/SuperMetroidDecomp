using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Tests;
using Game.Menus;
using Godot;

namespace Game.Tests.MenuWalk;

/// <summary>
/// The game begun straight on its page of mods, the real one, as MODS on the title opens it, on the stand-in assets of
/// <see cref="StandInMenuAssets"/>, <see cref="StandInTitleAssets"/> and <see cref="StandInMods"/>, for a check to press
/// its way through and read as the player does: no ROM, no extracted assets and no network.
/// </summary>
public sealed class ModsWalk : GameWalk
{
    /// <summary>
    /// Opens the page of mods, with the mods <paramref name="install"/> installs in the game's folder of mods, or none,
    /// and those <paramref name="offered"/> as the repositories offering them.
    /// </summary>
    public ModsWalk(Func<string, InstalledMods>? install = null, IReadOnlyList<RepositoryMod>? offered = null)
        : base(() => new BeforeMods(), assets => StandInTitleAssets.WriteTitle(assets),
            install ?? (folder => new InstalledMods(folder, _ => true)), game => game.ModsOffered = offered ?? []) =>
        Opening(() =>
        {
            Until(() => Session.Mode is ModsMode, "The page of mods opening");

            // Its fade in plays out: nothing pressed while it fades does anything.
            for (int update = 0; update < Most; update++)
                Wait();
        });

    /// <summary>The file chooser, shown on an update before, answers between updates, as the system's does once it is closed.</summary>
    protected override void BeforeUpdate() => Offers.AnswerShown();

    /// <summary>What the page of mods shows now.</summary>
    public ShownModsPage Shown => ShownModsPage.Of(Session.Mode as ModsMode
        ?? throw new CheckFailedException($"The page of mods is no longer shown: {Session.Mode.GetType().Name} is."));

    /// <summary>The stand-in repositories, whose file chooser a check answers.</summary>
    public StandInModOffers Offers => (StandInModOffers)Session.Service<ModOffers>();

    /// <summary>Types <paramref name="words"/> on a computer's keyboard, a key an update (<see cref="PressKey"/>).</summary>
    public void Type(string words)
    {
        foreach (char typed in words)
        {
            Key key = typed switch
            {
                >= 'a' and <= 'z' => Godot.Key.A + (typed - 'a'),
                >= '0' and <= '9' => Godot.Key.Key0 + (typed - '0'),
                '/' => Godot.Key.Slash,
                '.' => Godot.Key.Period,
                ' ' => Godot.Key.Space,
                _ => throw new ArgumentException($"The walk types no \"{typed}\".", nameof(words)),
            };
            PressKey(key, typed);
        }
    }

    /// <summary>
    /// Presses <paramref name="key"/> on a computer's keyboard, typing <paramref name="typed"/>, and lets it go, for one
    /// update, as the player does: the window passes the key to the game's picture, where a box words are typed in takes
    /// it, and the game's controls take it as the actions it is bound to, read as the update is played.
    /// </summary>
    public void PressKey(Key key, char typed = '\0')
    {
        Wait();
        var down = new InputEventKey { Keycode = key, PhysicalKeycode = key, Unicode = typed, Pressed = true };
        string? button = Options.KeyOf(down);
        GameAction[] actions = [.. Session.Definition.AllActions.Where(action => Session.Options.ButtonsOf(action.Name).Contains(button))];
        Picture.PushInput(down);
        Picture.PushInput(new InputEventKey { Keycode = key, PhysicalKeycode = key, Pressed = false });
        Step(new GameInput(actions, actions));
    }

    /// <summary>The picture the game is drawn into, which the window passes the keys pressed on to (<see cref="GamePicture"/>).</summary>
    private GamePicture Picture => Session.Mode.GetViewport() as GamePicture
        ?? throw new CheckFailedException($"{Session.Mode.GetType().Name} is not drawn in the game's picture.");

    /// <summary>
    /// Lets the page fade out and the title come in, then reads the title as it rests, or fails where the page of mods
    /// gives way to no title, or the title does not come to rest.
    /// </summary>
    public ShownTitle TitleAtRest()
    {
        Until(() => Session.Mode is not ModsMode, "The page of mods giving way once left");
        if (Session.Mode is not TitleMode)
            throw new CheckFailedException($"The page of mods gave way to {Session.Mode.GetType().Name}, not the title.");
        Until(() => Title.AtRest, "The title coming to its rest");
        return Title;
    }
}
