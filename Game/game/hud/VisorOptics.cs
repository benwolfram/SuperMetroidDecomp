using Engine.Configuration;
using Engine.Core;
using Engine.Shared;
using Game.Settings;

namespace Game;

/// <summary>
/// What all that is seen on Samus's visor has in common, what is lit on it (<see cref="VisorGlass"/>) and the messages' band
/// (<see cref="VisorBandGlass"/>): how the glass curves and darkens toward its corners, how a part of it powers on and off,
/// and what of it holds still for a player who asked for that.
/// </summary>
public static class VisorOptics
{
    /// <summary>
    /// What the visor's shaders share: where what is seen at a place of the screen lies on the glass, curved by so much; and
    /// how dark the room is there, none of it in the middle. The glass is seen from inside, so it curves around the eye: what
    /// is on it bows toward the middle of each edge, and its corners stay in the screen's corners.
    /// </summary>
    public const string Shared = """

vec2 bend(vec2 q, float k) { vec2 p = q - 0.5; return 0.5 + p * (1.0 - k * dot(p, p)) / (1.0 - 0.5 * k); }
float corners(vec2 q) { return 0.55 * smoothstep(0.25, 0.65, length((q - 0.5) * vec2(1.0, 0.8))); }

""";

    /// <summary>
    /// How much nearer the middle the glass curved by <paramref name="k"/> shows what lies at its middle; nothing in its
    /// corners moves, so this is the furthest it moves anything.
    /// </summary>
    public static float Nearest(float k) => 1 - 0.5f * k;

    /// <summary>How long a part takes to power on, in seconds: from then it is open, a flare dying away.</summary>
    public const float OpenSeconds = Dot + Opens;

    private const float Dot = 0.07f, Opens = 0.13f, Line = 0.04f;

    /// <summary>
    /// How far open a part is across and down <paramref name="seconds"/> after it began to power on, and how bright: a dot
    /// stretches to a line, and the line opens, with a flare as it settles. Nothing before it begins.
    /// </summary>
    public static (float Across, float Down, float Gain) Opening(float seconds)
    {
        if (seconds < 0)
            return (0, 0, 1);
        float across = EaseOut(seconds / Dot);
        float down = seconds < Dot ? Line : Math.Max(Line, EaseOut((seconds - Dot) / Opens));
        return (across, down, seconds > OpenSeconds ? 1 + 1.1f * MathF.Exp(-(seconds - OpenSeconds) * 9) : 1);
    }

    /// <summary>How far open a part is <paramref name="seconds"/> after it began to power off: it closes to a line, the line to a dot, and it is gone.</summary>
    public static (float Across, float Down, float Gain) Closing(float seconds)
    {
        const float closes = 0.05f, shrinks = 0.04f;
        if (seconds <= 0)
            return (1, 1, 1);
        return seconds >= closes + shrinks ? (0, 0, 1)
            : (1 - Math.Clamp((seconds - closes) / shrinks, 0, 1), Math.Max(Line, 1 - Math.Clamp(seconds / closes, 0, 1)), 1);
    }

    /// <summary>Whether what is on the visor moves, as it powers on, shifts with Samus and is typed, and flickers and pulses: not with REDUCED MOTION on.</summary>
    public static bool Moves(IConfiguration settings) => !settings.Get<DisplaySettings>().ReducedMotion;


    /// <summary>How far a change has come at <paramref name="t"/> of it, quick at first and slow at its end.</summary>
    internal static float EaseOut(float t) => 1 - MathF.Pow(1 - Math.Clamp(t, 0, 1), 3);
}
