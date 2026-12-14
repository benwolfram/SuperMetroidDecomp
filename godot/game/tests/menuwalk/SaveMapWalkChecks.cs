using Engine.Input;
using Engine.Tests;
using Game.Menus;

namespace Game.Tests.MenuWalk;

/// <summary>
/// Walks the game's own map of where a game was saved, the real one, on stand-in assets with no ROM, reading it as the
/// player does: a game saved at a station is chosen and the map comes up on the planet; confirm and pause open the
/// area's own map, and back closes it; the directions move the area's map and nothing on the planet; back on the planet
/// leaves for the choice of saved game, and confirm on the area's map leaves for the game.
/// </summary>
public sealed class SaveMapWalkChecks
{
    /// <summary>The most updates the screen may take to come up, to open or close a map, or to leave.</summary>
    private const int Most = 120;

    /// <summary>How long a direction is held to move the area's map.</summary>
    private const int Held = 16;

    /// <summary>
    /// A game saved at a station, chosen, comes up on the map of the planet, the area it was saved in named and no area it
    /// was not; there the directions, item select and the moment's wait open nothing.
    /// </summary>
    [Check]
    public void TheChosenGameComesUpOnThePlanetWhereOnlyConfirmPauseAndBackDoAnything()
    {
        using ContinueWalk walk = Chosen();
        Expect.Equal(StandInContinueAssets.Words["save_map_crateria"], string.Join(", ", Shown(walk).Names), "the areas the planet names: the one the game was saved in");
        foreach (GameAction still in new[] { GameAction.MenuUp, GameAction.MenuDown, GameAction.MenuLeft, GameAction.MenuRight, Data.Actions.ItemSelect })
        {
            walk.Press(still);
            walk.Wait(Most);
            ShownSaveMap shown = Shown(walk);
            Expect.True(shown.Planet, $"{still} on the planet stays on the planet; the screen shows {shown.Showing}");
            Expect.Equal(0f, shown.Dark, $"{still} on the planet leaves the screen lit");
        }
    }

    /// <summary>
    /// Confirm and pause on the planet each open the area's map, and back there closes it back to the planet; the
    /// area's map opens each time laid about the place the game was saved at, wherever it was moved to before.
    /// </summary>
    [Check]
    public void ConfirmAndPauseOpenTheAreasMapAndBackClosesItToThePlanet()
    {
        using ContinueWalk walk = Chosen();
        Godot.Vector2? first = null;
        foreach (GameAction opens in new[] { GameAction.Confirm, GameAction.Pause, GameAction.Confirm })
        {
            ShownSaveMap shown = Opened(walk, opens);
            first ??= shown.Marker;
            Expect.Equal(first.Value, shown.Marker, $"{opens} opens the area's map laid about the place saved at, as it first opened, however it was moved since");

            walk.Hold(GameAction.MenuRight, Held);
            walk.Press(GameAction.Cancel);
            walk.WaitUntil(() => Shown(walk).Planet, Most, "Back on the area's map did not close it back to the planet");
            Expect.Equal(0f, Shown(walk).Dark, "back on the area's map leaves the screen lit");
        }
    }

    /// <summary>
    /// On the area's map each direction held moves the map that way, the marker of the place saved at moving the other way
    /// across the screen; the map stays shown.
    /// </summary>
    [Check]
    public void EachDirectionHeldMovesTheAreasMap()
    {
        using ContinueWalk walk = Chosen();
        (GameAction Way, Godot.Vector2 MarkerMoves)[] ways =
        [
            (GameAction.MenuLeft, Godot.Vector2.Right), (GameAction.MenuRight, Godot.Vector2.Left),
            (GameAction.MenuUp, Godot.Vector2.Down), (GameAction.MenuDown, Godot.Vector2.Up),
        ];
        foreach ((GameAction way, Godot.Vector2 markerMoves) in ways)
        {
            Godot.Vector2 from = Opened(walk, GameAction.Confirm).Marker;
            walk.Hold(way, Held);
            ShownSaveMap shown = Shown(walk);
            Expect.True(shown.AreaMap, $"{way} held on the area's map stays on it; the screen shows {shown.Showing}");
            Godot.Vector2 moved = shown.Marker - from;
            Expect.True(moved.Normalized() == markerMoves, $"{way} held moves the map {way}, the marker {markerMoves}; it moved by {moved}");

            walk.Press(GameAction.Cancel);
            walk.WaitUntil(() => Shown(walk).Planet, Most, "Back on the area's map did not close it back to the planet");
        }
    }

    /// <summary>Back on the planet darkens the screen and leaves for the choice of saved game.</summary>
    [Check]
    public void BackOnThePlanetLeavesForTheChoiceOfSavedGame()
    {
        using ContinueWalk walk = Chosen();
        walk.Press(GameAction.Cancel);
        Expect.True(walk.Mode is SaveMapMode, $"back on the planet: the map stays while it darkens; {walk.Mode.GetType().Name} is shown");
        walk.WaitUntil(() => walk.Mode is not SaveMapMode, Most, "Back on the planet did not leave the map");
        walk.Shown<FileSelectMode>("back on the planet");
    }

    /// <summary>Confirm on the area's map darkens the screen and leaves for the game.</summary>
    [Check]
    public void ConfirmOnTheAreasMapLeavesForTheGame()
    {
        using ContinueWalk walk = Chosen();
        Opened(walk, GameAction.Confirm);
        walk.Press(GameAction.Confirm);
        Expect.True(walk.Mode is SaveMapMode, $"confirm on the area's map: the map stays while it darkens; {walk.Mode.GetType().Name} is shown");
        walk.WaitUntil(() => walk.Mode is not SaveMapMode || Shown(walk).Dark == 1f, Most, "Confirm on the area's map did not darken the screen");
        walk.WaitUntil(() => walk.Mode is not SaveMapMode, Most, "Confirm on the area's map did not leave the map");
        walk.Shown<GameLoad>("confirm on the area's map");
    }

    /// <summary>
    /// The game saved at the stand-in station chosen, as the choice of saved game starts it (<see cref="GameLoad.OfChosen"/>),
    /// with the map come up on the planet.
    /// </summary>
    private static ContinueWalk Chosen()
    {
        var walk = new ContinueWalk(() => new SavedThen(
            (StandInContinueAssets.StationRoom, StandInContinueAssets.Station), StandInContinueAssets.Explored, GameLoad.OfChosen));
        walk.WaitUntil(() => walk.Mode is SaveMapMode && Shown(walk).Planet, Most, "The map of where the game was saved did not come up on the planet");
        return walk;
    }

    /// <summary>Presses <paramref name="opens"/> on the planet and waits for the area's map to open, which it must.</summary>
    private static ShownSaveMap Opened(ContinueWalk walk, GameAction opens)
    {
        walk.Press(opens);
        walk.WaitUntil(() => Shown(walk).AreaMap, Most, $"{opens} on the planet did not open the area's map");
        // The map's signs come on the update after it opens.
        walk.Wait(1);
        return Shown(walk);
    }

    private static ShownSaveMap Shown(ContinueWalk walk) => ShownSaveMap.Of(walk.Shown<SaveMapMode>("the map of where the game was saved"));
}
