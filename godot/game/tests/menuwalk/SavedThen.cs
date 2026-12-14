using Engine.Core;
using Engine.Input;

namespace Game.Tests.MenuWalk;

/// <summary>
/// A blank screen that, on its first update, saves the game to the session's slot as a save station does (where it is
/// given a place to save at), and then gives way to the screen it is given.
/// </summary>
public partial class SavedThen : GameMode
{
    private readonly (string Room, string EntryPoint)? _at;
    private readonly IReadOnlyList<(string Area, int Column, int Row)> _explored;
    private readonly Func<GameSession, GameMode> _next;

    /// <summary>
    /// Saves the game to be resumed in <paramref name="at"/>'s room at its entry point, with <paramref name="explored"/>
    /// explored of the maps, or saves nothing for no <paramref name="at"/>; and then shows the screen
    /// <paramref name="next"/> makes.
    /// </summary>
    public SavedThen((string Room, string EntryPoint)? at, IReadOnlyList<(string Area, int Column, int Row)> explored, Func<GameSession, GameMode> next) =>
        (_at, _explored, _next) = (at, explored, next);

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        if (_at is { } at)
        {
            foreach ((string area, int column, int row) in _explored)
                Session.Progress.MarkExplored(area, column, row);
            Session.Progress.Record(SaveData.SavedAtFact(at.EntryPoint));
            Session.Saves.Write(Session.Slot, SaveData.Capture(Session, at.Room, at.EntryPoint));
        }

        return _next(Session);
    }
}
