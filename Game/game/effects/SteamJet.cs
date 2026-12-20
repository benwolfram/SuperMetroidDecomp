using Engine.Actors.Components;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <summary>
/// A vent's steam as a jet of particles (the experiment of #3999), in place of the vent's own pictures, which are made
/// clear and go on being read by everything of play as before. While the vent's timeline shows its jet (a picture whose
/// name says "jet": bursting, lengthening, full) puffs stream out of the vent the way its pictures point, fast at first
/// and slowing, about as far as the vent's own jet reaches, swelling and thinning as they go and rising a little, and
/// drift on and fade once it stops. They lie in the room, as the vent does. The way is
/// read from the picture's name ("up", "down", "left" or "right"). It gives off no light and takes none: steam is seen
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
    /// How fast a puff leaves the vent, in pixels a second, at its slowest and fastest, and how hard it is slowed: it
    /// stops some 20 to 40 pixels out, about where the vent's own jet reaches (40 pixels in a fifth of a second).
    /// </summary>
    private const float SlowestOut = 220, FastestOut = 280, LeastSlowing = 1000, MostSlowing = 1200;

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

    private readonly CpuParticles2D _jet = new()
    {
        // Its puffs lie in the room, as the vent does: they go with it as the room is shown scrolled or turned.
        Name = "Jet", Amount = 80, Lifetime = 0.45, Emitting = false, LocalCoords = true, Spread = 10,
        InitialVelocityMin = SlowestOut, InitialVelocityMax = FastestOut, DampingMin = LeastSlowing, DampingMax = MostSlowing,
        Gravity = new Vector2(0, -20), ScaleAmountMin = 0.8f, ScaleAmountMax = 1.2f, Texture = Puff,
        EmissionShape = CpuParticles2D.EmissionShapeEnum.Rectangle, LightMask = 0,
    };

    public SteamJet()
    {
        // Each puff swells as it goes, and thins to nothing.
        var swell = new Curve { MaxValue = 2 };
        swell.AddPoint(new Vector2(0, 0.4f));
        swell.AddPoint(new Vector2(1, 1.8f));
        _jet.ScaleAmountCurve = swell;
        var thinning = new Gradient();
        thinning.SetColor(0, new Color(0.92f, 0.95f, 1f, 0.5f));
        thinning.SetColor(1, new Color(0.92f, 0.95f, 1f, 0f));
        _jet.ColorRamp = thinning;
        _jet.Material = new CanvasItemMaterial { LightMode = CanvasItemMaterial.LightModeEnum.Unshaded };
        AddChild(_jet);
    }

    /// <inheritdoc/>
    public override void _Ready() => _of = GetNode<ActorVisual>(Visual);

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
            _jet.Emitting = false;
            return;
        }

        visual.Modulate = new Color(1, 1, 1, 0);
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
        if (picture.Length == 0)
            return;
        _jet.Direction = picture.Contains("_left", StringComparison.Ordinal) ? Vector2.Left
            : picture.Contains("_up", StringComparison.Ordinal) ? Vector2.Up
            : picture.Contains("_down", StringComparison.Ordinal) ? Vector2.Down
            : picture.Contains("_right", StringComparison.Ordinal) ? Vector2.Right
            : throw new InvalidOperationException($"The steam's picture \"{visual.Picture}\" names no way its jet points.");
        // The puffs leave from across the vent's mouth, 12 pixels wide.
        _jet.EmissionRectExtents = _jet.Direction.X == 0 ? new Vector2(6, 1) : new Vector2(1, 6);
    }

    /// <summary>
    /// Sets the puff about to blow as hard as <paramref name="strength"/>: it leaves as fast as ever, slowed the harder
    /// the weaker it is, so it reaches as much less far in the same time, and shows as much thinner.
    /// </summary>
    private void Blow(float strength)
    {
        (_jet.DampingMin, _jet.DampingMax) = (LeastSlowing / strength, MostSlowing / strength);
        _jet.Modulate = new Color(1, 1, 1, Math.Clamp(0.4f + 0.6f * strength, 0, 1));
    }

    /// <summary>Where in <see cref="Strengths"/> this vent starts, by where it lies in its room.</summary>
    private int Lane()
    {
        Vector2 at = GetParent<Node2D>().Position;
        return (int)((uint)((int)at.X * 39 + (int)at.Y * 12) / 4 % Strengths.Length);
    }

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
