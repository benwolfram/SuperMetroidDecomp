using Engine.Core;
using Engine.Input;
using Engine.Tests;
using Engine.Tests.Content;
using Game.Menus;

namespace Game.Tests.MenuWalk;

/// <summary>
/// The game's own options menu, the real one, opened over a stand-in screen, or from the title, on the stand-in assets
/// of <see cref="StandInMenuAssets"/>, for a check to press its way through and read as the player does: no ROM and no
/// extracted assets.
/// </summary>
public sealed class OptionsWalk : GameWalk
{
    /// <summary>Opens the options over a stand-in screen made by <paramref name="beneath"/>, the game run as <paramref name="machine"/>, or as the check's own machine.</summary>
    public OptionsWalk(Func<GameMode> beneath, Platform? machine = null)
        : this(beneath, null, machine, static _ => { })
    {
    }

    private OptionsWalk(Func<GameMode> first, Action<TempAssets>? more, Platform? machine, Action<OptionsWalk> opens)
        : base(first, more, ready: machine is null ? null : game => game.Machine = machine) =>
        Opening(() =>
        {
            opens(this);
            UntilOpen();
        });

    /// <summary>Plays updates until the options are open and their fade in has played out: nothing pressed while they fade does anything.</summary>
    public void UntilOpen()
    {
        Until(() => Session.Mode is OptionsMenuMode, "The options opening");
        for (int update = 0; update < Most; update++)
            Wait();
    }

    /// <summary>Opens the options from the home screen: the title at its rest, its OPTIONS chosen and taken; the game run as <paramref name="machine"/>, or as the check's own machine.</summary>
    public static OptionsWalk AtHome(Platform? machine = null) => new(() => new TitleMode(TitleMode.Beginning.AtRest), StandInTitleAssets.Write, machine, walk =>
    {
        walk.Until(() => walk.Title.AtRest, "The title coming to its rest");
        walk.Choose(ShownTitle.Options);
        walk.Press(GameAction.Confirm);
    });

    /// <summary>What the menu shows now.</summary>
    public ShownMenu Shown => ShownMenu.Of(Session.Mode as OptionsMenuMode
        ?? throw new CheckFailedException($"The options are no longer shown: {Session.Mode.GetType().Name} is."));
}
