using Engine.Core;
using Godot;

namespace Game;

/// <summary>
/// The corners of Samus's visor: the room darkens toward them, and in an escape its edges glow the alarm's red, over half as
/// much of the display as is darkened. It covers the display only where the room is darkened, about the clear middle.
/// </summary>
public partial class VisorCorners : Node2D
{
    private const string Code = """
shader_type canvas_item;
render_mode unshaded;
uniform float strength = 1.0;
uniform float alarm = 0.0;
""" + VisorOptics.Shared + """
// The alarm's red is as strong at the display's edge as the dark is, and fades out this many times nearer it, which has it
// cover half of what the dark does.
const float NEARER = 2.409;

void fragment() {
	vec2 p = SCREEN_UV - 0.5;
	// How far the middle is from the display's edge this way, as the corners measure it.
	float at = length(p * vec2(1.0, 0.8)), edge = at / max(2.0 * max(abs(p.x), abs(p.y)), 0.001);
	float dark = corners(SCREEN_UV) * strength, red = smoothstep(0.25, 0.65, edge - (edge - at) * NEARER) * alarm;
	COLOR = vec4(vec3(1.0, 0.16, 0.08) * red / max(dark + red, 0.001), dark + red);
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
