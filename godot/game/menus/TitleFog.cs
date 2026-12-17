using System;
using Godot;

namespace Game.Menus;

/// <summary>
/// The cold the capsule vents and pours, as a heavy gas: puffs of it spill over the rim of its base on both sides, sink
/// to the floor in a slow fall that stretches them, settle and creep out along it, slowing, spreading and thinning as
/// they go, many thin and overlapping; the oldest, warming, lift a little off the floor and drift apart around the dead,
/// showing them, to lie on either side of them. It begins with a short
/// vent as the capsule depressurizes, then a thin trickle that thickens slowly. Each puff is a soft oval in the floor's
/// points less the display's left edge (the lit look's own, <see cref="TitleEntranceLight"/>), worked out from how long
/// ago it left the rim alone, so any moment of it can be shown without having shown the ones before. Presentation alone.
/// </summary>
public static class TitleFog
{
    /// <summary>The most puffs alive at once, as many as the look takes.</summary>
    public const int Most = 132;

    /// <summary>Seconds between one puff leaving the rim and the next.</summary>
    private const double Every = 0.14;

    /// <summary>Seconds a puff lasts, fading through its last two fifths.</summary>
    public const double Lasts = 18;

    /// <summary>The rim of the capsule's base it spills from: its middle, how far out its edge is, and its height.</summary>
    private const double Column = 160, Rim = 25, RimY = 178;

    /// <summary>Where the dead lie across the floor, and how far either side of them the fog parts, as it lifts, to show them.</summary>
    private const double Dead = 240, Parts = 45, PartsBy = 65;

    /// <summary>
    /// Fills <paramref name="at"/> (middle, then half its width and height) and <paramref name="thick"/> with the puffs
    /// <paramref name="since"/> seconds after the vent, the capsule pouring until <paramref name="stops"/> seconds after
    /// it, and gives how many there are. None before the vent. <paramref name="stir"/> is how much it moves once it
    /// lies: at less than 1 it rises less, so it lies stiller. <paramref name="lift"/> is how far it lifts off the floor
    /// as it warms, a share of its whole lift, apart from how it parts and spreads: at 0 it keeps to the floor. Each puff
    /// takes its own share of it, some lifting early and some late, so that as it grows the cold does not lift as one.
    /// </summary>
    public static int Puffs(double since, double stops, Span<Vector4> at, Span<float> thick, double stir = 1, double lift = 1)
    {
        if (since < 0)
            return 0;
        int count = 0;
        long first = Math.Max(0, (long)Math.Ceiling((since - Lasts) / Every) - 1), last = (long)Math.Floor(since / Every);
        for (long i = first; i <= last && count < Math.Min(Most, Math.Min(at.Length, thick.Length)); i++)
        {
            double left = i * Every + 0.6 * Every * Hash(i, 1);
            double age = since - left;
            if (left > stops || age < 0 || age >= Lasts)
                continue;
            double side = Hash(i, 2) < 0.5 ? -1 : 1;
            // It falls slowly from the rim to the floor, easing in and settling; the oldest, warming, rise off it, each in
            // its own time, so what lies does not move as one.
            double floor = 203 + 5 * Hash(i, 4);
            double settled = 1 - Math.Exp(-Math.Pow(age / 1.3, 2));
            double risen = Smooth(Part(age, 3 + 3 * Hash(i, 12), 5.5)) * stir;
            double lifts = Math.Pow(Math.Clamp(lift, 0, 1), 0.5 + 1.5 * Hash(i, 10));
            double y = RimY + (floor - RimY) * settled - 24 * risen * lifts;
            // Most creep outward along the floor, slowing, some far; a few back in under the base.
            double run = (40 + 120 * Math.Pow(Hash(i, 5), 1.5)) * (Hash(i, 6) < 0.2 ? -0.35 : 1);
            double x = Column + side * (Rim + 3 * Hash(i, 3) + 5 * settled + run * (1 - Math.Exp(-age / 4)));
            // Lifting, what lies over the dead drifts apart, away from them to either side.
            double off = x - Dead;
            // Each drifts its own way and so far, so what parts spreads out in strands rather than gathering in one bank.
            x += PartsBy * (0.4 + 0.9 * Hash(i, 8)) * risen * (off < 0 ? -1 : 1) * Math.Exp(-Math.Pow(off / Parts, 2));
            y -= 10 * Hash(i, 9) * risen * lifts;
            // It spreads as it goes, stretched tall while it falls, flattened once it lies, billowing as it rises.
            double wide = (3 + 8 * Math.Sqrt(age) + 1.2 * age) * (0.8 + 0.5 * Hash(i, 7));
            wide *= 1 + 0.5 * risen;
            double tall = wide * (1.4 - settled - 0.15 * risen);
            // Lifting, it thins a little; and at last it is gone, each puff in its own time, so the cold thins away
            // unevenly rather than all at once.
            double fades = Lasts * (0.6 + 0.25 * Hash(i, 11));
            double mass = 0.64 * (1 - 0.3 * risen) * Strength(left, stops) * Smooth(Part(age, 0, 0.6)) * (1 - Smooth(Part(age, fades, Lasts - fades)));
            at[count] = new Vector4((float)x, (float)y, (float)wide, (float)tall);
            thick[count] = (float)(mass * Math.Pow(40 / (wide * tall), 0.55));
            count++;
        }

        return count;
    }

    /// <summary>
    /// How much a puff that left the rim <paramref name="left"/> seconds after the vent carries, the capsule pouring until
    /// <paramref name="stops"/>: the vent's short burst, then a thin trickle thickening slowly, tapering off before it stops.
    /// </summary>
    internal static double Strength(double left, double stops)
    {
        double vent = 0.8 * Math.Exp(-Math.Pow((left - 0.3) / 0.4, 2));
        double pour = 0.12 + 0.88 * Smooth(Part(left, 0.8, 5));
        return Math.Max(vent, pour) * (1 - Smooth(Part(left, stops - 2.5, 2.5)));
    }

    private static double Part(double t, double from, double lasting) => Math.Clamp((t - from) / lasting, 0, 1);

    private static double Smooth(double x) => x * x * (3 - 2 * x);

    /// <summary>A number from 0 to 1 that stands for puff <paramref name="i"/>'s <paramref name="k"/>th chance.</summary>
    private static double Hash(long i, int k)
    {
        ulong h = (ulong)i * 0x9E3779B97F4A7C15UL ^ (ulong)k * 0xC2B2AE3D27D4EB4FUL;
        h ^= h >> 31;
        h *= 0xBF58476D1CE4E5B9UL;
        h ^= h >> 29;
        return (h >> 11) / (double)(1UL << 53);
    }
}
