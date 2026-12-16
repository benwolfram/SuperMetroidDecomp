using Godot;

namespace Game.Effects;

/// <summary>
/// A bolt of lightning in a 3D scene (the experiment of #3999): energy crackling from one point to another along a
/// jagged path that jumps to a new one every few updates, in one of its shapes (<see cref="Shape"/>): a sharp zigzag of
/// even teeth that still shivers (a pirate's eye beam), or a bundle of thin strands of tight, jumpy lightning (the
/// grapple's line, whose picture is a squiggle of electricity, and the arcs of the Wrecked Ship's sparks); drawn as a ribbon facing
/// the camera, white-hot along its core and its colour in a soft glow about it, added on. A space pirate's eye beam and
/// Samus's grapple beam are each one, laid where their pictures lie; it may end in a glowing knot (the grapple's end, the
/// flare at a pirate's eye before its beam). Presentation alone: nothing of play reads it.
/// </summary>
public sealed class BoltInDepth
{
    /// <summary>
    /// Its looks' uniforms, each named once: a name given as text is made a new name each time it is set, an
    /// object the collector must finalize.
    /// </summary>
    private static readonly StringName ColourUniform = "colour";
    private static readonly StringName StrengthUniform = "strength";

    private const string Code = """
        shader_type spatial;
        render_mode unshaded, blend_add, depth_draw_never, cull_disabled;
        uniform vec3 colour : source_color;
        uniform float strength = 1.0;
        void fragment() {
            // Across the ribbon, from its middle (0) to its edges (1): a white core, its colour about it, fading out.
            float across = abs(UV.y * 2.0 - 1.0);
            float core = exp(-across * across * 60.0);
            float glow = exp(-across * across * 6.0);
            ALBEDO = (colour * glow * 0.9 + vec3(1.0) * core) * strength;
        }
        """;

    private const string KnotCode = """
        shader_type spatial;
        render_mode unshaded, blend_add, depth_draw_never, cull_disabled;
        uniform vec3 colour : source_color;
        uniform float strength = 1.0;
        void fragment() {
            float from_middle = length(UV * 2.0 - 1.0);
            float core = exp(-from_middle * from_middle * 18.0);
            float glow = exp(-from_middle * from_middle * 3.5);
            ALBEDO = (colour * glow + vec3(1.0) * core) * strength;
        }
        """;

    private static readonly Shader Look = new() { Code = Code };
    private static readonly Shader KnotLook = new() { Code = KnotCode };

    /// <summary>
    /// The shape of a bolt: a zigzag of even teeth (a pirate's eye beam, whose picture is one) or lightning; how far apart
    /// its points lie along it and how far they reach either way; how many strands it is (the grapple's line is a bundle
    /// of thin crackling strands, as its picture is a squiggle of electricity); and how often it jumps to a new path.
    /// </summary>
    /// <param name="Arcs">For lightning, whether its strands crackle as the grapple's do: each a new erratic path every
    /// update, its kinks thrown forward and back along it as well as across, each flickering on its own, short sparks
    /// forking off them.</param>
    public readonly record struct Shape(bool Zigzag, float Spacing, float Reach, int Strands, float Jumps, bool Arcs = false);

    /// <summary>A pirate's eye beam: one zigzag of even teeth that shivers.</summary>
    public static Shape Zigzag { get; } = new(true, 3.5f, 2.6f, 1, 0.05f);

    /// <summary>
    /// The grapple's line, as its picture is: a tightly bound bundle of three thin, erratic bolts, a sharp kink every
    /// pixel or two, re-jagged every update.
    /// </summary>
    public static Shape Crackling { get; } = new(false, 1.8f, 2.2f, 3, 0f, Arcs: true);

    /// <summary>
    /// A Wrecked Ship spark's arcs (<see cref="SparkInDepth"/>): one erratic bolt lashing out of the spark, kinked every
    /// two pixels or so, re-jagged every update, forking short sparks.
    /// </summary>
    public static Shape Discharge { get; } = new(false, 2.2f, 1.8f, 1, 0f, Arcs: true);

    private readonly ImmediateMesh _mesh = new();
    private readonly MeshInstance3D _ribbon;
    private readonly MeshInstance3D _knot;
    private readonly ShaderMaterial _look = new() { Shader = Look };
    private readonly ShaderMaterial _knotLook = new() { Shader = KnotLook };
    private readonly RandomNumberGenerator _random = new();
    private readonly Shape _shape;
    private float _sinceJump;
    private Vector3 _from, _to;

    /// <summary>
    /// Its strands' paths, one for each, laid anew as it jumps; and the sparks forking off them now, the first
    /// <see cref="_sparksShown"/> of those kept, each a short path. The lists are kept and laid again, not made anew: a
    /// bolt that jumps every update, as a spark's arcs do, made a dozen lists each update for the collector (#4326).
    /// </summary>
    private readonly List<List<Vector2>> _paths = [];
    private readonly List<List<Vector2>> _sparks = [];
    private int _sparksShown;
    private bool _laid;

    /// <summary>A bolt of a shape in <paramref name="scene"/>.</summary>
    public BoltInDepth(Node scene, Shape shape)
    {
        _shape = shape;
        _sinceJump = shape.Jumps;
        for (int strand = 0; strand < shape.Strands; strand++)
            _paths.Add([]);
        _random.Seed = EffectNoise.Chance.Randi();
        _ribbon = new MeshInstance3D { Mesh = _mesh, MaterialOverride = _look, Name = "Bolt" };
        _knot = new MeshInstance3D { Mesh = new QuadMesh { Size = Vector2.One }, MaterialOverride = _knotLook, Name = "Knot", Visible = false };
        scene.AddChild(_ribbon);
        scene.AddChild(_knot);
    }

    /// <summary>
    /// Shows the bolt from <paramref name="from"/> to <paramref name="to"/>, each strand so many units wide, in its colour
    /// and as strong as asked; a knot as large as asked glows at its end (none for a size of nothing). A bolt with no
    /// length shows only its knot.
    /// </summary>
    public void Show(Vector3 from, Vector3 to, float width, Color colour, float strength, float knot, float delta)
    {
        _ribbon.Visible = true;
        _look.SetShaderParameter(ColourUniform, colour);
        _look.SetShaderParameter(StrengthUniform, strength);
        _knotLook.SetShaderParameter(ColourUniform, colour);
        _knotLook.SetShaderParameter(StrengthUniform, strength);
        _knot.Visible = knot > 0;
        _knot.Position = to + new Vector3(0, 0, 1);
        _knot.Scale = new Vector3(knot, knot, 1);

        // It jumps to a new path every so often, and whenever its ends move far.
        _sinceJump += delta;
        if (!_laid || _sinceJump >= _shape.Jumps || (from - _from).Length() > 3 || (to - _to).Length() > 3)
        {
            (_from, _to, _sinceJump, _laid) = (from, to, 0, true);
            foreach (List<Vector2> path in _paths)
                Jagged(new Vector2(from.X, from.Y), new Vector2(to.X, to.Y), path);
            _sparksShown = _shape.Arcs ? Sparks() : 0;
        }

        _mesh.ClearSurfaces();
        for (int strand = 0; strand < _paths.Count; strand++)
        {
            // An arc flickers on its own: now bright, now thin, now and then gone for an update.
            float flicker = _shape.Arcs ? (_random.Randf() < 0.08f ? 0 : _random.RandfRange(0.55f, 1.15f)) : 1;
            if (_paths[strand].Count >= 2 && flicker > 0)
                Ribbon(_paths[strand], width * flicker);
        }

        for (int spark = 0; spark < _sparksShown; spark++)
            Ribbon(_sparks[spark], width * 0.55f);
    }

    /// <summary>Shows nothing.</summary>
    public void Hide()
    {
        _ribbon.Visible = false;
        _knot.Visible = false;
    }

    /// <summary>Takes it out of the scene.</summary>
    public void Free()
    {
        _ribbon.QueueFree();
        _knot.QueueFree();
    }

    /// <summary>
    /// One path from one point to another: points between them its shape's spacing apart, thrown out across the line by
    /// its reach, by turns either way for a zigzag (each shivering a little) and at random for lightning; the ends on
    /// the line, lightning reaching least near them.
    /// </summary>
    private void Jagged(Vector2 from, Vector2 to, List<Vector2> path)
    {
        path.Clear();
        path.Add(from);
        Vector2 along = to - from;
        float length = along.Length();
        if (length < 0.5f)
        {
            path.Add(to);
            return;
        }

        Vector2 across = new Vector2(-along.Y, along.X) / length;
        int count = Math.Max(2, (int)Math.Round(length / _shape.Spacing));
        for (int i = 1; i < count; i++)
        {
            float at = (float)i / count;
            float off = _shape.Zigzag
                ? (i % 2 == 0 ? 1 : -1) * _shape.Reach + _random.RandfRange(-0.6f, 0.6f)
                : _random.RandfRange(-_shape.Reach, _shape.Reach) * Math.Min(1, Math.Min(at, 1 - at) * 8);
            // A crackling strand's kinks are thrown forward and back along it too, so it folds on itself, erratic.
            float shift = _shape.Arcs ? _random.RandfRange(-0.7f, 0.7f) * _shape.Spacing / length : 0;
            path.Add(from + along * (at + shift) + across * off);
        }

        path.Add(to);
    }

    /// <summary>Short sparks forking off the strands at random points: a few each update, each a crooked little path.</summary>
    private int Sparks()
    {
        int laid = 0;
        foreach (List<Vector2> path in _paths)
        {
            if (path.Count < 4 || _random.Randf() > 0.45f)
                continue;
            int at = _random.RandiRange(1, path.Count - 2);
            Vector2 start = path[at], way = Vector2.FromAngle(_random.RandfRange(0, Mathf.Tau));
            float reach = _random.RandfRange(1.5f, 3f);
            Vector2 bend = start + way * reach * 0.5f + new Vector2(_random.RandfRange(-1, 1), _random.RandfRange(-1, 1));
            if (laid == _sparks.Count)
                _sparks.Add([]);
            List<Vector2> spark = _sparks[laid++];
            spark.Clear();
            spark.Add(start);
            spark.Add(bend);
            spark.Add(start + way * reach);
        }

        return laid;
    }

    /// <summary>Lays a ribbon along a path, so wide, facing the camera, its across from one edge (0) to the other (1).</summary>
    private void Ribbon(List<Vector2> path, float width)
    {
        _mesh.SurfaceBegin(Mesh.PrimitiveType.TriangleStrip);
        for (int i = 0; i < path.Count; i++)
        {
            Vector2 before = path[Math.Max(i - 1, 0)], after = path[Math.Min(i + 1, path.Count - 1)];
            Vector2 way = (after - before).Normalized();
            Vector2 side = new Vector2(-way.Y, way.X) * width / 2;
            _mesh.SurfaceSetUV(new Vector2(0, 0));
            _mesh.SurfaceAddVertex(new Vector3(path[i].X + side.X, path[i].Y + side.Y, 0));
            _mesh.SurfaceSetUV(new Vector2(0, 1));
            _mesh.SurfaceAddVertex(new Vector3(path[i].X - side.X, path[i].Y - side.Y, 0));
        }

        _mesh.SurfaceEnd();
    }
}
