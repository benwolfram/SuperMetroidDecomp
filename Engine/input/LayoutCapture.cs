using Engine.Core;

namespace Engine.Input;

/// <summary>
/// A controller's layout made by the player pressing each of its controls in turn when asked (#4753), read as Godot
/// gives the controller (<see cref="GodotPad"/>): what the game then reads it through (<see cref="LaidOutPad"/>). Each
/// control is asked once: it takes the first button pressed or axis pushed, or is left out after <see cref="Wait"/>
/// updates.
/// </summary>
public sealed class LayoutCapture
{
    /// <summary>
    /// The controls asked for, each by the binding of the standard controller it is, in the owner's order: "L1-L3,
    /// R1-R3, the dpad, the sticks, start, select, face buttons"; a stick by its right and down.
    /// </summary>
    public static readonly IReadOnlyList<string> Controls =
    [
        "pad:9", "axis:4", "pad:7", "pad:10", "axis:5", "pad:8",
        "pad:11", "pad:12", "pad:13", "pad:14",
        "axis:0", "axis:1", "axis:2", "axis:3",
        "pad:6", "pad:4",
        "pad:0", "pad:1", "pad:2", "pad:3",
    ];

    /// <summary>How many updates a control is waited for before it is left out: five seconds, the owner's.</summary>
    public const int Wait = 5 * 60;

    /// <summary>
    /// How far from where it rests an axis is pushed before it answers a control: half a stick's reach. A stick knocked
    /// as it is clicked (#4877) moves less, and is no answer; a stick, trigger or D-pad pushed to answer goes further.
    /// </summary>
    public const float Answering = 0.5f;

    private readonly IPadState _pad;
    private readonly float _least;
    private readonly Dictionary<string, PadSource> _layout = [];
    private readonly HashSet<int> _heldButtons = [];
    private readonly HashSet<int> _pushedAxes = [];
    private float[]? _rest;
    private int _at, _waited;

    /// <summary>The button that answered the last control, while it is held: the next control is asked for once it is let go.</summary>
    private int? _answeredBy;

    /// <summary>Asks <paramref name="pad"/>, as Godot gives it, for each of <see cref="Controls"/>, an axis counting as held until it is back within <paramref name="least"/> of where it rests.</summary>
    public LayoutCapture(IPadState pad, float least)
    {
        _pad = pad ?? throw new ArgumentNullException(nameof(pad));
        _least = least;
    }

    /// <summary>The control asked for now; null once every one has been.</summary>
    public string? Current => _at < Controls.Count ? Controls[_at] : null;

    /// <summary>How many updates are left before the control asked for now is left out.</summary>
    public int UpdatesLeft => Wait - _waited;

    /// <summary>Whether every control has been asked for.</summary>
    public bool IsDone => _at >= Controls.Count;

    /// <summary>The layout made so far: each control taken, by what gives it.</summary>
    public IReadOnlyDictionary<string, PadSource> Layout => _layout;

    /// <summary>
    /// One update: on the first, notes where each axis rests and what is held then; after it, takes for the control
    /// asked for a button pressed or an axis pushed that was not held as it was asked for, or leaves it out once it has
    /// waited long enough. While the button that answered the last control is held, the next is not yet asked for, and
    /// what else is pressed or pushed meanwhile is part of that press: a stick clicked is knocked as it is pressed
    /// (#4877). Says whether it went on to the next control.
    /// </summary>
    /// <exception cref="InvalidOperationException">Every control has been asked for.</exception>
    public bool Step()
    {
        string control = Current ?? throw new InvalidOperationException("Every control has been asked for.");
        float[] now = Read();
        if (_rest is null)
        {
            _rest = now;
            NoteHeld(now);
            return false;
        }

        if (_answeredBy is { } answer)
        {
            if (_pad.IsPressed(answer))
            {
                NoteHeld(now);
                return false;
            }

            _answeredBy = null;
        }

        // What was held as the control was asked for counts once it has been let go.
        _heldButtons.RemoveWhere(button => !_pad.IsPressed(button));
        _pushedAxes.RemoveWhere(axis => !IsPushed(now, axis));
        int? pressed = IsStick(control) ? null : NewlyPressed();
        PadSource? source = pressed is { } button ? new PadSource($"pad:{button}") : FurthestPushed(now);
        if (source is null && ++_waited < Wait)
            return false;

        if (source is not null)
            _layout[control] = source;
        _answeredBy = pressed;
        _at++;
        _waited = 0;
        NoteHeld(now);
        return true;
    }

    /// <summary>Whether <paramref name="control"/> is one of a stick's axes, which only an axis can give.</summary>
    private static bool IsStick(string control) => control.StartsWith("axis:", StringComparison.Ordinal)
        && StickReading.IsStickAxis(int.Parse(control["axis:".Length..], System.Globalization.CultureInfo.InvariantCulture));

    /// <summary>The first button pressed that was not held as the control was asked for; null if none.</summary>
    private int? NewlyPressed()
    {
        for (int button = 0; button < ControllerInput.Buttons; button++)
        {
            if (_pad.IsPressed(button) && !_heldButtons.Contains(button))
                return button;
        }

        return null;
    }

    /// <summary>The axis, not held as the control was asked for, pushed furthest from rest and at least <see cref="Answering"/>, the way it is pushed; null if none.</summary>
    private PadSource? FurthestPushed(float[] now)
    {
        float[] rest = _rest ?? throw new InvalidOperationException("Where the axes rest is noted on the first update.");
        int? furthest = null;
        for (int axis = 0; axis < ControllerInput.Axes; axis++)
        {
            if (Math.Abs(now[axis] - rest[axis]) >= Answering && !_pushedAxes.Contains(axis)
                && (furthest is not { } far || Math.Abs(now[axis] - rest[axis]) > Math.Abs(now[far] - rest[far])))
                furthest = axis;
        }

        return furthest is { } pushed ? new PadSource(Options.AxisButton(pushed, now[pushed] > rest[pushed]), rest[pushed]) : null;
    }

    /// <summary>Notes what is held as a control is asked for: the buttons pressed and the axes pushed.</summary>
    private void NoteHeld(float[] now)
    {
        _heldButtons.Clear();
        _pushedAxes.Clear();
        for (int button = 0; button < ControllerInput.Buttons; button++)
        {
            if (_pad.IsPressed(button))
                _heldButtons.Add(button);
        }

        for (int axis = 0; axis < ControllerInput.Axes; axis++)
        {
            if (IsPushed(now, axis))
                _pushedAxes.Add(axis);
        }
    }

    private bool IsPushed(float[] now, int axis) => _rest is { } rest && Math.Abs(now[axis] - rest[axis]) >= _least;

    private float[] Read() => [.. Enumerable.Range(0, ControllerInput.Axes).Select(_pad.Axis)];
}
