namespace Engine.Ui;

/// <summary>
/// The layer a message is shown on, and the message on it (<see cref="ShownMessage"/>). It shows; the mode that presents it
/// decides what is shown and when it is dismissed, and it grants nothing and saves nothing itself.
/// </summary>
public partial class MessageBox : ScreenLayer
{
    /// <summary>The message shown, as last given it; none before it is first given one.</summary>
    public ShownMessage? Shown { get; private set; }

    /// <summary>Has <paramref name="message"/> shown in place of what was.</summary>
    public void Show(ShownMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);
        Shown?.QueueFree();
        Shown = message;
        AddChild(message);
    }
}
