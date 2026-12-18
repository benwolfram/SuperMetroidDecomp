using Godot;

namespace Engine.Ui;

/// <summary>
/// A layer of the screen, drawn over or under others by its number, whose things are laid out on the standard
/// screen: it moves with the display's own placing of the standard screen in its middle, as what is drawn beneath
/// every layer does. Every screen of the game is drawn on one; what covers the whole display, however wide, is a
/// <see cref="ScreenCover"/> on it.
/// </summary>
public partial class ScreenLayer : CanvasLayer
{
    /// <summary>A layer that keeps to the standard screen wherever the display places it.</summary>
    public ScreenLayer() => FollowViewportEnabled = true;

    /// <summary>The whole display, in the coordinates <paramref name="item"/> is placed in: its parent's.</summary>
    public static Rect2 WholeDisplayAround(CanvasItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        Transform2D parentToDisplay = item.GetGlobalTransformWithCanvas() * item.GetTransform().AffineInverse();
        return parentToDisplay.AffineInverse() * item.GetViewportRect();
    }
}
