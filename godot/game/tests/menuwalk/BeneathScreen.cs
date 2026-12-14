using Engine.Core;
using Engine.Input;
using Game.Menus;

namespace Game.Tests.MenuWalk;

/// <summary>A blank screen the options are opened over, as over play, which opens them on its first update and takes control back as they leave.</summary>
public partial class BeneathScreen : GameMode
{
    private bool _opened;

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        if (_opened)
            return this;
        _opened = true;
        return OptionsMenuMode.Over(this, "");
    }
}
