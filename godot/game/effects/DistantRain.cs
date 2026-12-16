using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <summary>
/// Rain falling far off behind the room (the experiment of #3999), part of <see cref="ParticleRain"/>: a sheet of fine,
/// faint, slow streaks drawn just in front of the backdrop and behind the room's tiles and all that stands in the
/// room, so it falls behind the rock and the ship. It falls straight down, untouched by the wind and the ground, and
/// moves with the view only part of the way, as distant things do. Like the backdrop it is out of reach of the room's
/// lights. Presentation alone: nothing of play reads it.
/// </summary>
public partial class DistantRain : Node2D
{
    /// <summary>How many drops fall at once; how fast, in pixels a second; and how long their streaks are.</summary>
    private const int Drops = 700;
    private const float Speed = 230, Length = 5;

    /// <summary>How much of the view's scrolling the sheet follows, as a backdrop's share of it.</summary>
    private const float ScrollShare = 0.3f;

    private static readonly Color Colour = new(0.7f, 0.76f, 0.92f, 0.65f);

    /// <summary>Its own generator, never the game's random number.</summary>
    private Random? _chance;

    /// <summary>The chance it goes by, its own from the first time it is asked.</summary>
    private Random Chance => _chance ??= EffectNoise.OwnChance();

    /// <summary>The drops' tips, on the display (0 to its size), and each one's speed.</summary>
    private readonly Vector2[] _at = new Vector2[Drops];
    private readonly float[] _speed = new float[Drops];

    /// <summary>The streaks as drawn, two lines a drop, and their colours, a faint tail and a brighter tip.</summary>
    private readonly Vector2[] _streaks = new Vector2[Drops * 4];
    private readonly Color[] _shades = Enumerable.Range(0, Drops * 2).Select(i => i % 2 == 0 ? Colour with { A = Colour.A * 0.35f } : Colour).ToArray();

    /// <summary>Where the display was last update, and its size, once the sheet has started.</summary>
    private PixelRect? _was;
    private bool _showing;

    public DistantRain()
    {
        ZIndex = RoomDepth.Backdrop + 1;
        ZAsRelative = false;
        LightMask = Backdrop.FarLightMask;
    }

    /// <summary>
    /// Moves the drops on by <paramref name="seconds"/> with the display at <paramref name="shown"/>; they are drawn
    /// while <paramref name="showing"/>.
    /// </summary>
    public void Step(PixelRect shown, float seconds, bool showing)
    {
        _showing = showing;
        if (_was is not { } was)
        {
            // The first drops are spread down the whole display, as though it had been raining all along.
            for (int i = 0; i < Drops; i++)
                (_at[i], _speed[i]) = (new Vector2(Across(shown), (float)Chance.NextDouble() * shown.Height), Fall());
        }
        else
        {
            // The view moving carries the sheet a share of the way, so on the display it slides the rest of it back.
            var moved = new Vector2(shown.Left - was.Left, shown.Top - was.Top) * (1 - ScrollShare);
            for (int i = 0; i < Drops; i++)
            {
                Vector2 at = _at[i] - moved + new Vector2(0, _speed[i] * seconds);
                // A drop that leaves the display comes round to its other side, so the sheet never thins.
                at.X = Mathf.PosMod(at.X, shown.Width);
                if (at.Y > shown.Height + Length || at.Y < -Length)
                {
                    at = new Vector2(Across(shown), at.Y > 0 ? -(float)Chance.NextDouble() * Length * 4 : shown.Height);
                    _speed[i] = Fall();
                }

                _at[i] = at;
            }
        }

        _was = shown;
        QueueRedraw();
    }

    private float Across(PixelRect shown) => (float)Chance.NextDouble() * shown.Width;

    private float Fall() => Speed * (0.85f + (float)Chance.NextDouble() * 0.3f);

    /// <inheritdoc/>
    public override void _Draw()
    {
        if (!_showing || _was is not { } shown)
            return;
        // The display's corner in the room, from where the rain stands in the room (this sheet stands where it does).
        Vector2 origin = new Vector2(shown.Left, shown.Top) - GetParent<Node2D>().Position;
        // A faint tail and a brighter tip a drop, all drawn at once.
        for (int i = 0; i < Drops; i++)
        {
            Vector2 tip = origin + _at[i];
            Vector2 middle = tip - new Vector2(0, Length * 0.45f);
            (_streaks[i * 4], _streaks[i * 4 + 1], _streaks[i * 4 + 2], _streaks[i * 4 + 3]) = (tip - new Vector2(0, Length), middle, middle, tip);
        }

        DrawMultilineColors(_streaks, _shades, -1);
    }
}
