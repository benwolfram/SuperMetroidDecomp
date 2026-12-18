using Engine.Core;

namespace Game.Menus
{
    /// <summary>A diagnostic run plays the title's demos: no game is begun or saved in it.</summary>
    public partial class GameLoad
    {
        private static partial GameMode SavedGameMap(GameSession session) =>
            throw new InvalidOperationException("A diagnostic run never saves a new game: it plays the title's demos.");
    }

    /// <summary>A diagnostic run plays the title's demos: Samus never dies in them.</summary>
    public partial class DeathBlackOut
    {
        private partial GameMode AfterBlackOut() =>
            throw new InvalidOperationException("Samus never dies in the title's demos, which a diagnostic run plays.");
    }
}

namespace Game.Cinematics
{
    /// <summary>A diagnostic run plays the title's demos: the game is never ended in them.</summary>
    public partial class Ending
    {
        private partial GameMode AfterEnding() =>
            throw new InvalidOperationException("The game is never ended in the title's demos, which a diagnostic run plays.");
    }
}
