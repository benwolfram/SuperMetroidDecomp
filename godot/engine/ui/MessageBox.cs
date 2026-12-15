using Godot;

namespace Engine.Ui;

/// <summary>
/// A box showing a message: what it shows (a picture of the message, or the message written out) lies across the middle
/// of the screen, seen through a window of so many lines about its middle line. It shows; the mode that presents it
/// decides what is shown and when it is dismissed, and it grants nothing and saves nothing itself.
/// </summary>
public partial class MessageBox : ScreenLayer
{
    private Control? _window;
    private Control? _shown;

    /// <summary>What a picture of a message shows: the picture, its size its own.</summary>
    public static Control PictureOf(Texture2D picture)
    {
        ArgumentNullException.ThrowIfNull(picture);
        return new TextureRect
        {
            Name = "Picture", Texture = picture, Size = picture.GetSize(), MouseFilter = Control.MouseFilterEnum.Ignore,
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
        };
    }

    /// <summary>What the box shows, as last given it; none before it is first given something.</summary>
    public Control? Shown => _shown;

    /// <summary>Has the box show <paramref name="content"/> in place of what it showed, across the middle of the screen.</summary>
    public void Show(Control content)
    {
        ArgumentNullException.ThrowIfNull(content);
        if (_window is null)
        {
            _window = new Control { Name = "Window", ClipContents = true, MouseFilter = Control.MouseFilterEnum.Ignore };
            AddChild(_window);
        }

        _shown?.QueueFree();
        _shown = content;
        _window.AddChild(content);
    }

    /// <summary>One update of what is shown that moves by its own clock (<see cref="VisorBand"/>); nothing for any other.</summary>
    public void Step() => (_shown as VisorBand)?.Step();

    /// <summary>
    /// Opens the window to <paramref name="radius"/> lines above the line <paramref name="centreY"/> pixels down the
    /// screen and below it, where the middle of what is shown lies: none of it while that is nothing. Opened to
    /// <paramref name="fullRadius"/> it shows all of what is shown, whatever its height: something taller than the
    /// full window is shown in the same steps, each as much bigger as it is taller.
    /// </summary>
    /// <exception cref="InvalidOperationException">Nothing is shown, or what is shown does not fit on the screen about its line.</exception>
    public void Open(int centreY, int radius, int fullRadius)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(radius);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(fullRadius);
        Control window = _window ?? throw new InvalidOperationException("The message box shows nothing to open its window on.");
        Control shown = _shown ?? throw new InvalidOperationException("The message box shows nothing to open its window on.");
        window.ClipContents = shown is not VisorBand;
        if (shown is VisorBand band)
        {
            // A band frames itself across the whole display and opens by its own clock, the window only starting and closing it.
            (window.Visible, window.Position, shown.Position) = (true, Vector2.Zero, Vector2.Zero);
            band.Open(radius, fullRadius);
            return;
        }

        int width = (int)shown.Size.X, height = (int)shown.Size.Y;
        int top = centreY - height / 2;
        if (top < 0 || top + height > Engine.Core.GameSession.StandardScreen.Y)
            throw new InvalidOperationException($"A message {height} pixels tall does not fit on the screen about the line {centreY} pixels down it.");
        int half = Math.Max((height + 1) / 2, fullRadius);
        int open = (radius * half + fullRadius - 1) / fullRadius;
        int first = Math.Max(top, centreY - open), end = Math.Min(top + height, centreY + open);
        window.Visible = end > first;
        if (end <= first)
            return;
        window.Position = new Vector2(0, first);
        window.Size = new Vector2(Engine.Core.GameSession.StandardScreen.X, end - first);
        shown.Position = new Vector2((Engine.Core.GameSession.StandardScreen.X - width) / 2, top - first);
    }
}
