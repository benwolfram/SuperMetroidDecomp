using Engine.Ui;
using Godot;

namespace Engine.Core;

/// <summary>
/// What is asked of the notice: to show <paramref name="Message"/>, or to put it away if it is the one up.
/// </summary>
public readonly record struct NoticeRequest(string Message, bool Shows);

/// <summary>
/// A message shown as a notice over play (<see cref="GameSession.RequestNotice"/>): it opens and closes as the game's
/// message box does, but play goes on under it, nothing need be pressed, and it closes on its own after a while.
/// </summary>
public partial class MessageNotice : Node
{
    /// <summary>How many updates a notice stays fully open before it closes on its own.</summary>
    public const int OpenUpdates = 120;

    private MessageBox? _box;
    private MessageBoxStyle? _style;
    private int _radius;
    private int _open;
    private bool _closing;

    /// <summary>Whether a notice is shown, opening, open or closing.</summary>
    public bool IsUp => _box is not null;

    /// <summary>The message up, by name, or empty when no notice is.</summary>
    public string Message { get; private set; } = "";

    /// <summary>
    /// Shows <paramref name="message"/> as <paramref name="session"/> shows its messages, in place of any notice up.
    /// </summary>
    public void Show(GameSession session, string message)
    {
        ArgumentNullException.ThrowIfNull(session);
        Close();
        string file = session.Definition.MessageBoxFile;
        if (file.Length == 0)
            throw new InvalidOperationException("The game's definition names no file that says how its messages are shown.");
        MessageBoxStyle style = MessageBoxStyle.Read(session.Content, file);
        _box = new MessageBox { Name = "Notice" };
        AddChild(_box);
        _box.Show(session.Definition.ShowsMessage(session, message, asks: false, style)
            ?? new BoxedMessage(message, false, session.Definition.WritesMessage(session, message, style.Lettering), style, session.Content, session.Text));
        (_style, _radius, _open, _closing, Message) = (style, 0, OpenUpdates, false, message);
        Draw();
    }

    /// <summary>Has the notice of <paramref name="message"/>, if it is the one up, close from where it is.</summary>
    public void Dismiss(string message) => _closing |= IsUp && Message == message;

    /// <summary>Takes the notice up, if one is, away at once.</summary>
    public void Close()
    {
        _box?.QueueFree();
        (_box, _style, Message) = (null, null, "");
    }

    /// <summary>Plays an update of the notice: it opens a step, counts down while open, or closes a step.</summary>
    public void Step()
    {
        if (_box is not { } box || _style is not { } style)
            return;
        box.Shown?.Step();
        if (_closing)
        {
            _radius -= style.RadiusStep;
            if (_radius < 0)
            {
                Close();
                return;
            }
        }
        else if (_radius < style.FullRadius)
            _radius = Math.Min(_radius + style.RadiusStep, style.FullRadius);
        else if (--_open <= 0)
            _closing = true;
        Draw();
    }

    private void Draw()
    {
        if (_box?.Shown is { } shown && _style is { } style)
            shown.Open(style.CentreY, _radius, style.FullRadius);
    }
}
