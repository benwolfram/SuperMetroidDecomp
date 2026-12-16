using Engine.Core;
using Engine.Input;
using Engine.World;
using Godot;

namespace Engine.Ui;

/// <summary>
/// What is shown over play: the player's energy, what they carry, where they are. The engine keeps a game's own one
/// on screen while its game is played and tells it when to show itself again; it changes nothing it shows.
/// </summary>
public abstract partial class GameHud : ScreenLayer
{
    /// <summary>Called once as play begins, before the first room is set up.</summary>
    public virtual void Present(GameSession session)
    {
    }

    /// <summary>How tall the HUD's strip along the top of the screen is, in pixels; nought for a HUD with none.</summary>
    public virtual int StripHeight => 0;

    /// <summary>
    /// How far down the top of the letters of a readout of play's own, as a station's work, stands at the top centre
    /// of the standard screen: as high as the HUD leaves room, under its strip where it has one.
    /// </summary>
    public virtual int TopReadoutY => StripHeight + 12;

    /// <summary>
    /// Whether a readout of play's own shows at the top centre now: it takes the place of what the HUD shows there, as
    /// the escape's countdown, which shows again as the readout goes. Set by the readout.
    /// </summary>
    public bool TopReadoutShows { get; set; }

    /// <summary>Called as each room is set up and after each update of play, to show things as they now are.</summary>
    public abstract void Refresh(GameSession session, Room room);

    /// <summary>
    /// The controls on the screen over play (#4627, #4814): places on the HUD the pointer presses and fingers hold, as it
    /// now shows them, each holding its actions (<see cref="ScreenControl"/>).
    /// </summary>
    protected abstract IEnumerable<ScreenControl> Controls { get; }

    /// <summary>The actions the fingers held through the controls in the update before.</summary>
    private IReadOnlySet<GameAction> _heldByFingers = new HashSet<GameAction>();

    /// <summary>
    /// Whether the controls on the screen are shown and held: over play the player plays, and not over a demo, which a
    /// recording plays (#4835).
    /// </summary>
    public bool ShowsControls { get; set; } = true;

    /// <summary>
    /// <paramref name="input"/> with the actions the controls shown hold, which play is then played with: held by the
    /// fingers on them, newly pressed where the fingers did not hold them in the update before, as a button's are; and
    /// held and pressed by the pointer for the update it is pressed on one, each press of it a press of its own.
    /// </summary>
    public GameInput WithControlsHeld(GameInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (!ShowsControls)
            return input;
        var byFingers = new HashSet<GameAction>();
        var byPointer = new HashSet<GameAction>();
        foreach (ScreenControl control in Controls)
        {
            if (!control.IsVisibleInTree())
                continue;
            byFingers.UnionWith(control.HeldBy([.. input.Touches.Select(touch => (touch.Finger, Pointer.OnItem(control, touch.At)))]));
            if (input.Pointer is { Pressed: true, At: { } pressedAt })
                byPointer.UnionWith(control.PressedBy(Pointer.OnItem(control, pressedAt)));
        }

        var pressed = byFingers.Where(action => !_heldByFingers.Contains(action)).Union(byPointer).ToList();
        _heldByFingers = byFingers;
        return byFingers.Count == 0 && byPointer.Count == 0 ? input : input.With(byFingers.Union(byPointer), pressed);
    }
}
