using Engine.Shared;
using Engine.Ui;
using Godot;

namespace Game;

/// <summary>
/// The timings of the visor's effects (PlayerSettings.ShowsVisorEffects), each by the update: what the HUD's shaders are
/// given for a pulse or a word decoding, and where the visor's names stand.
/// </summary>
public static class VisorCues
{
    /// <summary>How many updates low energy's alarm beats over: a strong beat, then a weaker one.</summary>
    public const int BeatUpdates = 72;

    /// <summary>
    /// Low energy's alarm at <paramref name="updates"/>, from nought to one: a strong beat and a weaker one after it, as
    /// a heart beats.
    /// </summary>
    public static float Beat(long updates)
    {
        float phase = updates % BeatUpdates / (float)BeatUpdates;
        static float Bump(float at) => Mathf.Exp(-at * at / 0.003f);
        return Math.Max(Math.Max(Bump(phase), Bump(phase - 1)), 0.6f * Bump(phase - 0.2f));
    }

    /// <summary>
    /// The visor's name's rules: at most as long, at least as long to be drawn at all, the gap between each and the words,
    /// and the clear space round the name's light on each side, in pixels.
    /// </summary>
    public const int RuleMost = 24, RuleLeast = 6, RuleGap = 6, BannerClear = 4;

    /// <summary>The gap between the name's lines, its title's two and the line under it, in pixels.</summary>
    public const int BannerLineGap = 4;

    /// <summary>
    /// How long the rules each side of the name are, with its words <paramref name="words"/> pixels wide in
    /// <paramref name="room"/> pixels between the HUD's lights: as long as fit, up to <see cref="RuleMost"/>; none where
    /// a shorter rule than <see cref="RuleLeast"/> would be all that fits; and less than nought where even the words do
    /// not fit, and the name must stand elsewhere.
    /// </summary>
    public static int BannerRule(int words, int room)
    {
        int rule = Math.Min(RuleMost, (room - words) / 2 - RuleGap - BannerClear);
        if (rule >= RuleLeast)
            return rule;
        return words + 2 * BannerClear <= room ? 0 : -1;
    }

    /// <summary>What the name shows, as the names of its words: its title, and a line under it, or none.</summary>
    public readonly record struct BannerWords(string Title, string Under);

    /// <summary>
    /// What the visor is to name now, or nothing new: a boss alone as it shows itself (<paramref name="boss"/>, the name of
    /// its words, empty otherwise); as she enters a room with a station, the station's words (<paramref name="station"/>)
    /// with the area's name under it; and the area alone as she comes into an area other than the one last named
    /// (<paramref name="named"/>).
    /// </summary>
    public static BannerWords? BannerFor(string area, string? named, bool entered, string station, string boss)
    {
        if (boss.Length > 0)
            return new BannerWords(boss, "");
        if (area.Length == 0)
            return null;
        if (entered && station.Length > 0)
            return new BannerWords(station, $"pause_area_{area}");
        return area != named ? new BannerWords($"pause_area_{area}", "") : null;
    }

    /// <summary>
    /// How many updates a name has shown after this one, of <paramref name="most"/>: one more, but all of them as she leaves
    /// the room it was named in (<paramref name="left"/>), so a name never stays over a room it does not name. It goes at
    /// once, not powering off: the HUD is not drawn while a door takes her through, which would hold it half off.
    /// </summary>
    public static int NameStep(int updates, bool left, int most) => left ? most : Math.Min(most, updates + 1);

    /// <summary>
    /// Whether a boss whose fight has started shows itself, to be named once it has for BossSeenUpdates: half of its
    /// pictures, at least half solid, lie in the camera's view (or a quarter of the view, for a boss too big to show half),
    /// and either it can be shot with a part it can be shot in in view, or it has no part to shoot or touch at all. A
    /// picture's edge is no proof: Draygon's frame reaches the view before he does, and Spore Spawn's shell shows a
    /// sliver as it lowers. Nor is a picture alone: Kraid's lies in view under the floor before he rises, and Ridley's in
    /// the dark before he comes out of it, both already touchable. Phantoon, fading in, has nothing to shoot or touch.
    /// </summary>
    public static bool BossShows(bool hittable, bool touchable, IEnumerable<PixelRect> shootable, IEnumerable<PixelRect> pictures, PixelRect view)
    {
        PixelRect[] seen = [.. pictures];
        long shown = seen.Sum(picture => Shared(picture, view)), whole = seen.Sum(picture => Shared(picture, picture));
        return shown > 0 && shown * 2 >= Math.Min(whole, Shared(view, view) / 2) && (!touchable || hittable && shootable.Any(part => part.Overlaps(view)));
    }

    // How many pixels two rectangles share.
    private static long Shared(PixelRect a, PixelRect b) =>
        (long)Math.Max(0, Math.Min(a.Right, b.Right) - Math.Max(a.Left, b.Left)) * Math.Max(0, Math.Min(a.Bottom, b.Bottom) - Math.Max(a.Top, b.Top));

    /// <summary>
    /// How many updates in all a boss must show itself (BossShows) to be named, so a boss dropping in has landed; in all,
    /// not in a row, so one that keeps darting in and out, as Draygon swooping past, is named too.
    /// </summary>
    public const int BossSeenUpdates = 45;

    /// <summary>How solid a picture must be shown to count as seen.</summary>
    public const float SeenSolid = 0.5f;

    /// <summary>The name of a boss's words on the visor, from its name in its room: "GoldenTorizo" is "boss_golden_torizo".</summary>
    public static string BossWords(string boss) =>
        "boss_" + System.Text.RegularExpressions.Regex.Replace(boss, "(?<=[a-z0-9])([A-Z])", "_$1").ToLowerInvariant();

    /// <summary>
    /// The words of a room's stations on the visor: saving, the map, or what its refills give, energy and missiles
    /// together where a room has both; none without a station.
    /// </summary>
    public static string StationWords(bool saves, bool map, bool energy, bool missiles) =>
        saves ? "visor_save_station"
        : map ? "visor_map_station"
        : energy && missiles ? "visor_refill_station"
        : energy ? "visor_energy_station"
        : missiles ? "visor_missile_station"
        : "";

    /// <summary>Where the name stands: the x its middle is at, how long its rules are, and whether it is on two lines.</summary>
    public readonly record struct BannerPlace(int Centre, int Rule, bool TwoLines);

    /// <summary>
    /// Fits the name, <paramref name="words"/> pixels wide on one line and <paramref name="split"/> on two, between
    /// <paramref name="left"/> and <paramref name="right"/> (the edges of the HUD's lights beside it): centred on
    /// <paramref name="middle"/> with its rules as long as fit (<see cref="BannerRule"/>); failing that, without rules,
    /// moved to the middle of the room; failing that, on two lines (where they are narrower than one), centred where they
    /// fit; and nowhere there where even they do not fit.
    /// </summary>
    public static BannerPlace? FitBanner(int words, int split, int left, int right, int middle)
    {
        int centred = 2 * Math.Min(middle - left, right - middle);
        int rule = BannerRule(words, centred);
        if (rule >= 0)
            return new BannerPlace(middle, rule, false);
        int between = (left + right) / 2;
        if (words + 2 * BannerClear <= right - left)
            return new BannerPlace(between, 0, false);
        if (split >= words || split + 2 * BannerClear > right - left)
            return null;
        return new BannerPlace(split + 2 * BannerClear <= centred ? middle : between, 0, true);
    }

    /// <summary>
    /// <paramref name="name"/> on two lines, broken at the space that leaves its longer line shortest, the later on a tie; a single word
    /// stays one line.
    /// </summary>
    public static string TwoLines(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        int best = -1;
        for (int at = name.IndexOf(' ', StringComparison.Ordinal); at >= 0; at = name.IndexOf(' ', at + 1))
        {
            if (best < 0 || Math.Max(at, name.Length - at - 1) <= Math.Max(best, name.Length - best - 1))
                best = at;
        }
        return best < 0 ? name : $"{name[..best]}\n{name[(best + 1)..]}";
    }

    /// <summary>The letters words on the visor scramble through as they decode: those of a few that <paramref name="letters"/> has.</summary>
    public static string Scrambled(PixelFont letters)
    {
        ArgumentNullException.ThrowIfNull(letters);
        return new string([.. "0123456789ABCDEFXZ".Where(letters.Has)]);
    }

    // How many updates a letter scrambles for before it shows itself.
    private const int ScrambleUpdates = 4;

    /// <summary>
    /// <paramref name="words"/> as they decode <paramref name="updates"/> in: each letter in turn from the left, starting
    /// <paramref name="first"/> updates in and <paramref name="apart"/> after the one before, shows nothing, then for four
    /// updates a letter of <paramref name="glyphs"/> that changes every two, then itself. A space or a line's break is there from the first.
    /// </summary>
    public static string Decoding(string words, int updates, int first, int apart, string glyphs)
    {
        ArgumentNullException.ThrowIfNull(words);
        ArgumentNullException.ThrowIfNull(glyphs);
        var shown = new System.Text.StringBuilder(words.Length);
        for (int index = 0; index < words.Length; index++)
        {
            int at = first + index * apart;
            char letter = words[index];
            if (letter is ' ' or '\n' || updates >= at + ScrambleUpdates || glyphs.Length == 0)
                shown.Append(letter);
            else if (updates < at)
                shown.Append(' ');
            else
                shown.Append(glyphs[(int)((uint)(index * 374761393 + (updates - first) / 2 * 668265263) % (uint)glyphs.Length)]);
        }

        return shown.ToString();
    }

    /// <summary>How many updates in <paramref name="words"/> have all decoded (<see cref="Decoding"/>): its last letter shows itself.</summary>
    public static int Decoded(string words, int first, int apart)
    {
        ArgumentNullException.ThrowIfNull(words);
        int last = words.TrimEnd().Length - 1;
        return last < 0 ? 0 : first + last * apart + ScrambleUpdates;
    }
}
