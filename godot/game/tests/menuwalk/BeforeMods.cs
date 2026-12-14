using Engine.Core;
using Engine.Input;
using Game.Menus;

namespace Game.Tests.MenuWalk;

/// <summary>
/// A blank screen the page of mods is opened from, as the title opens it on MODS: it gives way to the page on its first
/// update, once the game is in the tree the page reads the repositories by.
/// </summary>
public partial class BeforeMods : GameMode
{
    /// <inheritdoc/>
    public override GameMode Step(GameInput input) => new ModsMode();
}
