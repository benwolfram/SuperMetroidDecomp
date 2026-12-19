using Engine.Core;
using Engine.Input;
using Game.Data;

namespace Game.Settings;

/// <summary>
/// DOWN ROLLS UP: whether down pressed while she is crouched curls her into the ball, as it does on the cartridge. The
/// player may turn it off (<see cref="PlayerSettings.DownKeepsCrouch"/>) only where something else still rolls her up: the
/// style played has a MORPH input on a button. CLASSIC has none, and play held to the cartridge's goes by CLASSIC, so it
/// is held on there.
/// </summary>
public static class DownRollsUp
{
    /// <summary>
    /// Whether it is held on now, whatever the player set: play is held to the cartridge's
    /// (<see cref="CartridgePlay.Holds"/>), or the style played has no MORPH on a button, and down is the only way to roll up.
    /// </summary>
    public static bool IsHeld(GameSession session) => CartridgePlay.Holds(session) || !MorphHasAButton(session);

    /// <summary>Whether down pressed while she is crouched rolls her up now: unless the player has turned it off where they may.</summary>
    public static bool Now(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        return !PlayerSettings.DownKeepsCrouch.In(session.Settings) || IsHeld(session);
    }

    /// <summary>Whether the style played has a MORPH input, and the player has given it a button.</summary>
    public static bool MorphHasAButton(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        ControlScheme play = session.Schemes.Play;
        return play.Has(Actions.Morph.Name) && session.Schemes.Mapping.ButtonsOf(play, Actions.Morph.Name).Count > 0;
    }
}
