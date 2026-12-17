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
    /// Where a readout of play's own, as a station's (<see cref="StationReadout"/>), stands on <paramref name="display"/>:
    /// the middle of the top of its letters, in the HUD's pixels, the standard screen's with the display's middle at its
    /// middle. By default at the top centre, as high as the HUD leaves room, under its strip where it has one.
    /// </summary>
    public virtual Vector2I TopReadoutAt(ShownView display) => new(GameSession.StandardScreen.X / 2, StripHeight + 12);

    /// <summary>
    /// Whether a readout of play's own shows now: it takes the place of what the HUD shows where it stands, as
    /// the escape's countdown, which shows again as the readout goes. Set by the readout.
    /// </summary>
    public bool TopReadoutShows { get; set; }

    /// <summary>Called as each room is set up and after each update of play, to show things as they now are.</summary>
    public abstract void Refresh(GameSession session, Room room);

    /// <summary>
    /// The controls on the screen over play (#4627): places on the HUD the pointer presses, as it now shows them, each
    /// pressing its intents (<see cref="ScreenControl"/>).
    /// </summary>
    protected abstract IEnumerable<ScreenControl> Controls { get; }

    /// <summary>
    /// <paramref name="input"/> with what the controls laid over play on a touch screen answer, by the fingers on them
    /// (#4814): as it is for a game, or while there are none.
    /// </summary>
    protected abstract GameInput WithTouchControls(GameInput input);

    /// <summary>
    /// Whether the controls on the screen are shown and held: over play the player plays, and not over a demo, which a
    /// recording plays (#4835).
    /// </summary>
    public bool ShowsControls { get; set; } = true;

    /// <summary>
    /// <paramref name="input"/> with what the controls shown on the screen ask for, which play is then played with: held and
    /// pressed by the pointer for the update it is pressed on one, each press of it a press of its own; and what the touch
    /// controls answer (<see cref="WithTouchControls"/>).
    /// </summary>
    public GameInput WithControlsHeld(GameInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (!ShowsControls)
            return input;
        if (input.Pointer is { Pressed: true, At: { } at })
        {
            List<GameAction> pressed = [.. Controls.Where(control => control.IsVisibleInTree()).SelectMany(control => control.PressedBy(Pointer.OnItem(control, at)))];
            if (pressed.Count > 0)
                input = input.With(pressed, pressed);
        }

        return WithTouchControls(input);
    }
}
