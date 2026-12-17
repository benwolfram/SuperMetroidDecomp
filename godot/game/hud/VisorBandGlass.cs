using Godot;

namespace Game;

/// <summary>How a message's band on Samus's visor (<see cref="VisorBand"/>) stands at a moment of its opening or closing.</summary>
/// <remarks>
/// It powers on as the visor's other parts do (<see cref="VisorOptics.Opening"/>): a dot stretches to a line, the line opens to
/// the band, which glows too bright and flickers twice before it holds, while Samus's eye pulls it into focus and its lines are
/// typed on one after another. It closes as she looks through it: it drifts forward and blurs, flares as it collapses to a line,
/// then to a dot, leaving a fading afterglow. Once open it holds still, as the game is paused under it, only the light about and
/// behind its words alive, and its letters sparking now and then. For a player who asked for less motion it comes in and goes
/// out as a whole, and nothing of it moves. Times are in seconds.
/// </remarks>
public static class VisorBandGlass
{
    /// <summary>How much of the full focus pull is used: a light touch, so the words never look smeared.</summary>
    public const float Focus = 0.2f;

    /// <summary>How long the closing takes once begun, in seconds: it must be over within the window's closing.</summary>
    public const float ClosingSeconds = 0.3f;

    /// <summary>How long the opening takes, in seconds: from then the band holds still until it closes.</summary>
    public const float SettledSeconds = 1.5f;

    /// <summary>How much faster than its own timing the closing is played, to end within <see cref="ClosingSeconds"/>.</summary>
    private const float ClosingPace = 1.25f;

    /// <summary>How wide a line of words is, in pixels, that takes its full typing time.</summary>
    private const float LongLine = 175;

    /// <summary>How long the band takes to come in, and to go out, where nothing of it moves.</summary>
    private const float ComesIn = 0.15f;

    /// <summary>
    /// The glass at <paramref name="opened"/> seconds since the band first showed, closing for
    /// <paramref name="closing"/> seconds (none while it has not begun to close), for lines of words
    /// <paramref name="rows"/> (each its rectangle, in pixels; a line under three pixels tall is a rule); where it
    /// <paramref name="moves"/> and <paramref name="flickers"/>.
    /// </summary>
    public static GlassState At(float opened, float? closing, IReadOnlyList<Rect2> rows, bool moves = true, bool flickers = true)
    {
        ArgumentNullException.ThrowIfNull(rows);
        var typed = new float[rows.Count];
        if (!moves)
        {
            Array.Fill(typed, 1f);
            float there = closing is { } going ? 1 - Between(going, 0, ComesIn) : Between(opened, 0, ComesIn);
            return new GlassState(
                Open: 1, Across: 1, Gain: 1, Blur: 0, Scale: 1, Picture: 1, Ghost: 0, Dot: 0, Presence: there, Shown: there > 0, Typed: typed,
                Jolt: Vector2.Zero, Breath: 0, Rim: -1, Roll: 0, Grain: 0, Letters: SparksAt(0), There: there);
        }

        // The light about the words and the letters' sparks hold as they were when the closing began, so it does not pop.
        float lived = closing is { } began ? Math.Max(0, opened - began) : opened;
        (float breath, float rim, float roll, float grain) = Life(lived);
        Sparks sparks = SparksAt(flickers ? lived : 0);
        if (!flickers)
            (breath, grain) = (0, 0);
        if (closing is { } real)
        {
            float tc = real * ClosingPace, drift = VisorOptics.EaseOut(tc / 0.2f);
            Array.Fill(typed, 1f);
            float gone = 0.22f;
            return new GlassState(
                Open: Math.Max(0.02f, 1 - EaseIn(Between(tc, 0.12f, 0.21f))),
                Across: tc < 0.21f ? 1 : 1 - EaseIn((tc - 0.21f) / 0.07f),
                Gain: 1 + 1.6f * Between(tc, 0.12f, 0.21f),
                Blur: 0.016f * drift * Focus,
                Scale: 1 + 0.1f * drift * Focus,
                Picture: 1,
                Ghost: tc > gone ? 0.3f * MathF.Exp(-(tc - gone) * 12) : 0,
                Dot: Between(tc, 0.22f, 0.27f) * MathF.Exp(-Math.Max(0, tc - 0.28f) * 7),
                Presence: 1 - Between(tc, 0.12f, 0.28f),
                Shown: tc < 0.28f,
                Typed: typed,
                Jolt: Vector2.Zero,
                Breath: breath,
                Rim: rim,
                Roll: roll,
                Grain: grain,
                Letters: sparks);
        }

        float to = Math.Min(opened, SettledSeconds), since = Math.Max(0, to - 0.07f);
        float pull = Math.Min(1.06f, 1 - MathF.Exp(-since * 4.5f) * MathF.Cos(since * 7));
        float settle = Between(to, 0.2f, 1.05f);
        (float across, float open, float gain) = VisorOptics.Opening(to);
        if (flickers && to is (> 0.27f and < 0.3f) or (> 0.37f and < 0.39f))
            gain *= 0.3f;
        for (int row = 0; row < rows.Count; row++)
        {
            bool rule = rows[row].Size.Y < 3;
            float start = 0.24f + 0.045f * row, takes = rule ? 0.14f : 0.06f + 0.12f * rows[row].Size.X / LongLine;
            typed[row] = Between(to, start, start + takes);
        }

        return new GlassState(
            Open: open,
            Across: across,
            Gain: gain,
            Blur: 0.02f * (1 - settle * settle * (3 - 2 * settle)) * Focus,
            Scale: 1 + 0.16f * (1 - pull) * Focus,
            Picture: Between(to, 0.2f, 0.28f),
            Ghost: 0,
            Dot: 0,
            Presence: Math.Min(1, to / 0.15f),
            Shown: true,
            Typed: typed,
            Jolt: to is > 0 and < 1.5f
                ? new Vector2(0.004f * MathF.Exp(-to * 6) * MathF.Sin(to * 19), -0.012f * MathF.Exp(-to * 6) * MathF.Sin(to * 24))
                : Vector2.Zero,
            Breath: breath,
            Rim: rim,
            Roll: roll,
            Grain: grain,
            Letters: sparks);
    }

    /// <summary>How long one breath of the glass's light takes, once open, in seconds.</summary>
    public const float BreathSeconds = 3.6f;

    /// <summary>How often a light runs along the band's edges, once open, in seconds, and how long it takes to cross.</summary>
    public const float RimEvery = 5f, RimSeconds = 1.1f;

    /// <summary>How long the faint bright bar behind the words takes to roll once down the band, in seconds.</summary>
    public const float RollSeconds = 7f;

    /// <summary>How many times a second the glass's faint grain changes.</summary>
    public const float GrainRate = 12;

    /// <summary>
    /// The life of the glass at <paramref name="opened"/> seconds: from when it shows, where a faint bright bar rolling
    /// down behind the words stands (nought to one, top to bottom) and which grain the glass shows; once open, how far
    /// into its breath the halo, background and edges are (nought to one, beginning at nought), and where along the edges
    /// a running light stands (a fraction of the screen's width, under nought for none). The words' own light never
    /// changes and nothing moves them, so they read as steadily as ever.
    /// </summary>
    internal static (float Breath, float Rim, float Roll, float Grain) Life(float opened)
    {
        float roll = opened / RollSeconds % 1, grain = MathF.Floor(opened * GrainRate);
        if (opened < SettledSeconds)
            return (0, -1, roll, grain);
        float since = opened - SettledSeconds;
        float breath = 0.5f - 0.5f * MathF.Cos(since * MathF.Tau / BreathSeconds);
        float run = (since - 1.5f) % RimEvery;
        float rim = since >= 1.5f && run < RimSeconds ? -0.1f + 1.2f * EaseInOut(run / RimSeconds) : -1;
        return (breath, rim, roll, grain);
    }

    /// <summary>How many times a second the letters' dots that spark are picked anew.</summary>
    public const float SparkRate = 5;

    /// <summary>How large a share of the letters' dots sparks at each turn, and how much brighter one is at its height.</summary>
    public const float SparkShare = 0.007f, SparkGain = 0.9f;

    /// <summary>How many times a second a letter may flare, how large a share of letters does, and how bright and quickly it fades.</summary>
    public const float FlareRate = 1.5f, FlareShare = 0.018f, FlareGain = 0.6f, FlareFade = 1.8f;

    /// <summary>
    /// The letters' sparks at <paramref name="opened"/> seconds, once open (<see cref="Sparks"/>): which turn of dots
    /// sparks and how far through its swell; which turn of letters flares and how bright the flares of this turn and the
    /// last are as they fade. None until the band is open, so the typing is not spoiled.
    /// </summary>
    internal static Sparks SparksAt(float opened)
    {
        if (opened < SettledSeconds)
            return new Sparks(-1, 0, -1, 0, 0);
        float since = opened - SettledSeconds;
        float turn = since * SparkRate, flare = since * FlareRate, age = flare - MathF.Floor(flare);
        return new Sparks(
            MathF.Floor(turn), SparkGain * MathF.Sin(MathF.PI * (turn - MathF.Floor(turn))),
            MathF.Floor(flare), FlareGain * MathF.Exp(-age * FlareFade), flare >= 1 ? FlareGain * MathF.Exp(-(age + 1) * FlareFade) : 0);
    }

    private static float EaseInOut(float x) => x * x * (3 - 2 * x);

    private static float EaseIn(float x) => MathF.Pow(Math.Clamp(x, 0, 1), 3);

    private static float Between(float t, float from, float to) => Math.Clamp((t - from) / (to - from), 0, 1);

    /// <summary>The most lines of words the shader reveals one by one; any more show with the last.</summary>
    public const int MostRows = 16;
}

/// <summary>A band on the glass at one moment (<see cref="VisorBandGlass.At"/>).</summary>
/// <param name="Open">How far open the band is about its middle line, from almost nought (a line) to one.</param>
/// <param name="Across">How far across the screen the band reaches from its middle, from nought to one.</param>
/// <param name="Gain">How bright the words are against their own light: over one as the projector overshoots.</param>
/// <param name="Blur">How far out of focus the words are, as a fraction of the screen.</param>
/// <param name="Scale">How much larger than at rest the band stands, out of focus.</param>
/// <param name="Picture">How far the item's picture has come in, from nought to one.</param>
/// <param name="Ghost">How bright the afterglow of the words is.</param>
/// <param name="Dot">How bright the dot the band closes to is.</param>
/// <param name="Presence">How much the glass's edges darken, from nought to one, as the band comes and goes.</param>
/// <param name="Shown">Whether the band shows at all.</param>
/// <param name="Typed">How much of each line of words is typed, from nought to one.</param>
/// <param name="Jolt">How far the band is knocked from its place as the item is picked up, as a fraction of the screen.</param>
/// <param name="Breath">How far into its breath the light about the words and the band's edges is, from nought to one.</param>
/// <param name="Rim">Where along the band's edges a running light stands, as a fraction of the screen's width; under nought for none.</param>
/// <param name="Roll">Where the faint bar rolling down behind the words stands, from nought (the band's top) to one.</param>
/// <param name="Grain">Which of the glass's grains shows: a new number for each.</param>
/// <param name="Letters">How the letters spark.</param>
/// <param name="There">How much of the whole band is there, for one that comes in and goes out as a whole.</param>
public readonly record struct GlassState(
    float Open, float Across, float Gain, float Blur, float Scale, float Picture, float Ghost, float Dot, float Presence, bool Shown,
    float[] Typed, Vector2 Jolt, float Breath, float Rim, float Roll, float Grain, Sparks Letters, float There = 1);

/// <summary>How the letters on the glass spark at one moment (<see cref="VisorBandGlass.SparksAt"/>).</summary>
/// <param name="Turn">Which turn of the letters' dots sparks: a new number for each; under nought for none.</param>
/// <param name="Glow">How much brighter a sparking dot is, swelling from nought and back within its turn.</param>
/// <param name="Flare">Which turn of letters flares: a new number for each; under nought for none.</param>
/// <param name="FlareGlow">How much brighter a letter flaring this turn is, fading.</param>
/// <param name="Fading">How much brighter a letter that flared the turn before still is.</param>
public readonly record struct Sparks(float Turn, float Glow, float Flare, float FlareGlow, float Fading);
