using Engine.Core;

namespace Game.Menus;

/// <summary>In the game, a death is followed by the game over screen.</summary>
public partial class DeathBlackOut
{
    /// <summary>The game over screen.</summary>
    private partial GameMode AfterBlackOut() => new GameOverMode();
}
