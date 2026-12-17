using Godot;

namespace Game;

/// <summary>
/// The HUD over the room, with no black strip (PlayerSettings.HudStyle): its pictures go through a group whose shader
/// keeps a dark edge round each of the strip's three parts and, lit, draws them as light on Samus's visor, which blooms,
/// ghosts, lies in rows, bends with the glass and moves in whole pixels; each part powers on in turn. The escape's
/// countdown is a fourth part, powering on when it first shows and lit red, breathing, in its last ten seconds. The game
/// over page goes through it too, each of its lines a part.
/// </summary>
public static class VisorLook
{
    /// <summary>The shader of the group the HUD's pictures are drawn through.</summary>
    public const string GroupShader = """
shader_type canvas_item;
render_mode unshaded, blend_premul_alpha;
uniform sampler2D hud : hint_screen_texture, filter_linear, repeat_disable;
uniform vec4 parts[8];
uniform int part_count = 4;
uniform float stagger = 0.14;
uniform int countdown_part = 3;
uniform vec2 motion;
uniform vec2 screen_px = vec2(426.0, 240.0);
uniform float lit = 1.0;
uniform float t_on = 0.0;
uniform float t_countdown = 0.0;
uniform float alarm = 0.0;
uniform float alarm_t = 0.0;
uniform float t_off = -1.0;
uniform float light = 0.7;
uniform float glow = 0.18;
uniform float depth = 0.135;

vec2 bend(vec2 q, float k) { vec2 p = q - 0.5; return 0.5 + p * (1.0 + k * dot(p, p)); }
vec4 H(vec2 q) { return textureLod(hud, q, 0.0); }

void fragment() {
	vec2 q = bend(SCREEN_UV - motion / screen_px, 0.22 * lit);
	float k = -1.0, home = 0.0; vec4 r = vec4(0.0);
	for (int i = 0; i < 8; i++) {
		if (i >= part_count) break;
		vec4 R = parts[i];
		if (q.x > R.x && q.x < R.z && q.y > R.y && q.y < R.w) { k = float(i); r = R; }
		if (SCREEN_UV.x > R.x && SCREEN_UV.x < R.z && SCREEN_UV.y > R.y && SCREEN_UV.y < R.w) home = 1.0;
	}
	// What lies outside the strip's parts, as the escape's countdown, shows as it is drawn.
	if (k < 0.0) { COLOR = home > 0.0 ? vec4(0.0) : H(SCREEN_UV); }
	else {
		vec2 c = (r.xy + r.zw) * 0.5, hb = (r.zw - r.xy) * 0.5;
		// power on: a dot, a line, then open with a short overshoot, each part in turn
		bool counts = int(k) == countdown_part;
		float tb = counts ? t_countdown : t_on - k * stagger, ox = 1.0, oy = 1.0, g = 1.0;
		if (tb < 0.6) {
			if (tb < 0.0) { ox = 0.0; oy = 0.0; }
			else {
				ox = 1.0 - pow(1.0 - clamp(tb / 0.07, 0.0, 1.0), 3.0);
				oy = tb < 0.07 ? 0.04 : max(0.04, 1.0 - pow(1.0 - clamp((tb - 0.07) / 0.13, 0.0, 1.0), 3.0));
				if (tb > 0.2) g = 1.0 + 1.1 * exp(-(tb - 0.2) * 9.0);
			}
		}
		// power off, last part first: it closes to a line, the line shrinks to a dot, and it is gone
		if (t_off >= 0.0) {
			float tf = t_off - (float(part_count) - 1.0 - k) * stagger;
			if (tf > 0.0) {
				oy = min(oy, max(0.04, 1.0 - clamp(tf / 0.05, 0.0, 1.0)));
				ox = min(ox, 1.0 - clamp((tf - 0.05) / 0.04, 0.0, 1.0));
				if (tf >= 0.09) { ox = 0.0; oy = 0.0; }
			}
		}
		float vis = step(abs(q.x - c.x), hb.x * ox) * step(abs(q.y - c.y), hb.y * oy);
		vec2 cq = q; cq.y = c.y + (q.y - c.y) / max(oy, 0.04);
		float ca = 0.0005 * lit * (1.0 + 2.0 * abs(q.x - 0.5));
		vec4 m = H(cq);
		vec3 col = vec3(H(cq + vec2(ca, 0.0)).r, m.g, H(cq - vec2(ca, 0.0)).b);
		// The countdown's last seconds: its light turns the alarm's red, its letters hot toward white at their middles so
		// they read at once, and its glow breathes twice a second.
		float red = counts ? alarm : 0.0;
		float bright = dot(col, vec3(0.3, 0.55, 0.15));
		vec3 alarm_red = mix(vec3(1.0, 0.22, 0.14), vec3(1.0, 0.72, 0.62), clamp(bright * 0.7, 0.0, 1.0)) * (0.85 + 0.5 * bright) * m.a;
		col = mix(col, alarm_red, red);
		float breath = mix(1.0, 0.55 + 0.9 * (0.5 + 0.5 * cos(alarm_t * 12.566)), red);
		float a = m.a * vis;
		vec2 px = 1.0 / screen_px;
		float n = 0.0;
		// A dark edge one pixel wide round what it shows, so its light reads over a bright room; lit, a little darker.
		for (int j = 0; j < 8; j++) { vec2 d = vec2(cos(float(j) * 0.785), sin(float(j) * 0.785)) * px; n = max(n, H(cq + d).a); }
		float halo = mix(0.55, 0.7, lit) * n * (1.0 - m.a) * vis;
		vec3 hc = col * vis * g;
		vec3 b = vec3(0.0);
		for (int j = 0; j < 12; j++) { vec2 d = vec2(cos(float(j) * 0.5236), sin(float(j) * 0.5236)) * vec2(0.006, 0.011); b += H(cq + d).rgb; }
		b = mix(b, vec3(dot(b, vec3(0.33))) * vec3(1.0, 0.24, 0.16) * 1.5, red) * breath;
		hc += min(b / 12.0, vec3(0.6)) * 1.4 * glow * lit * vis * g * (1.0 - m.a);
		hc += mix(H(cq + vec2(0.004, 0.007)).rgb, col, red) * 0.4 * depth * lit * vis * g * (1.0 - m.a);
		hc *= 1.0 - 0.4 * lit * step(0.6, fract(cq.y * screen_px.y));
		float shows = 1.0 - 0.8 * light * lit;
		hc *= 1.0 + 0.3 * light * lit;
		if (oy > 0.0 && oy < 1.0) {
			float e = (1.0 - smoothstep(0.0, 0.003, abs(abs(q.y - c.y) - hb.y * oy))) * step(abs(q.x - c.x), hb.x * ox);
			hc += vec3(1.0, 0.97, 0.85) * e * (1.0 - oy) * 1.4;
		}
		COLOR = vec4(hc, clamp(a * g * shows + halo, 0.0, 1.0));
	}
}
""";

    /// <summary>The most parts <see cref="GroupShader"/> lights.</summary>
    public const int MostParts = 8;

    /// <summary>
    /// The "parts" <see cref="GroupShader"/> is given for <paramref name="areas"/>, placed by <paramref name="toScreen"/> on
    /// a screen <paramref name="screen"/> pixels across: each a little larger, so that its light's edge shows, as a
    /// share of the screen, and as many empty parts after them as make the most. Areas past the most light nothing: a
    /// page with more lines than the visor lights shows the rest dark rather than ending the game.
    /// </summary>
    public static Vector4[] ScreenParts(IReadOnlyList<Rect2I> areas, Transform2D toScreen, Vector2 screen)
    {
        ArgumentNullException.ThrowIfNull(areas);
        var rects = new Vector4[MostParts];
        for (int part = 0; part < Math.Min(areas.Count, MostParts); part++)
        {
            Vector2 from = toScreen * (areas[part].Position - new Vector2(6, 6));
            Vector2 to = toScreen * (areas[part].End + new Vector2(6, 6));
            // An area that is not there, as the countdown's when no escape runs, lights nothing.
            if (areas[part].Size != Vector2I.Zero)
                rects[part] = new Vector4(from.X / screen.X, from.Y / screen.Y, to.X / screen.X, to.Y / screen.Y);
        }

        return rects;
    }

    /// <summary>A group whose children are lit as light on the visor, by <see cref="GroupShader"/>.</summary>
    public static CanvasGroup Group() => new()
    {
        Name = "Visor", FitMargin = 30, ClearMargin = 30,
        Material = new ShaderMaterial { Shader = new Shader { Code = GroupShader } },
    };

    /// <summary>
    /// Lights a page in <paramref name="group"/> (<see cref="Group"/>), still, with no countdown: its
    /// <paramref name="areas"/>, in its own pixels, power on in turn <paramref name="stagger"/> seconds apart from
    /// <paramref name="on"/> seconds in (less than nought: not yet), and power off from <paramref name="off"/> (less
    /// than nought: not yet).
    /// </summary>
    public static void LightPage(CanvasGroup group, IReadOnlyList<Rect2I> areas, float on, float stagger, float off = -1f)
    {
        ArgumentNullException.ThrowIfNull(group);
        var material = (ShaderMaterial)group.Material;
        Vector2 screen = group.GetViewport().GetVisibleRect().Size;
        material.SetShaderParameter("parts", ScreenParts(areas, group.GetGlobalTransformWithCanvas(), screen));
        material.SetShaderParameter("part_count", areas.Count);
        material.SetShaderParameter("countdown_part", -1);
        material.SetShaderParameter("screen_px", screen);
        material.SetShaderParameter("motion", Vector2.Zero);
        material.SetShaderParameter("lit", 1f);
        material.SetShaderParameter("t_on", on);
        material.SetShaderParameter("stagger", stagger);
        material.SetShaderParameter("t_off", off);
    }

    // The countdown's figures decode left to right as it powers on: the first shows the time from this update, and each
    // after it this many updates later.
    private const int DecodedFrom = 14, DecodeStep = 3;

    /// <summary>
    /// The countdown's six figures for <paramref name="hundredths"/> left, two each of minutes, seconds and hundredths,
    /// <paramref name="shown"/> updates after it began to show: until each has decoded, a figure that changes every update.
    /// </summary>
    public static int[] CountdownFigures(int hundredths, int shown)
    {
        int minutes = hundredths / 6000, seconds = hundredths / 100 % 60, rest = hundredths % 100;
        int[] figures = [minutes / 10 % 10, minutes % 10, seconds / 10, seconds % 10, rest / 10, rest % 10];
        for (int place = 0; place < figures.Length; place++)
        {
            if (shown < DecodedFrom + place * DecodeStep)
                figures[place] = (shown * 7 + place * 13 + 3) % 10;
        }

        return figures;
    }

    /// <summary>The shader of the cover that darkens the room toward the corners of the curved glass.</summary>
    /// During the escape the glass's edges glow the alarm's red, breathing ("alarm" 1 while it runs, "alarm_t" its
    /// seconds): slowly, and twice a second in its last ten.
    public const string GlassShader = """
shader_type canvas_item;
uniform float alarm = 0.0;
uniform float alarm_t = 0.0;
uniform float alarm_rate = 0.7;
void fragment() {
	vec2 p = SCREEN_UV - 0.5;
	float edge = smoothstep(0.25, 0.65, length(p * vec2(1.0, 0.8)));
	float breath = 0.5 + 0.5 * cos(alarm_t * 6.2832 * alarm_rate);
	float r = alarm * edge * (0.2 + 0.22 * breath);
	float dark = 0.55 * edge;
	COLOR = vec4(vec3(1.0, 0.16, 0.08) * r / max(dark + r, 0.001), dark + r);
}
""";
}

/// <summary>
/// How the visor's HUD moves with Samus, in whole game pixels. It rests whenever she keeps on as she is: a change in her
/// movement (setting off, stopping, a jump, its top, a fall) nudges it up to two pixels against the change, and it
/// settles back within a quarter second; landing sinks it as far as she fell fast, and a hit shakes it.
/// </summary>
public sealed class VisorMotion
{
    private Vector2 _at, _speed, _last, _moving, _settled;
    private bool _started, _wasOnGround = true;
    private float _shake;
    private int _updates;

    public Vector2I Step(Vector2 position, bool onGround, bool hit)
    {
        _updates++;
        if (!_started)
            (_started, _last) = (true, position);
        Vector2 moved = position - _last;
        _last = position;
        // A door moves her far in one update, further than a shinespark: no movement to follow.
        if (moved.Length() > 48)
            moved = Vector2.Zero;
        _moving = _moving.Lerp(moved, 0.35f);
        _settled = _settled.Lerp(_moving, 0.08f);

        Vector2 change = _moving - _settled;
        var target = new Vector2(Mathf.Clamp(-change.X * 0.8f, -2, 2), Mathf.Clamp(-change.Y * 0.5f, -2, 2));
        if (onGround && !_wasOnGround)
            _speed.Y += Math.Min(2.2f, Math.Max(0, _moving.Y) * 0.5f + 0.5f);
        if (hit)
            _shake = 12;
        _wasOnGround = onGround;
        _speed += (target - _at) * 0.22f;
        _speed *= 0.6f;
        _at += _speed;
        Vector2 at = _at;
        if (_shake > 0)
        {
            _shake--;
            at.X += (_updates % 4 < 2 ? 1 : -1) * Mathf.Ceil(_shake / 6f);
        }
        return new Vector2I(Mathf.RoundToInt(at.X), Mathf.RoundToInt(at.Y));
    }
}
