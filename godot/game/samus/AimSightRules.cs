using Godot;

namespace Game;

/// <summary>
/// How the free aim's sight line (<see cref="AimSight"/>) behaves in each suit, worked out from the update alone, so
/// it plays the same way every time and a recording shows it as it was.
/// <list type="bullet">
/// <item>The Power Suit's line is a rough light red one: it reaches less far, its strength wavers from update to update,
/// a grain crawls along it, and now and then it cuts out for a few updates.</item>
/// <item>The Varia Suit's line is a steady deep red at the usual reach, a little stronger, but still alive: it breathes slowly, light
/// ripples out along it, and a faint pulse runs out along it now and then.</item>
/// <item>The Gravity Suit's line is green and reaches past the screen's edge, to whatever is in its way, and is the
/// most precise: a tighter glow, a core that holds its strength far out, a fine quick ripple, and only the faintest
/// breath.</item>
/// </list>
/// In every suit the line lights the room about it, and where it lands on something it throws back sparks in that
/// thing's colour, bright off an enemy her shots hurt, dull off rock. It flares as her beam charges, marks where a
/// missile would land, turns the grapple's blue on what the grapple would latch to, bends at the water's waving
/// surface with a glint where it goes in and a faint line thrown back off it when it meets it slant, fades with depth
/// under water as red light does, lights the rain falling through it, shoots out and runs out rather than popping, and keeps to the SNES's colours.
/// </summary>
public static class AimSightRules
{
    /// <summary>The suits the line tells apart: the best she wears.</summary>
    public enum Suit
    {
        Power,
        Varia,
        Gravity,
    }

    /// <summary>
    /// How a suit's line looks: how far it <paramref name="Reach"/>es in pixels with nothing in its way and the
    /// <paramref name="Tail"/> it fades out over there; the glow beside it, one and two pixels out
    /// (<paramref name="Glow"/>, <paramref name="FarGlow"/>), as shares of the line's strength; and the share of its
    /// strength it keeps at its full reach (<paramref name="FarStrength"/>); and how strong it is over all
    /// (<paramref name="Brightness"/>), since a darker colour adds less light.
    /// </summary>
    public readonly record struct Feel(int Reach, float Tail, float Glow, float FarGlow, float FarStrength, float Brightness);

    /// <summary>The look of the line in <paramref name="suit"/>.</summary>
    public static Feel FeelOf(Suit suit) => suit switch
    {
        Suit.Power => new(88, 32, 0.21f, 0.07f, 0.4f, 1),
        Suit.Varia => new(112, 40, 0.21f, 0.07f, 0.4f, 1.15f),
        Suit.Gravity => new(Endless, 40, 0.13f, 0.035f, 0.55f, 1),
        _ => throw new ArgumentOutOfRangeException(nameof(suit), suit, null),
    };

    /// <summary>A reach past every edge of the screen, however she stands in it: the Gravity Suit's, without end.</summary>
    public const int Endless = 512;

    /// <summary>The colour of the line in <paramref name="suit"/>, each part 0 to 255.</summary>
    public static (byte Red, byte Green, byte Blue) ColourOf(Suit suit) => suit switch
    {
        Suit.Power => (255, 104, 88),
        Suit.Varia => (220, 28, 24),
        Suit.Gravity => (96, 232, 72),
        _ => throw new ArgumentOutOfRangeException(nameof(suit), suit, null),
    };

    /// <summary>
    /// How much the light along the line moves <paramref name="gone"/> pixels along it on <paramref name="update"/>,
    /// as a share of its strength, more or less: in the Power Suit an uneven grain, each pixel its own and changing
    /// every other update; in the Varia Suit soft ripples running outward; in the Gravity Suit finer, fainter,
    /// quicker ones.
    /// </summary>
    public static float Shimmer(Suit suit, long update, float gone) => suit switch
    {
        Suit.Power => 0.36f * (Noise(((long)gone << 24) ^ (update >> 1)) - 0.5f),
        Suit.Varia => 0.08f * MathF.Sin((gone - (update * 1.5f)) * MathF.Tau / 16),
        Suit.Gravity => 0.05f * MathF.Sin((gone - (update * 2.5f)) * MathF.Tau / 24),
        _ => throw new ArgumentOutOfRangeException(nameof(suit), suit, null),
    };

    /// <summary>How many updates a window of the Power Suit's line lasts, in which it may cut out once.</summary>
    public const int CutWindow = 150;

    /// <summary>
    /// The line's whole strength on <paramref name="update"/> in <paramref name="suit"/>, as a share of its full
    /// strength: 0 while the Power Suit's line has cut out.
    /// </summary>
    public static float Strength(Suit suit, long update) => suit switch
    {
        Suit.Power => CutsOut(update) ? 0 : 0.72f + (0.28f * Noise(update >> 1)),
        Suit.Varia => 0.93f + (0.07f * MathF.Sin(update * MathF.Tau / 96)),
        Suit.Gravity => 0.97f + (0.03f * MathF.Sin(update * MathF.Tau / 128)),
        _ => throw new ArgumentOutOfRangeException(nameof(suit), suit, null),
    };

    /// <summary>
    /// Whether the Power Suit's line has cut out on <paramref name="update"/>: in two windows of
    /// <see cref="CutWindow"/> updates out of three, once, for two to five updates, at a place in it its number picks.
    /// </summary>
    public static bool CutsOut(long update)
    {
        long window = update / CutWindow;
        uint picked = Hash(window);
        if (picked % 3 == 0)
            return false;
        int start = 10 + (int)((picked >> 4) % (CutWindow - 20));
        int length = 2 + (int)((picked >> 12) % 4);
        int into = (int)(update % CutWindow);
        return into >= start && into < start + length;
    }

    /// <summary>How many updates apart the Varia Suit's pulses start.</summary>
    public const int PulseEvery = 100;

    /// <summary>How fast a pulse runs out along the line, in pixels an update.</summary>
    public const float PulseSpeed = 4;

    /// <summary>
    /// How much a pulse adds to the Varia Suit's line <paramref name="gone"/> pixels along it on
    /// <paramref name="update"/>, as a share of its strength: a soft band 6 pixels wide running out from the barrel;
    /// nothing in the other suits.
    /// </summary>
    public static float Pulse(Suit suit, long update, float gone)
    {
        if (suit != Suit.Varia)
            return 0;
        float front = (update % PulseEvery) * PulseSpeed;
        float off = MathF.Abs(gone - front) / 6;
        return off >= 1 ? 0 : 0.22f * (1 - off) * (1 - off);
    }

    /// <summary>How far apart the lights the line casts into the room stand along it, at most, in pixels.</summary>
    public const int LightEvery = 32;

    /// <summary>The most lights the line casts into the room along it, however long it is.</summary>
    public const int MostLights = 6;

    /// <summary>
    /// Where along a line <paramref name="length"/> pixels long its lights stand, as shares of its length: evenly, no
    /// more than <see cref="LightEvery"/> apart where there are few enough, none at the barrel, the last at its end.
    /// </summary>
    public static IEnumerable<float> LightsAlong(float length)
    {
        int count = Math.Clamp((int)MathF.Ceiling(length / LightEvery), 1, MostLights);
        for (int n = 1; n <= count; n++)
            yield return n / (float)count;
    }

    /// <summary>How many updates a spark lives.</summary>
    public const int SparkLife = 10;

    /// <summary>How many updates apart sparks are thrown.</summary>
    public const int SparkEvery = 1;

    /// <summary>How fast sparks fall, in pixels an update, each update.</summary>
    public const float SparkFall = 0.05f;

    /// <summary>
    /// The sparks thrown back off where the line lands on <paramref name="update"/>: each where it is from the point it
    /// lands, in pixels, and how bright it is, from 1 as it is thrown to nothing. One is thrown every
    /// <see cref="SparkEvery"/> updates, back the way the line came (<paramref name="back"/>, one pixel long) within 70
    /// degrees either side, at a speed its number picks, and falls as it flies.
    /// </summary>
    public static IEnumerable<(Vector2 At, float Strength)> Sparks(Vector2 back, long update)
    {
        for (long born = update - (update % SparkEvery); born > update - SparkLife; born -= SparkEvery)
        {
            uint picked = Hash(born ^ 0x5A5A5A5AL);
            float turn = ((picked & 0xFFFF) / 65535f * 2 - 1) * (70 * MathF.PI / 180);
            float speed = 0.6f + (((picked >> 16) & 0xFF) / 255f * 0.8f);
            float age = update - born;
            Vector2 way = back.Rotated(turn) * speed;
            Vector2 at = (way * age) + new Vector2(0, SparkFall * age * age / 2);
            yield return (at, 1 - (age / SparkLife));
        }
    }

    /// <summary>
    /// The line's <paramref name="whole"/> strength while her beam has a <paramref name="charge"/> share of its charge
    /// in: it flares as the charge fills, and once <paramref name="full"/> it throbs, as her arm cannon flashes.
    /// </summary>
    public static float Charged(float whole, float charge, bool full, long update)
    {
        if (charge <= 0)
            return whole;
        float flared = MathF.Max(whole, 0.6f) * (1 + (0.45f * charge));
        return full ? flared * (0.9f + (0.18f * MathF.Sin(update * MathF.Tau / 16))) : flared;
    }

    /// <summary>How much wider its glow spreads with a <paramref name="charge"/> share in, one pixel out or two (<paramref name="far"/>).</summary>
    public static float ChargeWidens(float charge, bool far) => 1 + ((far ? 2 : 1.2f) * Math.Clamp(charge, 0, 1));

    /// <summary>How much more slowly light goes in water than in air, which bends it at the surface.</summary>
    public const float WaterBends = 1.33f;

    /// <summary>How much wider its glow spreads under water, scattered.</summary>
    public const float UnderwaterScatter = 1.7f;

    /// <summary>What each pixel of the line costs of its reach under water: more, short of the Gravity Suit.</summary>
    public static float UnderwaterCost(Suit suit) => suit == Suit.Gravity ? 1 : 1 / 0.8f;

    /// <summary>
    /// The way a line going <paramref name="along"/> (one pixel long) goes on past the water's surface, crossing it
    /// from under the water or from above it (<paramref name="fromUnder"/>): into water bent toward the surface's
    /// straight down or up, out of it bent away; and back under, mirrored at the surface, where it meets it too slant
    /// to leave. Where a wave tilts the surface it goes <paramref name="slope"/> pixels down for each pixel across.
    /// </summary>
    public static (Vector2 Way, bool Under) Bend(Vector2 along, bool fromUnder, float slope = 0)
    {
        float tilt = MathF.Atan(slope);
        Vector2 flat = along.Rotated(-tilt);
        float sideways = flat.X * (fromUnder ? WaterBends : 1 / WaterBends);
        if (MathF.Abs(sideways) >= 1)
            return (new Vector2(flat.X, -flat.Y).Rotated(tilt), fromUnder);
        return (new Vector2(sideways, MathF.Sign(flat.Y) * MathF.Sqrt(1 - (sideways * sideways))).Rotated(tilt), !fromUnder);
    }

    /// <summary>The way a line going <paramref name="along"/> goes on thrown back off the surface, tilted <paramref name="slope"/>.</summary>
    public static Vector2 Mirrored(Vector2 along, float slope = 0)
    {
        float tilt = MathF.Atan(slope);
        Vector2 flat = along.Rotated(-tilt);
        return new Vector2(flat.X, -flat.Y).Rotated(tilt);
    }

    /// <summary>
    /// How much of a line going <paramref name="along"/> the surface, tilted <paramref name="slope"/>, throws back
    /// rather than lets through, crossing it from under or above (<paramref name="fromUnder"/>): hardly any where it
    /// meets it head on, more and more as it meets it slant, all of it where it is too slant to leave the water.
    /// </summary>
    public static float Reflects(Vector2 along, bool fromUnder, float slope = 0)
    {
        Vector2 flat = along.Rotated(-MathF.Atan(slope));
        float across = MathF.Abs(flat.Y);
        if (fromUnder)
        {
            // Out of water it is the way it leaves by that counts.
            float sideways = flat.X * WaterBends;
            if (MathF.Abs(sideways) >= 1)
                return 1;
            across = MathF.Sqrt(1 - (sideways * sideways));
        }

        float headOn = MathF.Pow((WaterBends - 1) / (WaterBends + 1), 2);
        return headOn + ((1 - headOn) * MathF.Pow(1 - Math.Clamp(across, 0, 1), 5));
    }

    /// <summary>How far the line thrown back off the surface reaches, fading as it goes.</summary>
    public const float ReflectedReach = 40;

    /// <summary>
    /// How far below its still height the water's surface lies at <paramref name="x"/> on <paramref name="update"/>,
    /// swelling in the same long, slow waves the real water look draws.
    /// </summary>
    public static float SurfaceWave(float x, long update)
    {
        float time = update / 60f;
        return (0.9f * MathF.Sin((x * 0.045f) + (time * 1.3f))) + (0.4f * MathF.Sin((x * 0.11f) - (time * 1.9f)));
    }

    /// <summary>How many pixels down the waved surface goes for each pixel across at <paramref name="x"/> on <paramref name="update"/>.</summary>
    public static float SurfaceSlope(float x, long update)
    {
        float time = update / 60f;
        return (0.9f * 0.045f * MathF.Cos((x * 0.045f) + (time * 1.3f))) + (0.4f * 0.11f * MathF.Cos((x * 0.11f) - (time * 1.9f)));
    }

    /// <summary>
    /// How much of the line is left <paramref name="goneUnder"/> pixels into the water, as the water drinks its light:
    /// red soon, the Gravity Suit's green hardly at all.
    /// </summary>
    public static float UnderwaterFade(Suit suit, float goneUnder) =>
        MathF.Exp(-MathF.Max(goneUnder, 0) / (suit == Suit.Gravity ? 600f : 72f));

    /// <summary>How many updates the line takes to shoot out from the barrel, and to run out once she lets go.</summary>
    public const int SnapUpdates = 3;

    /// <summary>The share of its length the line shows <paramref name="shownFor"/> updates after she plants.</summary>
    public static float Grown(long shownFor) => Math.Clamp((shownFor + 1) / (float)SnapUpdates, 0, 1);

    /// <summary>The share of its length left <paramref name="goneFor"/> updates after she lets go: none once it has run out.</summary>
    public static float Left(long goneFor) => Math.Clamp(1 - ((goneFor + 1) / (float)SnapUpdates), 0, 1);

    /// <summary><paramref name="value"/>, 0 to 1, rounded to the five bits a colour part has on the SNES.</summary>
    public static float FiveBit(float value) => MathF.Round(Math.Clamp(value, 0, 1) * 31) / 31;

    /// <summary>The pixels of the small diamond that marks where a missile would land, about that point.</summary>
    public static readonly Vector2[] MissileMark =
        [new(0, -3), new(1, -2), new(2, -1), new(3, 0), new(2, 1), new(1, 2), new(0, 3), new(-1, 2), new(-2, 1), new(-3, 0), new(-2, -1), new(-1, -2)];

    /// <summary>How bright the grapple's blue mark is on <paramref name="update"/>: it flashes, eight updates on, eight dimmer.</summary>
    public static float GrappleFlash(long update) => (update >> 3) % 2 == 0 ? 1 : 0.55f;

    /// <summary>
    /// How the sparks look off what the line lands on: how near white they start and how strong they are. Off rock or
    /// an enemy her shots cannot hurt (<paramref name="hurts"/> false), dull; off one they can, bright.
    /// </summary>
    public static (float Whiten, float Strength) SparkLook(bool hurts) => hurts ? (0.7f, 1.3f) : (0.2f, 0.6f);

    /// <summary>A share from 0 to 1 picked by <paramref name="at"/> alone.</summary>
    private static float Noise(long at) => (Hash(at) & 0xFFFF) / 65535f;

    /// <summary>A number spread across all its bits, picked by <paramref name="at"/> alone.</summary>
    private static uint Hash(long at)
    {
        unchecked
        {
            uint hash = (uint)at ^ (uint)(at >> 32);
            hash ^= hash >> 16;
            hash *= 0x7FEB352D;
            hash ^= hash >> 15;
            hash *= 0x846CA68B;
            hash ^= hash >> 16;
            return hash;
        }
    }
}
