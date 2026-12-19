using Engine.Configuration;
using Engine.Core;
using Engine.Input;
using Game.Menus;
using Game.Schemes;
using Game.Settings;
using Godot;

namespace Game;

/// <summary>
/// The controls laid over play on a touch screen (#4814), while they are shown (<see cref="PlayerSettings.TouchControlsShown"/>):
/// those of the touch scheme chosen, each where it stands (<see cref="TouchLayout"/>). It knows which finger is on
/// which, and gives the scheme what each is doing (<see cref="WithFingers"/>). They are laid out in the display's own pixels,
/// again as the display, the scheme or the player's layout of them changes; they are drawn by the game, over play and under the screens laid over it, and
/// are not the game's picture's.
/// </summary>
public partial class TouchOverlay : CanvasLayer
{
    private readonly GameSession _session;

    /// <summary>The controls as they were last laid out; none until they are first shown.</summary>
    private TouchLayout? _layout;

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
        if (!Visible || _layout is not { Scheme: var scheme } layout)
            return input;
        var states = new Dictionary<string, InputState>(StringComparer.Ordinal);
        foreach (TouchControl control in layout.Controls)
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
        scheme.Step(new SchemeInputs(states), _session.Definition.SituationOf(_session), intents);
        return input.With(intents);
    }

    /// <summary>
    /// Shows the controls or not, as the settings now say, and over play the player plays alone
    /// (<paramref name="playerPlays"/>, #4835), laid out again for another scheme, display, language or layout of the player's,
    /// and as solid as the player has them.
    /// </summary>
    public void Refresh(GameSession session, bool playerPlays)
    {
        ArgumentNullException.ThrowIfNull(session);
        Visible = playerPlays && session.Configuration.Get<ControlSettings>().TouchControlsShown;
        if (!Visible)
            return;
        if (_layout?.IsCurrent != true)
            Lay(session);

        // Every control as solid as the player has them (#5196).
        float opacity = session.Configuration.Get<ControlSettings>().TouchOpacityShare;
        foreach (TouchControl control in _layout!.Controls)
        {
            if (control.Modulate.A != opacity)
                control.Modulate = control.Modulate with { A = opacity };
        }
    }

    /// <summary>
    /// <paramref name="area"/> of the display, raised above every control it would lie under while the controls show,
    /// with a gap of <see cref="Gap"/> pixels; as it is where none is in its way, or where the player has put them so that
    /// it would leave the display.
    /// </summary>
    public Rect2I Clear(Rect2I area)
    {
        if (!Visible)
            return area;
        Rect2I raised = area;
        foreach (TouchControl control in (_layout?.Controls ?? []).OrderByDescending(control => control.Position.Y))
        {
            var under = new Rect2I((Vector2I)control.Position.Floor(), (Vector2I)control.Size.Ceil());
            if (under.Intersects(raised))
                raised.Position = new Vector2I(raised.Position.X, under.Position.Y - Gap - raised.Size.Y);
        }

        return raised.Position.Y < 0 ? area : raised;
    }

    /// <summary>The pixels left between a control and what <see cref="Clear"/> raises above it.</summary>
    public const int Gap = 4;

    /// <summary>Lays the controls out as they now stand, in place of those there were.</summary>
    private void Lay(GameSession session)
    {
        foreach (TouchControl control in _layout?.Controls ?? [])
        {
            RemoveChild(control);
            control.QueueFree();
        }

        _heldBefore = [];
        _layout = new TouchLayout(session, (GetParent() as Hud)?.StripHeight ?? 0);
        foreach (TouchControl control in _layout.Controls)
            AddChild(control);
    }
}
