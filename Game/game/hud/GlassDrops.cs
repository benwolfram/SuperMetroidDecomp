using Godot;

namespace Game;

/// <summary>
/// Water on the outer face of Samus's visor, an update at a time. Rain strikes the glass
/// as droplets, mostly tiny; a droplet that lands on a bead joins it, so beads grow by gathering. A bead too heavy to
/// cling runs, in fits and starts, sweeping up the beads in its way (which speeds it) and drawn along the wet path of a
/// run before it, shedding water to a wet trail and a few small beads, and stops once it is light. Going under water
/// washes the glass clear, and she comes out with it clear: water on the glass is rain alone, as a camera's lens
/// takes rain but a swim would make it a lens. Leaving the rain, what is left dries away and no more comes. What Samus does moves it (<see cref="Push"/>): the air as she runs drives the heavier beads across, a landing
/// or a hit jolts them loose, a spin flings them off and a speed boost blows the glass all but clear.
/// </summary>
/// <remarks>
/// It is laid out on a screen 720 rows tall and as wide as the display. It draws from a generator of its own, never the
/// game's random number: it is for show alone, and nothing of play reads it.
/// </remarks>
public sealed class GlassDrops
{
    /// <summary>
    /// What Samus does to the glass in an update: <paramref name="Air"/> the air across it as she moves, in the layout's
    /// pixels an update (the way it blows); <paramref name="Jolted"/> whether she has just landed or been hit; <paramref
    /// name="Spinning"/> whether she spins; <paramref name="Blowing"/> whether she is so fast the air blows it clear.
    /// </summary>
    public readonly record struct Push(float Air, bool Jolted, bool Spinning, bool Blowing);

    /// <summary>One bead: where it is, how big it is, how fast it runs, and its trail while it runs.</summary>
    public sealed class Bead
    {
        /// <summary>Where it is: the middle of its round head.</summary>
        public Vector2 At;

        public float Radius, Speed;

        /// <summary>From nought to one, for its outline's own irregularity.</summary>
        public float Seed;

        /// <summary>
        /// From nought to one, how flat it lies on the glass: a flat bead bends the room less, its rim is thinner and its
        /// point of light broader and fainter.
        /// </summary>
        public float Flat;

        /// <summary>Updates left of two beads settling into one after they join, and the way the two lay.</summary>
        public int Settle;

        public Vector2 Toward;

        /// <summary>How far apart the two beads that joined lay, in its own radius, from its middle to each.</summary>
        public float Apart;

        /// <summary>How far a bead settling after a join is still drawn out toward where its two lay, in its own radius.</summary>
        public float Pinch => Settle <= 0 || Speed > 0 ? 0 : Apart * Mathf.SmoothStep(0, 1, Settle / (float)SettleUpdates);

        /// <summary>Updates a running bead still clings for before it slips on.</summary>
        public int Stuck;

        /// <summary>Whether it dries away whatever the rain: one left by water or by a run.</summary>
        public bool Dries;

        /// <summary>How fast the air drives it across the glass, in the layout's pixels an update.</summary>
        public float Drift;

        public Trail? Trail;

        /// <summary>Which way and how fast it moves: across with the air, down as it runs.</summary>
        public Vector2 Moving => new(Drift, Speed);

        /// <summary>How much longer than wide it is drawn: a running bead is drawn out behind it, a heavy one sags.</summary>
        public float Stretch => Moving.Length() > 0.2f ? 1 + Math.Min(0.9f, Moving.Length() * 0.3f) : Stuck > 0 ? 1.25f : 1 + Math.Max(0, Radius - 6) * 0.008f;
    }

    /// <summary>The wet trail a running bead leaves: its points, how wide it is, and how many updates old.</summary>
    public sealed class Trail
    {
        public readonly List<Vector2> Points = [];
        public float Width;
        public int Age;

        /// <summary>How long it shows unfaded, and how long it takes to fade after.</summary>
        public int Holds, Fades;

        /// <summary>How much of it shows, from nought to one.</summary>
        public float Shown => 1 - Mathf.SmoothStep(0, 1, (Age - Holds) / (float)Fades);
    }

    private readonly Random _chance;
    private readonly List<Bead> _beads = [];
    private readonly List<Trail> _trails = [];
    private readonly List<Bead> _left = [];
    private int _shed;

    /// <summary>How many beads on the glass have joined another this update, still listed until the update ends.</summary>
    private int _gone;

    /// <summary>How hard it rains on the glass, from nought to one: it eases toward the rain outside, so it comes and goes gently.</summary>
    public float Rain { get; private set; }

    /// <summary>How much of the glass shows, from nought to one: a wash under water takes it all away quickly.</summary>
    public float Shown { get; private set; } = 1;

    /// <summary>The beads on the glass.</summary>
    public IReadOnlyList<Bead> Beads => _beads;

    /// <summary>The trails on the glass.</summary>
    public IReadOnlyList<Trail> Trails => _trails;

    /// <summary>How wide the screen it is laid out on is: 720 rows tall, as wide as the display.</summary>
    public float Width { get; set; } = 1280;

    public const float Height = 720;

    /// <summary>The most beads at once: a glass in steady rain shows the room through it, never a sheet of beads.</summary>
    public const int MostBeads = 60;

    /// <summary>The most trails kept.</summary>
    private const int MostTrails = 48;

    /// <summary>The radius past which a bead is too heavy to cling and runs, and the one under which a run stops.</summary>
    private const float RunsFrom = 9f, StopsUnder = 5.8f;

    /// <summary>
    /// How many droplets strike the glass an update in steady rain: a share of the room's nearer sheet of rain
    /// (<see cref="Effects.ParticleRain.NearDrops"/>), so heavier rain in the room is heavier on the glass.
    /// </summary>
    private const float Strikes = Effects.ParticleRain.NearDrops / 800f;

    /// <summary>How many updates two beads take to settle into one after they join.</summary>
    public const int SettleUpdates = 9;

    private bool _wasUnder;
    private float _washing = -1;

    public GlassDrops(int seed) => _chance = new Random(seed);

    private float Next() => (float)_chance.NextDouble();

    /// <summary>Clears the glass at once, as for a style that shows no water.</summary>
    public void Clear()
    {
        _beads.Clear();
        _trails.Clear();
        (Rain, Shown, _washing, _wasUnder) = (0, 1, -1, false);
    }

    /// <summary>
    /// One update: <paramref name="raining"/> whether rain falls on her, <paramref name="under"/> whether her head is
    /// under water.
    /// </summary>
    public void Step(bool raining, bool under, Push push = default)
    {
        // Going under washes the glass: what is on it goes in a few updates, and nothing gathers under water.
        if (under && !_wasUnder && (_beads.Count > 0 || _trails.Count > 0))
            _washing = 0;
        _wasUnder = under;
        if (_washing >= 0)
        {
            _washing++;
            Shown = 1 - _washing / 6f;
            if (_washing >= 6)
            {
                _beads.Clear();
                _trails.Clear();
                (_washing, Shown) = (-1, 1);
            }
        }

        // Rain strikes as droplets, most of them tiny, and a strike now and then throws a few specks round it.
        Rain = Mathf.MoveToward(Rain, raining && !under ? 1 : 0, 1f / 120);
        if (!under)
        {
            for (float strikes = Strikes * Rain; strikes > 0; strikes--)
            {
                if (Next() >= strikes)
                    break;
                var at = new Vector2(Next() * Width, Next() * Height * 0.92f);
                Land(new Bead { At = at, Radius = 1.6f + 7.2f * Next() * Next(), Seed = Next(), Flat = Next() });
                if (Next() < 0.25f)
                {
                    for (int speck = (int)(1 + Next() * 3); speck > 0; speck--)
                        Land(new Bead { At = at + new Vector2(Next() - 0.5f, Next() - 0.5f) * 24, Radius = 0.9f + Next() * 0.9f, Seed = Next(), Flat = Next() });
                }
            }
        }

        // Out of the rain, what it left dries away as water does: the small soon, the large over several seconds.
        float drying = 1 - Rain;
        List<Bead> left = _left;
        left.Clear();
        _shed = 0;
        for (int i = 0; i < _beads.Count; i++)
        {
            Bead bead = _beads[i];
            if (bead.Radius <= 0)
                continue;
            bead.Settle = Math.Max(0, bead.Settle - 1);
            Shove(bead, push);
            if (bead.Speed > 0 || bead.Stuck > 0)
                RunOn(bead, left);
            else if (bead.Radius > RunsFrom)
                StartRun(bead);
            float dry = (0.004f + 0.0018f * bead.Radius) * (bead.Dries ? 1 : drying);
            bead.Radius -= bead.Speed > 0 ? 0 : dry;

            if (bead.Radius > 0.5f && bead.At.Y > -30 && bead.At.Y < Height + 30 && bead.At.X > -30 && bead.At.X < Width + 30)
                left.Add(bead);
        }

        _beads.Clear();
        _gone = 0;
        foreach (Bead bead in left)
        {
            if (bead.Radius > 0.5f)
                _beads.Add(bead);
        }
        foreach (Trail trail in _trails)
            trail.Age++;
        _trails.RemoveAll(trail => trail.Shown <= 0);
        while (_trails.Count > MostTrails)
            _trails.RemoveAt(0);
    }

    // What she does moves the water: the air as she moves drives the beads too heavy to cling across the glass (all
    // but the smallest when she is fast enough to blow it clear), a landing or a hit jolts the heavy ones loose, and a spin flings
    // them out toward the glass's edges.
    private void Shove(Bead bead, Push push)
    {
        float air = push.Air * (push.Blowing ? 3 : 1);
        float drift = Math.Sign(air) * Math.Max(0, Math.Abs(air) - 6 / bead.Radius);
        bead.Drift = Mathf.MoveToward(bead.Drift, drift, 0.1f + Math.Abs(air) * 0.06f);
        bead.At.X += bead.Drift;
        if (push.Spinning && bead.Radius > 3)
            bead.At += (bead.At - new Vector2(Width / 2, Height / 2)).Normalized() * (bead.Radius - 3) * 0.15f;
        if (!push.Jolted || bead.Speed > 0 || bead.Stuck > 0)
            return;
        if (bead.Radius > 6 && Next() < 0.6f)
        {
            StartRun(bead);
            bead.Speed = 1.5f;
        }
        else
            bead.At.Y += bead.Radius * 0.15f;
    }

    // A droplet lands: on a bead it touches it joins it, the two as one of their joined water, centred between them by
    // their weight, and the bead grown takes in any it now touches; otherwise it clings where it fell. On a glass already
    // full of beads it runs into the nearest.
    private void Land(Bead drop)
    {
        Bead? nearest = null;
        float nearestSq = 40 * 40;
        foreach (Bead bead in _beads)
        {
            if (bead.Radius <= 0 || bead.Speed > 0)
                continue;
            float apart = bead.At.DistanceSquaredTo(drop.At);
            if (apart < Sq(bead.Radius + drop.Radius + 1.6f))
            {
                Join(bead, drop);
                foreach (Bead other in _beads)
                {
                    if (other != bead && other.Radius > 0 && other.Speed <= 0 && other.At.DistanceSquaredTo(bead.At) < Sq(bead.Radius + other.Radius))
                    {
                        Join(bead, other);
                        _gone++;
                    }
                }
                return;
            }
            if (apart < nearestSq)
                (nearest, nearestSq) = (bead, apart);
        }
        if (_beads.Count - _gone < MostBeads)
            _beads.Add(drop);
        else if (nearest is not null)
            Join(nearest, drop);
    }

    private static float Sq(float x) => x * x;

    // Joins <paramref name="other"/>'s water to <paramref name="bead"/>, which keeps going as it was.
    // A join of two beads near in size shows: the one bead is drawn out toward where the two lay and settles round.
    private static void Join(Bead bead, Bead other)
    {
        float a = bead.Radius * bead.Radius * bead.Radius, b = other.Radius * other.Radius * other.Radius;
        Vector2 apart = other.At - bead.At;
        if (bead.Speed <= 0)
            bead.At = (bead.At * a + other.At * b) / (a + b);
        bead.Flat = (bead.Flat * a + other.Flat * b) / (a + b);
        bead.Radius = MathF.Cbrt(a + b);
        if (bead.Speed <= 0 && other.Radius > 0.35f * MathF.Cbrt(a) && apart.LengthSquared() > 0.01f)
            (bead.Settle, bead.Toward, bead.Apart) = (SettleUpdates, apart.Normalized(), Math.Min(0.7f, apart.Length() * 0.5f / bead.Radius));
        bead.Dries &= other.Dries;
        other.Radius = 0;
    }

    private void StartRun(Bead bead)
    {
        bead.Speed = 0.25f;
        LeaveTrail(bead);
    }

    private void LeaveTrail(Bead bead)
    {
        bead.Trail = new Trail { Width = bead.Radius * 0.9f, Holds = bead.Dries ? 100 : 200, Fades = bead.Dries ? 220 : 420 };
        bead.Trail.Points.Add(bead.At);
        _trails.Add(bead.Trail);
    }

    // A running bead goes in fits and starts: it slips, catches on the glass for a moment, and slips on, faster the
    // heavier it is. It sweeps up the beads in its way, which feeds it, and loses water to its trail and to the few small
    // beads it leaves, until it is light enough to cling.
    private void RunOn(Bead bead, List<Bead> left)
    {
        if (bead.Stuck > 0)
        {
            if (--bead.Stuck == 0)
                bead.Speed = 0.25f;
            return;
        }
        // On glass a run before it has wetted it slips freely, quicker, and is drawn along that run's path.
        float? wetX = WetBelow(bead);
        float most = Math.Min(4.2f, 0.4f + (bead.Radius - StopsUnder) * 0.3f) * (wetX is null ? 1 : 1.3f);
        bead.Speed = Math.Min(most, bead.Speed + 0.06f + 0.01f * bead.Radius);
        if (wetX is null && bead.Radius < 11 && Next() < 0.035f)
            (bead.Speed, bead.Stuck) = (0, 4 + (int)(Next() * 22));
        bead.At.Y += bead.Speed;
        bead.At.X += wetX is float x
            ? Math.Clamp(x - bead.At.X, -0.5f, 0.5f) + (Next() - 0.5f) * 0.2f
            : Mathf.Sin(bead.At.Y * 0.035f + bead.Seed * 40) * 0.35f + (Next() - 0.5f) * 0.5f;
        // A run longer than its trail stays wet goes on with a fresh one, so the glass just behind it is always wet.
        if (bead.Trail is { } laid && laid.Age > laid.Holds)
            LeaveTrail(bead);
        if (bead.Trail is { } trail && trail.Points[^1].DistanceSquaredTo(bead.At) > 9)
            trail.Points.Add(bead.At);

        // What it touches on its way down joins it.
        foreach (Bead other in _beads)
        {
            if (other != bead && other.Radius > 0 && other.At.Y > bead.At.Y - bead.Radius
                && other.At.DistanceSquaredTo(bead.At) < Sq(bead.Radius + other.Radius * 0.8f))
            {
                Join(bead, other);
                _gone++;
                bead.Speed += 0.3f;
            }
        }

        bead.Radius = MathF.Cbrt(Math.Max(0, bead.Radius * bead.Radius * bead.Radius - 0.3f * bead.Speed * bead.Radius));
        // Blown across, it sheets away whole rather than leaving beads behind.
        if (Math.Abs(bead.Drift) < 2 && _beads.Count - _gone + _shed < MostBeads && Next() < 0.04f * bead.Speed)
        {
            _shed++;
            left.Add(new Bead { At = bead.At + new Vector2((Next() - 0.5f) * bead.Radius, -bead.Radius - 2), Radius = 1.2f + Next() * 2.2f, Dries = true, Seed = Next(), Flat = Next() });
        }
        if (bead.Radius < StopsUnder)
            (bead.Speed, bead.Stuck, bead.Trail, bead.Dries) = (0, 0, null, true);
    }

    // Where across the nearest fresh trail of another run lies just below a running bead, within its reach; none if none.
    private float? WetBelow(Bead bead)
    {
        float? best = null;
        float reach = bead.Radius + 4;
        foreach (Trail trail in _trails)
        {
            if (trail == bead.Trail || trail.Shown < 0.3f || Math.Abs(trail.Points[0].X - bead.At.X) > 40)
                continue;
            foreach (Vector2 point in trail.Points)
            {
                float across = point.X - bead.At.X;
                if (point.Y > bead.At.Y && point.Y < bead.At.Y + 12 && Math.Abs(across) < reach)
                    (best, reach) = (point.X, Math.Abs(across));
            }
        }
        return best;
    }
}
