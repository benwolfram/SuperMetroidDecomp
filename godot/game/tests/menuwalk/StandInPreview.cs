using Engine.Core;
using Engine.Input;
using Game.Menus;

namespace Game.Tests.MenuWalk;

/// <summary>
/// A blank picture of the game for the options at home to show on their Graphics page, in place of play of the Landing
/// Site, whose room is the cartridge's: the page is laid out beside it as beside the game's own.
/// </summary>
public partial class StandInPreview : GameMode, IGraphicsPreview
{
    /// <inheritdoc/>
    public GameMode Mode => this;

    /// <inheritdoc/>
    public void Play(bool blasts)
    {
    }

    /// <summary>It is never in control: the menu it lies beneath is.</summary>
    public override GameMode Step(GameInput input) => this;
}
