using Godot;

namespace Engine.Ui;

/// <summary>
/// How a band seen on the visor's glass (<see cref="VisorBand"/>) stands at a moment of its opening or
/// closing, and the shader that draws it: the band's words, recoloured to the visor's cyan, projected on curved glass
/// over the room.
/// </summary>
/// <remarks>
/// It powers on as a projector does: a dot stretches to a line, the line opens to the band, which glows too bright and
/// flickers twice before it holds, while Samus's eye pulls it into focus and its lines are typed on one after another.
/// It closes as she looks through it: it drifts forward and blurs, flares as it collapses to a line, then to a dot,
/// leaving a fading afterglow. Once open it holds still, as the game is paused under it, only the light about and behind its words alive, and its letters sparking now and then. Times are in seconds.
/// </remarks>
public static class VisorGlass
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

    /// <summary>
    /// The glass at <paramref name="opened"/> seconds since the band first showed, closing for
    /// <paramref name="closing"/> seconds (none while it has not begun to close), for lines of words
    /// <paramref name="rows"/> (each its rectangle, in pixels; a line under three pixels tall is a rule).
    /// </summary>
    public static GlassState At(float opened, float? closing, IReadOnlyList<Rect2> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        var typed = new float[rows.Count];
        // The light about the words and the letters' sparks hold as they were when the closing began, so it does not pop.
        float lived = closing is { } began ? Math.Max(0, opened - began) : opened;
        (float breath, float rim, float roll, float grain) = Life(lived);
        Sparks sparks = SparksAt(lived);
        if (closing is { } real)
        {
            float tc = real * ClosingPace, drift = EaseOut(tc / 0.2f);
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
        float gain = 1 + (to > 0.2f ? 1.3f * MathF.Exp(-(to - 0.2f) * 9) : 0);
        if (to is > 0.27f and < 0.3f or > 0.37f and < 0.39f)
            gain *= 0.3f;
        for (int row = 0; row < rows.Count; row++)
        {
            bool rule = rows[row].Size.Y < 3;
            float start = 0.24f + 0.045f * row, takes = rule ? 0.14f : 0.06f + 0.12f * rows[row].Size.X / LongLine;
            typed[row] = Between(to, start, start + takes);
        }

        return new GlassState(
            Open: to < 0.07f ? 0.02f : Math.Max(0.02f, EaseOut((to - 0.07f) / 0.15f)),
            Across: EaseOut(to / 0.07f),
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

    private static float Clamp(float x) => Math.Clamp(x, 0, 1);

    private static float EaseOut(float x) => 1 - MathF.Pow(1 - Clamp(x), 3);

    private static float EaseIn(float x) => MathF.Pow(Clamp(x), 3);

    private static float Between(float t, float from, float to) => Clamp((t - from) / (to - from));

    /// <summary>The most lines of words the shader reveals one by one; any more show with the last.</summary>
    public const int MostRows = 12;

    /// <summary>
    /// Draws the room (the screen as drawn so far) with the band's words (<c>hud</c>, a picture the size of the screen)
    /// on the glass over it. Positions are fractions of the screen; <c>pixel</c> is one of the standard screen's pixels.
    /// </summary>
    public const string Code = """
        shader_type canvas_item;
        render_mode unshaded;
        uniform sampler2D screen : hint_screen_texture, filter_linear;
        uniform sampler2D hud : filter_linear;
        uniform float open_y;
        uniform float across;
        uniform float gain;
        uniform float blur;
        uniform float pull;
        uniform float picture;
        uniform float ghost;
        uniform float dot_glow;
        uniform float presence;
        uniform float shown;
        uniform vec2 jolt;
        uniform float breath;
        uniform float rim;
        uniform float roll;
        uniform float grain;
        uniform float warm;
        uniform float spark;
        uniform float spark_glow;
        uniform float spark_share;
        uniform float flare;
        uniform float flare_glow;
        uniform float flare_fading;
        uniform float flare_share;

        // A number from nought to one for a place on the glass at a turn (a spark's or a flare's), alike each time asked.
        // Turns are wrapped so the sine stays small enough to scatter well however long the band is open.
        float pick(vec2 at, float turn) { return fract(sin(dot(at, vec2(12.9898, 78.233)) + mod(turn, 512.0) * 0.731) * 43758.5453); }
        uniform vec2 pixel;
        uniform float centre_y;
        uniform float half_height;
        uniform vec4 picture_rect;
        uniform vec4 rows[12];
        uniform float typed[12];
        uniform int row_count;

        // The words' own colours turned to the visor's cyan: the amber title brightest, white words cyan, grey dim.
        vec3 cyan(vec3 c) {
            float l = max(c.r, max(c.g, c.b));
            if (c.r > c.g + 0.2) return vec3(0.68, 1.0, 0.97) * l;
            if (c.g > c.r + 0.15 && c.g > c.b + 0.15) return vec3(0.37, 0.94, 0.88) * l;
            if (l < 0.86 && abs(c.r - c.b) < 0.12) return vec3(0.2, 0.64, 0.6) * l / 0.74;
            return vec3(0.37, 0.94, 0.88) * l;
        }

        vec3 words(vec2 at) { vec4 m = texture(hud, at); return cyan(m.rgb) * m.a; }

        vec2 bend(vec2 q, float k) { vec2 p = q - 0.5; return 0.5 + p * (1.0 + k * dot(p, p)); }

        void fragment() {
            vec2 s = SCREEN_UV;
            vec3 room = texture(screen, s).rgb;
            vec2 q = bend(s - jolt, 0.18);
            vec2 middle = vec2(0.5, centre_y);
            q = middle + (q - middle) / pull;
            float d = abs(q.y - centre_y);
            float inside = step(d, half_height * open_y) * step(abs(q.x - 0.5), across) * shown;
            vec2 cq = vec2(q.x, centre_y + (q.y - centre_y) / max(open_y, 0.02));

            vec3 colour;
            if (blur > 0.0001) {
                vec3 sum = words(cq);
                for (int i = 0; i < 8; i++) {
                    float a = float(i) * 0.785;
                    sum += words(cq + vec2(cos(a), sin(a)) * blur * vec2(0.5625, 1.0));
                }
                colour = sum / 9.0;
            } else {
                float fringe = 0.0016 * (1.0 + 4.0 * abs(q.x - 0.5));
                colour = vec3(words(cq + vec2(fringe, 0.0)).r, words(cq).g, words(cq - vec2(fringe, 0.0)).b);
            }

            // How much of this pixel's line is typed, the cursor at its end, and the picture's flash as it comes.
            float reveal = 0.0, cursor = 0.0, flash = 0.0;
            if (all(greaterThanEqual(cq, picture_rect.xy - pixel * 1.5)) && all(lessThanEqual(cq, picture_rect.zw + pixel * 1.5))) {
                reveal = step(0.001, picture);
                flash = (1.0 - picture) * reveal * 1.6;
            } else {
                for (int i = 0; i < 12; i++) {
                    if (i >= row_count) break;
                    vec4 l = rows[i];
                    if (cq.y < l.y - pixel.y || cq.y > l.w + pixel.y) continue;
                    float p = typed[i];
                    if (l.w - l.y < 3.0 * pixel.y) {
                        float w = (l.z - l.x) * 0.5;
                        reveal = step(abs(cq.x - l.x - w), w * p) * step(0.001, p);
                    } else {
                        float edge = l.x - 4.0 * pixel.x + (l.z - l.x + 8.0 * pixel.x) * p;
                        reveal = step(cq.x, edge) * step(0.001, p);
                        cursor = step(edge - 3.0 * pixel.x, cq.x) * step(cq.x, edge) * step(p, 0.999) * step(0.001, p)
                            * step(l.y, cq.y) * step(cq.y, l.w);
                    }
                }
            }

            // The background's lines drift down, twenty-eight rows each roll of the bar (four a second; even, so each roll ends
            // where the next begins), drawn soft so they slide rather than strobe.
            float row = 0.5 + 0.5 * sin((q.y / pixel.y - roll * 28.0) * 3.14159);
            vec3 band = vec3(0.016, 0.08, 0.085) * (1.0 + 0.7 * row) * (1.0 + 0.6 * breath) * inside;
            // Behind the words only: a faint bar rolling down the band and a fine grain, as a projector's light hums.
            float down = (q.y - centre_y + half_height) / (2.0 * half_height);
            float off = fract(down - roll + 0.5) - 0.5;
            band += vec3(0.03, 0.1, 0.1) * exp(-off * off / 0.03) * inside;
            vec2 speck = floor(q / pixel);
            band += vec3(0.01, 0.027, 0.027) * fract(sin(dot(speck, vec2(12.9898, 78.233)) + mod(grain, 512.0) * 7.13) * 43758.5453) * inside;
            float edge = abs(d - half_height * open_y);
            float running = rim < -0.5 ? 0.0 : smoothstep(0.16, 0.0, abs(q.x - rim));
            band += vec3(0.37, 0.94, 0.88) * smoothstep(0.0045 + blur, 0.0015, edge) * (1.0 - 30.0 * blur)
                * step(abs(q.x - 0.5), across) * step(0.01, open_y) * (0.65 + 0.5 * breath) * shown;
            band += vec3(0.68, 1.0, 0.97) * smoothstep(0.006, 0.0015, edge) * running * step(abs(q.x - 0.5), across) * 0.35 * shown;

            float lit = inside * reveal * gain * (1.0 - 25.0 * blur);
            // The letters' sparks: now and then a dot of a letter swells and fades, and a soft glow the size of a letter
            // wells up about one and dies away. Only light: nothing about the words moves.
            vec2 dot_at = floor(cq / pixel);
            float lively = 1.0;
            if (spark_glow > 0.0 && pick(dot_at, spark) < spark_share)
                lively += spark_glow;
            if (flare_glow + flare_fading > 0.0) {
                vec2 size = pixel * vec2(6.0, 8.0), cell = floor(cq / size);
                for (int dx = -1; dx <= 1; dx++)
                    for (int dy = -1; dy <= 1; dy++) {
                        vec2 near = cell + vec2(float(dx), float(dy));
                        vec2 away = (cq - (near + 0.5) * size) / pixel;
                        float soft = exp(-dot(away, away) / 9.0);
                        if (pick(near, flare) < flare_share) lively += flare_glow * soft;
                        if (pick(near, flare - 1.0) < flare_share) lively += flare_fading * soft;
                    }
            }
            lit *= lively;
            vec3 text = colour * lit + colour * flash * inside + vec3(0.68, 1.0, 0.97) * cursor * inside * 0.85;
            vec3 glow = vec3(0.0);
            for (int i = 0; i < 12; i++) {
                float a = float(i) * 0.5236;
                glow += words(cq + vec2(cos(a), sin(a)) * vec2(0.0035, 0.006));
            }
            text += glow / 12.0 * (0.3 + 0.7 * breath) * lit;
            text += words(cq + vec2(0.006, 0.008)) * 0.18 * lit;
            text += words(q) * vec3(0.4, 1.0, 0.72) * ghost * (1.0 - min(lit, 1.0));
            text *= 0.84 + 0.16 * sin(FRAGCOORD.y * 3.14159 / 1.6);

            vec3 seen = room * (1.0 - 0.7 * inside) * (1.0 - 0.7 * inside);
            vec3 outc = band + text * 1.15;
            if (open_y > 0.0 && open_y < 1.0) {
                float line = smoothstep(0.0025, 0.0, abs(d - half_height * open_y)) * step(abs(q.x - 0.5), across);
                outc += vec3(0.68, 1.0, 0.97) * line * (1.0 - open_y) * 1.5 * shown;
            }
            float r = length((q - middle) * vec2(1.0, 0.5625));
            outc += vec3(0.68, 1.0, 0.97) * dot_glow * (smoothstep(0.006, 0.0, r) * 1.5 + smoothstep(0.05, 0.0, r) * 0.35);
            // A notice's glass is orange: the visor's light, not the room behind it, turned from cyan to amber.
            outc = mix(outc, vec3(outc.g, outc.g * 0.62, outc.r * 0.2), warm) + seen;
            vec2 p = s - 0.5;
            outc *= 1.0 - 0.55 * presence * smoothstep(0.25, 0.62, length(p * vec2(1.0, 0.8)));
            COLOR = vec4(outc, 1.0);
        }
        """;
}

/// <summary>A band on the glass at one moment (<see cref="VisorGlass.At"/>).</summary>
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
public readonly record struct GlassState(
    float Open, float Across, float Gain, float Blur, float Scale, float Picture, float Ghost, float Dot, float Presence, bool Shown,
    float[] Typed, Vector2 Jolt, float Breath, float Rim, float Roll, float Grain, Sparks Letters);

/// <summary>How the letters on the glass spark at one moment (<see cref="VisorGlass.SparksAt"/>).</summary>
/// <param name="Turn">Which turn of the letters' dots sparks: a new number for each; under nought for none.</param>
/// <param name="Glow">How much brighter a sparking dot is, swelling from nought and back within its turn.</param>
/// <param name="Flare">Which turn of letters flares: a new number for each; under nought for none.</param>
/// <param name="FlareGlow">How much brighter a letter flaring this turn is, fading.</param>
/// <param name="Fading">How much brighter a letter that flared the turn before still is.</param>
public readonly record struct Sparks(float Turn, float Glow, float Flare, float FlareGlow, float Fading);
