using Engine.Core;

namespace Game.Cinematics;

/// <summary>In the game, the ending is followed by the title.</summary>
public partial class Ending
{
    /// <summary>The title, from its opening.</summary>
    private partial GameMode AfterEnding() => new Menus.TitleMode();
}
