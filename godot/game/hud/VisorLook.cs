using Engine.Core;
using Godot;

namespace Game;

/// <summary>
/// A part of what is lit on the visor: where it lies, how long ago it began to power on and to power off, in seconds (less
/// than nought: not yet), and how far its light is turned to the alarm's red. One of no size is not there.
/// </summary>
public readonly record struct VisorPart(Rect2I Area, float On, float Off = -1, float Red = 0);

/// <summary>
/// What is drawn as light on Samus's visor: pictures go through a group whose shader curves them with the glass, shifts them
/// with Samus, lays a fringe, a faint glow and rows over them, and lets the room through, each part of them powering on and
/// off by itself. The HUD is lit so (<see cref="VisorHud"/>), and the game over page and the warning at Ceres, a part a line.
/// </summary>
public static class VisorLook
{
    /// <summary>The most parts the shader lights.</summary>
    public const int MostParts = 8;

    private const string GroupShader = """
shader_type canvas_item;
render_mode unshaded, blend_premul_alpha;
uniform sampler2D hud : hint_screen_texture, filter_linear, repeat_disable;
uniform vec4 parts[8];
uniform vec4 shown[8];
uniform int part_count = 0;
uniform vec2 motion;
uniform vec2 screen_px = vec2(426.0, 240.0);
uniform float breath = 1.0;
""" + VisorOptics.Shared + """
const float STRENGTH = 0.7, GLOW = 0.18, DEPTH = 0.135;

vec4 H(vec2 q) { return textureLod(hud, q, 0.0); }

void fragment() {
	vec2 q = bend(SCREEN_UV - motion / screen_px, 0.22);
	int part = -1;
	for (int i = 0; i < part_count; i++) {
		vec4 R = parts[i];
		if (q.x > R.x && q.x < R.z && q.y > R.y && q.y < R.w) part = i;
	}
	COLOR = vec4(0.0);
	if (part >= 0) {
		vec4 r = parts[part], state = shown[part];
		vec2 c = (r.xy + r.zw) * 0.5, hb = (r.zw - r.xy) * 0.5;
		float vis = step(abs(q.x - c.x), hb.x * state.x) * step(abs(q.y - c.y), hb.y * state.y);
		vec2 cq = vec2(q.x, c.y + (q.y - c.y) / max(state.y, 0.04));
		float ca = 0.0005 * (1.0 + 2.0 * abs(q.x - 0.5));
		vec4 m = H(cq);
		vec3 col = vec3(H(cq + vec2(ca, 0.0)).r, m.g, H(cq - vec2(ca, 0.0)).b);
		// The alarm's red: hot toward white at the letters' middles so they read at once, its glow breathing.
		float red = state.w, bright = dot(col, vec3(0.3, 0.55, 0.15));
		vec3 alarm_red = mix(vec3(1.0, 0.22, 0.14), vec3(1.0, 0.72, 0.62), clamp(bright * 0.7, 0.0, 1.0)) * (0.85 + 0.5 * bright) * m.a;
		col = mix(col, alarm_red, red);
		// What is drawn whole is light, which lets the room through; what is drawn in part is the dark edge about it.
		float solid = smoothstep(0.6, 1.0, m.a);
		vec3 around = (H(cq + vec2(0.0042, 0.0078)) + H(cq + vec2(-0.0042, 0.0078)) + H(cq + vec2(0.0042, -0.0078)) + H(cq - vec2(0.0042, 0.0078))).rgb / 4.0;
		around = mix(around, vec3(dot(around, vec3(0.33))) * vec3(1.0, 0.24, 0.16) * 1.5, red) * mix(1.0, breath, red);
		vec3 light = col + (min(around, vec3(0.6)) * 1.4 * GLOW + mix(H(cq + vec2(0.004, 0.007)).rgb, col, red) * 0.4 * DEPTH) * (1.0 - solid);
		light *= vis * state.z * (1.0 - 0.4 * step(0.6, fract(cq.y * screen_px.y))) * (1.0 + 0.3 * STRENGTH);
		if (state.y > 0.0 && state.y < 1.0) {
			float e = (1.0 - smoothstep(0.0, 0.003, abs(abs(q.y - c.y) - hb.y * state.y))) * step(abs(q.x - c.x), hb.x * state.x);
			light += vec3(1.0, 0.97, 0.85) * e * (1.0 - state.y) * 1.4;
		}
		COLOR = vec4(light, clamp(mix(m.a, (1.0 - 0.8 * STRENGTH) * state.z, solid) * vis, 0.0, 1.0));
	}
}
""";

    /// <summary>A group whose children are lit on the visor, once it is told how (<see cref="Light"/>).</summary>
    public static CanvasGroup Group() => Lit(new CanvasGroup { Name = "Visor" });

    /// <summary>Has <paramref name="group"/>'s children lit on the visor.</summary>
    internal static T Lit<T>(T group) where T : CanvasGroup
    {
        // The glass moves what lies near the display's edges inward, so the group reaches past what it draws.
        (group.FitMargin, group.ClearMargin) = (30, 30);
        group.Material = new ShaderMaterial { Shader = KeptShaders.Of(GroupShader) };
        return group;
    }

    /// <summary>
    /// Lights <paramref name="parts"/> of what <paramref name="group"/> draws, in its own pixels, each a little past its area,
    /// by <paramref name="margin"/>, so that its light's edge shows; shifted by <paramref name="motion"/> pixels, the alarm's
    /// glow as bright as <paramref name="breath"/>.
    /// </summary>
    /// <exception cref="ArgumentException">They are more than the visor lights.</exception>
    public static void Light(CanvasGroup group, IReadOnlyList<VisorPart> parts, int margin, Vector2I motion = default, float breath = 1)
    {
        ArgumentNullException.ThrowIfNull(group);
        ArgumentNullException.ThrowIfNull(parts);
        if (parts.Count > MostParts)
            throw new ArgumentException($"The visor lights {MostParts} parts at most, not {parts.Count}.", nameof(parts));
        Vector2 screen = group.GetViewport().GetVisibleRect().Size;
        Transform2D toScreen = group.GetGlobalTransformWithCanvas();
        var areas = new Vector4[MostParts];
        var shown = new Vector4[MostParts];
        for (int at = 0; at < parts.Count; at++)
        {
            VisorPart part = parts[at];
            if (part.Area.Size == Vector2I.Zero)
                continue;
            Vector2 from = toScreen * (Vector2)(part.Area.Position - new Vector2I(margin, margin)) / screen, to = toScreen * (Vector2)(part.Area.End + new Vector2I(margin, margin)) / screen;
            areas[at] = new Vector4(from.X, from.Y, to.X, to.Y);
            (float across, float down, float gain) = part.Off >= 0 ? VisorOptics.Closing(part.Off) : VisorOptics.Opening(part.On);
            shown[at] = new Vector4(across, down, gain, part.Red);
        }

        var material = (ShaderMaterial)group.Material;
        material.SetShaderParameter("parts", areas);
        material.SetShaderParameter("shown", shown);
        material.SetShaderParameter("part_count", parts.Count);
        material.SetShaderParameter("screen_px", screen);
        material.SetShaderParameter("motion", (Vector2)motion);
        material.SetShaderParameter("breath", breath);
    }

    /// <summary>How long a part powered on long ago has been on, for one that is simply there.</summary>
    public const float LongOn = 10;

    /// <summary>
    /// The parts of a page whose <paramref name="areas"/> power on in turn <paramref name="apart"/> seconds from each other,
    /// <paramref name="on"/> seconds after the first began to; and, from <paramref name="off"/> (less than nought: not yet),
    /// power off in turn <paramref name="offApart"/> from each other, the last first.
    /// </summary>
    public static List<VisorPart> Page(IReadOnlyList<Rect2I> areas, float on, float apart, float off = -1, float offApart = 0)
    {
        ArgumentNullException.ThrowIfNull(areas);
        return [.. areas.Select((area, at) => new VisorPart(area, on - at * apart, off < 0 ? -1 : Math.Max(0, off - (areas.Count - 1 - at) * offApart)))];
    }
}
