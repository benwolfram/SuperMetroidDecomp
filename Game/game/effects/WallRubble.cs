using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <summary>
/// EXPLORATION ONLY: a blast tearing a piece out of the shaft's wall. A small explosion, the elevator door's own,
/// goes off on the wall's face, and chunks of the wall, the pictures of Ceres's falling ceiling, are thrown out of it,
/// tumble, bounce once off a ledge and crumble to dust. Only drawn: nothing of it plays, and it draws on no chance.
/// It is laid on the shaft's picture, so it turns and is knocked with it.
/// </summary>
public partial class WallRubble : Node2D
{
    private const string Explosion = "effects/dust_small_explosion.json", Dust = "effects/dust_small_dust_cloud.json";

    private static readonly string[] Chunks =
    [
        "effects/ceres_debris_light/projectile_ceres_falling_debris_light.png",
        "effects/ceres_debris_dark/projectile_ceres_falling_debris_dark.png",
    ];

    /// <summary>How fast a chunk falls faster, in pixels an update each update.</summary>
    private const float Gravity = 0.16f;

    /// <summary>The inner faces of the shaft's two walls, in the room.</summary>
    private const int LeftFace = 32, RightFace = 224;

    /// <summary>How far out from a wall's face the pieces it throws start, past the reach of what stops them.</summary>
    private const int ClearOfFace = 4;

    private Room? _room;
    private Vector2 _origin;
    private Texture2D[] _chunks = [];
    private FrameTimeline? _explosion, _dust;
    private Func<string, Texture2D>? _load;
    private readonly List<Chunk> _flying = [];
    private readonly List<Played> _playing = [];
    private int _blasts;

    /// <summary>
    /// The shaft's picture as the floor draws it, its own colours swapped for a copy the blasts carve holes in, so what
    /// lies behind the wall, the room's own background, shows through; and the colours it had, put back when it goes.
    /// </summary>
    private CanvasTexture? _drawn;
    private Texture2D? _whole;
    private Image? _carved, _original;
    private ImageTexture? _carvedTexture;

    /// <summary>Where the picture's top-left pixel lies in the room, and how many of its pixels make one of the room's.</summary>
    private Vector2 _pictureAt, _fine = Vector2.One;

    /// <summary>The picture's own darkest colour, that a broken edge is shaded in.</summary>
    private Color _shadow;

    private sealed class Chunk
    {
        public required Sprite2D Sprite;
        public Vector2 Velocity;
        public float Spin;
        public int Bounces, Lying;
    }

    private sealed class Played
    {
        public required Sprite2D Sprite;
        public required FrameTimeline Timeline;
        public int Step, Left;
    }

    /// <summary>Sets it up on the shaft's picture, which lies at <paramref name="origin"/> in <paramref name="room"/>.</summary>
    public void Setup(Room room, TurningFloor floor)
    {
        (_room, _origin) = (room, floor.LiesAt);
        ContentLibrary pictures = room.Session.Content.DrawnWith(room.Terrain.Graphics);
        if (pictures.LoadTexture(floor.Picture) is CanvasTexture { DiffuseTexture: { } whole } drawn)
        {
            Image image = whole.GetImage();
            if (image.IsCompressed())
                image.Decompress();
            image.Convert(Image.Format.Rgba8);
            (_drawn, _whole, _carved, _original) = (drawn, whole, image, (Image)image.Duplicate());
            _fine = new Vector2(image.GetWidth(), image.GetHeight()) / whole.GetSize();
            _pictureAt = floor.LiesAt + floor.PictureCorner;
            _shadow = Colors.White;
            for (int y = 0; y < image.GetHeight(); y++)
            {
                for (int x = 0; x < image.GetWidth(); x++)
                {
                    Color colour = image.GetPixel(x, y);
                    if (colour.A > 0.5f && colour.Luminance < _shadow.Luminance)
                        _shadow = colour;
                }
            }
        }

        _load = pictures.LoadTexture;
        _chunks = [.. Chunks.Select(pictures.LoadTexture)];
        _explosion = FrameTimeline.Read(room.Content, Explosion);
        _dust = FrameTimeline.Read(room.Content, Dust);
    }

    /// <summary>
    /// A blast as hard as <paramref name="strength"/> tears into the wall, somewhere in <paramref name="view"/>: the
    /// walls take it in turn, each at a height further along a fixed course.
    /// </summary>
    public void Blast(PixelRect view, float strength)
    {
        if (_room is null)
            return;
        int[] heights = [70, 150, 40, 120, 95, 60, 170, 30];
        bool left = _blasts % 2 == 0;
        float y = view.Top + heights[_blasts % heights.Length];
        float x = left ? LeftFace : RightFace;
        int way = left ? 1 : -1;
        // Torn from open wall, never just above a ledge, so what it throws out has room to fall.
        for (int tries = 0; tries < 6 && _room.Terrain.IsSolidIn(new PixelRect((int)x + (left ? 0 : -40), (int)y - 8, 40, 48), SlopeTreatment.Ignore); tries++)
            y -= 24;
        Tear(x, y, way, _blasts);
        Scatter(x, y, way, strength);
        Play(_explosion!, new Vector2(x - way * 2, y));
        int count = strength >= 1 ? 5 : 3;
        for (int each = 0; each < count; each++)
        {
            // A fixed spread, turned a little each blast: out from the wall and up, the biggest pieces slowest.
            int seed = _blasts * 7 + each * 3;
            float out_ = (1.0f + seed % 5 * 0.4f) * (0.6f + 0.4f * strength);
            float up = 1.2f + (seed * 13 % 7) * 0.35f;
            float size = each < 2 ? 1 : 0.6f + (seed % 3) * 0.15f;
            var sprite = new Sprite2D
            {
                Texture = _chunks[seed % _chunks.Length],
                // Clear of the wall's face, so it is thrown out, not caught against it.
                Position = new Vector2(x + way * ClearOfFace, y + (each - count / 2) * 4) - _origin,
                Scale = new Vector2(size, size),
                TextureFilter = TextureFilterEnum.Nearest,
            };
            AddChild(sprite);
            _flying.Add(new Chunk { Sprite = sprite, Velocity = new Vector2(way * out_, -up), Spin = way * (0.08f + seed % 4 * 0.05f) });
        }

        _blasts++;
    }

    /// <summary>Moves everything on by one update.</summary>
    public void Step()
    {
        StepSpecks();
        if (_room is null)
            return;
        for (int each = _flying.Count - 1; each >= 0; each--)
        {
            Chunk chunk = _flying[each];
            // Come to rest on a ledge, it lies there a while, then crumbles to dust; one fallen out of the room is gone.
            if (chunk.Lying > 0)
            {
                if (--chunk.Lying == 0)
                    Crumble(each);
                continue;
            }

            chunk.Velocity += new Vector2(0, Gravity);
            Vector2 next = chunk.Sprite.Position + chunk.Velocity;
            Vector2 inRoom = next + _origin;
            if (inRoom.Y > _room.Terrain.HeightInPixels)
            {
                Crumble(each);
                continue;
            }

            bool lands = chunk.Velocity.Y > 0 && _room.Terrain.IsSolidIn(new PixelRect((int)inRoom.X - 2, (int)inRoom.Y + 3, 4, 2), SlopeTreatment.Ignore);
            if (lands)
            {
                // The first time it lands it bounces, the second it rests.
                if (chunk.Bounces++ == 0)
                {
                    Dent(inRoom.X, MathF.Floor((inRoom.Y + 5) / 16) * 16, each);
                    chunk.Velocity = new Vector2(chunk.Velocity.X * 0.5f, -chunk.Velocity.Y * 0.35f);
                }
                else
                    chunk.Lying = 40 + each * 7 % 25;
                continue;
            }

            if (_room.Terrain.IsSolidIn(new PixelRect((int)inRoom.X - 2, (int)inRoom.Y - 2, 4, 4), SlopeTreatment.Ignore))
                chunk.Velocity = chunk.Velocity with { X = -chunk.Velocity.X * 0.4f };
            else
                chunk.Sprite.Position = next;
            chunk.Sprite.Rotation += chunk.Spin;
        }

        for (int each = _playing.Count - 1; each >= 0; each--)
        {
            Played played = _playing[each];
            if (--played.Left > 0)
                continue;
            if (++played.Step >= played.Timeline.Steps.Count)
            {
                played.Sprite.QueueFree();
                _playing.RemoveAt(each);
                continue;
            }

            Show(played);
        }
    }

    /// <summary>
    /// Knocks a hole out of the wall whose face is at <paramref name="x"/>, around <paramref name="y"/>: a few of the
    /// wall's eight-pixel tiles gone, broken unevenly at their edges, so the room's background shows through. The shape
    /// is fixed by <paramref name="seed"/>.
    /// </summary>
    private void Tear(float x, float y, int way, int seed)
    {
        // Which tiles go: always the two at the face, more above and below and further in as the seed has it.
        var cells = new HashSet<(int Deep, int Row)> { (0, 0), (0, -1) };
        for (int row = -2; row <= 1; row++)
        {
            if ((seed * 5 + row * 3 & 3) != 0)
                cells.Add((0, row));
            if ((seed * 3 + row * 7 & 3) == 0)
                cells.Add((1, row));
        }

        float top = MathF.Floor(y / 8) * 8;
        var gone = new List<Rect2>();
        foreach ((int deep, int row) in cells)
            gone.Add(new Rect2(way > 0 ? x - 8 * (deep + 1) : x + 8 * deep, top + row * 8, 8, 8));
        Carve(gone, seed);
    }

    /// <summary>A brick landing hard on the ledge whose top is <paramref name="top"/> knocks a notch out of it.</summary>
    private void Dent(float x, float top, int seed) =>
        Carve([new Rect2(MathF.Floor(x) - 3, top + Lip, 5 + seed % 3, 3)], seed);

    /// <summary>
    /// Takes <paramref name="gone"/>, in the room's pixels, out of the shaft's picture, with a ragged pixel or two more
    /// about it, and shades the rock left at its edge in the picture's darkest colour, every other pixel a little
    /// further in, as the old game's own pictures shade.
    /// </summary>
    private void Carve(List<Rect2> gone, int seed)
    {
        if (_carved is not { } image || _drawn is null)
            return;
        Rect2 all = gone.Aggregate((one, other) => one.Merge(other)).Grow(3);
        bool Hole(int x, int y)
        {
            // Within the tiles, or a pixel or two past them where the seed breaks the edge further.
            var at = new Vector2(x + 0.5f, y + 0.5f);
            float near = gone.Min(each => Mathf.Max(Mathf.Max(each.Position.X - at.X, at.X - each.End.X), Mathf.Max(each.Position.Y - at.Y, at.Y - each.End.Y)));
            int breaks = (x * 7 + y * 13 + seed * 5) % 7;
            // The wall's own edge stays whole: a lip of rock is left between the hole and the open shaft, so the hole is
            // one in the wall's face, never a bite out of its edge.
            if (!Rock(x - Lip, y) || !Rock(x + Lip, y) || !Rock(x, y - Lip) || !Rock(x, y + Lip))
                return false;
            return near <= 0 || near <= 1 && breaks < 4 || near <= 2 && breaks < 1;
        }

        var holes = new HashSet<(int, int)>();
        for (int y = (int)all.Position.Y; y < all.End.Y; y++)
        {
            for (int x = (int)all.Position.X; x < all.End.X; x++)
            {
                if (Hole(x, y))
                    holes.Add((x, y));
            }
        }

        // Where the face plate came away the wall's inside shows: the same tiles, seen further back, so darker and set
        // down and in a little, in shadow under the plate's edge above it. The edge the plate broke along is shaded
        // where it hangs over the hole and catches the light where it stands below it, as the game's own pictures shade.
        var under = new Vector2I(0, 3);
        for (int y = (int)all.Position.Y - 1; y < all.End.Y + 1; y++)
        {
            for (int x = (int)all.Position.X - 1; x < all.End.X + 1; x++)
            {
                if (holes.Contains((x, y)))
                {
                    bool shadowed = !holes.Contains((x, y - 1)) || !holes.Contains((x, y - 2)) || !holes.Contains((x + 1, y)) || !holes.Contains((x - 1, y));
                    float dark = shadowed ? 0.78f : 0.55f;
                    Paint(image, x, y, fine => Inside(fine + under * (int)_fine.X).Lerp(_shadow, dark));
                }
                else if (Rock(x, y) && (holes.Contains((x, y + 1)) || holes.Contains((x - 1, y)) || holes.Contains((x + 1, y))))
                    Paint(image, x, y, _ => _shadow);
                else if (Rock(x, y) && holes.Contains((x, y - 1)))
                    Paint(image, x, y, fine => Inside(fine).Lightened(0.35f));
            }
        }

        _carvedTexture ??= ImageTexture.CreateFromImage(image);
        _carvedTexture.Update(image);
        if (_drawn.DiffuseTexture != _carvedTexture)
        {
            _carvedTexture.SetSizeOverride((Vector2I)_whole!.GetSize());
            _drawn.DiffuseTexture = _carvedTexture;
        }
    }

    /// <summary>How much of the wall's edge is left standing between a hole and the open shaft, in pixels.</summary>
    private const int Lip = 4;

    /// <summary>Whether the room's pixel is in the wall: solid in the room's terrain. The picture is drawn whole, open shaft too.</summary>
    private bool Rock(int x, int y) => _room!.Terrain.IsSolidIn(new PixelRect(x, y, 1, 1), SlopeTreatment.Ignore);

    /// <summary>The picture's pixel as it was before any blast, held within the picture.</summary>
    private Color Inside(Vector2I fine) =>
        _original!.GetPixel(Math.Clamp(fine.X, 0, _original.GetWidth() - 1), Math.Clamp(fine.Y, 0, _original.GetHeight() - 1));

    /// <summary>Paints each of the picture's pixels under the room's pixel at <paramref name="x"/>, <paramref name="y"/> as <paramref name="colour"/> has it.</summary>
    private void Paint(Image image, int x, int y, Func<Vector2I, Color> colour)
    {
        Vector2 from = (new Vector2(x, y) - _pictureAt) * _fine;
        for (int fineY = (int)from.Y; fineY < (int)(from.Y + _fine.Y); fineY++)
        {
            for (int fineX = (int)from.X; fineX < (int)(from.X + _fine.X); fineX++)
            {
                if (fineX >= 0 && fineY >= 0 && fineX < image.GetWidth() && fineY < image.GetHeight())
                    image.SetPixel(fineX, fineY, colour(new Vector2I(fineX, fineY)) with { A = 1 });
            }
        }
    }

    private enum Kind
    {
        Grit,
        Spark,
        Smoke,
    }

    private sealed class Speck
    {
        public Kind Kind;
        public Vector2 At, Velocity;
        public Color Colour;
        public int Age, Lasts;
        public float Size;
    }

    private readonly List<Speck> _specks = [];

    /// <summary>
    /// What a blast throws off besides its chunks, all from a fixed spread turned a little each blast: grit, pixels of
    /// the very tiles it tore out, spraying from the wall and falling; sparks, flying fast and burning out; and smoke
    /// that rolls out of the hole, spreading and rising as it thins.
    /// </summary>
    private void Scatter(float x, float y, int way, float strength)
    {
        for (int each = 0; each < 36; each++)
        {
            int seed = _blasts * 31 + each * 7;
            float angle = -1.25f + seed % 13 * 0.2f;
            float speed = (0.8f + seed % 7 * 0.35f) * (0.7f + 0.3f * strength);
            // The grit is the wall's own colour where it was torn from, sampled about the hole.
            Color colour = _original is null ? _shadow : Inside((Vector2I)((new Vector2(x - way * (2 + seed % 10), y - 6 + seed % 13) - _pictureAt) * _fine));
            _specks.Add(new Speck
            {
                Kind = Kind.Grit, At = new Vector2(x, y - 4 + seed % 9) - _origin, Colour = colour,
                Velocity = new Vector2(way * Mathf.Cos(angle), Mathf.Sin(angle)) * speed, Lasts = 40 + seed % 30, Size = 1 + seed % 3,
            });
        }

        for (int each = 0; each < 18; each++)
        {
            int seed = _blasts * 17 + each * 11;
            float angle = -1.4f + seed % 15 * 0.19f;
            float speed = 2.2f + seed % 5 * 0.6f;
            _specks.Add(new Speck
            {
                Kind = Kind.Spark, At = new Vector2(x, y) - _origin, Colour = new Color(1, 0.85f, 0.45f),
                Velocity = new Vector2(way * Mathf.Cos(angle), Mathf.Sin(angle)) * speed, Lasts = 12 + seed % 14, Size = 1,
            });
        }

        for (int each = 0; each < 5; each++)
        {
            int seed = _blasts * 13 + each * 5;
            _specks.Add(new Speck
            {
                Kind = Kind.Smoke, At = new Vector2(x + way * (3 + each * 3), y - 2 + seed % 7 - 3) - _origin,
                Colour = _shadow.Lerp(new Color(0.7f, 0.66f, 0.64f), 0.7f),
                Velocity = new Vector2(way * (0.35f + seed % 3 * 0.12f), -0.15f - seed % 4 * 0.06f), Lasts = 60 + seed % 30, Size = 3 + seed % 3,
            });
        }
    }

    private void StepSpecks()
    {
        for (int each = _specks.Count - 1; each >= 0; each--)
        {
            Speck speck = _specks[each];
            if (++speck.Age >= speck.Lasts)
            {
                _specks.RemoveAt(each);
                continue;
            }

            switch (speck.Kind)
            {
                case Kind.Grit:
                    speck.Velocity += new Vector2(0, Gravity);
                    break;
                case Kind.Spark:
                    speck.Velocity = speck.Velocity * 0.93f + new Vector2(0, Gravity * 0.5f);
                    break;
                default:
                    speck.Velocity *= 0.97f;
                    speck.Size += 0.12f;
                    break;
            }

            speck.At += speck.Velocity;
        }

        QueueRedraw();
    }

    public override void _Draw()
    {
        foreach (Speck speck in _specks)
        {
            float left = 1 - speck.Age / (float)speck.Lasts;
            // Drawn on the game's pixels: whole pixels, smoke in flat rounds.
            Vector2 at = speck.At.Floor();
            switch (speck.Kind)
            {
                case Kind.Smoke:
                    DrawCircle(at, Mathf.Round(speck.Size), speck.Colour with { A = 0.8f * left });
                    break;
                case Kind.Spark:
                    // A spark draws its streak: where it was a moment ago to where it is, cooling to red as it dies.
                    Color hot = speck.Colour.Lerp(new Color(0.9f, 0.25f, 0.1f), 1 - left);
                    DrawLine(at, (speck.At - speck.Velocity * 1.5f).Floor(), hot, 1);
                    break;
                default:
                    DrawRect(new Rect2(at, Vector2.One * speck.Size), speck.Colour with { A = Mathf.Min(1, left * 3) });
                    break;
            }
        }
    }

    /// <summary>The shaft's picture is whole again once the shaft is gone.</summary>
    public override void _ExitTree()
    {
        if (_drawn is not null && _whole is not null)
            _drawn.DiffuseTexture = _whole;
    }

    private void Crumble(int index)
    {
        Chunk chunk = _flying[index];
        Play(_dust!, chunk.Sprite.Position + _origin);
        chunk.Sprite.QueueFree();
        _flying.RemoveAt(index);
    }

    private void Play(FrameTimeline timeline, Vector2 at)
    {
        var sprite = new Sprite2D { Position = at - _origin, Centered = false, TextureFilter = TextureFilterEnum.Nearest, ZIndex = 1 };
        AddChild(sprite);
        var played = new Played { Sprite = sprite, Timeline = timeline };
        _playing.Add(played);
        Show(played);
    }

    private void Show(Played played)
    {
        TimelineStep step = played.Timeline.Steps[played.Step];
        played.Left = step.Updates;
        played.Sprite.Texture = step.Picture.Length > 0 ? _load!(step.Picture) : null;
        played.Sprite.Offset = new Vector2(step.Offset.X, step.Offset.Y);
    }
}
