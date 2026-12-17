using Engine.Ui;
using Godot;

namespace Game.Menus;

/// <summary>
/// The menus' starfield with its planet, moved right on a display wider than the standard screen, so that the planet
/// stands clear of the rows at the left rather than behind them: twice as far as the display reaches past the standard
/// screen's right edge, so that it goes no further than a display wide enough to have room for it, and never so far
/// that the planet leaves the display. On the standard screen it stands where the cartridge has it. Its stars, shown
/// again beyond its sides, go with it.
/// </summary>
public partial class LeaningBackground : WidePicture
{
    /// <summary>Where the planet's right edge stands across the picture, and how far clear of the display's edge it keeps.</summary>
    private const int PlanetRight = 170, EdgeRoom = 8;

    /// <summary>How far right it stands on a display that reaches <paramref name="beyond"/> past the standard screen's right edge.</summary>
    public static int LeanOf(int beyond) =>
        Math.Max(0, Math.Min(2 * beyond, OptionsMenuLook.ScreenWidth + beyond - EdgeRoom - PlanetRight));

    /// <inheritdoc/>
    public override void _EnterTree() => Lean();

    /// <inheritdoc/>
    public override void _Process(double delta) => Lean();

    /// <summary>Stands it as far right as the display's width now has it: the display may change its size.</summary>
    private void Lean()
    {
        int beyond = Mathf.FloorToInt(ScreenLayer.WholeDisplayAround(this).End.X) - OptionsMenuLook.ScreenWidth;
        Position = Position with { X = LeanOf(beyond) };
    }
}
