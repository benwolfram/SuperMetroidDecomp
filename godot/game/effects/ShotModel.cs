using Godot;

namespace Game.Effects;

/// <summary>
/// A shot of Samus's modelled in three dimensions from its picture (the experiment of #3999): the picture is the
/// reference, not the geometry. Each separate piece of it (each of a spazer's bars, each of a wave shot's orbs) is
/// measured and given a smooth form of its own kind: a bar a cylinder lying along it, square at its ends as the
/// picture's are, and one whose colours repeat every few pixels along it (a zigzag across it) two tubes, a thin bright
/// one inside a dimmer one, with a bolt of energy zigzagging over the outer one's face; a piece whose brightness climbs
/// steadily to one end is propelled, a bullet with its nose at the bright end and a jet of flame from its back; a star
/// (arms reaching well past the notches between them) a sphere with a cone along each arm; a
/// ring (a piece closed about an empty middle) a torus, with whatever lies inside it modelled on its own; anything
/// else a sphere. Each is as large as the piece and lies as it lies. Every form is coloured from the picture itself,
/// smoothed: the picture's colours, spread into its empty pixels and enlarged smoothly, are laid onto the form from
/// the front, so a comet's white head, orange body and dark tail, an orb's bright middle and dark rim and a spazer's
/// twist fall where the picture has them, without a pixel's step; the form is then shaded as round, with a shine. Each
/// form keeps its shape but is not smooth about its outside (<see cref="EffectNoise"/>): its surface pushed in and out
/// by noise that moves with time, its edge ragged where the noise is low, its colours stirring, each form by as much as
/// the owner tuned it (2026-11-30): an orb, a ring and a bullet, and a thin bar, at half; a thick bar and a star in full.
/// Presentation alone: nothing of play reads it.
/// </summary>
public static class ShotModel
{
    /// <summary>
    /// Its looks' uniforms, each named once: a name given as text is made a new name each time it is set, an
    /// object the collector must finalize.
    /// </summary>
    private static readonly StringName AxisUniform = "axis";
    private static readonly StringName ColoursUniform = "colours";
    private static readonly StringName CoreUniform = "core";
    private static readonly StringName EnergyUniform = "energy";
    private static readonly StringName InnerUniform = "inner";
    private static readonly StringName OriginUniform = "origin";
    private static readonly StringName PeriodUniform = "period";
    private static readonly StringName RimUniform = "rim";
    private static readonly StringName RoughUniform = "rough";
    private static readonly StringName ShellUniform = "shell";
    private static readonly StringName SideUniform = "side";
    private static readonly StringName SizeUniform = "size";
    private static readonly StringName WidthUniform = "width";

    private const string Code = """
        shader_type spatial;
        render_mode unshaded, cull_disabled;
        uniform sampler2D colours : source_color, filter_nearest, repeat_disable;
        uniform vec2 size;
        uniform float rough = 1.0;
        // All it hands from the vertex to the pixel, as one: a graphics card may take no more than one besides Godot's own,
        // and a shader with more is not drawn at all there (a PowerVR BXM-8-256's 16, in Vulkan: #4898).
        varying vec3 place;
        """ + EffectNoise.Code + """
        // A cubic's weight at a distance, Catmull-Rom's (as Godot's own cubic enlarging of a picture weighs pixels).
        float cubic(float x) {
            x = abs(x);
            return x <= 1.0 ? (1.5 * x - 2.5) * x * x + 1.0 : (x < 2.0 ? ((-0.5 * x + 2.5) * x - 4.0) * x + 2.0 : 0.0);
        }
        // The picture's colours enlarged smoothly: a cubic through the sixteen pixels about the point, the edge pixels
        // standing for what lies past the edge.
        vec3 smoothed(vec2 uv) {
            ivec2 cells = textureSize(colours, 0);
            vec2 p = uv * vec2(cells) - 0.5;
            vec2 corner = floor(p);
            vec2 f = p - corner;
            vec3 sum = vec3(0.0);
            for (int n = -1; n <= 2; n++) {
                float down = cubic(f.y - float(n));
                for (int m = -1; m <= 2; m++) {
                    ivec2 cell = clamp(ivec2(corner) + ivec2(m, n), ivec2(0), cells - 1);
                    sum += texelFetch(colours, cell, 0).rgb * down * cubic(f.x - float(m));
                }
            }
            return clamp(sum, 0.0, 1.0);
        }
        void vertex() {
            place = VERTEX;
            // Its surface pushed a little in and out by moving noise: its own shape, not quite smooth about its outside.
            VERTEX += NORMAL * churn(VERTEX * 0.6, 0.0) * 3.0 * rough;
        }
        void fragment() {
            // Its colours stir a little with the noise, and its edge is a little ragged: frayed where the noise is low.
            float n = churn(place * 0.8, 3.1);
            // The picture's own place under this point, the form being built in the picture's pixels with up as up.
            vec2 at = vec2(place.x / size.x + 0.5, 0.5 - place.y / size.y);
            vec3 colour = smoothed(at) * (1.0 - 0.3 * rough + 0.75 * rough * (n + 0.5));
            vec3 seenFrom = FRONT_FACING ? NORMAL : -NORMAL;
            if (clamp(dot(seenFrom, VIEW), 0.0, 1.0) < (0.39 + n * 0.84) * rough) {
                discard;
            }
            vec3 normal = FRONT_FACING ? NORMAL : -NORMAL;
            vec3 light = normalize(vec3(-0.35, 0.55, 0.75));
            float lit = max(dot(normal, light), 0.0);
            float facing = clamp(dot(normal, VIEW), 0.0, 1.0);
            float shine = pow(max(dot(reflect(-light, normal), VIEW), 0.0), 20.0);
            colour *= 0.8 + 0.35 * lit;
            colour *= mix(0.7, 1.0, smoothstep(0.0, 0.5, facing));
            ALBEDO = colour + vec3(0.3 * shine);
        }
        """;

    /// <summary>The outer tube of a bar of energy: a dim glow, brighter facing out, and a bolt zigzagging over it.</summary>
    private const string BoltCode = """
        shader_type spatial;
        render_mode unshaded, cull_disabled;
        uniform vec4 rim : source_color;
        uniform vec4 shell : source_color;
        uniform vec4 core : source_color;
        uniform vec4 energy : source_color;
        uniform float inner;
        uniform vec2 origin;
        uniform vec2 axis;
        uniform vec2 side;
        uniform float period;
        uniform float width;
        uniform float rough = 1.0;
        // How far along the tube a point lies (w) and which way its surface faces there (xyz), handed on as one, as the
        // form's own place is above.
        varying vec4 surface;
        """ + EffectNoise.Code + """
        void vertex() {
            surface = vec4(NORMAL, dot(VERTEX.xy - origin, axis));
            // Its tube pushed a little in and out by moving noise, as every form of a shot is.
            VERTEX += NORMAL * churn(VERTEX * 0.6, 1.7) * 2.55 * rough;
        }
        void fragment() {
            float along = surface.w;
            float across = dot(surface.xy, side);
            vec3 seen = (VIEW_MATRIX * MODEL_MATRIX * vec4(surface.xyz, 0.0)).xyz;
            float facing = normalize(seen).z;
            // Only the near face: the bolt runs over the side seen.
            if (facing <= 0.0) {
                discard;
            }
            // The outer tube glows in the bar's own colour, going to its rim colour over its outer part, as the picture's bands do.
            vec3 colour = mix(shell.rgb, rim.rgb, smoothstep(0.45, 1.0, abs(across)));
            // The inner tube, seen through the outer: where the line of sight crosses it, brighter the more of it the
            // line passes through. (The point seen across the face is at the tube's radius times its across.)
            float through = sqrt(max(0.0, 1.0 - pow(across / inner, 2.0)));
            colour = mix(colour, core.rgb, 0.85 * through);
            // A zigzag a period long, from one side of the face to the other and back, crawling along the tube: a hot
            // line in a softer glow.
            float zig = abs(fract(along / period + TIME * 2.0) * 2.0 - 1.0) * 2.0 - 1.0;
            float off = abs(across - zig * 0.75);
            float line = smoothstep(width, width * 0.3, off);
            float glow = smoothstep(width * 3.0, 0.0, off) * 0.6;
            float bolt = max(line, glow);
            ALBEDO = mix(colour, energy.rgb, bolt);
        }
        """;

    private static readonly Shader Look = new() { Code = Code };
    private static readonly Shader Bolt = new() { Code = BoltCode };

    /// <summary>A shot's form: its mesh, from the picture's middle with up as up, and the jets it trails.</summary>
    public sealed record Form(ArrayMesh Mesh, IReadOnlyList<Jet> Jets);

    /// <summary>A jet of flame from a propelled shot's back: where, which way out, how wide, and its colours, hottest first.</summary>
    public sealed record Jet(Vector2 At, Vector2 Back, float Radius, Color Hot, Color Body, Color Cool);

    /// <summary>The picture modelled.</summary>
    public static Form Build(Image picture)
    {
        var pixels = new Pixels(picture);
        var look = new ShaderMaterial { Shader = Look };
        look.SetShaderParameter(ColoursUniform, ImageTexture.CreateFromImage(Smoothed(pixels)));
        look.SetShaderParameter(SizeUniform, new Vector2(picture.GetWidth(), picture.GetHeight()));
        var calmer = (ShaderMaterial)look.Duplicate();
        calmer.SetShaderParameter(RoughUniform, Calmer);
        var looks = new Looks(look, calmer);
        var mesh = new ArrayMesh();
        var jets = new List<Jet>();
        foreach (List<Vector2I> piece in PiecesOf(pixels))
            Model(mesh, jets, picture, piece, looks);
        return new Form(mesh, jets);
    }

    /// <summary>Gives <paramref name="body"/> the form: its mesh, and a burning jet for each of its jets in place of any before.</summary>
    public static void Dress(MeshInstance3D body, Form form)
    {
        if (body.Mesh == form.Mesh)
            return;
        body.Mesh = form.Mesh;
        foreach (CpuParticles3D old in body.GetChildren().OfType<CpuParticles3D>())
            old.QueueFree();
        foreach (Jet jet in form.Jets)
            body.AddChild(Burning(jet));
    }

    /// <summary>
    /// What every jet's droplets share, made once: their form and look, and how they swell; and each kind of jet's
    /// colours, made the first time a jet of it burns. A shot is fired every few updates, and anything made new for each
    /// holds its buffers on the graphics card until it is collected.
    /// </summary>
    private static readonly SphereMesh Droplet = new()
    {
        Radius = 1, Height = 2, RadialSegments = 8, Rings = 4,
        // Its colours are given as sRGB, as the Compatibility renderer takes them; Vulkan and Direct3D 12 would take them as linear, and draw them paler.
        Material = new StandardMaterial3D
        {
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded, VertexColorUseAsAlbedo = true, VertexColorIsSrgb = true,
            BlendMode = BaseMaterial3D.BlendModeEnum.Add, DepthDrawMode = BaseMaterial3D.DepthDrawModeEnum.Disabled,
        },
    };

    private static readonly Curve Swell = SwellCurve();
    private static readonly Dictionary<Jet, Gradient> Ramps = [];

    private static Curve SwellCurve()
    {
        var swell = new Curve();
        swell.AddPoint(new Vector2(0, 0.6f));
        swell.AddPoint(new Vector2(1, 1.5f));
        return swell;
    }

    /// <summary>
    /// A jet's flame: a short, wide spray of fine glowing droplets fanning out of the back and slowing as they spread,
    /// hottest colour first, swelling a little as they cool and fade. It rides with the shot, so it keeps its shape
    /// however fast the shot flies.
    /// </summary>
    private static CpuParticles3D Burning(Jet jet)
    {
        if (!Ramps.TryGetValue(jet, out Gradient? colours))
        {
            Ramps[jet] = colours = new Gradient();
            colours.SetColor(0, jet.Hot);
            colours.SetColor(1, Colors.Black);
            colours.AddPoint(0.25f, jet.Body);
            colours.AddPoint(0.6f, jet.Cool);
        }

        return new CpuParticles3D
        {
            UseFixedSeed = true, Seed = EffectNoise.Chance.Randi(),
            Mesh = Droplet, Amount = 960, Lifetime = 0.12, Preprocess = 0.12, LocalCoords = true,
            Transform = Pointing(jet.Back, new Vector3(jet.At.X, jet.At.Y, 0)),
            EmissionShape = CpuParticles3D.EmissionShapeEnum.Sphere, EmissionSphereRadius = jet.Radius * 0.6f,
            Direction = Vector3.Up, Spread = 60, Gravity = Vector3.Zero, InitialVelocityMin = 40, InitialVelocityMax = 70,
            DampingMin = 250, DampingMax = 350,
            ScaleAmountMin = jet.Radius * 0.06f, ScaleAmountMax = jet.Radius * 0.12f, ScaleAmountCurve = Swell, ColorRamp = colours,
        };
    }

    /// <summary>
    /// A picture's pixels, read once (four bytes a pixel), each as Godot reads a pixel's colour, and which of them are
    /// opaque: the picture is read here, not a pixel at a time across to Godot.
    /// </summary>
    private sealed class Pixels
    {
        public int Width { get; }

        public int Height { get; }

        private readonly Color[] _colours;
        private readonly bool[] _opaque;

        public Pixels(Image picture)
        {
            if (picture.IsCompressed() || picture.GetFormat() != Image.Format.Rgba8)
                throw new ArgumentException($"A shot is modelled from a picture of four bytes a pixel, not {picture.GetFormat()}.", nameof(picture));
            (Width, Height) = (picture.GetWidth(), picture.GetHeight());
            byte[] data = picture.GetData();
            _colours = new Color[Width * Height];
            _opaque = new bool[Width * Height];
            for (int i = 0; i < _colours.Length; i++)
            {
                _colours[i] = new Color(Level(data[i * 4]), Level(data[i * 4 + 1]), Level(data[i * 4 + 2]), Level(data[i * 4 + 3]));
                _opaque[i] = _colours[i].A >= 0.5f;
            }
        }

        /// <summary>A byte's level, as Godot's own reading of a pixel works it.</summary>
        private static float Level(byte value) => (float)(value / 255.0);

        public Color this[int x, int y] => _colours[y * Width + x];

        public bool Opaque(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height && _opaque[y * Width + x];
    }

    /// <summary>
    /// The picture's colours spread into its empty pixels (each empty pixel taking its filled neighbours' mean, ring by
    /// ring outward), so nothing at a form's edge is mixed with the empty black. The look enlarges it smoothly as it
    /// draws: enlarging it eight times over here held the frame 16 to 30 ms for each new picture (#4326).
    /// </summary>
    private static Image Smoothed(Pixels picture)
    {
        int width = picture.Width, height = picture.Height;
        var colours = new Color[width * height];
        var known = new bool[width * height];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (picture.Opaque(x, y))
                    (colours[y * width + x], known[y * width + x]) = (picture[x, y] with { A = 1 }, true);
            }
        }

        // Ring by ring: each empty pixel beside a known one takes their mean, from the ring before only.
        var next = new Color[colours.Length];
        var nextKnown = new bool[known.Length];
        bool spread = true;
        while (spread)
        {
            spread = false;
            Array.Copy(colours, next, colours.Length);
            Array.Copy(known, nextKnown, known.Length);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (known[y * width + x])
                        continue;
                    Color sum = new(0, 0, 0, 0);
                    int count = 0;
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            int nx = x + dx, ny = y + dy;
                            if (nx >= 0 && ny >= 0 && nx < width && ny < height && known[ny * width + nx])
                                (sum, count) = (sum + colours[ny * width + nx], count + 1);
                        }
                    }

                    if (count > 0)
                    {
                        (next[y * width + x], nextKnown[y * width + x]) = (sum / count, true);
                        spread = true;
                    }
                }
            }

            (colours, next) = (next, colours);
            (known, nextKnown) = (nextKnown, known);
        }

        var filled = Image.CreateEmpty(width, height, false, Image.Format.Rgba8);
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
                filled.SetPixel(x, y, known[y * width + x] ? colours[y * width + x] : Colors.Black);
        }

        return filled;
    }

    /// <summary>The picture's opaque pixels, gathered into pieces that touch, corners included.</summary>
    private static IEnumerable<List<Vector2I>> PiecesOf(Pixels picture)
    {
        int width = picture.Width, height = picture.Height;
        var seen = new bool[width, height];
        for (int y0 = 0; y0 < height; y0++)
        {
            for (int x0 = 0; x0 < width; x0++)
            {
                if (seen[x0, y0] || !picture.Opaque(x0, y0))
                    continue;
                var piece = new List<Vector2I>();
                var open = new Stack<Vector2I>();
                open.Push(new Vector2I(x0, y0));
                seen[x0, y0] = true;
                while (open.Count > 0)
                {
                    Vector2I at = open.Pop();
                    piece.Add(at);
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            int nx = at.X + dx, ny = at.Y + dy;
                            if (picture.Opaque(nx, ny) && !seen[nx, ny])
                            {
                                seen[nx, ny] = true;
                                open.Push(new Vector2I(nx, ny));
                            }
                        }
                    }
                }

                yield return piece;
            }
        }
    }

    /// <summary>
    /// The piece's pixels that its empty middle does not reach: those that touch, side by side, the empty pixels
    /// joined to the picture's edge. With an empty middle of more than a few pixels the piece is a ring and these are
    /// it; the rest lie inside it. Null when the piece has no such middle.
    /// </summary>
    private static HashSet<Vector2I>? RingOf(List<Vector2I> piece)
    {
        var inPiece = piece.ToHashSet();
        int left = piece.Min(p => p.X) - 1, right = piece.Max(p => p.X) + 1;
        int top = piece.Min(p => p.Y) - 1, bottom = piece.Max(p => p.Y) + 1;
        var outside = new HashSet<Vector2I>();
        var open = new Stack<Vector2I>();
        open.Push(new Vector2I(left, top));
        outside.Add(new Vector2I(left, top));
        Vector2I[] sides = [Vector2I.Left, Vector2I.Right, Vector2I.Up, Vector2I.Down];
        while (open.Count > 0)
        {
            Vector2I at = open.Pop();
            foreach (Vector2I side in sides)
            {
                Vector2I next = at + side;
                if (next.X < left || next.X > right || next.Y < top || next.Y > bottom || inPiece.Contains(next) || !outside.Add(next))
                    continue;
                open.Push(next);
            }
        }

        int enclosed = (right - left + 1) * (bottom - top + 1) - outside.Count - piece.Count;
        if (enclosed < 6)
            return null;
        return piece.Where(p => sides.Any(side => outside.Contains(p + side))).ToHashSet();
    }

    /// <summary>A pixel's middle, from the picture's middle with up as up.</summary>
    private static Vector2 Place(Image picture, Vector2I pixel) =>
        new(pixel.X + 0.5f - picture.GetWidth() / 2f, picture.GetHeight() / 2f - pixel.Y - 0.5f);

    /// <summary>How bright a colour looks to the eye.</summary>
    private static float Brightness(Color colour) => 0.299f * colour.R + 0.587f * colour.G + 0.114f * colour.B;

    /// <summary>Gives one piece its form, by what its pixels make.</summary>
    /// <remarks>A piece <paramref name="inside"/> a ring is part of the ring's shot, never propelled itself.</remarks>
    private static void Model(ArrayMesh mesh, List<Jet> jets, Image picture, List<Vector2I> piece, Looks looks, bool inside = false)
    {
        if (RingOf(piece) is { } ring)
        {
            List<Vector2> round = ring.Select(p => Place(picture, p)).ToList();
            Vector2 centre = round.Aggregate(Vector2.Zero, (sum, p) => sum + p) / round.Count;
            float outer = round.Max(p => (p - centre).Length()) + 0.5f;
            float inner = round.Min(p => (p - centre).Length()) - 0.5f;
            var torus = new TorusMesh { InnerRadius = inner, OuterRadius = outer, Rings = 32, RingSegments = 12 };
            // A torus is made lying flat, about its up; stood up, it faces the camera.
            Add(mesh, torus, new Transform3D(new Basis(Vector3.Right, Mathf.Pi / 2), new Vector3(centre.X, centre.Y, 0)), looks.Calmer);
            var within = piece.Where(p => !ring.Contains(p)).ToList();
            foreach (List<Vector2I> part in Connected(within))
                Model(mesh, jets, picture, part, looks, inside: true);
            return;
        }

        List<Vector2> pixels = piece.Select(p => Place(picture, p)).ToList();
        Vector2 middle = pixels.Aggregate(Vector2.Zero, (sum, p) => sum + p) / pixels.Count;

        // The line the piece spreads furthest along, and how far along and across it.
        float xx = 0, yy = 0, xy = 0;
        foreach (Vector2 at in pixels)
        {
            Vector2 d = at - middle;
            (xx, yy, xy) = (xx + d.X * d.X, yy + d.Y * d.Y, xy + d.X * d.Y);
        }

        float angle = 0.5f * Mathf.Atan2(2 * xy, xx - yy);
        var along = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        var across = new Vector2(-along.Y, along.X);
        float Spread(Vector2 way) => pixels.Max(p => (p - middle).Dot(way)) - pixels.Min(p => (p - middle).Dot(way)) + 1;
        float length = Spread(along), thickness = Spread(across);

        // A bar: long, or a block filling the rectangle it spans (as a spazer's short thick start does). A cylinder lying
        // along it, square at its ends.
        int spanned = (piece.Max(p => p.X) - piece.Min(p => p.X) + 1) * (piece.Max(p => p.Y) - piece.Min(p => p.Y) + 1);
        if (length >= thickness * 2.5f || (length >= thickness * 1.1f && piece.Count >= spanned * 0.92f))
        {
            if (RepeatOf(picture, piece, along, across) is { } period)
            {
                EnergyBar(mesh, picture, piece, middle, along, across, length, thickness, period, IsThin(thickness) ? Calmer : 1);
                return;
            }

            var bar = new CylinderMesh { TopRadius = thickness / 2, BottomRadius = thickness / 2, Height = length, RadialSegments = 20, Rings = RingsAlong(length) };
            Add(mesh, bar, Pointing(along, new Vector3(middle.X, middle.Y, 0)), IsThin(thickness) ? looks.Calmer : looks.Full);
            return;
        }

        // Propelled: its brightness climbs steadily toward one end, its nose; the rest of it trails as flame.
        List<Color> colours = piece.Select(p => picture.GetPixel(p.X, p.Y)).ToList();
        float top = colours.Max(Brightness), bottom = colours.Min(Brightness);
        var hottest = pixels.Where((_, i) => Brightness(colours[i]) >= top - 0.08f).ToList();
        Vector2 toward = hottest.Aggregate(Vector2.Zero, (sum, p) => sum + p) / hottest.Count - middle;
        if (!inside && toward.Length() > 0.25f && Climb(pixels, colours, middle, toward.Normalized()) >= 0.6f)
        {
            // Its nose points the nearest of the eight ways shots fly.
            Vector2 nose = Vector2.Right.Rotated(Mathf.Round(toward.Angle() / (Mathf.Pi / 4)) * (Mathf.Pi / 4));
            Bullet(mesh, jets, pixels, colours, middle, nose, (top + bottom) / 2, looks.Calmer);
            return;
        }

        // How far the piece reaches from its middle each sixteenth of the way around; its arms are the eight main ways
        // that reach well past the least of them, the notches between.
        float Reach(Vector2 way) => pixels.Where(p => Mathf.Abs((p - middle).Cross(way)) <= 0.75f && (p - middle).Dot(way) > 0)
            .Select(p => (p - middle).Dot(way) + 0.5f).DefaultIfEmpty(0).Max();
        float heart = Enumerable.Range(0, 16).Min(k => Reach(Vector2.Right.Rotated(k * Mathf.Pi / 8)));
        var arms = Enumerable.Range(0, 8).Select(k => Vector2.Right.Rotated(k * Mathf.Pi / 4))
            .Select(way => (Way: way, Reach: Reach(way)))
            .Where(arm => arm.Reach >= heart * 1.2f && arm.Reach >= heart + 1.5f)
            .ToList();
        if (arms.Count >= 3)
        {
            // A star: a sphere for its heart, a cone along each arm.
            Add(mesh, new SphereMesh { Radius = heart, Height = heart * 2, RadialSegments = 24, Rings = 12 }, Transform3D.Identity.Translated(new Vector3(middle.X, middle.Y, 0)), looks.Full);
            foreach ((Vector2 way, float reach) in arms)
            {
                float stretch = reach - heart * 0.6f;
                var cone = new CylinderMesh { TopRadius = 0, BottomRadius = heart * 0.45f, Height = stretch, RadialSegments = 12, Rings = RingsAlong(stretch) };
                Vector2 at = middle + way * (heart * 0.6f + stretch / 2);
                Add(mesh, cone, Pointing(way, new Vector3(at.X, at.Y, 0)), looks.Full);
            }

            return;
        }

        // Anything else: a sphere as large as the piece.
        float radius = Math.Max(length, thickness) / 2;
        Add(mesh, new SphereMesh { Radius = radius, Height = radius * 2, RadialSegments = 24, Rings = 12 }, Transform3D.Identity.Translated(new Vector3(middle.X, middle.Y, 0)), looks.Calmer);
    }

    /// <summary>How steadily brightness climbs along <paramref name="way"/>: the correlation of the two, from -1 to 1.</summary>
    private static float Climb(List<Vector2> pixels, List<Color> colours, Vector2 middle, Vector2 way)
    {
        var along = pixels.Select(p => (p - middle).Dot(way)).ToList();
        var bright = colours.Select(Brightness).ToList();
        float meanAlong = along.Average(), meanBright = bright.Average();
        float together = 0, alongSpread = 0, brightSpread = 0;
        for (int i = 0; i < along.Count; i++)
        {
            together += (along[i] - meanAlong) * (bright[i] - meanBright);
            alongSpread += (along[i] - meanAlong) * (along[i] - meanAlong);
            brightSpread += (bright[i] - meanBright) * (bright[i] - meanBright);
        }

        return alongSpread * brightSpread == 0 ? 0 : together / Mathf.Sqrt(alongSpread * brightSpread);
    }

    /// <summary>
    /// A propelled shot: a bullet, its body as wide as the picture's brighter half (the pixels at least halfway from its
    /// darkest to its brightest) and running from that half's back to its front, a flat back and a long round nose;
    /// coloured from the picture. Its jet burns from a little inside its back, in the picture's own colours: its
    /// brightest, its most coloured and its darkest.
    /// </summary>
    private static void Bullet(ArrayMesh mesh, List<Jet> jets, List<Vector2> pixels, List<Color> colours, Vector2 middle, Vector2 nose,
        float halfway, Material look)
    {
        var bright = pixels.Where((_, i) => Brightness(colours[i]) >= halfway).ToList();
        Vector2 side = nose.Orthogonal();
        float back = bright.Min(p => (p - middle).Dot(nose)) - 0.5f, front = bright.Max(p => (p - middle).Dot(nose)) + 0.5f;
        float radius = (bright.Max(p => (p - middle).Dot(side)) - bright.Min(p => (p - middle).Dot(side)) + 1) / 2;
        float point = radius * 1.4f, body = Math.Max(0.5f, front - back - point);
        Vector2 rear = middle + nose * back;
        Vector2 bodyMiddle = rear + nose * (body / 2);
        Add(mesh, new CylinderMesh { TopRadius = radius, BottomRadius = radius, Height = body, RadialSegments = 20, Rings = RingsAlong(body), CapTop = false },
            Pointing(nose, new Vector3(bodyMiddle.X, bodyMiddle.Y, 0)), look);
        Vector2 shoulder = rear + nose * body;
        Transform3D nosePlace = Pointing(nose, new Vector3(shoulder.X, shoulder.Y, 0)) * new Transform3D(Basis.FromScale(new Vector3(1, 1.4f, 1)), Vector3.Zero);
        // A whole sphere, stretched: its back half lies inside the body.
        Add(mesh, new SphereMesh { Radius = radius, Height = radius * 2, RadialSegments = 20, Rings = 12 }, nosePlace, look);
        Color hot = colours.MaxBy(Brightness), cool = colours.MinBy(Brightness), most = colours.MaxBy(c => c.S * c.V);
        // The spray starts a little inside the body, toward the nose, so it bursts from around the back rather than behind it.
        jets.Add(new Jet(rear + nose * (radius * 0.6f), -nose, radius, hot, most, cool));
    }

    /// <summary>
    /// How many pixels a bar's colours take to repeat along it, read along each of its lines: the longest of the lines'
    /// own repeats, when it is a few pixels (a zigzag); null when some line repeats less often or never.
    /// </summary>
    private static int? RepeatOf(Image picture, List<Vector2I> piece, Vector2 along, Vector2 across)
    {
        // A step of one pixel along the bar's main way, in the picture's own pixels (down as down).
        var step = new Vector2(along.X, -along.Y) / Math.Max(Mathf.Abs(along.X), Mathf.Abs(along.Y));
        var stepI = new Vector2I(Mathf.RoundToInt(step.X), Mathf.RoundToInt(step.Y));
        var inPiece = piece.ToHashSet();
        int longest = 1;
        // Each line starts at a pixel with no pixel of the piece behind it.
        foreach (Vector2I start in piece.Where(p => !inPiece.Contains(p - stepI)))
        {
            var line = new List<Color>();
            for (Vector2I at = start; inPiece.Contains(at); at += stepI)
                line.Add(picture.GetPixel(at.X, at.Y));
            if (line.Count < 8)
                continue;
            int? own = Enumerable.Range(1, 6).Cast<int?>()
                .FirstOrDefault(p => Enumerable.Range(0, line.Count - p!.Value).All(i => line[i].IsEqualApprox(line[i + p!.Value])));
            if (own is not { } repeat)
                return null;
            longest = Math.Max(longest, repeat);
        }

        return longest >= 2 ? longest : null;
    }

    /// <summary>
    /// A bar of energy: a tube as thick as the bar glowing in its most coloured colour, going to its darkest at its
    /// edges, with a thin tube of its brightest colour inside it, seen through it as a bright line along its middle
    /// (worked out in the outer tube's look, from where the line of sight crosses the inner one); and over its face a
    /// bolt, a lighter shade of its colour, zigzagging a zig and a zag for each repeat of the picture's colours along
    /// it, and crawling along it.
    /// </summary>
    private static void EnergyBar(ArrayMesh mesh, Image picture, List<Vector2I> piece, Vector2 middle, Vector2 along, Vector2 across,
        float length, float thickness, int period, float rough)
    {
        List<Color> colours = piece.Select(p => picture.GetPixel(p.X, p.Y)).ToList();
        Color core = colours.MaxBy(Brightness), energy = colours.MaxBy(c => c.S * c.V), rim = colours.MinBy(Brightness);
        float innerRadius = Math.Max(0.45f, thickness * 0.17f);
        var outer = new ShaderMaterial { Shader = Bolt };
        outer.SetShaderParameter(RimUniform, rim);
        outer.SetShaderParameter(ShellUniform, energy);
        outer.SetShaderParameter(CoreUniform, core);
        outer.SetShaderParameter(InnerUniform, innerRadius / (thickness / 2));
        outer.SetShaderParameter(EnergyUniform, energy.Lerp(Colors.White, 0.8f));
        outer.SetShaderParameter(OriginUniform, middle);
        outer.SetShaderParameter(AxisUniform, along);
        outer.SetShaderParameter(SideUniform, across);
        outer.SetShaderParameter(PeriodUniform, (float)period);
        outer.SetShaderParameter(WidthUniform, 1.5f / thickness);
        outer.SetShaderParameter(RoughUniform, rough);
        Transform3D placed = Pointing(along, new Vector3(middle.X, middle.Y, 0));
        Add(mesh, new CylinderMesh { TopRadius = thickness / 2, BottomRadius = thickness / 2, Height = length, RadialSegments = 24, Rings = RingsAlong(length) }, placed, outer);
    }

    /// <summary>The pixels gathered into pieces that touch, corners included.</summary>
    private static IEnumerable<List<Vector2I>> Connected(List<Vector2I> pixels)
    {
        var left = pixels.ToHashSet();
        while (left.Count > 0)
        {
            Vector2I first = left.First();
            left.Remove(first);
            var part = new List<Vector2I> { first };
            for (int i = 0; i < part.Count; i++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        var next = new Vector2I(part[i].X + dx, part[i].Y + dy);
                        if (left.Remove(next))
                            part.Add(next);
                    }
                }
            }

            yield return part;
        }
    }

    /// <summary>A placing at <paramref name="at"/> that turns a form's own up, its length, to lie along <paramref name="way"/>.</summary>
    private static Transform3D Pointing(Vector2 way, Vector3 at)
    {
        float turn = Mathf.Atan2(way.Y, way.X) - Mathf.Pi / 2;
        return new Transform3D(new Basis(Vector3.Back, turn), at);
    }

    /// <summary>Adds a ready-made form to the mesh, placed, as a surface of its own with its look.</summary>
    /// <summary>How rough a calmer form is against a full one: an orb, a ring, a bullet and a thin bar (the owner's, 2026-11-30).</summary>
    private const float Calmer = 0.5f;

    /// <summary>A bar thinner than this, in pixels, is a thin one, roughened at half; a thicker one in full (a charged spazer's).</summary>
    private const float ThinBar = 3.5f;

    private static bool IsThin(float thickness) => thickness < ThinBar;

    /// <summary>A shot's looks: its forms' in full, and its calmer forms'.</summary>
    private sealed record Looks(Material Full, Material Calmer);

    /// <summary>
    /// How many rings a form so long is cut into along its length: one every pixel and a half, so the noise that pushes
    /// its surface in and out (<see cref="EffectNoise"/>) bends it along its whole length, not at its ends alone.
    /// </summary>
    private static int RingsAlong(float length) => Math.Max(1, (int)MathF.Ceiling(length / 1.5f));

    private static void Add(ArrayMesh mesh, PrimitiveMesh form, Transform3D placed, Material look)
    {
        Godot.Collections.Array arrays = form.GetMeshArrays();
        var vertices = (Vector3[])arrays[(int)Mesh.ArrayType.Vertex];
        var normals = (Vector3[])arrays[(int)Mesh.ArrayType.Normal];
        for (int i = 0; i < vertices.Length; i++)
        {
            vertices[i] = placed * vertices[i];
            normals[i] = (placed.Basis * normals[i]).Normalized();
        }

        arrays[(int)Mesh.ArrayType.Vertex] = vertices;
        arrays[(int)Mesh.ArrayType.Normal] = normals;
        arrays[(int)Mesh.ArrayType.Tangent] = default;
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
        mesh.SurfaceSetMaterial(mesh.GetSurfaceCount() - 1, look);
    }
}
