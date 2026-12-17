using Godot;

namespace Game;

/// <summary>What the HUD draws on: it shows the pictures and rectangles it is given (<see cref="HudDrawing"/>), and nothing else.</summary>
public partial class HudCanvas : Node2D
{
    private HudDrawing _drawing = new();

    /// <summary>Shows <paramref name="drawing"/> in place of what it showed.</summary>
    public void Show(HudDrawing drawing)
    {
        ArgumentNullException.ThrowIfNull(drawing);
        _drawing = drawing;
        QueueRedraw();
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        foreach (HudDrawing.Drawn drawn in _drawing.All.Where(drawn => drawn.Edged))
            DrawEdge(drawn);
        foreach (HudDrawing.Drawn drawn in _drawing.All)
        {
            if (drawn.Picture is not { } picture)
                DrawRect(drawn.Area, drawn.Colour);
            else if (drawn.Edged)
                DrawTextureRectRegion(picture, drawn.Area.Grow(-drawn.Scale), new Rect2(Vector2.One, picture.GetSize() - 2 * Vector2.One), drawn.Colour);
            else
                DrawTextureRect(picture, drawn.Area, tile: false, drawn.Colour);
        }
    }

    /// <summary>The edge of one thing: the outermost pixel of a picture's each side, or the edge's colour about a rectangle.</summary>
    private void DrawEdge(HudDrawing.Drawn drawn)
    {
        if (drawn.Picture is not { } picture)
        {
            Rect2 about = drawn.Area.Grow(drawn.Scale);
            Rect2 within = drawn.Area;
            DrawRect(new Rect2(about.Position, about.Size.X, drawn.Scale), _drawing.Edge);
            DrawRect(new Rect2(about.Position.X, within.End.Y, about.Size.X, drawn.Scale), _drawing.Edge);
            DrawRect(new Rect2(about.Position.X, within.Position.Y, drawn.Scale, within.Size.Y), _drawing.Edge);
            DrawRect(new Rect2(within.End.X, within.Position.Y, drawn.Scale, within.Size.Y), _drawing.Edge);
            return;
        }

        Vector2 size = picture.GetSize();
        foreach (Rect2 side in new Rect2[] { new(0, 0, size.X, 1), new(0, size.Y - 1, size.X, 1), new(0, 1, 1, size.Y - 2), new(size.X - 1, 1, 1, size.Y - 2) })
            DrawTextureRectRegion(picture, new Rect2(drawn.Area.Position + side.Position * drawn.Scale, side.Size * drawn.Scale), side);
    }
}
