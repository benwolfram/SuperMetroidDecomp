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
                    chunk.Velocity = new Vector2(chunk.Velocity.X * 0.5f, -chunk.Velocity.Y * 0.35f);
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
