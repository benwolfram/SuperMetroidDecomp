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

    private Room? _room;
    private Vector2 _origin;
    private Texture2D[] _chunks = [];
    private FrameTimeline? _explosion, _dust;
    private Func<string, Texture2D>? _load;
    private readonly List<Chunk> _flying = [];
    private readonly List<Played> _playing = [];
    private int _blasts;

    /// <summary>The holes torn in the walls and the dents knocked in ledges, kept for as long as the shaft is shown.</summary>
    private readonly List<(Rect2 Area, Color Colour)> _marks = [];

    private static readonly Color Hollow = new(0.03f, 0.02f, 0.04f), Rim = new(0.42f, 0.46f, 0.44f),
        Shade = new(0.10f, 0.11f, 0.12f), Ember = new(0.85f, 0.32f, 0.10f);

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
    public void Setup(Room room, Vector2 origin)
    {
        (_room, _origin) = (room, origin);
        ContentLibrary pictures = room.Session.Content.DrawnWith(room.Terrain.Graphics);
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
                Position = new Vector2(x, y + (each - count / 2) * 4) - _origin,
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
    /// wall's eight-pixel blocks gone, black inside with a hot edge at the back, broken light edges where the blocks
    /// came away and chips knocked off around it. The shape is fixed by <paramref name="seed"/>.
    /// </summary>
    private void Tear(float x, float y, int way, int seed)
    {
        // Which blocks go: always the two at the face, more above and below and further in as the seed has it.
        var cells = new List<(int Deep, int Row)> { (0, 0), (0, -1) };
        for (int row = -2; row <= 1; row++)
        {
            if ((seed * 5 + row * 3 & 3) != 0)
                cells.Add((0, row));
            if ((seed * 3 + row * 7 & 3) == 0)
                cells.Add((1, row));
        }

        float top = MathF.Floor(y / 8) * 8;
        foreach ((int deep, int row) in cells.Distinct())
        {
            float left = way > 0 ? x - 8 * (deep + 1) : x + 8 * deep;
            var block = new Rect2(left, top + row * 8, 8, 8);
            Mark(block, Hollow);
            // The far side of the hole glows where it burned through; the broken edges catch the light.
            Mark(new Rect2(way > 0 ? left : left + 7, block.Position.Y + 1, 1, 6), deep == 1 || !cells.Contains((1, row)) ? Ember : Hollow);
            if (!cells.Contains((deep, row - 1)))
                Mark(new Rect2(left, block.Position.Y, 8, 1), Rim);
            if (!cells.Contains((deep, row + 1)))
                Mark(new Rect2(left, block.Position.Y + 7, 8, 1), Shade);
        }

        // Chips knocked off the face around the hole.
        for (int each = 0; each < 5; each++)
        {
            int pick = seed * 11 + each * 17;
            float chipY = top + (pick % 6 - 3) * 8 + pick % 5;
            float chipX = x - way * (1 + pick % 3 * 3) - (way > 0 ? 2 : 0);
            Mark(new Rect2(chipX, chipY, 2, 2), Shade);
        }
    }

    /// <summary>A brick landing hard on the ledge whose top is <paramref name="top"/> knocks a notch out of it.</summary>
    private void Dent(float x, float top, int seed)
    {
        float left = MathF.Floor(x) - 3;
        int wide = 5 + seed % 3;
        Mark(new Rect2(left, top, wide, 2), Hollow);
        Mark(new Rect2(left + 1, top + 2, wide - 2, 1), Shade);
        Mark(new Rect2(left - 1, top, 1, 1), Rim);
        Mark(new Rect2(left + wide, top, 1, 1), Rim);
    }

    private void Mark(Rect2 inRoom, Color colour)
    {
        _marks.Add((new Rect2(inRoom.Position - _origin, inRoom.Size), colour));
        QueueRedraw();
    }

    public override void _Draw()
    {
        foreach ((Rect2 area, Color colour) in _marks)
            DrawRect(area, colour);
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
