using Engine.Actors.Components;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <summary>
/// A vent's steam as a jet of particles (the experiment of #3999), in place of the vent's own pictures, which are made
/// clear and go on being read by everything of play as before. While the vent's timeline shows its jet (a picture whose
/// name says "jet": bursting, lengthening, full) steam is forced out of a narrow nozzle the way its pictures point and
/// fans out in a cone, each wisp leaving fast as a speck, swelling as it goes and stopping somewhere along the vent's
/// own jet, so it shows as a stream and not a clump; once stopped it rises, swells and thins away. The way is read from the picture's name ("up", "down", "left" or "right").
/// As the room is shown turned (<see cref="Room.ShownTurn"/>) the steam leaves along the turned pipe but rises to the
/// screen's top, as steam does whatever its pipe does, and when the room is jolted aside the steam in the air is left
/// behind a moment and caught up with. It gives off no light and takes none: steam is seen
/// by the light it scatters, drawn pale and see-through over what lies behind it. Each puff blows as hard as the next of a
/// fixed, uneven course says, so a vent hisses weakly one time and gushes the next, as when a pipe is giving way; the
/// vent's own timing, which play reads, is kept. When the room is knocked (<see cref="RoomTurn.Moved"/>) mid-puff, the puff
/// gushes as hard as any; a vent between puffs is left be. Presentation alone: nothing of play reads it.
/// </summary>
public partial class SteamJet : Node2D
{
    /// <summary>The visual whose pictures are the vent's.</summary>
    [Export]
    public NodePath Visual { get; set; } = "../Visual";

    /// <summary>
    /// How fast steam leaves the vent, in pixels a second, at its slowest and fastest, and how hard it is slowed: every
    /// wisp bursts out fast, and is braked hard or less so it stops somewhere from 13 to 40 pixels out, the furthest
    /// about where the vent's own jet reaches (40 pixels in a fifth of a second). Leaving alike, none overtakes another.
    /// </summary>
    private const float SlowestOut = 270, FastestOut = 330, LeastSlowing = 1300, MostSlowing = 2800;

    /// <summary>How long a wisp lasts, in seconds, and how fast it rises once stopped, in pixels a second each second.</summary>
    private const float Lasts = 0.75f, Rise = 80;

    /// <summary>
    /// How long, in seconds, steam left behind by a lurch takes to be most of the way caught up with: about as long as
    /// a jolt lasts, so it is seen to trail and not to hang.
    /// </summary>
    private const float CatchUp = 0.12f;

    /// <summary>
    /// How hard each puff blows, in turn, as a share of the vent's own jet: how far it reaches and how thick it shows.
    /// Most are wisps and a few gush, so the steam does not read as one steady beat; none is less than a wisp, for
    /// every puff hurts as the vent's jet does. Each vent starts at its own place in the course, by where it lies, so
    /// no two keep step.
    /// </summary>
    private static readonly float[] Strengths = [1.1f, 0.45f, 0.5f, 0.85f, 0.45f, 0.55f, 0.5f, 1.15f, 0.45f, 0.6f];

    /// <summary>How hard a puff gushes when a knock lands on it: as hard as the hardest of <see cref="Strengths"/>, and a little more.</summary>
    private const float Gush = 1.3f;

    /// <summary>A soft puff, made once: a small round glow.</summary>
    private static readonly ImageTexture Puff = MakePuff();

    private ActorVisual? _of;

    /// <summary>How many puffs it has blown, and whether it is blowing one now.</summary>
    private int _puffs;

    private bool _blowing;

    /// <summary>Whether the room was shown knocked aside when last drawn.</summary>
    private bool _knocked;

    /// <summary>
    /// How far the vent is shown jolted aside (<see cref="RoomTurn.Moved"/>), in pixels, as far as the steam has caught
    /// up with it.
    /// </summary>
    private Vector2 _caughtUp;

    /// <summary>How thick the steam shows now, eased to the puff's own so a new puff does not flash the steam still in the air.</summary>
    private float _thickness = 1, _thick = 1;

    private CanvasGroup? _group;

    private readonly CpuParticles2D _jet = new()
    {
        // Its puffs lie in the room, as the vent does: they go with it as the room is shown scrolled or turned.
        Name = "Jet", Amount = 140, Lifetime = Lasts, Emitting = false, LocalCoords = true, Spread = 16,
        InitialVelocityMin = SlowestOut, InitialVelocityMax = FastestOut, DampingMin = LeastSlowing, DampingMax = MostSlowing,
        Gravity = new Vector2(0, -Rise), ScaleAmountMin = 0.8f, ScaleAmountMax = 1.2f, Texture = Puff,
        EmissionShape = CpuParticles2D.EmissionShapeEnum.Rectangle, LightMask = 0,
    };

    public SteamJet()
    {
        // Each wisp is slowed only while it streams out (under a third of its life), so once stopped it is free to rise.
        var slowing = new Curve();
        slowing.AddPoint(new Vector2(0, 1));
        slowing.AddPoint(new Vector2(0.3f, 1));
        slowing.AddPoint(new Vector2(0.42f, 0));
        _jet.DampingCurve = slowing;
        // It leaves the nozzle a speck and swells as it goes, most as it rises and spreads, and thins to nothing.
        var swell = new Curve { MaxValue = 3 };
        swell.AddPoint(new Vector2(0, 0.15f));
        swell.AddPoint(new Vector2(0.2f, 1.5f));
        swell.AddPoint(new Vector2(1, 2f));
        _jet.ScaleAmountCurve = swell;
        var thinning = new Gradient();
        thinning.SetColor(0, new Color(0.95f, 0.97f, 1f, 0.55f));
        thinning.SetColor(1, new Color(0.92f, 0.95f, 1f, 0f));
        thinning.AddPoint(0.3f, new Color(0.92f, 0.95f, 1f, 0.25f));
        _jet.ColorRamp = thinning;
        _jet.Material = new CanvasItemMaterial { LightMode = CanvasItemMaterial.LightModeEnum.Unshaded };
        if (CeresExplore.TintedSteam)
        {
            var dim = new Gradient();
            dim.SetColor(0, new Color(0.82f, 0.74f, 0.74f, 0.5f));
            dim.SetColor(1, new Color(0.62f, 0.5f, 0.52f, 0f));
            dim.AddPoint(0.3f, new Color(0.72f, 0.62f, 0.64f, 0.24f));
            _jet.ColorRamp = dim;
        }

        if (CeresExplore.Chunky)
            _jet.TextureFilter = TextureFilterEnum.Nearest;
        if (CeresExplore.Stepped)
            _jet.Texture = MakeSteppedPuff();
        _jet.UseFixedSeed = true;
        if (CeresExplore.PixelSteam)
        {
            _group = new CanvasGroup { Name = "Pixels", Material = new ShaderMaterial { Shader = new Shader { Code = CeresExplore.PixelShader } } };
            _group.AddChild(_jet);
            AddChild(_group);
        }
        else
        {
            AddChild(_jet);
        }
    }

    /// <inheritdoc/>
    public override void _Ready()
    {
        _of = GetNode<ActorVisual>(Visual);
        // Its own fixed draws, from where its vent is, so no two vents puff alike.
        _jet.Seed = (uint)(Vent.Position.X.Whole * 39 + Vent.Position.Y.Whole * 12);
    }

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        if (_of is not { } visual)
            return;
        // With steam switched off, the vent's own pictures show, and no puffs.
        Room? room = FindRoom();
        if (room?.Session.Light.Shows(Look.InDepth) == false)
        {
            visual.Modulate = Colors.White;
            // Switched back on, the next puff is a fresh one.
            _jet.Emitting = _blowing = _knocked = false;
            (_caughtUp, _thickness, _jet.Position) = (Vector2.Zero, _thick, Vector2.Zero);
            return;
        }

        visual.Modulate = new Color(1, 1, 1, 0);
        if (_group?.Material is ShaderMaterial pixels)
            pixels.SetShaderParameter("pixel", (GetViewport().GetFinalTransform() * GetCanvasTransform()).Scale.X);
        if (_group?.Material is ShaderMaterial shaded)
        {
            shaded.SetShaderParameter("shades", CeresExplore.Shades);
            shaded.SetShaderParameter("dithers", CeresExplore.Dithers);
        }
        string picture = visual.IsVisibleInTree() && visual.ShownPicture is not null ? Path.GetFileNameWithoutExtension(visual.Picture) : "";
        bool blowing = picture.Contains("_jet", StringComparison.Ordinal);
        if (blowing && !_blowing)
            Blow(Strengths[(_puffs++ + Lane()) % Strengths.Length]);
        _jet.Emitting = _blowing = blowing;

        // A knock landing on a puff makes it gush, as though the blast forced more steam through the pipe.
        bool knocked = room?.ShownTurn is { Moved: var moved } && moved != Vector2I.Zero;
        if (knocked && !_knocked && blowing)
            Blow(Gush);
        _knocked = knocked;

        // The jet leaves along its pipe as the room is turned, and its steam rises to the screen's top all the same.
        double radians = room?.ShownTurn is { } turn && turn.Turns(Vent) ? turn.Radians : 0;
        _jet.Rotation = (float)radians;
        _jet.Gravity = new Vector2(0, -Rise).Rotated(-(float)radians);
        // Jolted aside, the steam in the air is left behind and caught up with: the jet is held back from where the vent
        // is shown by what it has not caught up with yet. A smooth swing carries it along, as air in a room.
        Vector2 shownMoved = room?.ShownTurn is { } thrown && thrown.Turns(Vent) ? thrown.Moved : Vector2.Zero;
        _caughtUp += (shownMoved - _caughtUp) * (1 - Mathf.Exp(-(float)delta / CatchUp));
        _jet.Position = _caughtUp - shownMoved;
        _thickness += (_thick - _thickness) * (1 - Mathf.Exp(-(float)delta / CatchUp));
        _jet.Modulate = new Color(1, 1, 1, _thickness);
        if (picture.Length == 0)
            return;
        _jet.Direction = picture.Contains("_left", StringComparison.Ordinal) ? Vector2.Left
            : picture.Contains("_up", StringComparison.Ordinal) ? Vector2.Up
            : picture.Contains("_down", StringComparison.Ordinal) ? Vector2.Down
            : picture.Contains("_right", StringComparison.Ordinal) ? Vector2.Right
            : throw new InvalidOperationException($"The steam's picture \"{visual.Picture}\" names no way its jet points.");
        // The steam is forced out of a nozzle 4 pixels across in the middle of the vent's mouth, and fans out from it.
        _jet.EmissionRectExtents = _jet.Direction.X == 0 ? new Vector2(2, 1) : new Vector2(1, 2);
    }

    /// <summary>
    /// Sets the puff about to blow as hard as <paramref name="strength"/>: it leaves as fast as ever, slowed the harder
    /// the weaker it is, so it reaches as much less far in the same time, and shows as much thinner.
    /// </summary>
    private void Blow(float strength)
    {
        (_jet.DampingMin, _jet.DampingMax) = (LeastSlowing / strength, MostSlowing / strength);
        _thick = Math.Clamp(0.4f + 0.6f * strength, 0, 1);
    }

    /// <summary>The vent whose steam it is.</summary>
    private RoomObject Vent => GetParent<RoomObject>();

    /// <summary>Where in <see cref="Strengths"/> this vent starts, by where it lies in its room (not where it is shown).</summary>
    private int Lane() => (int)((uint)(Vent.Position.X.Whole * 39 + Vent.Position.Y.Whole * 12) / 4 % Strengths.Length);

    /// <summary>The room it is in: the nearest above it.</summary>
    private Room? FindRoom()
    {
        for (Node? node = GetParent(); node is not null; node = node.GetParent())
        {
            if (node is Room room)
                return room;
        }

        return null;
    }

    /// <summary>EXPLORATION: a puff 10 pixels across in four hard steps of thickness, a pixel-art puff.</summary>
    private static ImageTexture MakeSteppedPuff()
    {
        const int Size = 10;
        var image = Image.CreateEmpty(Size, Size, false, Image.Format.Rgba8);
        for (int y = 0; y < Size; y++)
        {
            for (int x = 0; x < Size; x++)
            {
                float apart = new Vector2(x + 0.5f - Size / 2f, y + 0.5f - Size / 2f).Length() / (Size / 2f);
                float strength = apart >= 1 ? 0 : (1 - apart) * (1 - apart);
                float stepped = MathF.Ceiling(strength * 4 - 0.2f) / 4;
                image.SetPixel(x, y, new Color(1, 1, 1, Math.Clamp(stepped, 0, 1)));
            }
        }

        return ImageTexture.CreateFromImage(image);
    }

    private static ImageTexture MakePuff()
    {
        const int Size = 12;
        var image = Image.CreateEmpty(Size, Size, false, Image.Format.Rgba8);
        for (int y = 0; y < Size; y++)
        {
            for (int x = 0; x < Size; x++)
            {
                float apart = new Vector2(x + 0.5f - Size / 2f, y + 0.5f - Size / 2f).Length() / (Size / 2f);
                float strength = apart >= 1 ? 0 : (1 - apart) * (1 - apart);
                image.SetPixel(x, y, new Color(1, 1, 1, strength));
            }
        }

        return ImageTexture.CreateFromImage(image);
    }
}
