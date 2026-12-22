using Engine.Core;
using Godot;

namespace Game;

/// <summary>
/// Draws the water on the visor's glass (<see cref="GlassDrops"/>) over the room and under the HUD, in the game's own
/// pixels and colours: each of its pixels is a whole pixel of the game's, and its colours the cartridge's (five bits a
/// channel), shaded in a fixed dither as the cartridge's own gradients are. Each bead is a lens: the room behind it
/// upside down and smaller, bending harder toward its edge, a dark pixel's rim below where light is turned back inside,
/// above it the rim mirroring what lies above, a lit crescent inside its lower edge, and a point of light of a pixel or
/// two high on it, tinted by the room and brighter as the room is lit, but never gone, and each bead a step of the
/// cartridge's lighter than behind it, so beads show on a dark night. A lightning flash lights every bead at once. A
/// small still bead is a set shape of whole pixels, as the cartridge draws its own; a larger one's edge dithers out, so
/// it lies soft on the glass. A running or blown bead is drawn out behind it, a heavy one
/// sags, two that join settle into one over a few updates, a large one's outline is not quite round, and each lies
/// flatter or rounder. Each trail is a thin film that bends what lies behind it by a pixel and, as it dries, breaks into
/// patches and dithers away.
/// </summary>
/// <remarks>
/// It lies under every part of the HUD, so only the room bends through a bead. Every bead is one quad, every trail
/// one strip, each five reads of the screen at most a pixel of the game's: a full glass costs far less than the room.
/// </remarks>
public partial class GlassDropsView : Node2D
{
    // What both shaders share: the game's pixel grid, the cartridge's colours and the dither. The grid's corner is given
    // in the canvas's pixels from its top; the screen's own may count from its bottom.
    private const string Pixels = """
uniform float gp = 3.0;
uniform vec2 origin = vec2(0.0);
uniform float canvas_h = 720.0;
float bayer(vec2 c) {
	ivec2 i = ivec2(mod(c, 4.0));
	int m[16] = int[](0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5);
	return (float(m[i.y * 4 + i.x]) + 0.5) / 16.0;
}
vec3 cartridge(vec3 c, float t) { return floor(clamp(c, 0.0, 1.0) * 31.0 + t) / 31.0; }
vec2 corner(vec2 sgn, float ratio) { return vec2(origin.x, sgn.y > 0.0 ? origin.y : canvas_h - origin.y) * ratio; }
""";

    /// <summary>
    /// The shader each bead is drawn through, on a quad a game's pixel larger than it each way. COLOR carries its
    /// outline's seed (r); how drawn out it is (g): up to a half a moving bead's tail, above a half two rounds settling
    /// into one; how flat it lies (b); and how much of the glass shows (a).
    /// </summary>
    public const string BeadShader = """
shader_type canvas_item;
render_mode unshaded;
uniform sampler2D screen : hint_screen_texture, filter_nearest;
uniform float light = 1.0;
uniform float flash = 0.0;
""" + Pixels + """
void fragment() {
	// Everything is worked out at the middle of the game's pixel this one lies in, so the bead is drawn in whole pixels.
	float ratio = 1.0 / (SCREEN_PIXEL_SIZE.y * canvas_h);
	float px = gp * ratio;
	mat2 J = mat2(dFdx(UV), dFdy(UV));
	vec2 sgn = sign(vec2(dFdx(SCREEN_UV.x), dFdy(SCREEN_UV.y)));
	vec2 o = corner(sgn, ratio);
	vec2 cell = floor((FRAGCOORD.xy - o) / px);
	vec2 delta = (cell + 0.5) * px + o - FRAGCOORD.xy;
	vec2 size = vec2(1.0 / max(length(vec2(J[0].x, J[1].x)), 1e-5), 1.0 / max(length(vec2(J[0].y, J[1].y)), 1e-5));
	vec2 inner = max(size - 2.0 * px, vec2(1.0));
	vec2 uv = (UV + J * delta - 0.5) * size / inner + 0.5;
	vec2 suv = SCREEN_UV + delta * sgn * SCREEN_PIXEL_SIZE;
	mat2 toFrag = inverse(J);
	float rgp = inner.x * 0.5 / px;

	float g = COLOR.g, flatness = COLOR.b;
	bool settling = g > 0.5;
	float s = 1.0 + (settling ? (g - 0.5) * 2.0 : g * 2.0);
	float c = s - 1.0, span = 2.0 * s - 1.0;
	// The bead's own space, a radius of one: a moving bead's round head at (0, c) with its tail drawn out above,
	// narrowing; a settling one's two rounds at (0, -c) and (0, c) with a waist between them that fills in as they settle.
	vec2 q = vec2(uv.x * 2.0 - 1.0, (uv.y * 2.0 - 1.0) * s);
	vec2 e, mid;
	if (settling) {
		float y = abs(q.y);
		float w = y < c ? 1.0 - 0.3 * smoothstep(0.0, 0.3, c) * (1.0 - y * y / (c * c)) : 1.0;
		e = vec2(q.x / w, sign(q.y) * max(y - c, 0.0));
		mid = vec2(0.0);
	} else {
		float k = clamp((c - q.y) / span, 0.0, 1.0);
		float w = q.y > c ? 1.0 : mix(1.0, 0.3, k * clamp(c * 3.0, 0.0, 1.0));
		e = vec2(q.x / w, q.y > c ? q.y - c : (q.y - c) / span);
		mid = vec2(0.0, c);
	}
	float a = atan(e.y, e.x);
	float d = length(e) * (1.0 + smoothstep(2.0, 5.0, rgp) * (0.05 * sin(3.0 * a + COLOR.r * 6.283) + 0.03 * sin(5.0 * a + COLOR.r * 17.0)));
	float t = bayer(cell);
	// A bead three pixels or less across that lies still is drawn as the cartridge draws its own: a set shape of whole
	// pixels about its middle, never dithered at its edge. Any other's edge dithers out over a pixel or so, so it lies
	// soft on the glass.
	float R = max(floor(rgp + 0.5), 1.0);
	bool small = !settling && g < 0.02 && R <= 3.0;
	vec2 cq = q * rgp;
	float soft = small ? step(length(cq), R) : smoothstep(1.0, 1.0 - 1.4 / max(rgp, 1.0), d);
	if (soft * COLOR.a <= t)
		discard;

	// From a step in the bead's space to one in the screen's.
	vec2 perUnit = vec2(0.5, 0.5 / s) * inner / size;
	vec2 head = suv - sgn * SCREEN_PIXEL_SIZE * (toFrag * ((q - mid) * perUnit));
	float h = sqrt(max(0.0, 1.0 - d * d));
	vec2 lens = settling ? vec2(q.x, q.y / s) : e;
	float bend = mix(1.6 + 1.4 * (1.0 - h), 0.5 + 0.6 * (1.0 - h), flatness);
	vec2 look = head - sgn * SCREEN_PIXEL_SIZE * (toFrag * (lens * bend * perUnit));
	vec2 b = SCREEN_PIXEL_SIZE * px * 0.5;
	vec3 room = 0.25 * (texture(screen, look + b).rgb + texture(screen, look - b).rgb
		+ texture(screen, look + vec2(b.x, -b.y)).rgb + texture(screen, look + vec2(-b.x, b.y)).rgb);
	// A step of the cartridge's lighter than what lies behind, so a bead still shows against a dark night.
	vec3 col = room * 1.08 + 0.035;

	float below = smoothstep(-0.6, 0.8, e.y / max(d, 0.001));
	float edge = 1.0 / max(rgp, 1.0);
	float rim = small ? step(2.0, R) * step(R - 1.0, length(cq)) : step(1.0 - edge * 1.1, d) * smoothstep(1.5, 2.5, rgp) * (1.0 - 0.4 * flatness);
	col *= 1.0 - rim * (0.35 + 0.4 * below);
	vec3 above = texture(screen, head - vec2(0.0, 3.0 * px) * sgn * SCREEN_PIXEL_SIZE).rgb;
	col += (above * 0.35 + 0.1) * rim * (1.0 - below);
	float ring = step(1.0 - edge * 2.2, d) * (1.0 - step(1.0 - edge * 1.1, d));
	col += (0.08 + 0.45 * room) * (1.0 - 0.5 * flatness) * ring * smoothstep(0.3, 0.9, below) * smoothstep(2.5, 3.5, rgp) * (small ? 0.0 : 1.0);

	// A point of light, a pixel or two, tinted by what lies above and as bright as the room is lit; a flash lights it all.
	vec3 tint = mix(vec3(1.0), clamp(above * 2.2 + 0.25, 0.0, 1.0), 0.4);
	// However dark the room, every bead keeps at least a pixel of it: a small one's is the pixel set high on its left.
	float glint = mix(0.6, 0.95, light) * (1.0 - 0.4 * flatness);
	float spot = max(0.22 + 0.12 * flatness, 0.75 / max(rgp, 0.75));
	float lit = small ? step(length(cq - floor(vec2(-0.4, -0.45) * R) - 0.5), 0.25)
		: step(length((e - vec2(-0.32, -0.42)) * vec2(1.0, 1.3)), spot);
	col = mix(col, tint, clamp(glint * lit + flash * (lit + 0.5 * rim * (1.0 - below)), 0.0, 1.0));
	col += flash * 0.08;
	COLOR = vec4(cartridge(col, t), 1.0);
}
""";

    /// <summary>
    /// The shader each trail is drawn through, on a strip a game's pixel wider than it each side: UV.x across it, UV.y
    /// along it in the layout's pixels, COLOR.a how much of it shows.
    /// </summary>
    public const string TrailShader = """
shader_type canvas_item;
render_mode unshaded;
uniform sampler2D screen : hint_screen_texture, filter_nearest;
""" + Pixels + """
float hash(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453); }
float noise(vec2 p) {
	vec2 i = floor(p), f = fract(p);
	f = f * f * (3.0 - 2.0 * f);
	return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), f.x), mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x), f.y);
}
void fragment() {
	float ratio = 1.0 / (SCREEN_PIXEL_SIZE.y * canvas_h);
	float px = gp * ratio;
	mat2 J = mat2(dFdx(UV), dFdy(UV));
	vec2 sgn = sign(vec2(dFdx(SCREEN_UV.x), dFdy(SCREEN_UV.y)));
	vec2 o = corner(sgn, ratio);
	vec2 cell = floor((FRAGCOORD.xy - o) / px);
	vec2 delta = (cell + 0.5) * px + o - FRAGCOORD.xy;
	vec2 uv = UV + J * delta;
	float across = 1.0 / max(length(vec2(J[0].x, J[1].x)), 1e-5);
	float u = ((uv.x - 0.5) * across / max(across - 2.0 * px, 1.0)) * 2.0;
	if (abs(u) > 1.0)
		discard;
	float film = 1.0 - u * u;
	// Drying, the film breaks into patches and dithers away from its edges.
	float patches = 0.7 * noise(vec2(uv.x * 3.0, uv.y * 0.12)) + 0.3 * noise(vec2(uv.x * 7.0, uv.y * 0.4));
	float dry = 1.0 - COLOR.a;
	float keep = smoothstep(dry - 0.15, dry + 0.15, 0.6 * patches + 0.5 * film);
	float t = bayer(cell);
	if (keep <= t)
		discard;
	vec2 suv = SCREEN_UV + delta * sgn * SCREEN_PIXEL_SIZE;
	vec3 c = texture(screen, suv + vec2(sign(u) * px, 0.0) * sgn * SCREEN_PIXEL_SIZE).rgb * (1.0 + 0.08 * film) + 0.01;
	COLOR = vec4(cartridge(c, t), 1.0);
}
""";

    // How much larger than the layout's size a bead is drawn: fewer beads, larger.
    private const float DrawScale = 1.3f;

    // How far from a bead's middle its lens reads the screen, in its drawn radius and in the game's pixels: it bends
    // through at most three times its radius by a lens a little more than one and a half (its round at a slant); a
    // small one's whole pixels about ten of the game's; its rim looks three pixels above; and the four reads about the
    // middle of its pixel, a pixel more.
    private const float BeadReachInRadius = 4.7f, BeadReachInPixels = 15;

    private GlassDrops? _drops;
    private Node2D? _trails, _beads;
    private ShaderMaterial? _trailLook, _beadLook;

    // The trails' strip, kept from one drawing to the next and grown as they need: only its first part is drawn.
    private Vector2[] _stripPoints = [], _stripUvs = [];
    private Color[] _stripColours = [];
    private int[] _stripIndices = [];

    // The copy of the screen under the glass, only of what its beads and trails read (ReadArea).
    private BackBufferCopy? _read;
    private Texture2D? _white;
    private float _gp = 3;

    // The corner of the game's pixel grid nearest the canvas's own.
    private Vector2 _corner;

    /// <summary>
    /// The game's pixel grid, in the canvas's pixels (<paramref name="pixel"/> wide, a corner at <paramref
    /// name="origin"/>), how much of the room's light is left (<paramref name="light"/>), and a lightning flash's
    /// strength (<paramref name="flash"/>), from nought to one.
    /// </summary>
    public void Light(float pixel, Vector2 origin, float light, float flash)
    {
        // With the glass clear nothing is drawn: it is all given again as soon as it shows.
        if (!Visible || _beadLook is null || _trailLook is null)
            return;
        _gp = Math.Max(1, pixel);
        _corner = new Vector2(Mathf.PosMod(origin.X, _gp), Mathf.PosMod(origin.Y, _gp));
        float height = GetViewportRect().Size.Y;
        Grid(_beadLook);
        Grid(_trailLook);
        _beadLook.SetShaderParameter("light", light);
        _beadLook.SetShaderParameter("flash", flash);

        void Grid(ShaderMaterial look)
        {
            look.SetShaderParameter("gp", _gp);
            look.SetShaderParameter("origin", _corner);
            look.SetShaderParameter("canvas_h", height);
        }
    }

    /// <summary>
    /// What of the screen <paramref name="beads"/> and <paramref name="trails"/> read, drawn <paramref name="scale"/> of
    /// the display's pixels to the layout's on a grid of game's pixels <paramref name="pixel"/> wide, in the render
    /// target's whole pixels (<paramref name="toTarget"/> from the view's): each bead's lens about its middle, and each
    /// trail with the pixel beside it. The copy takes the render target's pixels as they lie, whatever the view's place.
    /// </summary>
    internal static Rect2 ReadArea(Transform2D toTarget, IReadOnlyList<GlassDrops.Bead> beads, IReadOnlyList<GlassDrops.Trail> trails, float scale, float pixel)
    {
        Rect2? read = null;
        foreach (GlassDrops.Bead bead in beads)
        {
            float reach = bead.Radius * DrawScale * scale * BeadReachInRadius + pixel * BeadReachInPixels;
            var lens = new Rect2(bead.At * scale - new Vector2(reach, reach), new Vector2(2 * reach, 2 * reach));
            read = read?.Merge(lens) ?? lens;
        }
        foreach (GlassDrops.Trail trail in trails)
        {
            // Each side a half of its width and a game's pixel, and the pixel beside that it reads, and the middle of it.
            float reach = trail.Width * DrawScale * 0.5f * scale + 2.5f * pixel;
            foreach (Vector2 at in trail.Points)
            {
                var strip = new Rect2(at * scale - new Vector2(reach, reach), new Vector2(2 * reach, 2 * reach));
                read = read?.Merge(strip) ?? strip;
            }
        }
        if (read is not { } area)
            return default;
        Rect2 shown = toTarget * area;
        Vector2 from = shown.Position.Floor();
        return new Rect2(from, shown.End.Ceil() - from);
    }

    /// <summary>Shows <paramref name="drops"/> as they now are; with the glass clear it draws nothing and takes no copy of the screen.</summary>
    public void Show(GlassDrops drops)
    {
        _drops = drops;
        Visible = drops.Beads.Count > 0 || drops.Trails.Count > 0;
        if (!Visible)
            return;
        if (_beads is null)
        {
            // The room under it is taken afresh for it to bend, only as much as it reads (ReadArea), set as its beads are drawn.
            _read = new BackBufferCopy { CopyMode = BackBufferCopy.CopyModeEnum.Rect };
            AddChild(_read);
            _trailLook = new ShaderMaterial { Shader = KeptShaders.Of(TrailShader) };
            _trails = new Node2D { Name = "Trails", Material = _trailLook };
            _trails.Draw += DrawTrails;
            AddChild(_trails);
            _beadLook = new ShaderMaterial { Shader = KeptShaders.Of(BeadShader) };
            _beads = new Node2D { Name = "Beads", Material = _beadLook };
            _beads.Draw += DrawBeads;
            AddChild(_beads);
            Image image = Image.CreateEmpty(2, 2, false, Image.Format.Rgba8);
            image.Fill(Colors.White);
            _white = ImageTexture.CreateFromImage(image);
        }
        _trails!.QueueRedraw();
        _beads.QueueRedraw();
    }

    // How many of the display's pixels one of the layout's is.
    private float LayoutScale => GetViewportRect().Size.Y / GlassDrops.Height;

    // Each trail as one strip a game's pixel wider each side, tapering in at its top; all of them in one draw.
    private void DrawTrails()
    {
        if (_drops is not { } drops || _trails is null)
            return;
        float scale = LayoutScale;
        int vertices = 0, triangles = 0;
        foreach (GlassDrops.Trail trail in drops.Trails)
        {
            if (trail.Shown * drops.Shown > 0 && trail.Points.Count >= 2)
                (vertices, triangles) = (vertices + 2 * trail.Points.Count, triangles + 6 * (trail.Points.Count - 1));
        }
        if (triangles == 0)
            return;
        if (_stripPoints.Length < vertices)
            (_stripPoints, _stripUvs, _stripColours) = (new Vector2[vertices * 2], new Vector2[vertices * 2], new Color[vertices * 2]);
        if (_stripIndices.Length < triangles)
            _stripIndices = new int[triangles * 2];
        Vector2[] points = _stripPoints, uvs = _stripUvs;
        Color[] colors = _stripColours;
        int[] indices = _stripIndices;
        int first = 0, k = 0;
        foreach (GlassDrops.Trail trail in drops.Trails)
        {
            float shown = trail.Shown * drops.Shown;
            int n = trail.Points.Count;
            if (shown <= 0 || n < 2)
                continue;
            float along = 0;
            for (int i = 0; i < n; i++)
            {
                Vector2 at = trail.Points[i];
                if (i > 0)
                    along += at.DistanceTo(trail.Points[i - 1]);
                Vector2 tangent = (trail.Points[Math.Min(n - 1, i + 1)] - trail.Points[Math.Max(0, i - 1)]).Normalized();
                float half = trail.Width * DrawScale * Math.Min(1, 0.3f + along / 24) * 0.5f * scale + _gp;
                Vector2 side = new Vector2(-tangent.Y, tangent.X) * half;
                int at2 = first + 2 * i;
                (points[at2], points[at2 + 1]) = (at * scale + side, at * scale - side);
                (uvs[at2], uvs[at2 + 1]) = (new Vector2(0, along), new Vector2(1, along));
                colors[at2] = colors[at2 + 1] = new Color(1, 1, 1, shown);
                if (i > 0)
                {
                    int v = at2 - 2;
                    (indices[k], indices[k + 1], indices[k + 2], indices[k + 3], indices[k + 4], indices[k + 5]) = (v, v + 1, v + 2, v + 1, v + 3, v + 2);
                    k += 6;
                }
            }
            first += 2 * n;
        }
        RenderingServer.CanvasItemAddTriangleArray(_trails.GetCanvasItem(), indices.AsSpan(0, triangles), points.AsSpan(0, vertices), colors.AsSpan(0, vertices), uvs.AsSpan(0, vertices), [], [], default, -1);
    }

    // Each bead as one quad a game's pixel larger each way, turned the way it moves: its round head at its place, drawn
    // out behind it as far as it stretches; or, settling after a join, about its middle, turned the way the two lay.
    private void DrawBeads()
    {
        if (_drops is not { } drops || _beads is null || _white is null || _read is null)
            return;
        float scale = LayoutScale, pad = _gp;
        // The copy is set as the beads are drawn: Godot draws them again as the window's size or scale changes, which
        // moves what they read in the render target's pixels, while play is held too.
        _read.Rect = ReadArea(GetViewport().GetFinalTransform() * GetGlobalTransformWithCanvas(), drops.Beads, drops.Trails, scale, _gp);
        foreach (GlassDrops.Bead bead in drops.Beads)
        {
            float r = bead.Radius * DrawScale * scale;
            Vector2 at = ((bead.At * scale - _corner) / _gp).Round() * _gp + _corner;
            if (bead.Pinch > 0)
            {
                float s = 1 + bead.Pinch;
                _beads.DrawSetTransform(at, bead.Toward.Angle() - Mathf.Pi / 2);
                _beads.DrawTextureRect(_white, new Rect2(-r - pad, -r * s - pad, 2 * (r + pad), 2 * (r * s + pad)), false, new Color(bead.Seed, 0.5f + bead.Pinch / 2, bead.Flat, drops.Shown));
                continue;
            }
            float stretch = bead.Stretch;
            Vector2 moving = bead.Moving;
            _beads.DrawSetTransform(at, moving.Length() > 0.2f ? moving.Angle() - Mathf.Pi / 2 : 0);
            _beads.DrawTextureRect(_white, new Rect2(-r - pad, r - 2 * r * stretch - pad, 2 * (r + pad), 2 * (r * stretch + pad)), false, new Color(bead.Seed, (stretch - 1) / 2, bead.Flat, drops.Shown));
        }
        _beads.DrawSetTransform(Vector2.Zero);
    }
}
