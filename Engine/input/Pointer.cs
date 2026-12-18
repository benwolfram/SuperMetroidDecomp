using Godot;

namespace Engine.Input;

/// <summary>
/// The player's pointer in one update (#4627): a place on the display, which a mouse moves and a finger on a touch screen
/// puts down, with what was asked of it since the update before. A mouse is the first device that drives it; whatever
/// reads it reads the pointer, never a mouse's buttons or a touch, so that touch controls are built on it as well (#4814).
/// </summary>
/// <param name="At">
/// Where it stands on the display, in the game's pixels from the display's top left: the pixel it is in. None until it
/// has first been seen; after that it stays where it was last seen.
/// </param>
/// <param name="Moved">Whether it came to stand in another pixel since the update before.</param>
/// <param name="Pressed">Whether it was pressed, a click or a tap, since the update before.</param>
/// <param name="Back">Whether it asked to go back since the update before: a mouse's right button.</param>
/// <param name="Wheel">
/// How many steps its wheel turned since the update before: up below nought, down above it, none at nought.
/// </param>
/// <param name="Tapped">
/// Whether its press was a tap on a touch screen (#4838): a finger put down and let go soon, without moving far, where
/// it let go. A tap shows the player it was taken, where a mouse's click does not.
/// </param>
/// <param name="Swiped">
/// The way a finger was swiped since the update before (#4836, #4837, #4844): moved a swipe's step the way it moved most,
/// as it moves, a step an update for as far as it moves. A swipe is no press, and asks what the menus' direction that way
/// asks (<see cref="GameInput.WasAsked"/>).
/// </param>
public sealed record Pointer(Vector2I? At, bool Moved, bool Pressed, bool Back, int Wheel, bool Tapped = false, Swipe Swiped = Swipe.None)
{
    /// <summary>A pointer never seen, asked nothing.</summary>
    public static Pointer None { get; } = new(null, false, false, false, 0);

    /// <summary>The menus' direction a swipe asks for, if any.</summary>
    public GameAction? SwipedDirection => Swiped switch
    {
        Swipe.Up => GameAction.MenuUp,
        Swipe.Down => GameAction.MenuDown,
        Swipe.Left => GameAction.MenuLeft,
        Swipe.Right => GameAction.MenuRight,
        _ => null,
    };

    /// <summary>
    /// Where the pointer stands in the coordinates <paramref name="item"/> lays out its own children in: the middle of
    /// the pixel it is in, carried through every transform between the display and the item. None while it has not
    /// been seen.
    /// </summary>
    public Vector2? On(CanvasItem item) => At is { } at ? OnItem(item, at) : null;

    /// <summary>
    /// Where the pixel <paramref name="pixel"/> of the display stands in the coordinates <paramref name="item"/> lays out
    /// its own children in: its middle, carried through every transform between the display and the item. As a pointer
    /// stands there, and a finger (<see cref="GameInput.Touches"/>).
    /// </summary>
    public static Vector2 OnItem(CanvasItem item, Vector2I pixel)
    {
        ArgumentNullException.ThrowIfNull(item);
        return item.GetGlobalTransformWithCanvas().AffineInverse() * (pixel + new Vector2(0.5f, 0.5f));
    }

    /// <summary>
    /// Where the pointer stands in the coordinates <paramref name="item"/> is placed in, its parent's, whatever that is
    /// (a layer of the screen among them): as <see cref="On"/>, without the item's own place. None while it has not been
    /// seen.
    /// </summary>
    public Vector2? Beside(CanvasItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return At is { } at ? (item.GetGlobalTransformWithCanvas() * item.GetTransform().AffineInverse()).AffineInverse() * (at + new Vector2(0.5f, 0.5f)) : null;
    }

    /// <summary>Whether the pointer stands within <paramref name="area"/>, given in <paramref name="item"/>'s own coordinates.</summary>
    public bool IsOver(CanvasItem item, Rect2 area) => On(item) is { } on && area.HasPoint(on);

    /// <summary>
    /// The choice it asks for this update among choices laid out as <paramref name="over"/> says, the choice it stands
    /// over, if any: marked, as moving onto it does, when the pointer moved onto it or pressed it; and taken, as
    /// confirming it does, when pressed. A pointer at rest marks nothing, so it never takes the choice back from the
    /// buttons.
    /// </summary>
    public (int? Marks, bool Takes) Asks(int? over) =>
        over is { } choice && (Moved || Pressed) ? (choice, Pressed) : (null, false);
}

/// <summary>
/// A finger on a touch screen in one update (#4814, #4846): Godot's number for it, the same for as long as it stays down,
/// and the pixel of the display it stands in.
/// </summary>
public readonly record struct Touch(int Finger, Vector2I At);

/// <summary>A way a finger was swiped on a touch screen (#4836, #4837), or none.</summary>
public enum Swipe
{
    /// <summary>No swipe.</summary>
    None,

    /// <summary>Swiped up the screen.</summary>
    Up,

    /// <summary>Swiped down the screen.</summary>
    Down,

    /// <summary>Swiped to the left.</summary>
    Left,

    /// <summary>Swiped to the right.</summary>
    Right,
}
