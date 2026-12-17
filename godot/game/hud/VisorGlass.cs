using Engine.Core;
using Godot;

namespace Game;

/// <summary>
/// A part of what is lit on the visor: where it lies, how long ago it began to power on and to power off, in seconds (less
/// than nought: not yet), how far its light is turned to the alarm's red, and how bright it is, from one. One of no size is
/// not there.
/// </summary>
public readonly record struct VisorPart(Rect2I Area, float On, float Off = -1, float Red = 0, float Gain = 1);

/// <summary>
/// What is drawn as light on Samus's visor: what is laid in it (<see cref="Drawn"/>) is drawn off screen, and shown through a
/// shader that curves it with the glass, shifts it with Samus, lays a fringe, a faint glow and rows over it, and lets the room
/// through, each part of it powering on and off by itself. The HUD is lit so (<see cref="VisorHud"/>), and the game over page
/// and the warning at Ceres, a part a line.
/// </summary>
/// <remarks>
/// It is drawn off screen at the display's own size, once each time it is lit (<see cref="Light"/>), and its shader runs where
/// its parts lie alone. A <see cref="CanvasGroup"/> would do the same from a copy of the screen, its shader run over all of the
/// display between its parts (#5114).
/// </remarks>
public partial class VisorGlass : Node2D
{
    /// <summary>The most parts the shader lights.</summary>
    public const int MostParts = 8;

    /// <summary>How long a part powered on long ago has been on, for one that is simply there.</summary>
    public const float LongOn = 10;

    /// <summary>How much nearer the middle the glass shows what lies in the display's corners, the furthest it moves anything.</summary>
    private const float Nearest = 1 / (1 + 0.22f * 0.5f);

    private const string Code = """
shader_type canvas_item;
render_mode unshaded, blend_premul_alpha;
uniform sampler2D drawn : filter_linear, repeat_disable;
uniform vec4 parts[8];
uniform vec4 shown[8];
uniform int part_count = 0;
uniform vec2 motion;
uniform vec2 screen_px = vec2(426.0, 240.0);
uniform float breath = 1.0;
uniform float sweep = 2.0;
uniform vec3 sweep_tint = vec3(0.88, 0.94, 1.0);
varying flat int mine;
""" + VisorOptics.Shared + """
const float STRENGTH = 0.7, GLOW = 0.18, DEPTH = 0.135;

vec4 H(vec2 q) { return textureLod(drawn, q, 0.0); }

void vertex() { mine = int(COLOR.r * 255.0 + 0.5); }

void fragment() {
	vec2 q = bend(SCREEN_UV - motion / screen_px, 0.22);
	int part = -1;
	for (int i = 0; i < part_count; i++) {
		vec4 R = parts[i];
		if (q.x > R.x && q.x < R.z && q.y > R.y && q.y < R.w) part = i;
	}
	COLOR = vec4(0.0);
	// Where two parts are drawn over each other, each place is lit by one of them.
	if (part == mine) {
		vec4 r = parts[part], state = shown[part];
		vec2 c = (r.xy + r.zw) * 0.5, hb = (r.zw - r.xy) * 0.5;
		float vis = step(abs(q.x - c.x), hb.x * state.x) * step(abs(q.y - c.y), hb.y * state.y);
		// A line sweeping down the glass shows only what lies above it.
		float swept = 0.0;
		if (sweep < 1.5) {
			swept = (1.0 - smoothstep(0.0, 2.0 / screen_px.y, abs(q.y - sweep))) * vis;
			vis *= step(q.y, sweep);
		}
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
		COLOR = vec4(light + sweep_tint * swept * 0.9, clamp(mix(m.a, (1.0 - 0.8 * STRENGTH) * state.z, solid) * vis + swept * 0.9, 0.0, 1.0));
	}
}
""";

    private readonly ShaderMaterial _look = new() { Shader = KeptShaders.Of(Code) };
    private readonly SubViewport _drawn = new()
    {
        Name = "Drawn", TransparentBg = true, Disable3D = true, RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled,
        CanvasItemDefaultTextureFilter = Viewport.DefaultCanvasItemTextureFilter.Nearest,
    };

    /// <summary>Where on the display each part shows, with its number.</summary>
    private readonly List<(Rect2 Area, int Part)> _quads = [];

    /// <summary>The glass, nothing lit on it yet.</summary>
    public VisorGlass()
    {
        (Name, Material) = ("Visor", _look);
        AddChild(_drawn);
        _look.SetShaderParameter("drawn", _drawn.GetTexture());
    }

    /// <summary>What is laid in this is what it shows, placed as it would be beside the glass.</summary>
    public Node Drawn => _drawn;

    /// <summary>
    /// Lights <paramref name="parts"/> of what is drawn on it as it now stands, in its own pixels, each a little past its area, by
    /// <paramref name="margin"/>, so that its light's edge shows; shifted by <paramref name="motion"/> pixels, the alarm's glow
    /// as bright as <paramref name="breath"/>.
    /// </summary>
    /// <exception cref="ArgumentException">They are more than the visor lights.</exception>
    public void Light(IReadOnlyList<VisorPart> parts, int margin, Vector2I motion = default, float breath = 1)
    {
        ArgumentNullException.ThrowIfNull(parts);
        if (parts.Count > MostParts)
            throw new ArgumentException($"The visor lights {MostParts} parts at most, not {parts.Count}.", nameof(parts));
        Viewport display = GetViewport();
        Vector2 screen = display.GetVisibleRect().Size;
        Transform2D toScreen = GetGlobalTransformWithCanvas();
        _drawn.Size = (Vector2I)display.GetTexture().GetSize();
        (_drawn.CanvasTransform, _drawn.GlobalCanvasTransform) = (toScreen, display.GetFinalTransform());
        _drawn.RenderTargetUpdateMode = SubViewport.UpdateMode.Once;

        var areas = new Vector4[MostParts];
        var shown = new Vector4[MostParts];
        _quads.Clear();
        for (int at = 0; at < parts.Count; at++)
        {
            VisorPart part = parts[at];
            if (part.Area.Size == Vector2I.Zero)
                continue;
            Vector2 from = toScreen * (Vector2)(part.Area.Position - new Vector2I(margin, margin)) / screen, to = toScreen * (Vector2)(part.Area.End + new Vector2I(margin, margin)) / screen;
            areas[at] = new Vector4(from.X, from.Y, to.X, to.Y);
            (float across, float down, float gain) = part.Off >= 0 ? VisorOptics.Closing(part.Off) : VisorOptics.Opening(part.On);
            shown[at] = new Vector4(across, down, gain * part.Gain, part.Red);
            if (across > 0)
                _quads.Add((OnDisplay(from, to, motion / screen, screen), at));
        }

        _look.SetShaderParameter("parts", areas);
        _look.SetShaderParameter("shown", shown);
        _look.SetShaderParameter("part_count", parts.Count);
        _look.SetShaderParameter("screen_px", screen);
        _look.SetShaderParameter("motion", (Vector2)motion);
        _look.SetShaderParameter("breath", breath);
        QueueRedraw();
    }

    /// <summary>
    /// Shows what is lit only above a line <paramref name="down"/> the display from its top, as shares of it, the line itself
    /// drawn in <paramref name="tint"/>; with none, all of it, with no line.
    /// </summary>
    public void Sweep(float? down, Color tint = default)
    {
        _look.SetShaderParameter("sweep", down ?? 2f);
        _look.SetShaderParameter("sweep_tint", new Vector3(tint.R, tint.G, tint.B));
    }

    /// <summary>What of the display a part from <paramref name="from"/> to <paramref name="to"/>, as shares of it, may show on once the glass has curved it nearer the middle and shifted it.</summary>
    private static Rect2 OnDisplay(Vector2 from, Vector2 to, Vector2 motion, Vector2 screen)
    {
        var middle = new Vector2(0.5f, 0.5f);
        (from, to) = (from - middle, to - middle);
        Vector2 least = from.Min(from * Nearest) + middle + motion, most = to.Max(to * Nearest) + middle + motion;
        return new Rect2(least * screen, (most - least) * screen).Grow(1);
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        // In the display's own pixels, wherever it is laid.
        DrawSetTransformMatrix(GetGlobalTransformWithCanvas().AffineInverse());
        foreach ((Rect2 area, int part) in _quads)
            DrawRect(area, Color.Color8((byte)part, 0, 0));
    }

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
