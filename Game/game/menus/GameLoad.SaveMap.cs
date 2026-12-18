using Engine.Core;

namespace Game.Menus;

/// <summary>The game's loads show the save map of where a game was saved (<see cref="SaveMapMode"/>), which then loads it.</summary>
public partial class GameLoad
{
    /// <summary>
    /// Where the game chosen on the file select starts: the map of where it was saved, which then loads it; a game saved
    /// at no place the map marks, loaded; or, with nothing in the slot, a new game as this game's begin.
    /// </summary>
    public static GameMode OfChosen(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        if (SaveMapMode.Of(session) is { } map)
            return map;
        return session.Saves.Has(session.Slot) ? OfSlot(appears: false) : session.Definition.CreateModeForNewGame(session);
    }

    /// <summary>A new game just saved shows the map of where it was saved, which then loads it.</summary>
    private static partial GameMode SavedGameMap(GameSession session) =>
        SaveMapMode.Of(session) ?? throw new InvalidOperationException("The game just saved has no map of where it was saved.");
}
