using Engine.Core;
using Engine.Input;
using Engine.Tests;
using Game.Menus;

namespace Game.Tests.MenuWalk;

/// <summary>
/// Walks the game's own title, the real one, on stand-in assets with no ROM, reading it as the player does: a press
/// cuts its opening short, up and down come to every choice and round again, and each choice opens the screen it names,
/// those that come back coming back to the title at rest on the choice that opened them.
/// </summary>
public sealed class TitleWalkChecks
{
    /// <summary>The choices the title offers, top to bottom, where no newer release is known.</summary>
    private static readonly string[] Choices = [ShownTitle.Play, ShownTitle.Options, ShownTitle.Mods, ShownTitle.Quit];

    /// <summary>The opening plays on, the menu unseen, until a press cuts it short: then the title comes to its rest on PLAY.</summary>
    [Check]
    public void APressCutsTheOpeningShort()
    {
        using var walk = Afresh();
        for (int update = 0; update < 60; update++)
            walk.Wait();
        Expect.False(walk.Title.Offered, "the menu is not shown while the opening plays");

        walk.Press(GameAction.Confirm);
        walk.Until(() => walk.Title.AtRest, "The title coming to its rest after the opening was cut short");
        Expect.Equal(ShownTitle.Play, walk.Title.Chosen, "the title comes to its rest on PLAY");
    }

    /// <summary>At rest, the title offers PLAY, OPTIONS, MODS and QUIT; down comes to each in turn and round to PLAY, and up the same the other way.</summary>
    [Check]
    public void AtRestUpAndDownComeToEveryChoiceAndRoundAgain()
    {
        using var walk = AtRest(TitleMode.Beginning.AtRest);
        Expect.Equal(string.Join(", ", Choices), string.Join(", ", walk.Title.Choices), "the choices the title offers");
        Expect.Equal(ShownTitle.Play, walk.Title.Chosen, "the title rests on PLAY");

        foreach ((GameAction move, int by) in new[] { (GameAction.MenuDown, 1), (GameAction.MenuUp, -1) })
        {
            var cameTo = new List<string>();
            for (int press = 0; press < Choices.Length; press++)
            {
                walk.Press(move);
                Expect.True(walk.Title.AtRest, $"{move} leaves the title at rest");
                cameTo.Add(walk.Title.Chosen);
            }

            string[] expected = [.. Enumerable.Range(1, Choices.Length).Select(step => Choices[((by * step % Choices.Length) + Choices.Length) % Choices.Length])];
            Expect.Equal(string.Join(", ", expected), string.Join(", ", cameTo), $"the choices {move} comes to from PLAY");
        }
    }

    /// <summary>PLAY opens the choice of saved game.</summary>
    [Check]
    public void PlayOpensTheChoiceOfSavedGame()
    {
        using var walk = AtRest(TitleMode.Beginning.AtRest);
        Take(walk, ShownTitle.Play);
        walk.Until(() => walk.Session.Mode is not TitleMode, "The title being left for PLAY");
        Expect.True(walk.Session.Mode is FileSelectMode, $"PLAY opens the choice of saved game, where {walk.Session.Mode.GetType().Name} is shown");
    }

    /// <summary>OPTIONS opens the options, and leaving them comes back to the title at rest on OPTIONS.</summary>
    [Check]
    public void OptionsOpensTheOptionsAndBackComesBackToOptions() =>
        OpensAndComesBack(ShownTitle.Options, mode => mode is OptionsMenuMode, "the options", TitleMode.Beginning.FromMods);

    /// <summary>MODS opens the page of mods, and leaving it comes back to the title at rest on MODS.</summary>
    [Check]
    public void ModsOpensTheModsAndBackComesBackToMods() =>
        OpensAndComesBack(ShownTitle.Mods, mode => mode is ModsMode, "the page of mods", TitleMode.Beginning.FromOptions);

    /// <summary>
    /// QUIT darkens the screen on the way out of the game, nothing else opened, and once it is wholly dark asks the
    /// program to end, once; the title stays dark, and nothing pressed after does anything. The check's game notes the
    /// ask (<see cref="StandInProgramEnd"/>), so that the check's program goes on.
    /// </summary>
    [Check]
    public void QuitDarkensTheScreenAndAsksTheProgramToEndOnce()
    {
        MenuGame? game = null;
        using var walk = new GameWalk(() => new TitleMode(TitleMode.Beginning.AtRest), StandInTitleAssets.Write, ready: made => game = made);
        walk.Until(() => walk.Title.AtRest, "The title coming to its rest");
        StandInProgramEnd end = (game ?? throw new InvalidOperationException("The walk made no game.")).ProgramEnd;
        Take(walk, ShownTitle.Quit);

        // The screen darkens, never lightening, until it is wholly dark; only then is the program asked to end.
        float darkness = 0;
        for (int update = 0; end.Asked == 0; update++)
        {
            Expect.True(update < StandInTitleAssets.LeaveFadeUpdates * 2, $"QUIT asks the program to end once the screen is dark, within {StandInTitleAssets.LeaveFadeUpdates * 2} updates");
            Expect.True(walk.Session.Mode is TitleMode, $"QUIT opens no other screen, where {walk.Session.Mode.GetType().Name} is shown");
            Expect.True(walk.Title.Darkness >= darkness, $"QUIT darkens the screen, never lightening it: {walk.Title.Darkness} after {darkness}");
            darkness = walk.Title.Darkness;
            Expect.True(darkness < 1, "the program is asked to end as the screen goes wholly dark, not later");
            walk.Wait();
        }

        Expect.Equal(1f, walk.Title.Darkness, "the screen as QUIT asks the program to end");

        // Waiting, or pressing anything, does nothing more: no screen opens, the screen stays dark, and the program is
        // not asked again.
        foreach (GameAction press in new[] { GameAction.Confirm, GameAction.Cancel, GameAction.MenuUp, GameAction.MenuDown, GameAction.Pause })
        {
            walk.Press(press);
            for (int update = 0; update < 10; update++)
                walk.Wait();
            Expect.True(walk.Session.Mode is TitleMode, $"{press} after QUIT opens no screen, where {walk.Session.Mode.GetType().Name} is shown");
            Expect.Equal(1f, walk.Title.Darkness, $"the screen after QUIT and {press}");
        }

        for (int update = 0; update < StandInTitleAssets.LeaveFadeUpdates * 10; update++)
            walk.Wait();
        Expect.True(walk.Session.Mode is TitleMode, $"left alone after QUIT the title opens nothing, where {walk.Session.Mode.GetType().Name} is shown");
        Expect.Equal(1, end.Asked, "how many times QUIT asks the program to end");
    }

    /// <summary>
    /// Takes <paramref name="choice"/>, which opens the screen <paramref name="opened"/> knows, and goes back from it:
    /// the title comes back at rest, on <paramref name="choice"/>. The title is begun as it is when the other of OPTIONS
    /// and MODS was left (<paramref name="from"/>), so that it does not rest on <paramref name="choice"/> already.
    /// </summary>
    private static void OpensAndComesBack(string choice, Func<GameMode, bool> opened, string what, TitleMode.Beginning from)
    {
        using var walk = AtRest(from);
        Expect.False(walk.Title.Chosen == choice, $"the title begins away from {choice}");
        Take(walk, choice);
        walk.Until(() => walk.Session.Mode is not TitleMode, $"The title being left for {choice}");
        Expect.True(opened(walk.Session.Mode), $"{choice} opens {what}, where {walk.Session.Mode.GetType().Name} is shown");

        // Nothing pressed while it fades in does anything.
        for (int update = 0; update < 60; update++)
            walk.Wait();
        walk.Press(GameAction.Cancel);
        walk.Until(() => walk.Session.Mode is TitleMode && walk.Title.AtRest, $"The title coming back to its rest from {what}");
        Expect.Equal(choice, walk.Title.Chosen, $"back from {what} comes back to {choice}");
    }

    /// <summary>Moves to <paramref name="choice"/> and confirms it.</summary>
    private static void Take(GameWalk walk, string choice)
    {
        walk.Choose(choice);
        walk.Press(GameAction.Confirm);
    }

    /// <summary>The game begun on its title from the opening, as the game starts.</summary>
    private static GameWalk Afresh() => new(() => new TitleMode(), StandInTitleAssets.Write);

    /// <summary>The game begun on its title as <paramref name="beginning"/> says, come to its rest.</summary>
    private static GameWalk AtRest(TitleMode.Beginning beginning)
    {
        var walk = new GameWalk(() => new TitleMode(beginning), StandInTitleAssets.Write);
        try
        {
            walk.Until(() => walk.Title.AtRest, "The title coming to its rest");
            return walk;
        }
        catch
        {
            walk.Dispose();
            throw;
        }
    }
}
