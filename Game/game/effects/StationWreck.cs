using Godot;

namespace Game.Effects;

/// <summary>
/// EXPLORATION ONLY: the space station breaking apart in its great blast. Its own picture is cut into ragged pieces
/// where it was last seen; they fly out from its middle, tumbling, cooling from white-hot to the red of embers and
/// fading as the view flies off, a ring of light racing out ahead of them. Only drawn, every piece fixed: it draws on
/// no chance and changes nothing of the cinematic's time.
/// </summary>
public partial class StationWreck : Node2D
{
    /// <summary>How many updates the wreck is seen for: the cinematic's hold after the blast.</summary>
    public const int Lasts = 200;

    private sealed class Piece
    {
        public required Polygon2D Shape;
        public Vector2 Velocity;
        public float Spin, Grows;
    }

    private readonly List<Piece> _pieces = [];
    private Line2D? _ring;
    private Vector2 _middle;
    private float _ringSpeed;
    private int _update;

    /// <summary>
    /// Breaks the part of <paramref name="station"/> from its corner <paramref name="size"/> pixels across, the station, drawn by <paramref name="laid"/> (its place,
    /// turn and size on the screen), into pieces about its <paramref name="centre"/>.
    /// </summary>
    public void Break(Texture2D station, Vector2 size, Transform2D laid, Vector2 centre, float squash)
    {
        _middle = laid * centre;
        // A grid of points across the picture, each but the border's pushed aside by a fixed amount, cut into
        // four-sided pieces: ragged, never the same as its neighbour, the same every time.
        const int across = 5, down = 4;
        var points = new Vector2[across + 1, down + 1];
        for (int x = 0; x <= across; x++)
        {
            for (int y = 0; y <= down; y++)
            {
                var at = new Vector2(size.X * x / across, size.Y * y / down);
                if (x > 0 && x < across && y > 0 && y < down)
                    at += new Vector2((x * 37 + y * 11) % 9 - 4, (x * 13 + y * 29) % 9 - 4) * size / 48;
                points[x, y] = at;
            }
        }

        for (int x = 0; x < across; x++)
        {
            for (int y = 0; y < down; y++)
            {
                Vector2[] corners = [points[x, y], points[x + 1, y], points[x + 1, y + 1], points[x, y + 1]];
                Vector2 middle = (corners[0] + corners[1] + corners[2] + corners[3]) / 4;
                Vector2 onScreen = laid * middle;
                int seed = x * 7 + y * 5;
                Vector2 away = (middle - centre).Normalized();
                if (away == Vector2.Zero)
                    away = Vector2.Up;
                float speed = 1.0f + seed % 5 * 0.45f;
                var shape = new Polygon2D
                {
                    Texture = station,
                    Polygon = [.. corners.Select(corner => corner - middle)],
                    UV = corners,
                    Position = onScreen,
                    Rotation = laid.Rotation,
                    Scale = laid.Scale,
                    TextureFilter = TextureFilterEnum.Nearest,
                };
                AddChild(shape);
                _pieces.Add(new Piece
                {
                    Shape = shape,
                    Velocity = laid.BasisXform(away).Normalized() * speed,
                    Spin = (seed % 2 == 0 ? 1 : -1) * (0.02f + seed % 4 * 0.015f),
                    // Some pieces fall away from the view, more come tumbling toward it.
                    Grows = seed % 3 == 0 ? 0.995f : 1.008f + seed % 4 * 0.004f,
                });
            }
        }

        // The ring is the blast's own shape, as wide as it is tall in its proportion.
        var ring = new Vector2[65];
        for (int point = 0; point < ring.Length; point++)
        {
            float angle = Mathf.Tau * point / (ring.Length - 1);
            ring[point] = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle) * squash);
        }

        _ring = new Line2D
        {
            Points = ring, Width = 0.06f, Position = _middle, Scale = Vector2.One * 8, DefaultColor = new Color(1, 0.9f, 0.7f),
            Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add },
        };
        AddChild(_ring);
        _ringSpeed = 9;
    }

    /// <summary>
    /// Moves it on one update, the view drifting by <paramref name="drift"/>; returns where on the screen a piece bursts
    /// on this update, if one does.
    /// </summary>
    public Vector2? Step(Vector2 drift)
    {
        _update++;
        float life = Mathf.Clamp(_update / (float)Lasts, 0, 1);
        // White-hot as it breaks, then the red of embers, then dark, fading out at the last.
        Color heat = life < 0.15f
            ? new Color(1, 1, 1).Lerp(new Color(1, 0.6f, 0.4f), life / 0.15f)
            : new Color(1, 0.6f, 0.4f).Lerp(new Color(0.45f, 0.25f, 0.3f), Mathf.Min((life - 0.15f) / 0.5f, 1));
        heat.A = life < 0.8f ? 1 : 1 - (life - 0.8f) / 0.2f;
        Vector2? burst = null;
        for (int each = 0; each < _pieces.Count; each++)
        {
            Piece piece = _pieces[each];
            piece.Shape.Position += piece.Velocity + drift;
            piece.Shape.Rotation += piece.Spin;
            // A piece coming toward the view grows and speeds across it; one falling away shrinks and slows.
            piece.Shape.Scale *= piece.Grows;
            piece.Velocity *= piece.Grows > 1 ? 1.004f : 0.99f;
            piece.Shape.Color = heat;
            if (_update > 12 && _update < Lasts * 0.6f && (_update * 3 + each * 17) % 53 == 0)
                burst = piece.Shape.Position;
        }

        if (_ring is { } ring)
        {
            ring.Position += drift;
            ring.Scale += Vector2.One * _ringSpeed;
            _ringSpeed *= 0.93f;
            ring.Width = 0.06f * 8 / ring.Scale.X * (3 - 2 * life);
            ring.DefaultColor = ring.DefaultColor with { A = Mathf.Max(0, 1 - _update / 40f) };
            if (_update > 40)
            {
                ring.QueueFree();
                _ring = null;
            }
        }

        if (_update >= Lasts)
            QueueFree();
        return burst;
    }

    /// <summary>How far the screen is thrown on this update: hard at the blast, dying away over half a second.</summary>
    public Vector2 Shake()
    {
        if (_update > 30)
            return Vector2.Zero;
        float strength = 6 * (1 - _update / 30f);
        return new Vector2((_update * 7 % 5 - 2) / 2f, (_update * 11 % 5 - 2) / 2f) * strength;
    }
}
