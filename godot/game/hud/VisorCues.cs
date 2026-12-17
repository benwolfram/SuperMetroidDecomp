using Godot;

namespace Game;

/// <summary>
/// The timings of the visor's effects (PlayerSettings.ShowsVisorEffects), each by the update: what the HUD's shaders are
/// given for a pulse or a roll of a readout's figures.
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

    /// <summary>How long a readout's figures take to roll to a new value: at least and at most, and per unit of the change.</summary>
    public const int RollLeast = 6, RollMost = 26;

    /// <summary>The least change a readout rolls for: a smaller one shows at once.</summary>
    public const int RollFrom = 3;

    /// <summary>How many updates a roll over <paramref name="change"/> units takes.</summary>
    public static int RollUpdates(int change) => Math.Clamp((int)Math.Round(Math.Abs(change) * 1.3), RollLeast, RollMost);

    /// <summary>The value shown <paramref name="updates"/> into a roll from <paramref name="from"/> to <paramref name="to"/> over <paramref name="lasts"/> updates.</summary>
    public static float Rolled(float from, int to, int updates, int lasts) =>
        updates >= lasts ? to : Mathf.Lerp(from, to, Mathf.SmoothStep(0, 1, updates / (float)lasts));

    /// <summary>
    /// The energy reading's roll from one value to the next, as a counter's wheels turn, by the game's update: a change
    /// of <see cref="RollFrom"/> or more rolls; a smaller one, as heat's steady drain, shows at once, or during a roll
    /// turns it without starting it over, since rolling all the while the figures would never read.
    /// </summary>
    public sealed class EnergyRoll
    {
        private float _from;
        private int _to = -1, _lasts;
        private long _start;

        /// <summary>The value shown on update <paramref name="now"/> with her energy at <paramref name="energy"/>; the first shows at once.</summary>
        public float Step(int energy, long now)
        {
            if (_to < 0)
                (_from, _to, _lasts) = (energy, energy, 0);
            if (energy != _to)
            {
                if (Math.Abs(energy - _to) < RollFrom)
                    _to = energy;
                else
                {
                    float shown = At(now);
                    (_from, _to, _start, _lasts) = (shown, energy, now, RollUpdates(energy - (int)shown));
                }
            }
            return At(now);
        }

        /// <summary>Forgets the value shown, so the next shows at once.</summary>
        public void Forget() => _to = -1;

        private float At(long now) => now - _start < _lasts ? Rolled(_from, _to, (int)(now - _start), _lasts) : _to;
    }
}
