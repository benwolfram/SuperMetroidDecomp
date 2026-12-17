using Engine.Collision;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Effects;

/// <summary>
/// Rain on the surface of Zebes, as falling drops (the experiment of #3999, in place of the cartridge's tiled rain
/// picture): streaks in two sheets, a nearer one fast and bright and a further one slower and fainter, driven a little
/// sideways by the wind, which now and then gusts and swings them for a moment, falling through the room across whatever
/// the display shows; and a third far off, behind the room (<see cref="DistantRain"/>). A drop that comes down onto
/// solid ground stops there and splashes: a few droplets thrown up and out that fall back. The drops are lit by the
/// room's lights like anything else in it. Where they start is chosen by a generator of the effect's own, never the
/// game's random number. It falls always while <see cref="AlwaysWhen"/> holds (the beginning, #4331), and otherwise as the
/// session's weather has it (<see cref="Weather"/>); the room has it only where it may rain (never in the escape). With
/// rain switched off (<see cref="Look.InDepth"/>) the rain overlay's own pictures show, while <see cref="CartridgeWhen"/>
/// holds, as on the cartridge. Presentation alone: nothing of play reads it.
/// </summary>
public partial class ParticleRain : OverlayEffect
{
    /// <summary>One falling drop: where its tip is, how fast it falls, and whether it is of the nearer sheet.</summary>
    private struct Drop
    {
        public Vector2 At;
        public float Speed;
        public bool Near;
    }

    /// <summary>One droplet of a splash: where it is, how it moves, and how long it has left.</summary>
    private struct Droplet
    {
        public Vector2 At;
        public Vector2 Moving;
        public float Left;
    }

    /// <summary>How many drops of each sheet fall at once.</summary>
    private const int NearDrops = 600, FarDrops = 450;

    /// <summary>How far the steady wind carries a drop across for each pixel it falls.</summary>
    private const float SteadyWind = 0.16f;

    /// <summary>
    /// The gusts: the seconds between one and the next, at least and at most; how long one lasts; and how far it may
    /// carry a drop across for each pixel it falls, beyond the steady wind, either way, at most. A gust eases in and
    /// back out.
    /// </summary>
    private const float GustsApartLeast = 2.5f, GustsApartMost = 7f, GustLastsLeast = 0.8f, GustLastsMost = 1.8f, GustMost = 0.75f;

    /// <summary>The wind now, across for each pixel fallen: the steady wind and the gust blowing, if one is.</summary>
    private float _wind = SteadyWind;

    /// <summary>Seconds until the next gust; the gust blowing, its strength, how long it lasts and how far into it.</summary>
    private float _untilGust = GustsApartLeast, _gust, _gustLasts = 1, _gustGone;

    /// <summary>How fast each sheet falls, in pixels a second, and how long its streaks are.</summary>
    private const float NearSpeed = 560, FarSpeed = 380, NearLength = 12, FarLength = 7;

    /// <summary>How far above the display and past its sides the drops start, in pixels.</summary>
    private const int Above = 40, Aside = 48;

    /// <summary>How droplets fall back, in pixels a second each second, and how long one lasts at most, in seconds.</summary>
    private const float DropletFall = 420, DropletLife = 0.32f;

    private static readonly Color NearColour = new(0.8f, 0.86f, 1f, 0.75f);
    private static readonly Color FarColour = new(0.7f, 0.76f, 0.92f, 0.4f);

    private readonly Random _chance = new();
    private readonly DistantRain _distant;
    private readonly Drop[] _drops = new Drop[NearDrops + FarDrops];

    /// <summary>The streaks as drawn, two lines a drop (its tail and its tip), and their colours, kept from update to update.</summary>
    private readonly Vector2[] _streaks = new Vector2[(NearDrops + FarDrops) * 4];
    private readonly Color[] _shades = new Color[(NearDrops + FarDrops) * 2];
    private readonly List<Droplet> _droplets = [];
    private Room? _room;
    private bool _started;

    /// <summary>
    /// Each drop shown falling now, its tip in the room, the way back along it and its length, for light it passes
    /// through to catch: none while the cartridge's rain shows in its place, and none past the room's sides.
    /// </summary>
    internal IEnumerable<(Vector2 Tip, Vector2 Back, float Length)> FallingDrops()
    {
        if (!IsActive || !_started || !ShowsOwn || _room is not { } room)
            yield break;
        Vector2 back = new Vector2(_wind, 1).Normalized();
        foreach (Drop drop in _drops)
        {
            if (AcrossRoom(room, drop.At.X))
                yield return (drop.At, back, drop.Near ? NearLength : FarLength);
        }
    }

    /// <summary>When it always falls, whatever the weather: the beginning, when the cartridge rains.</summary>
    [Export]
    public Condition? AlwaysWhen { get; set; }

    /// <summary>When the cartridge rains, its pictures shown with rain's look switched off.</summary>
    [Export]
    public Condition? CartridgeWhen { get; set; }

    /// <summary>Whether, in the room's version, it always falls; and whether the cartridge rains in it.</summary>
    private bool _always, _cartridge;

    public ParticleRain()
    {
        _distant = new DistantRain { Name = "Distant" };
        AddChild(_distant, @internal: InternalMode.Front);
    }

    /// <inheritdoc/>
    protected override void OnSetup(Room room)
    {
        _room = room;
        _started = false;
        _droplets.Clear();
        _always = (AlwaysWhen ?? throw new InvalidOperationException("The rain does not say when it always falls.")).IsTrue(room);
        _cartridge = (CartridgeWhen ?? throw new InvalidOperationException("The rain does not say when the cartridge rains.")).IsTrue(room);
        base.OnSetup(room);
        Fall(room);
    }

    /// <inheritdoc/>
    protected override Look? Own => Look.InDepth;

    /// <summary>
    /// The drops are lit by the room's lights like anything else in it, Samus's visor's too, thrown from behind the
    /// front (<see cref="Engine.World.BehindFront"/>), which without it passed through the rain unseen (#4690).
    /// </summary>
    protected override int OwnLightMask => 1 | Engine.World.GlowLight.Mask | Engine.World.BehindFront.Mask;

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        if (_room is not { } room)
            return;
        Fall(room);
        PixelRect shown = room.Session.Shown.RectOf(room.Session.Camera);
        float seconds = (float)delta;
        if (!_started)
        {
            // The first drops are spread down the whole display, as though it had been raining all along.
            for (int i = 0; i < _drops.Length; i++)
                _drops[i] = NewDrop(shown, i < NearDrops, anywhere: true);
            _started = true;
        }

        _distant.Step(shown, seconds, IsActive && ShowsOwn);
        Blow(seconds);
        for (int i = 0; i < _drops.Length; i++)
        {
            ref Drop drop = ref _drops[i];
            Vector2 next = drop.At + new Vector2(_wind, 1) * (drop.Speed * seconds);
            // A drop that starts within solid ground (above the display, in a ceiling of rock) is not rain anyone sees:
            // it starts again, unseen. One that comes down onto ground splashes there.
            if (IsSolidAt(room, drop.At))
            {
                drop = NewDrop(shown, drop.Near, anywhere: false);
                continue;
            }

            if (IsActive && HitsGround(room, drop.At, next) is { } ground)
            {
                // Only a drop falling within the room splashes: one blown in from past its side, into the wall there,
                // starts again unseen.
                if (InRoom(room, drop.At))
                    Splash(ground, drop.Near);
                drop = NewDrop(shown, drop.Near, anywhere: false);
                continue;
            }

            // Rain falls only in the room: a drop blown in from past its side, through a doorway there, starts again unseen.
            if (!AcrossRoom(room, drop.At.X) && AcrossRoom(room, next.X) && next.Y >= 0)
            {
                drop = NewDrop(shown, drop.Near, anywhere: false);
                continue;
            }

            drop.At = next;
            float past = (shown.Height + Above) * (SteadyWind + GustMost);
            if (drop.At.Y > shown.Top + shown.Height + Above || drop.At.X > shown.Left + shown.Width + Aside + past || drop.At.X < shown.Left - Aside - past)
                drop = NewDrop(shown, drop.Near, anywhere: false);
        }

        for (int i = _droplets.Count - 1; i >= 0; i--)
        {
            Droplet droplet = _droplets[i];
            droplet.Left -= seconds;
            droplet.Moving += new Vector2(0, DropletFall * seconds);
            droplet.At += droplet.Moving * seconds;
            if (droplet.Left <= 0)
                _droplets.RemoveAt(i);
            else
                _droplets[i] = droplet;
        }

        QueueRedraw();
    }

    /// <summary>
    /// Has it fall now or not: with its own look shown, always at the beginning and otherwise as the weather has it;
    /// with rain's look switched off, as the cartridge rains.
    /// </summary>
    private void Fall(Room room) => SetActive(ShowsOwn ? _always || room.Session.Weather.Raining : _cartridge);

    /// <summary>
    /// Moves the wind on: between gusts it is the steady wind; a gust, due after a wait of its own, takes a strength and
    /// a length of its own, mostly with the steady wind and now and then against it, and eases in and back out.
    /// </summary>
    private void Blow(float seconds)
    {
        if (_gust == 0)
        {
            _untilGust -= seconds;
            if (_untilGust <= 0)
            {
                float strength = GustMost * (0.45f + 0.55f * (float)_chance.NextDouble());
                _gust = _chance.NextDouble() < 0.7 ? strength : -strength;
                _gustLasts = GustLastsLeast + (GustLastsMost - GustLastsLeast) * (float)_chance.NextDouble();
                _gustGone = 0;
            }
        }
        else
        {
            _gustGone += seconds;
            if (_gustGone >= _gustLasts)
            {
                _gust = 0;
                _untilGust = GustsApartLeast + (GustsApartMost - GustsApartLeast) * (float)_chance.NextDouble();
            }
        }

        // Eased in and out: nothing at a gust's start and end, all of it at its middle.
        float through = _gust == 0 ? 0 : Mathf.Sin(Mathf.Pi * Math.Clamp(_gustGone / _gustLasts, 0f, 1f));
        _wind = SteadyWind + _gust * through;
    }

    /// <summary>Whether a place across lies within the room's sides.</summary>
    private static bool AcrossRoom(Room room, float x) => x >= 0 && x < room.Terrain.WidthInPixels;

    /// <summary>Whether a place lies within the room's pixels.</summary>
    private static bool InRoom(Room room, Vector2 at) =>
        at.X >= 0 && at.Y >= 0 && at.X < room.Terrain.WidthInPixels && at.Y < room.Terrain.HeightInPixels;

    /// <summary>Whether a place in the room is in solid ground; outside the room nothing is.</summary>
    private static bool IsSolidAt(Room room, Vector2 at)
    {
        Terrain terrain = room.Terrain;
        int x = (int)Math.Floor(at.X), y = (int)Math.Floor(at.Y);
        return x >= 0 && y >= 0 && x < terrain.WidthInPixels && y < terrain.HeightInPixels
            && terrain.IsSolidIn(new PixelRect(x, y, 1, 1), SlopeTreatment.Climb);
    }

    /// <summary>
    /// Where a drop going from <paramref name="from"/> to <paramref name="to"/> first comes onto solid ground, a pixel
    /// at a time down its way; none where it meets none, or is outside the room.
    /// </summary>
    private static Vector2? HitsGround(Room room, Vector2 from, Vector2 to)
    {
        int steps = Math.Max(1, (int)Math.Ceiling(to.Y - from.Y));
        for (int step = 1; step <= steps; step++)
        {
            Vector2 at = from.Lerp(to, (float)step / steps);
            if (IsSolidAt(room, at))
                return new Vector2(at.X, (float)Math.Floor(at.Y));
        }

        return null;
    }

    /// <summary>A splash where a drop came down: a few droplets thrown up and out, the nearer sheet's more and higher.</summary>
    private void Splash(Vector2 at, bool near)
    {
        int count = near ? 4 : 2;
        float strength = near ? 1f : 0.6f;
        for (int i = 0; i < count; i++)
        {
            float across = ((float)_chance.NextDouble() * 2 - 1) * 70 * strength;
            float up = -(60 + (float)_chance.NextDouble() * 90) * strength;
            _droplets.Add(new Droplet
            {
                At = at + new Vector2(0, -1),
                Moving = new Vector2(across + _wind * 120, up),
                Left = DropletLife * (0.5f + (float)_chance.NextDouble() * 0.5f),
            });
        }
    }

    /// <summary>A new drop: above the display, or anywhere down it at the start.</summary>
    private Drop NewDrop(PixelRect shown, bool near, bool anywhere)
    {
        // They start across the display and far enough past it either way that wind of any strength blows drops in.
        float reach = (shown.Height + Above) * (SteadyWind + GustMost);
        float x = shown.Left - Aside - reach + (float)_chance.NextDouble() * (shown.Width + 2 * Aside + 2 * reach);
        float y = anywhere
            ? shown.Top - Above + (float)_chance.NextDouble() * (shown.Height + Above)
            : shown.Top - Above - (float)_chance.NextDouble() * Above * 2;
        float speed = (near ? NearSpeed : FarSpeed) * (0.9f + (float)_chance.NextDouble() * 0.2f);
        return new Drop { At = new Vector2(x, y), Speed = speed, Near = near };
    }

    /// <inheritdoc/>
    protected override void DrawOwn()
    {
        if (!IsActive || !_started || _room is not { } room)
            return;
        var at = new Vector2(Position.X, Position.Y);
        // Each drop a thin streak a screen pixel wide, whatever the game's scale: a faint tail and a bright tip, all of
        // them drawn at once.
        Vector2 back = new Vector2(_wind, 1).Normalized();
        for (int i = 0; i < _drops.Length; i++)
        {
            Drop drop = _drops[i];
            float length = drop.Near ? NearLength : FarLength;
            Color colour = drop.Near ? NearColour : FarColour;
            Vector2 tip = drop.At - at;
            // A drop past the room's side is clear: nothing of the room lies there to rain in.
            if (!AcrossRoom(room, drop.At.X))
                colour = Colors.Transparent;
            Vector2 middle = tip - back * (length * 0.45f);
            (_streaks[i * 4], _streaks[i * 4 + 1], _streaks[i * 4 + 2], _streaks[i * 4 + 3]) = (tip - back * length, middle, middle, tip);
            (_shades[i * 2], _shades[i * 2 + 1]) = (colour with { A = colour.A * 0.35f }, colour);
        }

        DrawMultilineColors(_streaks, _shades, -1);

        foreach (Droplet droplet in _droplets)
        {
            float fade = Math.Clamp(droplet.Left / DropletLife * 1.6f, 0f, 1f);
            // Half a pixel of the game across: a droplet, smaller than the drops it splashed from.
            DrawRect(new Rect2(droplet.At - at - new Vector2(0.25f, 0.25f), new Vector2(0.5f, 0.5f)), NearColour with { A = NearColour.A * fade });
        }
    }
}
