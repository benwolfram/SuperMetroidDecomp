using Engine.Core;
using Engine.Input;
using Game.Menus;
using Game.Schemes;
using Game.Settings;
using Godot;
using Rebirth.Shared;

namespace Game;

/// <summary>
/// The controls laid over play on a touch screen (#4814), while they are shown (<see cref="PlayerSettings.TouchControlsShown"/>):
/// those of the touch scheme chosen (<see cref="TouchScheme.Screen"/>), each where it stands. It knows which finger is on
/// which, and gives the scheme what each is doing (<see cref="WithFingers"/>). They are laid out in the display's own pixels,
/// again as the display or the scheme changes; they are drawn by the game, over play and under the screens laid over it, and
/// are not the game's picture's.
/// </summary>
public partial class TouchOverlay : CanvasLayer
{
    private readonly GameSession _session;
    private readonly List<TouchControl> _controls = [];

    /// <summary>The scheme, the display's size and the language of their words the controls were last laid out for.</summary>
    private (TouchScheme Scheme, Vector2I Display, string Language)? _laidFor;

    /// <summary>The scheme's inputs the fingers held in the update before.</summary>
    private HashSet<string> _heldBefore = [];

    /// <summary>The controls of the session's play, laid over it in the display's own pixels.</summary>
    public TouchOverlay(GameSession session)
    {
        _session = session ?? throw new ArgumentNullException(nameof(session));
        FollowViewportEnabled = false;
        Visible = false;
    }

    /// <summary>
    /// <paramref name="input"/> with what the touch scheme answers in this update, by the fingers on its controls; as it is
    /// while they are not shown. Called once an update of play.
    /// </summary>
    public GameInput WithFingers(GameInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (!Visible || _laidFor is not var (scheme, _, _))
            return input;
        var states = new Dictionary<string, InputState>(StringComparer.Ordinal);
        foreach (TouchControl control in _controls)
        {
            foreach ((string given, InputState state) in control.Read([.. input.Touches.Select(touch => (touch.Finger, Pointer.OnItem(control, touch.At)))]))
            {
                // Two controls may be mapped to one input: it is held while either is.
                foreach (string name in scheme.InputsOf(_session, given))
                    states[name] = state with { Held = state.Held || states.GetValueOrDefault(name).Held };
            }
        }

        foreach ((string name, InputState state) in states.ToArray())
            states[name] = state with { Pressed = state.Held && !_heldBefore.Contains(name) };
        _heldBefore = [.. states.Where(state => state.Value.Held).Select(state => state.Key)];
        var intents = new SchemeIntents();
        scheme.Step(new SchemeInputs(states), intents);
        return input.With(intents);
    }

    /// <summary>
    /// Shows the controls or not, as the settings now say, and over play the player plays alone
    /// (<paramref name="playerPlays"/>, #4835), laid out again for another scheme, display or language.
    /// </summary>
    public void Refresh(GameSession session, bool playerPlays)
    {
        ArgumentNullException.ThrowIfNull(session);
        Visible = playerPlays && PlayerSettings.TouchControlsShown(session.Settings);
        if (!Visible)
            return;
        (TouchScheme, Vector2I, string) asked = (InstalledSchemes.Of(session).Touch(session), session.Shown.Size, PlayerSettings.Language.In(session.Settings));
        if (_laidFor != asked)
            Lay(asked);
    }

    /// <summary>
    /// <paramref name="area"/> of the display, raised above every control it would lie under while the controls show,
    /// with a gap of <see cref="Gap"/> pixels; where none is in its way, as it is.
    /// </summary>
    public Rect2I Clear(Rect2I area)
    {
        if (!Visible)
            return area;
        foreach (TouchControl control in _controls.OrderByDescending(control => control.Position.Y))
        {
            var under = new Rect2I((Vector2I)control.Position.Floor(), (Vector2I)control.Size.Ceil());
            if (under.Intersects(area))
                area.Position = new Vector2I(area.Position.X, under.Position.Y - Gap - area.Size.Y);
        }

        return area;
    }

    /// <summary>The pixels left between a control and what <see cref="Clear"/> raises above it.</summary>
    public const int Gap = 4;

    /// <summary>Lays the controls of <paramref name="laid"/>'s scheme out on a display of its size.</summary>
    private void Lay((TouchScheme Scheme, Vector2I Display, string Language) laid)
    {
        foreach (TouchControl control in _controls)
        {
            RemoveChild(control);
            control.QueueFree();
        }

        _controls.Clear();
        _heldBefore = [];
        _laidFor = laid;
        int strip = (GetParent() as Hud)?.StripHeight ?? 0;
        foreach (TouchPlace place in laid.Scheme.Screen)
        {
            TouchControl control = Made(place, _session.Text.Find(place.Words) ?? place.Words);
            control.Name = place.Name;
            control.Position = (MiddleOf(place, laid.Display, strip) - control.Size / 2).Round();
            AddChild(control);
            _controls.Add(control);
        }
    }

    /// <summary>The control <paramref name="place"/> says, with <paramref name="words"/> on it.</summary>
    private static TouchControl Made(TouchPlace place, string words) => place.Shape switch
    {
        TouchShape.Pad => new TouchPad(place.Size),
        TouchShape.Stick => new TouchStick(place.Name, place.Size, place.Rings ?? []),
        TouchShape.Long => new TouchButton(place.Name, words, new Vector2(Math.Max(place.Size, words.Length * OptionsMenuLook.CellWidth + 8), TouchButton.LongHeight), round: false),
        _ => new TouchButton(place.Name, words, new Vector2(place.Size, place.Size), round: true),
    };

    /// <summary>Where the middle of <paramref name="place"/> is on a display of <paramref name="display"/>, whose top <paramref name="strip"/> pixels are the HUD's.</summary>
    private static Vector2 MiddleOf(TouchPlace place, Vector2I display, int strip) => place.Corner switch
    {
        ScreenCorner.TopLeft => new Vector2(place.At.X, strip + place.At.Y),
        ScreenCorner.TopRight => new Vector2(display.X - place.At.X, strip + place.At.Y),
        ScreenCorner.BottomLeft => new Vector2(place.At.X, display.Y - place.At.Y),
        ScreenCorner.BottomRight => new Vector2(display.X - place.At.X, display.Y - place.At.Y),
        _ => new Vector2(display.X / 2 + place.At.X, display.Y - place.At.Y),
    };
}
