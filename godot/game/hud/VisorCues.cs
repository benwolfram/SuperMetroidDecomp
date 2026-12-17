using Godot;

namespace Game;

/// <summary>
/// The timings of the visor's effects (PlayerSettings.ShowsVisorEffects), each by the update: what the HUD's shaders are
/// given for a pulse, a tear or a dropout.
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

    /// <summary>How many updates a tear lasts.</summary>
    public const int TearUpdates = 3;

    /// <summary>How hard a hit tears the HUD <paramref name="updates"/> after it, given how hard it tears at first.</summary>
    public static float Tear(int updates, float strength) =>
        updates is >= 0 and < TearUpdates ? strength * (1 - updates / (float)TearUpdates) : 0;

    /// <summary>
    /// How long ago the map began to power on, in seconds (<see cref="VisorPart.On"/>), <paramref name="updates"/> after a
    /// hit at low energy, while it drops out: hidden for two updates after the tear, then powered on again from nothing as
    /// it powers on when the style is chosen, until its overshoot has settled. None once it is back at rest.
    /// </summary>
    public static float? Dropout(int updates) => updates switch
    {
        < TearUpdates => null,
        < TearUpdates + 2 => -1,
        < DropoutUpdates => (updates - TearUpdates - 2) / 60f,
        _ => null,
    };

    /// <summary>How many updates after a hit at low energy the map's dropout ends, its power-on settled.</summary>
    public const int DropoutUpdates = TearUpdates + 2 + 36;

    /// <summary>How many updates apart the map dims to save power at low energy, and how long it stays dim.</summary>
    public const int RationUpdates = 300, RationDim = 5;

    /// <summary>How bright the map is at low energy at <paramref name="updates"/>: now and then dimmed a moment, as if power were saved for life support.</summary>
    public static float Ration(long updates) => updates % RationUpdates < RationDim ? 0.45f : 1;

    /// <summary>How many updates the alarm holds at its peak after a hit at low energy, and how long it takes to settle back.</summary>
    public const int HoldUpdates = 30, HoldEase = 12;

    /// <summary>
    /// Low energy's alarm, from nought to one, <paramref name="sinceHit"/> updates after a hit at low energy (negative for
    /// none), with <paramref name="beat"/> the alarm as it beats: held at its peak, then eased back into the beat.
    /// </summary>
    public static float Held(int sinceHit, float beat)
    {
        if (sinceHit < 0 || sinceHit >= HoldUpdates + HoldEase)
            return beat;
        if (sinceHit < HoldUpdates)
            return 1;
        return Mathf.Lerp(1, beat, Mathf.SmoothStep(0, 1, (sinceHit - HoldUpdates) / (float)HoldEase));
    }
}
