using Godot;

namespace Game;

/// <summary>
/// The timings of the visor's effects (PlayerSettings.ShowsVisorEffects), each by the update: what the HUD's shaders are
/// given for a pulse.
/// </summary>
public static class VisorCues
{
    /// <summary>How many updates low energy's alarm beats over: a strong beat, then a weaker one.</summary>
    public const int BeatUpdates = 72;

    /// <summary>
    /// Low energy's alarm at <paramref name="updates"/>, from nought to one: a strong beat and a weaker one after it, as
    /// a heart beats.
    /// </summary>
    public static float Beat(long updates)
    {
        float phase = updates % BeatUpdates / (float)BeatUpdates;
        static float Bump(float at) => Mathf.Exp(-at * at / 0.003f);
        return Math.Max(Math.Max(Bump(phase), Bump(phase - 1)), 0.6f * Bump(phase - 0.2f));
    }

    /// <summary>How many updates the glass's heat takes to come on in full, and to go.</summary>
    public const int HeatOnUpdates = 20, HeatOffUpdates = 30;

    /// <summary>How many updates the line her suit holds against heat takes to come on in full, and to go.</summary>
    public const int ShieldUpdates = 40;

    /// <summary>
    /// A warning's level, from nought to one, an update after <paramref name="level"/>: rising toward one over
    /// <paramref name="up"/> updates while <paramref name="on"/>, else falling to nought over <paramref name="down"/>.
    /// </summary>
    public static float Eased(float level, bool on, int up, int down) =>
        Math.Clamp(level + (on ? 1f / up : -1f / down), 0, 1);
}
