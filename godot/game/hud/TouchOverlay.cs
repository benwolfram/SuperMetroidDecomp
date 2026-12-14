using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Data;
using Game.Menus;
using Game.Settings;
using Godot;
using Cartridge = Game.Data.Controls;

namespace Game;

/// <summary>
/// The controls laid over play on a touch screen (#4814), while they are shown (<see cref="PlayerSettings.TouchControlsShown"/>),
/// in the scheme set (<see cref="PlayerSettings.TouchScheme"/>). CLASSIC is the cartridge's controller: the d-pad, A, B,
/// X, Y, L, R, SELECT and START, each of the buttons holding the action the player mapped it to, or what they have on
/// that control of the cartridge's (<see cref="PlayerSettings.TouchActionOf"/>), the menus' confirm on A and cancel on B
/// as the cartridge reads them, and START the pause. MODERN is a stick on the left
/// (<see cref="TouchStick"/>) and shoot and jump on the right; the rest of play is the HUD's own controls (#4627). They are
/// laid out in the display's own pixels, at its corners, below the strip, again as the display or the scheme changes; they
/// are drawn by the game, over play and under the screens laid over it, and are not the game's picture's.
/// </summary>
public partial class TouchOverlay : CanvasLayer
{
    /// <summary>The MODERN scheme's name, as the setting holds it (<see cref="PlayerSettings.TouchScheme"/>).</summary>
    public const string Modern = "MODERN";

    /// <summary>How far in from the display's edges the controls stand.</summary>
    private const int Edge = 8;

    private readonly GameSession _session;
    private readonly List<ScreenControl> _controls = [];

    /// <summary>The scheme, the display's size and the language of their words the controls were last laid out for.</summary>
    private (string Scheme, Vector2I Display, string Language)? _laidFor;

    /// <summary>The controls of the session's play, laid over it in the display's own pixels.</summary>
    public TouchOverlay(GameSession session)
    {
        _session = session ?? throw new ArgumentNullException(nameof(session));
        FollowViewportEnabled = false;
        Visible = false;
    }

    /// <summary>The controls laid over play, while they are shown.</summary>
    public IEnumerable<ScreenControl> Controls => Visible ? _controls : [];

    /// <summary>
    /// Shows the controls or not, as the settings now say, and over play the player plays alone
    /// (<paramref name="playerPlays"/>, #4835), laid out again for another scheme, display or language.
    /// </summary>
    public void Refresh(GameSession session, bool playerPlays)
    {
        ArgumentNullException.ThrowIfNull(session);
        Visible = playerPlays && PlayerSettings.TouchControlsShown(session.Settings, session.Service<Menus.Platform>());
        if (!Visible)
            return;
        (string, Vector2I, string) asked = (PlayerSettings.TouchScheme.In(session.Settings), session.Shown.Size, PlayerSettings.Language.In(session.Settings));
        if (_laidFor != asked)
            Lay(asked);
    }

    /// <summary>Lays the controls of <paramref name="laid"/>'s scheme out on a display of its size.</summary>
    private void Lay((string Scheme, Vector2I Display, string Language) laid)
    {
        foreach (ScreenControl control in _controls)
        {
            RemoveChild(control);
            control.QueueFree();
        }

        _controls.Clear();
        _laidFor = laid;
        (int width, int height) = (laid.Display.X, laid.Display.Y);
        if (laid.Scheme == Modern)
        {
            Add(new TouchStick { Name = "Stick" }, new Vector2(Edge + TouchStick.Reach, height - Edge - TouchStick.Reach));
            // SHOT and JUMP half as large again as they were (#4851), about the same middles.
            // SHOT uses what is in her hand: the X-ray scope by the run it is held by, which MODERN has no button for
            // (#4858), and every other item by the shot.
            Add(Button("SHOT", "touch_shot", 27, () => [ControlStyle.UsedBy(((Samus)_session.Player).Selected)]), new Vector2(width - Edge - 92, height - Edge - 22));
            Add(Button("JUMP", "touch_jump", 33, () => [GameAction.Jump]), new Vector2(width - Edge - 26, height - Edge - 44));
            return;
        }

        // The cartridge's controller: the d-pad and the four buttons as its are, its shoulders below the strip, and
        // SELECT and START between.
        int strip = (GetParent() as Hud)?.StripHeight ?? 0;
        var pad = new Vector2(Edge + TouchPad.Reach, height - Edge - TouchPad.Reach);
        Add(new TouchPad { Name = "Pad" }, pad);
        var buttons = new Vector2(width - Edge - 40, height - Edge - 40);
        Add(Button("A", ButtonWords(Cartridge.A), 13, () => [.. OnControl(Cartridge.A), GameAction.Confirm]), buttons + new Vector2(26, 0));
        Add(Button("B", ButtonWords(Cartridge.B), 13, () => [.. OnControl(Cartridge.B), GameAction.Cancel]), buttons + new Vector2(0, 26));
        Add(Button("X", ButtonWords(Cartridge.X), 13, () => OnControl(Cartridge.X)), buttons + new Vector2(0, -26));
        Add(Button("Y", ButtonWords(Cartridge.Y), 13, () => OnControl(Cartridge.Y)), buttons + new Vector2(-26, 0));
        Add(Shoulder("L", ButtonWords(Cartridge.L), () => OnControl(Cartridge.L)), new Vector2(Edge + 28, strip + Edge + 9));
        Add(Shoulder("R", ButtonWords(Cartridge.R), () => OnControl(Cartridge.R)), new Vector2(width - Edge - 28, strip + Edge + 9));
        Add(Shoulder("SELECT", ButtonWords(Cartridge.Select), () => OnControl(Cartridge.Select)), new Vector2(width / 2 - 30, height - Edge - 9));
        Add(Shoulder("START", "touch_start", () => [GameAction.Pause]), new Vector2(width / 2 + 30, height - Edge - 9));
    }

    /// <summary>The name of the words CLASSIC's button for the cartridge's control <paramref name="control"/> is shown by, as the Touch Mapping page names it too.</summary>
    public static string ButtonWords(string control) => "touch_" + control.ToLowerInvariant();

    /// <summary>The action of play CLASSIC's button for the cartridge's control <paramref name="control"/> holds, if any.</summary>
    private IEnumerable<GameAction> OnControl(string control) =>
        PlayerSettings.TouchActionOf(_session.Settings, _session.Options, control) is { } action ? [action] : [];

    /// <summary>
    /// A round button of <paramref name="radius"/>, named <paramref name="name"/>, showing the words named
    /// <paramref name="words"/>, holding what <paramref name="holds"/> gives as it is held.
    /// </summary>
    private TouchButton Button(string name, string words, int radius, Func<IEnumerable<GameAction>> holds) =>
        new() { Name = name, Words = _session.Text.Get(words), Size = new Vector2(2 * radius, 2 * radius), Round = true, Holding = holds };

    /// <summary>A long button, as the cartridge's shoulders and SELECT and START are, named <paramref name="name"/>, wide enough for its words.</summary>
    private TouchButton Shoulder(string name, string words, Func<IEnumerable<GameAction>> holds)
    {
        string shown = _session.Text.Get(words);
        return new() { Name = name, Words = shown, Size = new Vector2(Math.Max(40, shown.Length * OptionsMenuLook.CellWidth + 8), 18), Holding = holds };
    }

    /// <summary>Adds <paramref name="control"/> with its middle at <paramref name="middle"/>.</summary>
    private void Add(ScreenControl control, Vector2 middle)
    {
        control.Position = (middle - control.Size / 2).Round();
        AddChild(control);
        _controls.Add(control);
    }
}

/// <summary>How the controls laid over play are drawn (#4814): light outlines and fills, brighter while held.</summary>
internal static class TouchLook
{
    /// <summary>A control's outline, its fill at rest, and its fill while held.</summary>
    public static readonly Color Outline = new(1, 1, 1, 0.55f), Rest = new(1, 1, 1, 0.12f), Held = new(1, 1, 1, 0.38f);

    /// <summary>Words in the small lettering of the game's own menus, in the middle of <paramref name="control"/>.</summary>
    public static Label Words(Control control, string words) => OptionsMenuLook.Words(
        "Words", words, OptionsMenuLook.Lettering.Small,
        ((int)control.Size.X - words.Length * OptionsMenuLook.CellWidth) / 2, ((int)control.Size.Y - OptionsMenuLook.CellHeight(OptionsMenuLook.Lettering.Small)) / 2);
}

/// <summary>A button laid over play (#4814): round or long, holding its actions while a finger is on it.</summary>
public partial class TouchButton : ScreenControl
{
    private bool _held;

    /// <summary>The words on it.</summary>
    public string Words { get; init; } = "";

    /// <summary>Whether it is round, its size a circle's; long otherwise, its whole rectangle.</summary>
    public bool Round { get; init; }

    /// <summary>The actions it holds, asked each time it is held, as the player's controls may have changed.</summary>
    public Func<IEnumerable<GameAction>> Holding { get; init; } = () => [];

    /// <inheritdoc/>
    public override void _Ready() => AddChild(TouchLook.Words(this, Words));

    /// <inheritdoc/>
    public override IReadOnlySet<GameAction> HeldBy(IReadOnlyList<(int Finger, Vector2 At)> fingers)
    {
        ArgumentNullException.ThrowIfNull(fingers);
        bool held = fingers.Any(finger => On(finger.At));
        if (held != _held)
        {
            _held = held;
            QueueRedraw();
        }

        return held ? Holding().ToHashSet() : new HashSet<GameAction>();
    }

    /// <summary>Whether <paramref name="at"/> is on the button.</summary>
    private bool On(Vector2 at) => Round ? at.DistanceTo(Size / 2) <= Size.X / 2 : new Rect2(Vector2.Zero, Size).HasPoint(at);

    /// <inheritdoc/>
    public override void _Draw()
    {
        Color fill = _held ? TouchLook.Held : TouchLook.Rest;
        if (Round)
        {
            DrawCircle(Size / 2, Size.X / 2, fill);
            DrawArc(Size / 2, Size.X / 2 - 0.5f, 0, Mathf.Tau, 32, TouchLook.Outline);
            return;
        }

        DrawRect(new Rect2(Vector2.Zero, Size), fill);
        DrawRect(new Rect2(new Vector2(0.5f, 0.5f), Size - Vector2.One), TouchLook.Outline, filled: false);
    }
}

/// <summary>The eight ways a finger can push from a middle, each 45 degrees about its own (#4814).</summary>
internal static class TouchWays
{
    /// <summary>The way <paramref name="push"/> points, counted round from right: 0 right, 1 up and right, 2 up, on to 7 down and right.</summary>
    public static int Of(Vector2 push) => ((int)Mathf.Round(Mathf.Atan2(-push.Y, push.X) / (Mathf.Pi / 4)) + 8) % 8;

    /// <summary>The player's directions a way holds, as the cartridge's d-pad held that way does.</summary>
    public static IEnumerable<GameAction> Directions(int way) => way switch
    {
        0 => [GameAction.Right],
        1 => [GameAction.Right, GameAction.Up],
        2 => [GameAction.Up],
        3 => [GameAction.Left, GameAction.Up],
        4 => [GameAction.Left],
        5 => [GameAction.Left, GameAction.Down],
        6 => [GameAction.Down],
        _ => [GameAction.Right, GameAction.Down],
    };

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

/// <summary>The cartridge's d-pad laid over play (#4814): pushed any of eight ways from its middle, it holds the directions that way.</summary>
public partial class TouchPad : ScreenControl
{
    /// <summary>How far from its middle it reaches, and how near its middle a finger holds nothing.</summary>
    public const int Reach = 34, Still = 5;

    /// <summary>How wide each arm of the cross is.</summary>
    private const int Arm = 22;

    private int? _way;
    private readonly KeptFinger _kept = new();

    /// <summary>A d-pad its reach across.</summary>
    public TouchPad() => Size = new Vector2(2 * Reach, 2 * Reach);

    /// <inheritdoc/>
    /// <remarks>Pushed by the finger that came onto it, however far it moves off it without letting go (#4846).</remarks>
    public override IReadOnlySet<GameAction> HeldBy(IReadOnlyList<(int Finger, Vector2 At)> fingers)
    {
        ArgumentNullException.ThrowIfNull(fingers);
        Vector2 middle = Size / 2;
        int? way = _kept.Of(fingers, middle, Reach * 1.25f) is { } finger && finger.DistanceTo(middle) >= Still ? TouchWays.Of(finger - middle) : null;
        if (way != _way)
        {
            _way = way;
            QueueRedraw();
        }

        return way is { } held ? TouchWays.Directions(held).ToHashSet() : new HashSet<GameAction>();
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        float half = Arm / 2f;
        var across = new Rect2(0, Reach - half, 2 * Reach, Arm);
        var down = new Rect2(Reach - half, 0, Arm, 2 * Reach);
        DrawRect(across, TouchLook.Rest);
        DrawRect(new Rect2(down.Position, new Vector2(Arm, Reach - half)), TouchLook.Rest);
        DrawRect(new Rect2(down.Position + new Vector2(0, Reach + half), new Vector2(Arm, Reach - half)), TouchLook.Rest);
        DrawPolyline(
        [
            new(Reach - half, 0.5f), new(Reach + half, 0.5f), new(Reach + half, Reach - half), new(2 * Reach - 0.5f, Reach - half),
            new(2 * Reach - 0.5f, Reach + half), new(Reach + half, Reach + half), new(Reach + half, 2 * Reach - 0.5f), new(Reach - half, 2 * Reach - 0.5f),
            new(Reach - half, Reach + half), new(0.5f, Reach + half), new(0.5f, Reach - half), new(Reach - half, Reach - half), new(Reach - half, 0.5f),
        ], TouchLook.Outline);
        if (_way is { } way)
        {
            Vector2 toward = new Vector2(Mathf.Cos(way * Mathf.Pi / 4), -Mathf.Sin(way * Mathf.Pi / 4)) * (Reach - half);
            DrawCircle(Size / 2 + toward, half, TouchLook.Held);
        }
    }
}

/// <summary>
/// MODERN's stick laid over play (#4814), in three zones by how far it is pulled from its middle: the inner turns Samus to
/// face the way pulled and aims, without moving her (straight up aims up, straight down crouches, a diagonal aims
/// diagonally that way: <see cref="GameAction.FaceLeft"/>, <see cref="GameAction.FaceRight"/>, and the angles); the
/// middle moves her, as the d-pad held that way does; the outer moves her and runs.
/// </summary>
public partial class TouchStick : ScreenControl
{
    /// <summary>
    /// How far from its middle the inner zone reaches (a fifth wider, twice over, for aiming without moving: #4847,
    /// #4852), the middle zone, and the stick itself, a finger beyond it pulling it all the way.
    /// </summary>
    public const int Inner = 19, Middle = 28, Reach = 44;

    /// <summary>How near its middle a finger holds nothing.</summary>
    private const int Still = 3;

    /// <summary>Where the finger on it stands, as it is drawn; none while none is.</summary>
    private Vector2? _knob;
    private readonly KeptFinger _kept = new();

    /// <summary>A stick its reach across.</summary>
    public TouchStick() => Size = new Vector2(2 * Reach, 2 * Reach);

    /// <inheritdoc/>
    /// <remarks>Pulled by the finger that came onto it, however far it moves off it without letting go (#4846).</remarks>
    public override IReadOnlySet<GameAction> HeldBy(IReadOnlyList<(int Finger, Vector2 At)> fingers)
    {
        ArgumentNullException.ThrowIfNull(fingers);
        Vector2 middle = Size / 2;
        Vector2? finger = _kept.Of(fingers, middle, Reach * 1.5f);
        if (finger != _knob)
        {
            _knob = finger;
            QueueRedraw();
        }

        return finger is { } on ? HeldPulled(on - middle).ToHashSet() : new HashSet<GameAction>();
    }

    /// <summary>The actions the stick holds pulled by <paramref name="pull"/> from its middle.</summary>
    public static IEnumerable<GameAction> HeldPulled(Vector2 pull)
    {
        float far = pull.Length();
        if (far < Still)
            return [];
        int way = TouchWays.Of(pull);
        if (far >= Inner)
            return far < Middle ? TouchWays.Directions(way) : [.. TouchWays.Directions(way), Actions.Run];

        // The inner zone: turned to face the way, aiming as it points, never moved.
        return way switch
        {
            0 => [GameAction.FaceRight],
            1 => [GameAction.FaceRight, Actions.AngleUp],
            2 => [GameAction.Up],
            3 => [GameAction.FaceLeft, Actions.AngleUp],
            4 => [GameAction.FaceLeft],
            5 => [GameAction.FaceLeft, Actions.AngleDown],
            6 => [GameAction.Down],
            _ => [GameAction.FaceRight, Actions.AngleDown],
        };
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        Vector2 middle = Size / 2;
        DrawCircle(middle, Reach, TouchLook.Rest);
        foreach (int zone in new[] { Inner, Middle, Reach })
            DrawArc(middle, zone - 0.5f, 0, Mathf.Tau, 48, TouchLook.Outline);
        if (_knob is { } knob)
        {
            Vector2 pull = knob - middle;
            DrawCircle(middle + (pull.Length() > Reach ? pull.Normalized() * Reach : pull), 9, TouchLook.Held);
        }
    }
}
