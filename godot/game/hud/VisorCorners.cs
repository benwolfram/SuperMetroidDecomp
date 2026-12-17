using Engine.Core;
using Godot;

namespace Game;

/// <summary>
/// The corners of Samus's visor: the room darkens toward them, and in an escape its edges glow the alarm's red, over half as
/// much of the display as is darkened. Its edges light with the visor's warnings too, each from nought to one: low energy
/// and a hit in a thin red at the very edge; heat burning her in amber round the whole edge; and heat her suit keeps out
/// as a still, faint warmth along the bottom, with a cool cyan line held there. It covers the display only about the clear
/// middle.
/// </summary>
public partial class VisorCorners : Node2D
{
    /// <summary>The shader the corners are drawn with.</summary>
    internal const string Code = """
shader_type canvas_item;
render_mode unshaded;
uniform float strength = 1.0;
uniform float alarm = 0.0;
uniform float low = 0.0;
uniform float hurt = 0.0;
uniform float heat = 0.0;
uniform float shield = 0.0;
""" + VisorOptics.Shared + """
// The alarm's red is as strong at the display's edge as the dark is, and fades out this many times nearer it, which has it
// cover half of what the dark does.
const float NEARER = 2.409;

void fragment() {
	vec2 p = SCREEN_UV - 0.5;
	// How far the middle is from the display's edge this way, as the corners measure it.
	float at = length(p * vec2(1.0, 0.8)), edge = at / max(2.0 * max(abs(p.x), abs(p.y)), 0.001);
	float dark = corners(SCREEN_UV) * strength, red = smoothstep(0.25, 0.65, edge - (edge - at) * NEARER) * alarm;
	vec3 pre = vec3(1.0, 0.16, 0.08) * red;
	float a = dark + red;
	// The warnings, over the dark and the alarm: each its own width of edge, the low energy's widened by a hit.
	float lowon = step(0.001, low);
	float band = smoothstep(0.38 - 0.12 * hurt * lowon, 0.74, at), rim = smoothstep(0.46, 0.76, at), wide = smoothstep(0.32, 0.72, at);
	// The warmth along the bottom fades out before the clear middle, which is not drawn.
	float floor_ = smoothstep(0.18, 0.5, p.y) * (0.6 + 0.4 * wide) * smoothstep(0.2, 0.24, at);
	vec3 w = vec3(band * low * 0.5 + rim * hurt * 0.38, wide * heat * 0.32, floor_ * shield * 0.12);
	float sum = w.x + w.y + w.z, ta = min(sum, 0.8);
	vec3 tint = (vec3(1.0, 0.1, 0.08) * w.x + vec3(1.0, 0.5, 0.1) * w.y + vec3(1.0, 0.62, 0.25) * w.z) / max(sum, 0.001);
	pre = pre * (1.0 - ta) + tint * ta;
	a = 1.0 - (1.0 - a) * (1.0 - ta);
	// Her suit keeping heat out: a cool cyan line held along the bottom, the heat glowing behind it.
	float x = SCREEN_UV.x, fade = smoothstep(0.0, 0.2, x) * smoothstep(1.0, 0.8, x);
	float dy = (SCREEN_UV.y - 1.0) * 720.0 + 46.0;
	float line = (exp(-dy * dy / 2.5) * 0.8 + exp(-dy * dy / 120.0) * 0.22) * fade * shield;
	pre = pre * (1.0 - line) + vec3(0.55, 0.92, 1.0) * line;
	a = 1.0 - (1.0 - a) * (1.0 - line);
	// A hit adds a hot, paler flash at the very edge, stronger over low energy's red so it still reads there.
	float hh = rim * hurt * (0.16 + 0.24 * lowon);
	pre = pre * (1.0 - hh) + vec3(1.0, 0.5, 0.42) * hh;
	a = 1.0 - (1.0 - a) * (1.0 - hh);
	COLOR = vec4(pre / max(a, 0.001), a);
}
""";

    /// <summary>How far from the middle the clear of it reaches, across and down, as shares of the display: where <see cref="VisorOptics.Shared"/>'s corners begin.</summary>
    private const float ClearAcross = 0.25f, ClearDown = 0.25f / 0.8f;

    private const int Sides = 24;
    private readonly ShaderMaterial _look = new() { Shader = KeptShaders.Of(Code) };
    private Vector2 _display;

    /// <summary>The corners, not yet shown.</summary>
    public VisorCorners() => (Name, Material) = ("Corners", _look);

    /// <summary>Shows them over the whole display, as dark as <paramref name="strength"/> of them and as red as <paramref name="alarm"/>.</summary>
    public void Show(float strength, float alarm = 0)
    {
        _look.SetShaderParameter("strength", strength);
        _look.SetShaderParameter("alarm", alarm);
        Vector2 display = GetViewportRect().Size;
        if (display == _display)
            return;
        _display = display;
        QueueRedraw();
    }

    /// <summary>Lights the visor's warnings at its edges, each from nought to one: low energy, a hit, heat burning her, and heat her suit keeps out.</summary>
    public void Warn(float low, float hurt, float heat, float shield)
    {
        _look.SetShaderParameter("low", low);
        _look.SetShaderParameter("hurt", hurt);
        _look.SetShaderParameter("heat", heat);
        _look.SetShaderParameter("shield", shield);
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        // In the display's own pixels, wherever it is laid: a ring of four-sided pieces from the clear middle out past the edge.
        DrawSetTransformMatrix(GetGlobalTransformWithCanvas().AffineInverse());
        Vector2 middle = _display / 2;
        // A piece's inner side cuts the corner of the clear middle, so it is drawn that much further in.
        float inner = MathF.Cos(MathF.PI / Sides);
        for (int side = 0; side < Sides; side++)
        {
            Vector2 from = Vector2.FromAngle(side * Mathf.Tau / Sides), to = Vector2.FromAngle((side + 1) * Mathf.Tau / Sides);
            var clear = new Vector2(ClearAcross, ClearDown) * _display * inner;
            DrawPrimitive([middle + from * clear, middle + from * _display, middle + to * _display, middle + to * clear], [Colors.White], []);
        }
    }
}
