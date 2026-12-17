using Engine.Content;
using Engine.Shared;
using Godot;

namespace Engine.Ui;

/// <summary>
/// A message in a box across the middle of the screen, seen through a window of so many lines about its middle line: the
/// words the game writes for it (<see cref="WrittenMessage"/>), or the cartridge's box with its words written over it.
/// </summary>
public partial class BoxedMessage : ShownMessage
{
    private readonly string _message;
    private readonly MessageBoxStyle _style;
    private readonly ContentLibrary _content;
    private readonly GameText _text;
    private readonly bool _isWritten;
    private Control _laid;
    private bool _yes = true;

    /// <summary>The message named <paramref name="message"/> in <paramref name="style"/>: <paramref name="written"/>, or the cartridge's for none, its yes chosen where it <paramref name="asks"/>.</summary>
    public BoxedMessage(string message, bool asks, WrittenMessage? written, MessageBoxStyle style, ContentLibrary content, GameText text)
    {
        ArgumentNullException.ThrowIfNull(style);
        (Name, ClipContents, MouseFilter) = ("Window", true, MouseFilterEnum.Ignore);
        (_message, _style, _content, _text, _isWritten) = (message, style, content, text, written is not null);
        _laid = written is null ? style.Notice(message, asks ? true : null, content, text) : style.Lettering.Lay(written, content);
        AddChild(_laid);
    }

    /// <summary>What a picture of a message shows: the picture, its size its own.</summary>
    public static Control PictureOf(Texture2D picture)
    {
        ArgumentNullException.ThrowIfNull(picture);
        return new TextureRect
        {
            Name = "Picture", Texture = picture, Size = picture.GetSize(), MouseFilter = MouseFilterEnum.Ignore, TextureFilter = TextureFilterEnum.Nearest,
        };
    }

    /// <summary>The box is laid again, with the other answer marked; what the game wrote marks none.</summary>
    public override void Choose(bool yes)
    {
        if (_isWritten || yes == _yes)
            return;
        _yes = yes;
        Vector2 at = _laid.Position;
        _laid.QueueFree();
        _laid = _style.Notice(_message, yes, _content, _text);
        _laid.Position = at;
        AddChild(_laid);
    }

    /// <inheritdoc/>
    /// <exception cref="InvalidOperationException">The box shows no such question, or its notice has not two answers.</exception>
    public override Rect2? AnswerArea(bool yes) =>
        _style.AnswerArea(_message, _laid, yes) is { } words ? new Rect2(_laid.Position + words.Position, words.Size) : null;

    /// <summary>
    /// Opens the window to <paramref name="radius"/> lines above the line <paramref name="centreY"/> pixels down the
    /// screen and below it, where the middle of what is shown lies: none of it while that is nothing. Opened to
    /// <paramref name="fullRadius"/> it shows all of what is shown, whatever its height: something taller than the
    /// full window is shown in the same steps, each as much bigger as it is taller.
    /// </summary>
    /// <exception cref="InvalidOperationException">What is shown does not fit on the screen about its line.</exception>
    public override void Open(int centreY, int radius, int fullRadius)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(radius);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(fullRadius);
        int width = (int)_laid.Size.X, height = (int)_laid.Size.Y;
        int top = centreY - height / 2;
        if (top < 0 || top + height > Core.GameSession.StandardScreen.Y)
            throw new InvalidOperationException($"A message {height} pixels tall does not fit on the screen about the line {centreY} pixels down it.");
        int half = Math.Max((height + 1) / 2, fullRadius);
        int open = (radius * half + fullRadius - 1) / fullRadius;
        int first = Math.Max(top, centreY - open), end = Math.Min(top + height, centreY + open);
        Visible = end > first;
        if (end <= first)
            return;
        Position = new Vector2(0, first);
        Size = new Vector2(Core.GameSession.StandardScreen.X, end - first);
        _laid.Position = new Vector2((Core.GameSession.StandardScreen.X - width) / 2, top - first);
    }
}
