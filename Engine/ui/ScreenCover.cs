using Godot;

namespace Engine.Ui;

/// <summary>
/// A colour over the whole display, however much wider or taller than the standard screen it is: the backdrop of a
/// screen laid out on the standard screen. It may cover only some rows of the screen (<see cref="RowsOnly"/>), all
/// the way across, as a strip along the top does. It keeps to the display as the window changes.
/// </summary>
public partial class ScreenCover : ColorRect
{
    /// <summary>A cover that lets the pointer through to nothing beneath it, as nothing of the game is pointed at.</summary>
    public ScreenCover() => MouseFilter = MouseFilterEnum.Ignore;

    /// <summary>
    /// Whether it covers only its own rows, from where it is placed down by its own height, all the way across the
    /// display; otherwise it covers the whole display.
    /// </summary>
    public bool RowsOnly { get; init; }

    /// <inheritdoc/>
    public override void _EnterTree() => Fit();

    /// <inheritdoc/>
    public override void _Process(double delta) => Fit();

    private void Fit()
    {
        Rect2 whole = ScreenLayer.WholeDisplayAround(this);
        Vector2 position = RowsOnly ? new Vector2(whole.Position.X, Position.Y) : whole.Position;
        Vector2 size = RowsOnly ? new Vector2(whole.Size.X, Size.Y) : whole.Size;
        if (position != Position)
            Position = position;
        if (size != Size)
            Size = size;
    }
}
