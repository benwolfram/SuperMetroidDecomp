using Engine.Core;
using Engine.Input;
using Godot;

namespace Game.Menus;

/// <summary>
/// Words a menu asks for, typed in <see cref="Entry"/> while the menu takes no presses of its own, and how typing them is
/// put away by other than the keys: the keys go to the words, Escape among them, which puts the asking away; a
/// controller's cancel, the pointer's back or a tap off the box does as Escape does; and a tap on the box brings back a
/// touch screen's keyboard, as the player may have put it away. Words entered, or put away by Escape, are taken in the
/// next update the menu gives the typing, which is the typing's whole: so Enter or Escape is not also a press of the menu's.
/// </summary>
public sealed class Typing
{
    private readonly Action _cancelled;

    /// <summary>What the key that ended the typing does, done as the next update is given to the typing; null while none has.</summary>
    private Action? _ended;

    /// <summary>
    /// Typing in <paramref name="entry"/>, whose words go to <paramref name="entered"/> as they are entered, and which
    /// <paramref name="cancelled"/> puts away as cancelling it does.
    /// </summary>
    public Typing(LineEdit entry, Action<string> entered, Action cancelled)
    {
        ArgumentNullException.ThrowIfNull(entry);
        ArgumentNullException.ThrowIfNull(entered);
        ArgumentNullException.ThrowIfNull(cancelled);
        (Entry, _cancelled) = (entry, cancelled);
        entry.TextSubmitted += words => _ended ??= () => entered(words);
        // A controller's cancel is taken with the game's input (Step), as a key's is not.
        entry.GuiInput += pressed =>
        {
            if (pressed is InputEventKey && pressed.IsActionPressed("ui_cancel"))
                _ended ??= cancelled;
        };
    }

    /// <summary>Where the words are typed.</summary>
    public LineEdit Entry { get; }

    /// <summary>
    /// Takes the update <paramref name="input"/> is of: the words entered or put away by a key since the last; else what of
    /// it is not the keys', putting the typing away or bringing back the keyboard.
    /// </summary>
    public void Step(GameInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (_ended is { } ended)
        {
            _ended = null;
            ended();
            return;
        }

        if (input.Pointer.Back || (input.WasPressed(GameAction.Cancel) && !input.ButtonsPressed.Any(Options.IsKey))
            || (input.Pointer.Tapped && input.Pointer.Beside(Entry) is { } at && !Entry.GetRect().HasPoint(at)))
        {
            _cancelled();
        }
        else if (input.Pointer.Tapped)
        {
            Entry.GrabFocus();
            Entry.Unedit();
            Entry.Edit();
        }
    }
}
