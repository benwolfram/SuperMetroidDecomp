using Engine.Core;

namespace Game.Settings;

/// <summary>
/// When play is held to the cartridge's, frame for frame: with the player's TAS SYNC on (#4375), in a movie (#5102), and
/// while one of the title's demos or the opening is played, which play recordings of the cartridge. Then play goes by the cartridge's own view, not
/// the wider display, and every option that would change what happens in play is set aside.
/// </summary>
public static class CartridgePlay
{
    /// <summary>Whether play is held to the cartridge's now.</summary>
    public static bool Holds(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        return HoldsThroughout(session) || PlaysRecording(session);
    }

    /// <summary>
    /// Whether the whole game is held to the cartridge's play, and not only the demo or the opening being played: the
    /// player has TAS SYNC on, or it is a movie. The opening and the ending are then not skipped by a button held.
    /// </summary>
    public static bool HoldsThroughout(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        return PlayerSettings.TasSync.In(session.Settings) || PlaysMovie(session);
    }

    /// <summary>Whether the game is played as a movie (<see cref="SuperMetroid.PlaysMovie"/>), which no setting of the player's changes.</summary>
    public static bool PlaysMovie(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        return session.Definition is SuperMetroid { PlaysMovie: true };
    }

    /// <summary>
    /// Whether an option that changes what happens in play takes effect now: it is set on, and play is not held to the
    /// cartridge's.
    /// </summary>
    public static bool Allows(GameSession session, FlagSetting option)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(option);
        return option.In(session.Settings) && !Holds(session);
    }

    /// <summary>Whether one of the title's demos or the opening is played now, which are recordings of the cartridge.</summary>
    public static bool PlaysRecording(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        for (GameMode? mode = session.Mode; mode is not null; mode = mode.Keeps)
        {
            if (mode is Menus.AttractDemoMode or Cinematics.Intro)
                return true;
        }

        return false;
    }
}
