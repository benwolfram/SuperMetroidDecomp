using Engine.Core;
using Engine.Input;
using Engine.Tests;
using Game.Menus;

namespace Game.Tests.MenuWalk;

/// <summary>
/// Walks the game's own game over screen, the real one, on stand-in assets with no ROM, reading it as the player does:
/// up, down and item select move the cursor between yes and no and round again, nothing else moves it, and each answer
/// leaves for the screen it should: no for the title, yes for the map of where the game was saved, or straight into
/// the game where the map marks no place.
/// </summary>
public sealed class GameOverWalkChecks
{
    /// <summary>The most updates the screen may take to come up, or to fade out once answered.</summary>
    private const int Most = 120;

    private static string Yes => StandInContinueAssets.Words["game_over_yes"];

    private static string No => StandInContinueAssets.Words["game_over_n_o"];

    /// <summary>
    /// The screen comes up with the cursor beside yes; down, up and item select each move it to the other answer, and
    /// round again from either end; left, right and back move it nowhere and leave the screen as it is.
    /// </summary>
    [Check]
    public void UpDownAndItemSelectMoveTheCursorBetweenYesAndNoAndNothingElseDoes()
    {
        using ContinueWalk walk = ShownAfter(at: null);
        ShownGameOver shown = Shown(walk);
        Expect.Equal($"{Yes}, {No}", string.Join(", ", shown.Answers), "the answers the page shows, top to bottom");
        Expect.Equal(Yes, shown.Pointed, "the screen comes up with the cursor beside yes");

        string at = Yes;
        foreach (GameAction move in new[] { GameAction.MenuDown, GameAction.MenuDown, GameAction.MenuUp, GameAction.MenuUp, Data.Actions.ItemSelect, Data.Actions.ItemSelect })
        {
            string from = at;
            at = at == Yes ? No : Yes;
            walk.Press(move);
            Expect.Equal(at, Shown(walk).Pointed, $"{move} from {from} moves the cursor to {at}");
        }

        foreach (GameAction still in new[] { GameAction.MenuLeft, GameAction.MenuRight, GameAction.Cancel })
        {
            walk.Press(still);
            walk.Wait(Most);
            ShownGameOver now = Shown(walk);
            Expect.Equal(Yes, now.Pointed, $"{still} leaves the cursor beside yes");
            Expect.Equal(0f, now.Dark, $"{still} leaves the screen lit, giving no answer");
        }
    }

    /// <summary>No, confirmed, fades the screen out and leaves for the title.</summary>
    [Check]
    public void NoLeavesForTheTitle()
    {
        using ContinueWalk walk = ShownAfter(At);
        walk.Press(GameAction.MenuDown);
        walk.Press(GameAction.Confirm);
        FadesOutThen<TitleMode>(walk, "no");
    }

    /// <summary>Yes, confirmed, for a game saved at a place the map marks, fades the screen out and leaves for that map.</summary>
    [Check]
    public void YesForAGameSavedAtAStationLeavesForTheMapOfWhereItWasSaved()
    {
        using ContinueWalk walk = ShownAfter(At);
        walk.Press(GameAction.Confirm);
        FadesOutThen<SaveMapMode>(walk, "yes for a game saved at a station");
    }

    /// <summary>
    /// Yes, confirmed, with no game in the slot (as for the game saved on arriving at Ceres, which the map marks no place
    /// of) leaves for the game at once, with no fade.
    /// </summary>
    [Check]
    public void YesForAGameTheMapMarksNoPlaceOfLeavesForTheGameAtOnce()
    {
        using ContinueWalk walk = ShownAfter(at: null);
        walk.Press(GameAction.Confirm);
        Expect.True(walk.Mode is GameLoad, $"yes for an empty slot leaves for the game on the update it is given; {walk.Mode.GetType().Name} is shown");
    }

    /// <summary>
    /// Yes, confirmed, for the game saved as Ceres was left (saved for where Samus lands, which the map marks no place
    /// of) fades the screen out and leaves for the game, with no map.
    /// </summary>
    [Check]
    public void YesForTheGameSavedAsCeresWasLeftFadesOutAndLeavesForTheGame()
    {
        using ContinueWalk walk = ShownAfter(("res://game/rooms/crateria/landing_site.tscn", "AtZebesArrival"));
        walk.Press(GameAction.Confirm);
        FadesOutThen<GameLoad>(walk, "yes for the game saved as Ceres was left");
    }

    /// <summary>The station the game is saved at, where the walk saves one.</summary>
    private static (string Room, string EntryPoint) At => (StandInContinueAssets.StationRoom, StandInContinueAssets.Station);

    /// <summary>The game over screen, come up, after the game is saved <paramref name="at"/> (or nothing saved).</summary>
    private static ContinueWalk ShownAfter((string Room, string EntryPoint)? at)
    {
        var walk = new ContinueWalk(() => new SavedThen(at, StandInContinueAssets.Explored, _ => new GameOverMode()));
        walk.WaitUntil(() => walk.Mode is GameOverMode screen && ShownGameOver.Of(screen).Dark == 0f, Most, "The game over screen did not come up");
        return walk;
    }

    /// <summary>The screen fades out from the answer, still showing, and then the <typeparamref name="T"/> is shown.</summary>
    private static void FadesOutThen<T>(ContinueWalk walk, string answer) where T : GameMode
    {
        Expect.True(walk.Mode is GameOverMode, $"{answer}: the game over screen stays while it fades out; {walk.Mode.GetType().Name} is shown");
        walk.WaitUntil(() => walk.Mode is not GameOverMode, Most, $"{answer}: the game over screen did not leave");
        walk.Shown<T>(answer);
    }

    private static ShownGameOver Shown(ContinueWalk walk) => ShownGameOver.Of(walk.Shown<GameOverMode>("the game over screen"));
}
