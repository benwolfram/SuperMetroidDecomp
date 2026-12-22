using Engine.Input;
using Godot;

namespace Engine.Ui;

/// <summary>
/// A message as it is seen while it is shown: the cartridge's box (<see cref="BoxedMessage"/>), or something of the game's
/// own (<see cref="Core.GameDefinition.ShowsMessage"/>). The mode that shows it decides when it opens, what is chosen and
/// when it closes, and tells it.
/// </summary>
public abstract partial class ShownMessage : Control
{
    /// <summary>
    /// Has it open as far as a window of <paramref name="radius"/> lines either side of the line <paramref name="centreY"/>
    /// pixels down the screen, of the <paramref name="fullRadius"/> it opens to: told each time that changes, as it opens and,
    /// the radius falling, as it closes.
    /// </summary>
    public abstract void Open(int centreY, int radius, int fullRadius);

    /// <summary>One update has passed while it shows.</summary>
    public virtual void Step()
    {
    }

    /// <summary>
    /// How many updates, once open, it stays up before the player can dismiss it: told as it is first shown, so what
    /// unfolds on it can be over by then.
    /// </summary>
    public virtual void Holds(int updates)
    {
    }

    /// <summary>For a question, has it show <paramref name="yes"/> or no chosen: told before it first opens, and as the choice moves.</summary>
    public abstract void Choose(bool yes);

    /// <summary>For a question, where the answer <paramref name="yes"/> or no is written, from its own corner; none where it is not written.</summary>
    public abstract Rect2? AnswerArea(bool yes);

    /// <summary>The answer <paramref name="pointer"/> stands on (#4627): yes, no, or none where it stands on neither.</summary>
    public bool? AnswerAt(Pointer pointer)
    {
        ArgumentNullException.ThrowIfNull(pointer);
        foreach (bool yes in new[] { true, false })
        {
            if (AnswerArea(yes) is { } area && pointer.IsOver(this, area))
                return yes;
        }

        return null;
    }
}
