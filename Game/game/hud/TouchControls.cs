using Engine.Input;
using Engine.Ui;
using Game.Menus;
using Game.Schemes;
using Godot;

namespace Game;

/// <summary>How the controls laid over play are drawn (#4814): light outlines and fills, brighter while held.</summary>
internal static class TouchLook
{
    /// <summary>A control's outline, its fill at rest, and its fill while held.</summary>
    public static readonly Color Outline = new(1, 1, 1, 0.55f), Rest = new(1, 1, 1, 0.12f), Held = new(1, 1, 1, 0.38f);

    /// <summary>Words in the small lettering of the game's own menus, in the middle of <paramref name="control"/> and kept there as it is resized (#5084).</summary>
    public static Label Words(Control control, string words)
    {
        Label label = OptionsMenuLook.Words("Words", words, OptionsMenuLook.Lettering.Small, 0, 0);
        Centre();
        control.Resized += Centre;
        return label;

        void Centre() => label.Position = OptionsMenuLook.PlaceOf(OptionsMenuLook.Lettering.Small,
            ((int)control.Size.X - words.Length * OptionsMenuLook.CellWidth) / 2, ((int)control.Size.Y - OptionsMenuLook.CellHeight(OptionsMenuLook.Lettering.Small)) / 2);
    }
}

/// <summary>A control laid over play that fingers hold (#4814). It says what each input it stands for is doing, and shows what holds it.</summary>
public abstract partial class TouchControl : Control
{
    /// <summary>A control <paramref name="size"/> in size, which Godot's own handling of fingers reaches through.</summary>
    protected TouchControl(Vector2 size)
    {
        Size = size;
        MouseFilter = MouseFilterEnum.Ignore;
    }

    /// <summary>
    /// What it is doing by the fingers on the screen, each by its number and where it stands in this control's own
    /// coordinates, any or none on it: the names of what it gives, each with whether it is held. It is asked once an update,
    /// with no fingers too, so that it may keep a finger that went down on it for as long as it stays down (#4846).
    /// </summary>
    public abstract IEnumerable<(string Name, InputState State)> Read(IReadOnlyList<(int Finger, Vector2 At)> fingers);
}

/// <summary>A button laid over play (#4814): round or long, held while a finger is on it.</summary>
public partial class TouchButton(string gives, string words, Vector2 size, bool round) : TouchControl(size)
{
    /// <summary>How tall a long button is, as the cartridge's shoulders and SELECT and START are drawn.</summary>
    private const int LongHeight = 18;

    /// <summary>A long button's size with <paramref name="words"/> on it: <paramref name="width"/> wide, or wider where they need it.</summary>
    public static Vector2 LongSize(string words, float width)
    {
        ArgumentNullException.ThrowIfNull(words);
        return new Vector2(Math.Max(width, words.Length * OptionsMenuLook.CellWidth + 8), LongHeight);
    }

    private bool _held;

    /// <inheritdoc/>
    public override void _Ready() => AddChild(TouchLook.Words(this, words));

    /// <inheritdoc/>
    public override IEnumerable<(string Name, InputState State)> Read(IReadOnlyList<(int Finger, Vector2 At)> fingers)
    {
        ArgumentNullException.ThrowIfNull(fingers);
        bool held = fingers.Any(finger => On(finger.At));
        if (held != _held)
        {
            _held = held;
            QueueRedraw();
        }

        return [(gives, new InputState(held, false))];
    }

    /// <summary>Whether <paramref name="at"/> is on the button.</summary>
    private bool On(Vector2 at) => round ? at.DistanceTo(Size / 2) <= Size.X / 2 : new Rect2(Vector2.Zero, Size).HasPoint(at);

    /// <inheritdoc/>
    public override void _Draw()
    {
        Color fill = _held ? TouchLook.Held : TouchLook.Rest;
        if (round)
        {
            DrawCircle(Size / 2, Size.X / 2, fill);
            DrawArc(Size / 2, Size.X / 2 - 0.5f, 0, Mathf.Tau, 32, TouchLook.Outline);
            return;
        }

        DrawRect(new Rect2(Vector2.Zero, Size), fill);
        DrawRect(new Rect2(new Vector2(0.5f, 0.5f), Size - Vector2.One), TouchLook.Outline, filled: false);
    }
}

/// <summary>
/// The finger a control pushed from its middle keeps (#4846): the one that came onto it, kept for as long as it stays down,
/// however far from the control it then moves, so that a finger slid off the stick without letting go still steers.
/// </summary>
internal sealed class KeptFinger
{
    private int? _finger;

    /// <summary>
    /// Where the finger kept stands; with none kept, the one nearest <paramref name="middle"/> within
    /// <paramref name="reach"/> of it, kept from now; none where there is neither.
    /// </summary>
    public Vector2? Of(IReadOnlyList<(int Finger, Vector2 At)> fingers, Vector2 middle, float reach)
    {
        foreach ((int finger, Vector2 at) in fingers)
        {
            if (finger == _finger)
                return at;
        }

        _finger = null;
        float nearest = reach;
        Vector2? found = null;
        foreach ((int finger, Vector2 at) in fingers)
        {
            if (at.DistanceTo(middle) > nearest)
                continue;
            (_finger, nearest, found) = (finger, at.DistanceTo(middle), at);
        }

        return found;
    }
}

/// <summary>The cartridge's d-pad laid over play (#4814): pushed any of eight ways from its middle, it holds the player's directions that way.</summary>
public partial class TouchPad(float size) : TouchControl(new Vector2(size, size))
{
    /// <summary>How near its middle a finger holds nothing, and how wide each arm of the cross is, as shares of its reach.</summary>
    private const float Still = 5 / 34f, ArmShare = 22 / 34f;

    private int? _way;
    private readonly KeptFinger _kept = new();

    /// <inheritdoc/>
    /// <remarks>Pushed by the finger that came onto it, however far it moves off it without letting go (#4846).</remarks>
    public override IEnumerable<(string Name, InputState State)> Read(IReadOnlyList<(int Finger, Vector2 At)> fingers)
    {
        ArgumentNullException.ThrowIfNull(fingers);
        Vector2 middle = Size / 2;
        float reach = Size.X / 2;
        int? way = _kept.Of(fingers, middle, reach * 1.25f) is { } finger && finger.DistanceTo(middle) >= reach * Still ? TouchWays.Of(finger - middle) : null;
        if (way != _way)
        {
            _way = way;
            QueueRedraw();
        }

        GameAction[] held = way is { } pushed ? [.. TouchWays.Directions(pushed)] : [];
        return GameAction.Directions.Select(direction => (direction.Name, new InputState(held.Contains(direction), false)));
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        float reach = Size.X / 2, arm = reach * ArmShare, half = arm / 2;
        var across = new Rect2(0, reach - half, 2 * reach, arm);
        var down = new Rect2(reach - half, 0, arm, 2 * reach);
        DrawRect(across, TouchLook.Rest);
        DrawRect(new Rect2(down.Position, new Vector2(arm, reach - half)), TouchLook.Rest);
        DrawRect(new Rect2(down.Position + new Vector2(0, reach + half), new Vector2(arm, reach - half)), TouchLook.Rest);
        DrawPolyline(
        [
            new(reach - half, 0.5f), new(reach + half, 0.5f), new(reach + half, reach - half), new(2 * reach - 0.5f, reach - half),
            new(2 * reach - 0.5f, reach + half), new(reach + half, reach + half), new(reach + half, 2 * reach - 0.5f), new(reach - half, 2 * reach - 0.5f),
            new(reach - half, reach + half), new(0.5f, reach + half), new(0.5f, reach - half), new(reach - half, reach - half), new(reach - half, 0.5f),
        ], TouchLook.Outline);
        if (_way is { } way)
        {
            Vector2 toward = new Vector2(Mathf.Cos(way * Mathf.Pi / 4), -Mathf.Sin(way * Mathf.Pi / 4)) * (reach - half);
            DrawCircle(Size / 2 + toward, half, TouchLook.Held);
        }
    }
}

/// <summary>A stick laid over play (#4814): how far a finger pulls it from its middle and which way, as shares of its reach, with the rings its scheme says drawn on it.</summary>
public partial class TouchStick(string gives, float size, IReadOnlyList<float> rings) : TouchControl(new Vector2(size, size))
{
    /// <summary>How large the knob is drawn, as a share of the stick's reach.</summary>
    private const float Knob = 9 / 44f;

    /// <summary>Where the finger on it stands, as it is drawn; none while none is.</summary>
    private Vector2? _knob;
    private readonly KeptFinger _kept = new();

    /// <inheritdoc/>
    /// <remarks>Pulled by the finger that came onto it, however far it moves off it without letting go (#4846); one beyond its reach pulls it all the way.</remarks>
    public override IEnumerable<(string Name, InputState State)> Read(IReadOnlyList<(int Finger, Vector2 At)> fingers)
    {
        ArgumentNullException.ThrowIfNull(fingers);
        Vector2 middle = Size / 2;
        float reach = Size.X / 2;
        Vector2? finger = _kept.Of(fingers, middle, reach * 1.5f);
        if (finger != _knob)
        {
            _knob = finger;
            QueueRedraw();
        }

        Vector2 pull = finger is { } on ? ((on - middle) / reach).LimitLength(1) : Vector2.Zero;
        return [(gives, new InputState(finger is not null, false, pull.X, pull.Y))];
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        Vector2 middle = Size / 2;
        float reach = Size.X / 2;
        DrawCircle(middle, reach, TouchLook.Rest);
        foreach (float ring in rings.Append(1))
            DrawArc(middle, ring * reach - 0.5f, 0, Mathf.Tau, 48, TouchLook.Outline);
        if (_knob is { } knob)
            DrawCircle(middle + (knob - middle).LimitLength(reach), reach * Knob, TouchLook.Held);
    }
}
