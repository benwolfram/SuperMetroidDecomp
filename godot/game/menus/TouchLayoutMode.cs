using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Godot;

namespace Game.Menus;

/// <summary>
/// The screen the player moves and resizes the controls laid over play on (#5084), come to from the options' Touch page: the
/// controls of the scheme chosen, whichever it is, as they stand over play (<see cref="TouchLayout"/>), the HUD's strip dark
/// above them, and in the middle BACK, with RESET TO DEFAULT beneath it, which puts them all back as their scheme lays them. A
/// finger put on a control chooses it and drags it. The one chosen is outlined, with a handle at its corner nearest the screen's
/// middle, and a finger that drags the handle makes it larger or smaller, the corner across from it staying. What is changed is
/// kept as the finger lets go.
/// </summary>
/// <remarks>The two buttons take a tap alone, so a control that stands under one can still be dragged out.</remarks>
public partial class TouchLayoutMode(GameMode over) : GameMode
{
    /// <summary>Above every screen it is laid over, and the black about the standard screen (<see cref="ScreenFrame"/>).</summary>
    private const int Depth = 60;

    /// <summary>How far from the handle's middle a finger still takes it, and how far off a control one still takes that.</summary>
    private const int HandleReach = 16, ControlReach = 8;

    /// <summary>The pixels between BACK and RESET TO DEFAULT beneath it.</summary>
    private const int ButtonsGap = 10;

    /// <summary>What the room shows in over play, so that the HUD's strip above it can be told from it.</summary>
    private static readonly Color Ground = new(0.12f, 0.14f, 0.2f);

    /// <summary>What a finger has hold of: the control, by its middle or by its handle, how far from that it was put down, and where the control stood.</summary>
    /// <param name="Anchor">For the handle, the corner that stays, and which way the handle's is from it; none for the control itself.</param>
    private sealed record Grip(int Finger, TouchControl Control, Vector2 Off, (Vector2 Corner, Vector2 Toward)? Anchor, Rect2 Before);

    private readonly CanvasLayer _screen = new() { Name = "Screen", Layer = Depth };
    private readonly Node2D _controls = new() { Name = "Controls" };
    private readonly ResizeHandle _handle = new() { Name = "Handle" };
    private readonly TapTake _backTake = new(), _resetTake = new();
    private OptionsMenuData? _data;
    private TouchLayout? _layout;
    private TouchButton? _back, _reset;
    private TouchControl? _chosen;
    private Grip? _grip;

    /// <summary>The fingers down in the update before, so that one newly put down is told from one that slid there.</summary>
    private HashSet<int> _fingers = [];

    /// <inheritdoc/>
    public override GameMode Keeps => over;

    /// <inheritdoc/>
    protected override void Enter()
    {
        OptionsMenuData data = _data = new OptionsMenuData();
        Session.Content.ReadData(OptionsMenuLook.DataFile, data.Deserialize);
        _back = Button("Back", "menu_back");
        _reset = Button("Reset", "menu_reset_to_default");
        AddChild(_screen);
        _screen.AddChild(new ScreenCover { Name = "Ground", Color = Ground });
        _screen.AddChild(new ScreenCover { Name = "StripBand", Color = Colors.Black, RowsOnly = true, Size = new Vector2(0, Strip) });
        _screen.AddChild(_controls);
        _screen.AddChild(_handle);
        _screen.AddChild(_back);
        _screen.AddChild(_reset);
        Lay();

        TouchButton Button(string name, string words) =>
            new(name, Session.Text.Get(words), TouchButton.LongSize(Session.Text.Get(words), 0), round: false) { Name = name };
    }

    /// <summary>How tall the HUD's strip is, of the play this is laid over: the game's, or at home the options' picture of it.</summary>
    private int Strip
    {
        get
        {
            GameMode? under = over;
            while (under is not null and not PlayingMode)
                under = under.Keeps;
            return (under as PlayingMode)?.Hud is Hud hud ? hud.StripHeight : throw new InvalidOperationException("The touch controls are moved over play, and there is none beneath.");
        }
    }

    /// <inheritdoc/>
    public override GameMode Step(GameInput input)
    {
        ArgumentNullException.ThrowIfNull(input);

        // What is held is noted for Samus, who plays none of these updates, as on the options' pages over play.
        if (Session.Player is { } player)
            player.NoteHeld(input);
        if (!(_layout ?? throw NotShown()).IsCurrent)
            Lay();
        if (Takes(_reset, _resetTake, input.Pointer))
        {
            LetGo();
            (_layout ?? throw NotShown()).Reset();
            Session.Sounds.Request((_data ?? throw NotShown()).SelectSound, channel: "menu");
        }

        if (Takes(_back, _backTake, input.Pointer) || input.AsksBack || input.WasPressed(GameAction.Confirm))
        {
            LetGo();
            Session.Sounds.Request((_data ?? throw NotShown()).SelectSound, channel: "menu");
            return over;
        }

        Drag([.. input.Touches.Select(touch => (touch.Finger, Pointer.OnItem(_controls, touch.At)))]);
        return this;
    }

    /// <summary>Whether <paramref name="button"/> is taken in this update: clicked, or tapped and its flash played out.</summary>
    private bool Takes(TouchButton? button, TapTake take, Pointer pointer)
    {
        TouchButton shown = button ?? throw NotShown();
        return take.Taken(pointer.Pressed && pointer.IsOver(shown, new Rect2(Vector2.Zero, shown.Size)), pointer.Tapped, () => TapFlash.Over(_screen, shown.GetRect()));
    }

    /// <summary>Lays the controls out as they now stand, the one chosen before still chosen, or the first, BACK in the display's middle and RESET TO DEFAULT beneath it.</summary>
    private void Lay()
    {
        _grip = null;
        foreach (Node control in _controls.GetChildren())
        {
            _controls.RemoveChild(control);
            control.QueueFree();
        }

        StringName? chosen = _chosen?.Name;
        _layout = new TouchLayout(Session, Strip);
        foreach (TouchControl control in _layout.Controls)
            _controls.AddChild(control);
        _chosen = _layout.Controls.FirstOrDefault(control => control.Name == chosen) ?? _layout.Controls.First();
        TouchButton back = _back ?? throw NotShown();
        back.Position = ((Session.Shown.Size - back.Size) / 2).Round();
        TouchButton reset = _reset ?? throw NotShown();
        reset.Position = new Vector2(Mathf.Round((Session.Shown.Size.X - reset.Size.X) / 2), back.Position.Y + back.Size.Y + ButtonsGap);
        ShowHandle();
    }

    /// <summary>Goes on with what a finger has hold of, or takes hold of what one newly put down is on.</summary>
    private void Drag(IReadOnlyList<(int Finger, Vector2 At)> fingers)
    {
        TouchLayout layout = _layout ?? throw NotShown();
        if (_grip is { } grip)
        {
            if (fingers.Where(finger => finger.Finger == grip.Finger).Select(finger => (Vector2?)finger.At).FirstOrDefault() is not { } at)
                LetGo();
            else if (grip.Anchor is { } anchor)
                layout.Resize(grip.Control, anchor.Corner, anchor.Toward, at - grip.Off);
            else
                layout.Move(grip.Control, at - grip.Off);
        }

        foreach ((int finger, Vector2 at) in fingers)
        {
            if (_grip is null && !_fingers.Contains(finger))
                _grip = Taken(finger, at);
        }

        _fingers = [.. fingers.Select(finger => finger.Finger)];
        ShowHandle();
    }

    /// <summary>
    /// What the finger <paramref name="finger"/> put down at <paramref name="at"/> takes hold of: the handle, where it is nearer
    /// that than the middle of the control it is of; or the nearest control, which is chosen; none where neither is in reach.
    /// </summary>
    private Grip? Taken(int finger, Vector2 at)
    {
        TouchControl chosen = _chosen ?? throw NotShown();
        Vector2 toward = TowardMiddle(chosen);
        float fromHandle = at.DistanceTo(_handle.At);
        if (fromHandle <= HandleReach && fromHandle < at.DistanceTo(MiddleOf(chosen)))
        {
            Vector2 half = toward * chosen.Size / 2;
            return new Grip(finger, chosen, at - (MiddleOf(chosen) + half), (MiddleOf(chosen) - half, toward), chosen.GetRect());
        }

        if ((_layout ?? throw NotShown()).Controls.Where(control => Off(control) <= ControlReach).OrderBy(Off).ThenBy(control => at.DistanceTo(MiddleOf(control))).FirstOrDefault() is not { } taken)
            return null;
        _chosen = taken;
        return new Grip(finger, taken, at - MiddleOf(taken), null, taken.GetRect());

        // How far the finger is off a control: nought on it.
        float Off(TouchControl control) => at.DistanceTo(at.Clamp(control.Position, control.Position + control.Size));
    }

    /// <summary>Lets go of what a finger had hold of, and keeps it as it now stands where it was changed.</summary>
    private void LetGo()
    {
        if (_grip is { } grip && grip.Control.GetRect() != grip.Before)
            (_layout ?? throw NotShown()).Keep(grip.Control);
        _grip = null;
    }

    private static Vector2 MiddleOf(Control control) => control.Position + control.Size / 2;

    /// <summary>Which way the display's middle is from that of <paramref name="control"/>, each way -1 or 1: the way its handle is.</summary>
    private Vector2 TowardMiddle(Control control)
    {
        // While its handle is dragged it stays at the corner it was taken by.
        if (_grip is { Anchor: { } anchor } grip && grip.Control == control)
            return anchor.Toward;
        Vector2 way = Session.Shown.Size / 2 - MiddleOf(control);
        return new Vector2(way.X < 0 ? -1 : 1, way.Y < 0 ? -1 : 1);
    }

    /// <summary>Shows the handle at its corner of the control chosen, just off it, and whole on the display.</summary>
    private void ShowHandle()
    {
        TouchControl chosen = _chosen ?? throw NotShown();
        Vector2 corner = MiddleOf(chosen) + TowardMiddle(chosen) * (chosen.Size / 2 + ResizeHandle.Radius * Vector2.One);
        _handle.Show(chosen.GetRect(), corner.Clamp(ResizeHandle.Radius * Vector2.One, Session.Shown.Size - ResizeHandle.Radius * Vector2.One), held: _grip?.Anchor is not null);
    }

    private static InvalidOperationException NotShown() => new("The touch controls' layout has not been shown.");
}

/// <summary>The outline about the control chosen on <see cref="TouchLayoutMode"/>, and the handle it is resized by.</summary>
public partial class ResizeHandle : Node2D
{
    /// <summary>How far the handle reaches from its middle.</summary>
    public const int Radius = 6;

    private Rect2 _around;
    private bool _held;

    /// <summary>Where the handle's middle is.</summary>
    public Vector2 At { get; private set; }

    /// <summary>Shows the outline about <paramref name="around"/> and the handle at <paramref name="at"/>, brighter while <paramref name="held"/>.</summary>
    public void Show(Rect2 around, Vector2 at, bool held)
    {
        if ((_around, At, _held) == (around, at, held))
            return;
        (_around, At, _held) = (around, at, held);
        QueueRedraw();
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        DrawRect(new Rect2(_around.Position + new Vector2(0.5f, 0.5f), _around.Size - Vector2.One), TouchLook.Outline, filled: false);
        DrawCircle(At, Radius, _held ? Colors.White : TouchLook.Outline);
    }
}
