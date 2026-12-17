using System.Runtime.CompilerServices;
using Engine.Actors;
using Engine.Actors.Components;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Game.Data;
using Godot;

namespace Game;

/// <summary>
/// The sight line of the control style's free aim (<see cref="Settings.FreeAim"/>): a soft line of light from her
/// barrel along the angle she aims, to the first terrain, solid or enemy in its way, or fading out at its suit's reach.
/// It adds light to what is behind it rather than covering it: a smoothed core fading along its length, a faint glow
/// two pixels wide, a hot glint at the barrel and a blinking point where it lands, throwing back sparks. It lights the
/// room too, where the room is lit by lights: soft lights along it and a brighter one where it lands, stopped by rock
/// and wavering and cutting out with it. Its colour, how far it reaches and how it moves go by her suit
/// (<see cref="AimSightRules"/>), and it answers to what she does and where: it flares as her beam charges, marks where
/// a missile would land, turns the grapple's blue on a block the grapple would latch to, throws sparks in the colour of
/// what it lands on, bends at the water's surface, lights the rain falling through it, shoots out from the barrel and
/// runs out when she lets go, and adds only colours the SNES could show.
/// </summary>
public sealed partial class AimSight : Node2D
{
    /// <summary>The line's strength at the barrel, at its fullest.</summary>
    private const float Core = 0.85f;

    /// <summary>How long the glint at the barrel is, in pixels.</summary>
    private const float Glint = 6;

    /// <summary>How strongly each light along the line and the light where it lands fall, at the usual darkness.</summary>
    private const float AlongStrength = 1.1f, LandingStrength = 2.4f;

    /// <summary>How wide each light along the line and the light where it lands spread, as a scale of their picture.</summary>
    private const float AlongSpread = 0.34f, LandingSpread = 0.3f;

    /// <summary>The grapple's own blue, a sign its line would latch where the sight lands.</summary>
    private static readonly Color GrappleBlue = Color.Color8(88, 176, 255);

    /// <summary>The colour of sparks off rock.</summary>
    private static readonly Color Dull = Color.Color8(140, 140, 150);

    /// <summary>The lights it casts into the room: along it, and the last where it lands.</summary>
    private readonly List<PointLight2D> _lights = [];

    private PointLight2D? _landingLight;

    /// <summary>The four pixels about one, <paramref name="far"/> away.</summary>
    private static Vector2[] Around(int far) => [new(far, 0), new(-far, 0), new(0, far), new(0, -far)];

    private static readonly Vector2[] Near = Around(1), Far = Around(2);

    /// <summary>Whose aim it shows.</summary>
    public Samus? Of { get; init; }

    /// <summary>The line as it is shown; none while it is not.</summary>
    private Shown? _shown;

    /// <summary>The line last shown, the update it first showed and the update it went, to shoot it out and run it out.</summary>
    private Shown? _lastLine;
    private long _shownSince = -1, _goneAt = -1;

    /// <summary>Rain drops near the line this update, each pixel of them to flash.</summary>
    private readonly HashSet<Vector2> _wet = [];

    /// <summary>The room the rain was last looked for in, and its rain.</summary>
    private Room? _rainRoom;
    private Effects.ParticleRain[] _rain = [];

    /// <summary>Each enemy's most coloured pixel, read once, from the first picture it shows the line; let go with it.</summary>
    private static readonly ConditionalWeakTable<Enemy, StrongBox<Color>> Coloured = [];

    /// <summary>One straight run of the line: where it starts, one pixel along it, how long it is, and whether it runs under water.</summary>
    private readonly record struct Run(Vector2 Start, Vector2 Along, float Length, bool Under);

    /// <summary>
    /// The line as it is shown: its runs (one, or two where it bends into or out of water), whether it
    /// <paramref name="Lands"/> on something, its <paramref name="Colour"/>, the <paramref name="Suit"/> whose look it
    /// has, the <paramref name="Update"/> it is shown on, how far she has charged, whether
    /// missiles are armed, whether her grapple would latch where it lands, the colour of what it lands on and whether
    /// her shots hurt it, and the faint line the water's surface throws back where it crosses one, with how strong it is.
    /// </summary>
    private sealed record Shown(Run[] Runs, bool Lands, Color Colour, AimSightRules.Suit Suit, long Update,
        float Charge, bool Charged, bool Missile, bool Grapple, Color? HitColour, bool Hurts, Run? Mirror = null, float MirrorStrength = 0)
    {
        public Vector2 Start => Runs[0].Start;

        public float Length => Runs.Sum(run => run.Length);

        public Vector2 End => Runs[^1].Start + (Runs[^1].Along * Runs[^1].Length);
    }

    /// <inheritdoc/>
    public override void _Ready()
    {
        ZIndex = RoomDepth.Frontmost;
        ZAsRelative = false;
        // It is light itself: added on, and not lit again by the room's lights.
        Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add, LightMode = CanvasItemMaterial.LightModeEnum.Unshaded };
        for (int n = 0; n < AimSightRules.MostLights; n++)
            _lights.Add(MakeLight(AlongSpread));
        _landingLight = MakeLight(LandingSpread);
    }

    /// <summary>A light of the line's in the room, stopped by rock, showing in the air too.</summary>
    private PointLight2D MakeLight(float spread)
    {
        var light = new PointLight2D
        {
            Texture = LightPictures.Round, TextureScale = spread, Height = 24, Enabled = false,
            ShadowEnabled = true, ShadowFilter = Light2D.ShadowFilterEnum.Pcf5, ShadowItemCullMask = 1 | BlocksLight.Mask,
        };
        AirLight.ShowIn(light);
        AddChild(light);
        return light;
    }

    /// <summary>Where along the line, <paramref name="gone"/> pixels from the barrel, it is.</summary>
    private static Vector2 PointAt(Shown line, float gone)
    {
        foreach (Run run in line.Runs)
        {
            if (gone <= run.Length)
                return run.Start + (run.Along * gone);
            gone -= run.Length;
        }

        return line.End;
    }

    /// <summary>
    /// Its lights where <paramref name="line"/> is, at its strength on its update, in rooms lit by lights and not lit
    /// whole; all out with no line.
    /// </summary>
    private void PlaceLights(Shown? shown, Room? room)
    {
        bool lit = shown is not null && room is not null && room.Session.Light.Shows(Look.Lighting) && !room.Session.Light.RoomLit;
        int used = 0;
        if (lit && shown is { } line)
        {
            float given = room!.Session.Light.Given;
            AimSightRules.Feel feel = AimSightRules.FeelOf(line.Suit);
            float whole = Whole(line, feel);
            float length = line.Length;
            foreach (float share in AimSightRules.LightsAlong(length))
            {
                PointLight2D light = _lights[used++];
                light.Enabled = whole > 0;
                light.GlobalPosition = PointAt(line, share * length);
                light.Color = line.Colour;
                // Faded out with the line where it lands on nothing.
                float fade = line.Lands ? 1 : Math.Clamp((1 - share) * length / feel.Tail, 0, 1);
                light.Energy = AlongStrength * given * whole * MathF.Max(fade, 0.25f) * (1 - ((1 - feel.FarStrength) * share * length / feel.Reach));
            }

            _landingLight!.Enabled = line.Lands && whole > 0;
            _landingLight.GlobalPosition = line.End;
            _landingLight.Color = line.Grapple ? GrappleBlue : (line.HitColour is { } hit && line.Hurts ? hit : line.Colour).Lerp(Colors.White, 0.3f);
            _landingLight.Energy = LandingStrength * given * whole * ((line.Update >> 1) % 3 == 0 ? 0.8f : 1) * (line.Hurts ? 1.4f : 1);
        }
        else if (_landingLight is not null)
        {
            _landingLight.Enabled = false;
        }

        for (int n = used; n < _lights.Count; n++)
            _lights[n].Enabled = false;
    }

    /// <summary>The line's whole strength on its update: its suit's life, and her charge.</summary>
    private static float Whole(Shown line, AimSightRules.Feel feel) =>
        AimSightRules.Charged(AimSightRules.Strength(line.Suit, line.Update) * feel.Brightness, line.Charge, line.Charged, line.Update);

    /// <inheritdoc/>
    public override void _Process(double delta)
    {
        Shown? shown = null;
        Room? inRoom = null;
        if (Of is { FreeHeading: { } heading } samus && samus.Visible && samus.GetParent() is Room room
            && Settings.ControlStyle.Of(room.Session).Aim is { Sight: true })
        {
            inRoom = room;
            shown = Trace(samus, room, heading);
        }

        long now = (Of?.GetParent() as Room)?.Session.Clock.Updates ?? 0;
        shown = Snapped(shown, now);

        _wet.Clear();
        if (shown is { } wetLine && inRoom is not null)
            FindWet(wetLine, inRoom);

        PlaceLights(shown, inRoom);
        _shown = shown;
        if (shown is { } line)
            GlobalPosition = line.Start;
        QueueRedraw();
    }

    /// <summary>The line shooting out over its first updates, and running out once she lets go.</summary>
    private Shown? Snapped(Shown? shown, long now)
    {
        if (shown is not null)
        {
            if (_lastLine is null || _goneAt >= 0)
                _shownSince = now;
            _goneAt = -1;
            _lastLine = shown;
            float share = AimSightRules.Grown(now - _shownSince);
            return share >= 1 ? shown : Cut(shown, share);
        }

        if (_lastLine is null)
            return null;
        if (_goneAt < 0)
            _goneAt = now;
        float left = AimSightRules.Left(now - _goneAt);
        if (left <= 0)
        {
            _lastLine = null;
            return null;
        }

        return Cut(_lastLine with { Update = now }, left);
    }

    /// <summary><paramref name="line"/> cut to a share of its length from the barrel, landing on nothing.</summary>
    private static Shown Cut(Shown line, float share)
    {
        float keep = line.Length * share;
        var runs = new List<Run>();
        foreach (Run run in line.Runs)
        {
            if (keep <= 0)
                break;
            runs.Add(run with { Length = Math.Min(run.Length, keep) });
            keep -= run.Length;
        }

        // Cut short of the water, it throws nothing back off it.
        Run? mirror = runs.Count > 1 ? line.Mirror : null;
        return line with { Runs = [.. runs], Lands = false, HitColour = null, Hurts = false, Grapple = false, Mirror = mirror };
    }

    /// <summary>The line from her barrel to what it lands on, or as far as her suit lets it reach.</summary>
    private static Shown Trace(Samus samus, Room room, int heading)
    {
        // The line starts at the barrel's end, between pixels as her arm turns, and looks for walls from its pixel.
        Vector2 tip = samus.SightStart;
        PixelPosition muzzle = samus.Position + PixelOffset.FromWhole((int)MathF.Round(tip.X), (int)MathF.Round(tip.Y));
        (int across, int down) = Settings.FreeAim.Along(heading);
        AimSightRules.Suit suit = samus.Inventory.IsOn(Equipment.GravitySuit) ? AimSightRules.Suit.Gravity
            : samus.Inventory.IsOn(Equipment.VariaSuit) ? AimSightRules.Suit.Varia : AimSightRules.Suit.Power;
        int reach = AimSightRules.FeelOf(suit).Reach;
        Vector2 way = new Vector2(across, down) / 256f;
        Liquid? water = room.Liquid;
        long update = room.Session.Clock.Updates;
        // Where the water is drawn swelling in waves, its surface for the line swells with them.
        bool waves = water is not null && room.Session.Light.Shows(Look.InDepth);
        bool Submerged(int x, int y) => water is not null
            && water.IsSubmerged(PixelPosition.FromWhole(x, y - (waves ? (int)MathF.Round(AimSightRules.SurfaceWave(x, update)) : 0)));
        bool startsUnder = Submerged(muzzle.X.Whole, muzzle.Y.Whole);
        // Under water a suit short of the Gravity Suit's sees less far.
        float Cost(bool under) => under ? AimSightRules.UnderwaterCost(suit) : 1;

        int reached = reach;
        bool lands = false;
        Enemy? hitEnemy = null;
        PixelRect last = default;
        float spent = 0;
        int bentAt = -1;
        for (int step = 1; step <= reach; step++)
        {
            var at = new PixelRect(muzzle.X.Whole + (across * step / 256), muzzle.Y.Whole + (down * step / 256), 1, 1);
            spent += way.Length() * Cost(startsUnder);
            if (Submerged(at.Left, at.Top) != startsUnder)
            {
                (reached, bentAt) = (step, step);
                break;
            }

            if (!room.Mover.IsFree(at, samus, samus.BodyMoves) || (hitEnemy = Hits(room, at)) is not null)
            {
                (reached, lands, last) = (step, true, at);
                break;
            }

            if (spent >= reach)
            {
                reached = step;
                break;
            }
        }

        var start = samus.GlobalPosition + tip;
        var runs = new List<Run> { new(start, way.Normalized(), reached * way.Length(), startsUnder) };
        Run? mirror = null;
        float mirrorStrength = 0;
        if (bentAt >= 0 && water is not null)
        {
            Vector2 from = runs[0].Start + (runs[0].Along * runs[0].Length);
            Vector2 local = room.ToLocal(from);

            // Into water the line bends toward the surface's straight down; out of it, away, or back under where it
            // meets the surface too slant to leave. A wave tilts the surface it meets.
            float slope = waves ? AimSightRules.SurfaceSlope(local.X, update) : 0;
            (Vector2 bent, bool under) = AimSightRules.Bend(way.Normalized(), startsUnder, slope);

            // Where it goes through, the surface throws a little of it back, more the slanter it meets it.
            if (under != startsUnder)
            {
                Vector2 back = AimSightRules.Mirrored(way.Normalized(), slope);
                float backGone = 0;
                while (backGone < AimSightRules.ReflectedReach)
                {
                    Vector2 point = local + (back * (backGone + 1));
                    if (!room.Mover.IsFree(new PixelRect((int)MathF.Floor(point.X), (int)MathF.Floor(point.Y), 1, 1), samus, samus.BodyMoves))
                        break;
                    backGone += 1;
                }

                mirror = new Run(from, back, backGone, startsUnder);
                mirrorStrength = AimSightRules.Reflects(way.Normalized(), startsUnder, slope);
            }

            float budget = (reach - spent) / Cost(under), gone = 0;
            while (gone < budget)
            {
                gone += 1;
                Vector2 point = local + (bent * gone);
                var at = new PixelRect((int)MathF.Floor(point.X), (int)MathF.Floor(point.Y), 1, 1);
                if (!room.Mover.IsFree(at, samus, samus.BodyMoves) || (hitEnemy = Hits(room, at)) is not null)
                {
                    (lands, last) = (true, at);
                    break;
                }
            }

            runs.Add(new Run(from, bent, gone, under));
        }

        (byte red, byte green, byte blue) = AimSightRules.ColourOf(suit);
        Color colour = Color.Color8(red, green, blue);

        float charge = 0;
        bool charged = false;
        if (samus.Weapons.Selected is { ChargeUpdates: > 0 } weapon)
        {
            charge = Math.Clamp(samus.Weapons.ChargedFor / (float)weapon.ChargeUpdates, 0, 1);
            charged = samus.Weapons.IsCharged;
        }

        bool missile = samus.ShownSelected is Amounts.Missiles or Amounts.SuperMissiles;
        float length = runs.Sum(run => run.Length);
        bool grapple = lands && hitEnemy is null && samus.Inventory.IsOn(Equipment.GrappleBeam)
            && samus.Grapple is { } line && length <= line.Reach
            && room.Terrain.BlocksIn(new PixelRect(last.Left - 1, last.Top - 1, 3, 3)).Any(block => block.Type.Contact is BlockContact.Latch or BlockContact.LatchOnce);
        Color? hitColour = null;
        bool hurts = false;
        if (lands)
        {
            hitColour = hitEnemy is not null ? ColourOf(hitEnemy) : Dull;
            hurts = hitEnemy?.IsHitBy(HitSide.Player) == true;
        }

        return new Shown([.. runs], lands, colour, suit, update, charge, charged, missile, grapple, hitColour, hurts, mirror, mirrorStrength);
    }

    /// <summary>An enemy's own colour, the most coloured pixel of the first picture of it the line lands on.</summary>
    private static Color ColourOf(Enemy enemy)
    {
        if (Coloured.TryGetValue(enemy, out StrongBox<Color>? known))
            return known.Value;
        if (FirstVisual(enemy)?.ShownPicture is not { } picture)
            return Colors.White;
        Image image = ContentLibrary.PixelsOf(picture);
        if (image.IsCompressed())
            image.Decompress();
        image.Convert(Image.Format.Rgba8);
        byte[] bytes = image.GetData();
        Color coloured = Colors.White;
        float most = -1;
        for (int at = 0; at + 3 < bytes.Length; at += 4)
        {
            if (bytes[at + 3] < 128)
                continue;
            Color pixel = Color.Color8(bytes[at], bytes[at + 1], bytes[at + 2]);
            if (pixel.S * pixel.V > most)
                (most, coloured) = (pixel.S * pixel.V, pixel);
        }

        Coloured.AddOrUpdate(enemy, new StrongBox<Color>(coloured));
        return coloured;
    }

    private static ActorVisual? FirstVisual(Node node)
    {
        foreach (Node child in node.GetChildren())
        {
            if (child is ActorVisual visual && visual.Visible)
                return visual;
            if (FirstVisual(child) is { } found)
                return found;
        }

        return null;
    }

    /// <summary>The pixels of the drops falling through the line, which catch its light.</summary>
    private void FindWet(Shown line, Room room)
    {
        if (room != _rainRoom)
            (_rainRoom, _rain) = (room, [.. room.FindChildren("*", "", true, false).OfType<Effects.ParticleRain>()]);
        if (_rain.Length == 0)
            return;

        // The box about the line, a drop's length out, to pass over drops nowhere near it.
        Vector2 least = line.Start, most = line.Start;
        foreach (Run run in line.Runs)
        {
            Vector2 end = run.Start + (run.Along * run.Length);
            (least, most) = (least.Min(end), most.Max(end));
        }

        Transform2D toGlobal = room.GlobalTransform;
        foreach (Effects.ParticleRain rain in _rain)
        {
            foreach ((Vector2 tip, Vector2 back, float length) in rain.FallingDrops())
            {
                Vector2 tipAt = toGlobal * tip;
                if (tipAt.X < least.X - length - 2 || tipAt.X > most.X + length + 2 || tipAt.Y < least.Y - 2 || tipAt.Y > most.Y + length + 2)
                    continue;
                for (float gone = 0; gone < length; gone += 1)
                {
                    Vector2 at = toGlobal * (tip - (back * gone));
                    if (Apart(line, at) < 1.5f)
                        _wet.Add(at.Floor());
                }
            }
        }
    }

    /// <summary>How far <paramref name="point"/> is from the line.</summary>
    private static float Apart(Shown line, Vector2 point)
    {
        float least = float.MaxValue;
        foreach (Run run in line.Runs)
        {
            float along = Math.Clamp((point - run.Start).Dot(run.Along), 0, run.Length);
            least = MathF.Min(least, (run.Start + (run.Along * along)).DistanceTo(point));
        }

        return least;
    }

    /// <summary>The live enemy that covers the pixel, if any, whether or not her shots can hurt it.</summary>
    private static Enemy? Hits(Room room, PixelRect at)
    {
        foreach (Enemy enemy in room.Enemies)
        {
            if (!enemy.IsDead && enemy.OwnRect is { } own && own.Overlaps(at))
                return enemy;
        }

        return null;
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        Vector2 origin = GlobalPosition;
        // Each pixel of light added in the SNES's colours, five bits a part, so its glow steps as the game's own do.
        void Light(Vector2 pixel, Color colour, float strength)
        {
            if (strength <= 0)
                return;
            var added = new Color(AimSightRules.FiveBit(colour.R * strength), AimSightRules.FiveBit(colour.G * strength), AimSightRules.FiveBit(colour.B * strength));
            if (added.R + added.G + added.B > 0)
                DrawRect(new Rect2(pixel - origin, Vector2.One), added);
        }

        if (_shown is not { } line)
            return;

        AimSightRules.Feel feel = AimSightRules.FeelOf(line.Suit);
        float whole = Whole(line, feel);
        float total = line.Length;
        // Its strength gone pixels from the barrel, under of them under water.
        float Strength(float gone, float under)
        {
            float strength = Core * whole * (1 - ((1 - feel.FarStrength) * gone / feel.Reach)) * (1 + AimSightRules.Pulse(line.Suit, line.Update, gone) + AimSightRules.Shimmer(line.Suit, line.Update, gone));
            strength *= AimSightRules.UnderwaterFade(line.Suit, under);
            return line.Lands ? strength : strength * Math.Clamp((total - gone) / feel.Tail, 0, 1);
        }

        // A line of light, each step shared between the two pixels across it by how far between them it falls.
        void DrawCore(Run run, Color colour, Func<float, float> strengthAt)
        {
            bool steep = Math.Abs(run.Along.Y) > Math.Abs(run.Along.X);
            float stride = 1 / Math.Max(Math.Abs(run.Along.X), Math.Abs(run.Along.Y));
            for (float gone = 0; gone <= run.Length; gone += stride)
            {
                Vector2 at = run.Start + (run.Along * gone) - new Vector2(0.5f, 0.5f);
                float strength = strengthAt(gone);
                if (steep)
                {
                    float x = MathF.Floor(at.X), share = at.X - x, y = MathF.Round(at.Y);
                    Light(new Vector2(x, y), colour, strength * (1 - share));
                    Light(new Vector2(x + 1, y), colour, strength * share);
                }
                else
                {
                    float y = MathF.Floor(at.Y), share = at.Y - y, x = MathF.Round(at.X);
                    Light(new Vector2(x, y), colour, strength * (1 - share));
                    Light(new Vector2(x, y + 1), colour, strength * share);
                }
            }
        }

        Color colour = line.Colour, hot = colour.Lerp(Colors.White, 0.55f), landing = colour.Lerp(Colors.White, 0.8f);
        float goneBefore = 0, underBefore = 0;
        foreach (Run run in line.Runs)
        {
            float before = goneBefore, underFrom = underBefore;
            float UnderAt(float gone) => run.Under ? underFrom + gone : underFrom;
            Vector2 start = run.Start, along = run.Along;
            // Under water it scatters, and as her beam charges it spreads: its glow wider.
            float scatter = run.Under ? AimSightRules.UnderwaterScatter : 1;
            float glow = feel.Glow * scatter * AimSightRules.ChargeWidens(line.Charge, far: false), farGlow = feel.FarGlow * scatter * AimSightRules.ChargeWidens(line.Charge, far: true);

            // The glow beside it and the glint at the barrel, on each pixel the line crosses.
            Vector2? last = null;
            for (float gone = 0; gone <= run.Length; gone += 0.5f)
            {
                Vector2 pixel = (start + (along * gone)).Floor();
                if (pixel == last)
                    continue;
                last = pixel;
                float strength = Strength(goneBefore + gone, UnderAt(gone));
                foreach (Vector2 near in Near)
                    Light(pixel + near, colour, strength * glow);
                foreach (Vector2 far in Far)
                    Light(pixel + far, colour, strength * farGlow);
                if (goneBefore + gone < Glint)
                    Light(pixel, hot, 0.4f * whole * (1 - ((goneBefore + gone) / Glint)));
            }

            // The line itself.
            DrawCore(run, colour, gone => Strength(before + gone, UnderAt(gone)));

            goneBefore += run.Length;
            if (run.Under)
                underBefore += run.Length;
        }

        // Where it crosses the water's surface, a glint, and the faint line the surface throws back, fading as it goes.
        if (line.Runs.Length > 1)
        {
            Vector2 surface = line.Runs[1].Start.Floor();
            Light(surface, landing, 0.6f * whole);
            foreach (Vector2 near in Near)
                Light(surface + near, hot, 0.18f * whole);
        }

        if (line.Mirror is { Length: > 0 } mirror)
            DrawCore(mirror, colour, gone => Core * whole * line.MirrorStrength * (1 - (gone / AimSightRules.ReflectedReach)));

        // Drops falling through it catch its light.
        foreach (Vector2 wet in _wet)
            Light(wet, colour.Lerp(Colors.White, 0.4f), 0.75f * whole);

        Vector2 end = line.End.Floor();
        Vector2 lastAlong = line.Runs[^1].Along;

        // With missiles armed, a small diamond where they would fly to.
        if (line.Missile)
        {
            Color mark = colour.Lerp(Colors.White, 0.6f);
            foreach (Vector2 corner in AimSightRules.MissileMark)
                Light(end + corner, mark, 0.8f * whole);
        }

        // Where it lands, a pale point that dims for a few updates now and then.
        if (line.Lands)
        {
            if (line.Grapple)
            {
                // Her grapple would latch here: a blue ring that flashes.
                float flash = AimSightRules.GrappleFlash(line.Update);
                foreach (Vector2 near in Near)
                    Light(end + near, GrappleBlue, flash);
                foreach (Vector2 far in Far)
                    Light(end + far, GrappleBlue, 0.6f * flash);
                Light(end, Colors.White, flash);
                return;
            }

            float bright = line.Hurts ? 1.4f : 1;
            Light(end, landing, whole * bright * ((line.Update >> 3) % 4 == 0 ? 0.56f : 0.71f));
            foreach (Vector2 near in Near)
                Light(end + near, colour, whole * bright * 0.26f);
            // Sparks thrown back off it, each a short streak: white-hot as they are thrown, cooling through its colour.
            // In the colour of what it lands on: bright off an enemy her shots hurt, dull off rock or one they cannot.
            Color sparkColour = line.HitColour ?? colour;
            (float whiten, float sparkStrength) = AimSightRules.SparkLook(line.Hurts);
            foreach ((Vector2 at, float strength) in AimSightRules.Sparks(-lastAlong, line.Update))
            {
                Color spark = sparkColour.Lerp(Colors.White, strength * whiten);
                Light((end + at).Floor(), spark, whole * sparkStrength * MathF.Min(1, 0.5f + strength));
                Light((end + (at * 0.75f)).Floor(), spark, whole * sparkStrength * strength * 0.6f);
            }
        }
    }
}
