using Engine.Actors;
using Engine.Content;
using Engine.Core;
using Game.Data;
using Godot;

namespace Game;

/// <summary>
/// The rules of the weapon readout (<see cref="WeaponReadout"/>): where its parts lie in its column, how a count is
/// coloured and laid out, how its meter is cut into sections, and how its colours keep to what the console could show.
/// </summary>
public static class WeaponReadoutRules
{
    /// <summary>How wide the column is: odd, as every part in it is, so each part centres on the same pixel.</summary>
    public const int Column = 17;

    /// <summary>How tall the column is, from the top of the item's picture to the dots' bottom.</summary>
    public const int Height = 30;

    /// <summary>How far the figures' pitch is: five pixels and a gap.</summary>
    public const int FigurePitch = 6;

    /// <summary>How much an expansion holds, the smallest section the meter has.</summary>
    public const int Expansion = 5;

    /// <summary>The most sections the meter has.</summary>
    public const int MostSections = 8;

    /// <summary>How full a count is: full, low (a quarter of what she can carry or less), or empty.</summary>
    public enum Level { Full, Low, Empty }

    /// <summary>How full <paramref name="amount"/> of <paramref name="capacity"/> is.</summary>
    public static Level LevelOf(int amount, int capacity) =>
        amount <= 0 ? Level.Empty : amount * 4 <= capacity ? Level.Low : Level.Full;

    /// <summary>How much each of the meter's sections holds: an expansion, or ten, twenty-five or fifty where there would be more than eight.</summary>
    public static int PerSection(int capacity)
    {
        foreach (int per in new[] { Expansion, 10, 25, 50, 100 })
        {
            if (capacity <= per * MostSections)
                return per;
        }
        return (capacity + MostSections - 1) / MostSections;
    }

    /// <summary>
    /// The meter's sections, from the left of the column: each its left edge and width, a pixel apart, the last running
    /// to the column's right edge.
    /// </summary>
    public static (int From, int Width)[] Sections(int capacity)
    {
        int per = PerSection(capacity);
        int count = Math.Max(1, (capacity + per - 1) / per);
        double pitch = (double)Column / count;
        var sections = new (int, int)[count];
        for (int index = 0; index < count; index++)
        {
            int from = Round(index * pitch), to = Round((index + 1) * pitch);
            sections[index] = (from, to - from - (index < count - 1 ? 1 : 0));
        }
        return sections;
    }

    /// <summary>The most a count shows: three figures fill the column.</summary>
    public const int MostShown = 999;

    /// <summary>How many figures a count is shown in: as many as what she can carry needs, or as the count needs where that is more, three at most.</summary>
    public static int Slots(int amount, int capacity) => Math.Max(Figures(Math.Min(amount, MostShown)), Figures(Math.Min(capacity, MostShown)));

    /// <summary>Where, from the column's left, a row of <paramref name="slots"/> figures starts so it centres.</summary>
    public static int FiguresFrom(int slots) => (Column - (slots * FigurePitch - 1)) / 2;

    /// <summary>Where, from the column's left, a row of <paramref name="count"/> two-pixel dots a pixel apart starts.</summary>
    public static int DotsFrom(int count) => (Column - (count * 3 - 1)) / 2;

    /// <summary>
    /// The count shown <paramref name="elapsed"/> updates into a climb from <paramref name="from"/> to
    /// <paramref name="to"/>, as a station counts it: one step every two updates, the climb taking 12 to 90 updates.
    /// </summary>
    public static int Climbing(int from, int to, int elapsed)
    {
        int lasts = ClimbUpdates(from, to);
        return elapsed >= lasts ? to : from + Round((double)(to - from) * elapsed / lasts);
    }

    /// <summary>How many updates a climb from <paramref name="from"/> to <paramref name="to"/> takes.</summary>
    public static int ClimbUpdates(int from, int to) => Math.Clamp((to - from) * 2, 12, 90);

    /// <summary>A colour as the console shows it: five bits a channel, the top bits repeated below.</summary>
    public static Color Snap(Color colour)
    {
        static float Channel(float value)
        {
            int n = Math.Clamp((int)Math.Round(value * 255), 0, 255);
            return ((n >> 3) << 3 | n >> 5) / 255f;
        }
        return new Color(Channel(colour.R), Channel(colour.G), Channel(colour.B));
    }

    /// <summary><paramref name="from"/> taken <paramref name="share"/> of the way to <paramref name="to"/>, each channel rounded to a whole step.</summary>
    public static Color Mix(Color from, Color to, float share)
    {
        static float Channel(float a, float b, float t) => (float)Math.Round((a + (b - a) * t) * 255) / 255f;
        return new Color(Channel(from.R, to.R, share), Channel(from.G, to.G, share), Channel(from.B, to.B, share));
    }

    /// <summary>A fade's share in thirds, as the console fades by a few colours and not by transparency.</summary>
    public static float Thirds(float share) => (float)Math.Round(share * 3) / 3;

    private static int Figures(int value) => Math.Max(1, value.ToString(System.Globalization.CultureInfo.InvariantCulture).Length);

    private static int Round(double value) => (int)Math.Floor(value + 0.5);
}

/// <summary>What the weapon readout and the energy display are drawn with, as their data file gives it (<see cref="WeaponReadoutData"/>).</summary>
public sealed class ReadoutLook
{
    /// <summary>Their data file.</summary>
    public const string DataFile = "hud/readout.json";

    private readonly ContentLibrary _content;

    private ReadoutLook(WeaponReadoutData data, ContentLibrary content) => (Data, _content) = (data, content);

    /// <summary>The values of the data file.</summary>
    public WeaponReadoutData Data { get; }

    /// <summary>Reads the look <paramref name="content"/> holds.</summary>
    public static ReadoutLook Read(ContentLibrary content)
    {
        ArgumentNullException.ThrowIfNull(content);
        var data = new WeaponReadoutData();
        content.ReadData(DataFile, data.Deserialize);
        if (data.Figures.Count != 10)
            throw new ContentException(DataFile, $"lists {data.Figures.Count} figures, where there are ten.");
        return new ReadoutLook(data, content);
    }

    /// <summary>A picture of it, by its path.</summary>
    public Texture2D Picture(string path) => _content.LoadTexture(path);

    /// <summary>The glow map of a picture of it, by the picture's path, for the picture drawn <paramref name="scale"/> times its size; none for a picture with none (#5157).</summary>
    public Texture2D? GlowOf(string path, int scale) => _content.LoadMapOf(path, scale == 1 ? "glow" : $"glow_{scale}");

    /// <summary>The picture of a figure.</summary>
    public Texture2D Figure(int figure) => Picture(Data.Figures[figure]);

    /// <summary>The colour of the bar and the dot of <paramref name="item"/>; empty for her beam, whose colour is that of the first beam whose ability she has, as <paramref name="can"/> says.</summary>
    public Color ColourOf(string item, Func<string, bool> can) => new(item.Length == 0 ? BeamOf(can).Colour : Of(item).Colour);

    /// <summary>The picture of <paramref name="item"/>, lit or not; empty for her beam, which shows the first of its pictures whose ability she has, as <paramref name="can"/> says.</summary>
    public Texture2D PictureOf(string item, bool lit, Func<string, bool> can) => Picture(PathOf(item, lit, can));

    /// <summary>The path of the picture of <paramref name="item"/> (<see cref="PictureOf"/>).</summary>
    public string PathOf(string item, bool lit, Func<string, bool> can)
    {
        if (item.Length > 0)
            return lit ? Of(item).LitPicture : Of(item).Picture;
        ReadoutBeamData beam = BeamOf(can);
        return lit ? beam.LitPicture : beam.Picture;
    }

    /// <summary>How the meter of <paramref name="item"/> shows it in use; none for an item whose meter shows nothing of its use.</summary>
    public ReadoutMeterData? MeterOf(string item) => Of(item).Meter;

    private ReadoutBeamData BeamOf(Func<string, bool> can)
    {
        ArgumentNullException.ThrowIfNull(can);
        return Data.Beams.Find(beam => beam.Ability.Length == 0 || can(beam.Ability))
            ?? throw new ContentException(DataFile, "has no beam for one with none of its abilities.");
    }

    private ReadoutItemData Of(string item) =>
        Data.Items.TryGetValue(item, out ReadoutItemData? shown) ? shown : throw new ContentException(DataFile, $"does not say how \"{item}\" is shown.");
}

/// <summary>What the weapon readout reads from play each update.</summary>
/// <param name="Selected">What she has selected: an item, or "" for her beam.</param>
/// <param name="Ring">What Select steps through: "" for her beam, then each item she has, in the game's order.</param>
/// <param name="Ammo">For each item with a count she has, its count and how many she can carry.</param>
/// <param name="Fires">The weapon each item fires, for those that fire one.</param>
/// <param name="Firings">How many times a weapon has fired, and the last that did.</param>
/// <param name="Charge">How far her beam is charged, nought to one; below nought while it is not charging.</param>
/// <param name="InUse">Whether what she has selected is in use, as her grapple beam is while it is out and her X-ray scope while it is open.</param>
public readonly record struct ReadoutInput(
    string Selected, IReadOnlyList<string> Ring, IReadOnlyDictionary<string, (int Amount, int Capacity)> Ammo, IReadOnlyDictionary<string, string> Fires,
    (int Count, string Last) Firings, float Charge, bool InUse);

/// <summary>The sounds the readout asks for in an update.</summary>
[Flags]
public enum ReadoutCues
{
    None = 0,

    /// <summary>A step of a count climbing.</summary>
    Tick = 1,

    /// <summary>A count reaching nought.</summary>
    Emptied = 2,
}

/// <summary>
/// The weapon readout: one column at the bottom right that shows what she has selected and steps as Select steps.
/// From the top: the item's picture, its count (or a sign for one that needs none), a meter, and a dot for each thing Select
/// steps through, the one selected lit. It reads play each update (<see cref="Step"/>) and draws itself
/// (<see cref="Draw"/>); it changes nothing of play.
/// </summary>
/// <remarks>
/// It answers what happens: a count climbs to a new one as a station counts, a shot kicks the count down a pixel, a
/// count reaching nought flashes white to red and shakes, and the last shot's nought shows for a while before the beam
/// does. For a player who asked for less motion nothing kicks or shakes. Her beam's meter is its charge; an item's in use
/// is as its data says (<see cref="ReadoutMeterData"/>): the grapple beam's runs out along its meter, the X-ray's opens
/// from the middle. Every colour is one the console could show, every move a whole pixel, and every fade a step of a third.
/// </remarks>
public sealed class WeaponReadout
{
    /// <summary>How many updates a count that has just reached nought shows before the beam's readout does.</summary>
    public const int PutAwayUpdates = 30;

    private const int ChargeLight = 10, PictureLit = 3, KickUpdates = 5, PickupFlash = 50, EmptyFlash = 24, ReleaseLight = 8;

    /// <summary>The item's picture, 11 by 10 within its edge, stands this far in from the column's left.</summary>
    private const int PictureIn = 3, PictureTall = 10;
    private static readonly int[] Shake = [0, 2, -2, 2, -1, 1, -1, 0];
    private static readonly Color White = Colors.White, Black = Colors.Black;

    private int _updates;
    private ReadoutInput? _last;
    private string _shown = "";
    private int _selectedAt = -99, _firedAt = -99, _releasedAt = -99, _usedAt = -1;
    private bool _releasedCharged;
    private (string Item, int At) _emptied = ("", -99), _picked = ("", -99);
    private int _awayUntil = -1;
    private readonly Dictionary<string, (int From, int At)> _climbs = new(StringComparer.Ordinal);

    /// <summary>What it shows: what she has selected, or, for a while after the last of it went, the item that ran out.</summary>
    public string Shown => _shown;

    /// <summary>The count it shows of <paramref name="item"/>: what she has, or where a climb to it has got to.</summary>
    public int ShownCount(string item)
    {
        if (_last is not { } input || !input.Ammo.TryGetValue(item, out var ammo))
            return 0;
        int amount = Math.Max(0, ammo.Amount);
        return _climbs.TryGetValue(item, out var climb) ? WeaponReadoutRules.Climbing(climb.From, amount, _updates - climb.At) : amount;
    }

    /// <summary>Reads play for an update, and gives the sounds that asks for.</summary>
    public ReadoutCues Step(ReadoutInput input)
    {
        _updates++;
        var cues = ReadoutCues.None;
        if (_last is not { } last)
        {
            (_last, _shown) = (input, input.Selected);
            return cues;
        }

        foreach ((string item, (int amount, int capacity)) in input.Ammo)
        {
            if (!last.Ammo.TryGetValue(item, out var before))
                continue;
            if (amount > before.Amount)
                _climbs[item] = (ShownCountBefore(item, before.Amount), _updates);
            if (capacity > before.Capacity)
                _picked = (item, _updates);
            if (amount <= 0 && before.Amount > 0)
            {
                _emptied = (item, _updates);
                cues |= ReadoutCues.Emptied;
                // The last of what she had selected puts it away: its nought shows a while before the beam does.
                if (last.Selected == item && input.Selected != item)
                    _awayUntil = _updates + PutAwayUpdates;
            }
        }

        foreach (string item in _climbs.Keys.ToList())
        {
            var climb = _climbs[item];
            int to = Math.Max(0, input.Ammo.TryGetValue(item, out var ammo) ? ammo.Amount : 0);
            if (_updates - climb.At >= WeaponReadoutRules.ClimbUpdates(climb.From, to))
                _climbs.Remove(item);
        }
        if (_climbs.Count > 0 && _updates % 4 == 0)
            cues |= ReadoutCues.Tick;

        // A choice made while the nought shows ends it at once.
        if (input.Selected != last.Selected && last.Firings.Count == input.Firings.Count)
            _awayUntil = -1;
        string shownBefore = _shown;
        _shown = _awayUntil > _updates && input.Ring.Contains(_emptied.Item) ? _emptied.Item : input.Selected;
        if (_awayUntil <= _updates)
            _awayUntil = -1;
        if (_shown != shownBefore)
            _selectedAt = _updates;

        if (input.Firings.Count != last.Firings.Count)
        {
            if (input.Firings.Last == (_shown.Length == 0 ? Arsenal.Beam : input.Fires.GetValueOrDefault(_shown)))
                _firedAt = _updates;
            if (input.Firings.Last == Arsenal.Beam)
                (_releasedAt, _releasedCharged) = (_updates, last.Charge >= 1);
        }
        _usedAt = input.InUse ? _usedAt < 0 ? _updates : _usedAt : -1;
        _last = input;
        return cues;

        int ShownCountBefore(string item, int amount) =>
            _climbs.TryGetValue(item, out var climb) ? WeaponReadoutRules.Climbing(climb.From, Math.Max(0, amount), _updates - 1 - climb.At) : Math.Max(0, amount);
    }

    /// <summary>
    /// Draws the column as it stands after the last update read: its top left corner at <paramref name="corner"/>, each pixel of
    /// it <paramref name="scale"/> of the HUD's, its beam's picture and colour by what she <paramref name="can"/> do; kicked and
    /// shaken where the HUD <paramref name="moves"/>.
    /// </summary>
    public void Draw(HudDrawing on, ReadoutLook look, Vector2I corner, int scale, Func<string, bool> can, bool moves)
    {
        ArgumentNullException.ThrowIfNull(on);
        ArgumentNullException.ThrowIfNull(look);
        if (_last is not { } input)
            return;
        var pen = new ReadoutPen(on, corner, scale);
        int left = 0, bottom = WeaponReadoutRules.Height;
        string item = _shown;
        Color colour = look.ColourOf(item, can), low = new(look.Data.Low), empty = new(look.Data.Empty);
        bool counted = input.Ammo.TryGetValue(item, out var ammo);

        // The dots: one for each thing Select steps through, the shown one lit, an item with none left hollow.
        int dotsFrom = left + WeaponReadoutRules.DotsFrom(input.Ring.Count);
        for (int index = 0; index < input.Ring.Count; index++)
        {
            string each = input.Ring[index];
            int x = dotsFrom + index * 3;
            if (each == item)
                pen.Fill(x, bottom - 2, 2, 2, look.ColourOf(each, can));
            else if (input.Ammo.TryGetValue(each, out var other) && other.Amount <= 0)
            {
                pen.Fill(x, bottom - 2, 2, 1, new Color(look.Data.EmptyDot));
                pen.Fill(x, bottom - 1, 1, 1, new Color(look.Data.EmptyDot));
            }
            else
                pen.Fill(x, bottom - 2, 2, 2, new Color(look.Data.Dot));
        }

        // A count reaching nought flashes white to red and, where the HUD moves, shakes; the dots keep still.
        int sinceEmptied = _emptied.Item == item ? _updates - _emptied.At : 99;
        int shake = moves && sinceEmptied < Shake.Length ? Shake[sinceEmptied] : 0;
        int kick = moves && _updates - _firedAt < KickUpdates ? 1 : 0;
        left += shake;
        int meterTop = bottom - 8, valueTop = bottom - 17, pictureBottom = valueTop - 3;
        ReadoutMeterData? use = item.Length == 0 ? null : look.MeterOf(item);
        int held = item.Length == 0 ? input.Charge >= 0 ? (int)Math.Round(input.Charge * 60) : -1
            : use is not null && _usedAt >= 0 ? _updates - _usedAt : -1;

        if (counted)
        {
            int amount = Math.Max(0, ammo.Amount), shown = ShownCount(item);
            WeaponReadoutRules.Level level = WeaponReadoutRules.LevelOf(amount, ammo.Capacity);
            Color figures = level switch { WeaponReadoutRules.Level.Low => low, WeaponReadoutRules.Level.Empty => empty, _ => White };
            Color meter = level switch { WeaponReadoutRules.Level.Low => low, WeaponReadoutRules.Level.Empty => empty, _ => colour };
            if (sinceEmptied < EmptyFlash)
                figures = WeaponReadoutRules.Mix(White, empty, WeaponReadoutRules.Thirds(Math.Clamp((sinceEmptied - 3) / 18f, 0, 1)));
            DrawCount(pen, look, shown, ammo.Capacity, left, valueTop + kick, figures);
            DrawMeter(pen, item, shown, ammo.Capacity, left, meterTop, meter);
        }
        else
        {
            bool bright = held >= 0 || _updates - _releasedAt < ReleaseLight;
            pen.Picture(look, look.Data.Unlimited, left + PictureIn, valueTop + 2 + kick, WeaponReadoutRules.Mix(colour, White, bright ? 0.7f : 0.35f));
            DrawUse(pen, item, use, held, left, meterTop, colour);
        }

        bool lit = _updates - _selectedAt < PictureLit || (held >= 0 && (item.Length > 0 || input.Charge >= 1));
        pen.Picture(look, look.PathOf(item, lit, can), left + PictureIn, pictureBottom - PictureTall, White);
    }

    private static void DrawCount(ReadoutPen pen, ReadoutLook look, int shown, int capacity, int left, int top, Color colour)
    {
        shown = Math.Min(shown, WeaponReadoutRules.MostShown);
        string figures = shown.ToString(System.Globalization.CultureInfo.InvariantCulture);
        int slots = WeaponReadoutRules.Slots(shown, capacity), from = left + WeaponReadoutRules.FiguresFrom(slots);
        Color dim = shown == 0 ? colour : WeaponReadoutRules.Mix(colour, Black, 0.68f);
        for (int slot = 0; slot < slots; slot++)
        {
            int pad = slots - figures.Length;
            int figure = slot < pad ? 0 : figures[slot - pad] - '0';
            pen.Picture(look, look.Data.Figures[figure], from + slot * WeaponReadoutRules.FigurePitch, top, slot < pad ? dim : colour);
        }
    }

    private void DrawMeter(ReadoutPen pen, string item, int shown, int capacity, int left, int top, Color colour)
    {
        Color track = WeaponReadoutRules.Mix(colour, Black, 0.72f);
        int per = WeaponReadoutRules.PerSection(capacity);
        (int From, int Width)[] sections = WeaponReadoutRules.Sections(capacity);
        float flash = _picked.Item == item ? Math.Max(0, 1 - (_updates - _picked.At) / (float)PickupFlash) : 0;
        for (int index = 0; index < sections.Length; index++)
        {
            (int from, int width) = sections[index];
            float full = Math.Clamp((shown - index * per) / (float)per, 0, 1);
            pen.Fill(left + from, top, width, 3, track);
            if (full > 0)
                pen.FillWithin(left + from, top, Math.Max(1, (int)Math.Floor(width * full + 0.5f)), 3, colour);
            if (index == sections.Length - 1 && WeaponReadoutRules.Thirds(flash) > 0)
                pen.FillWithin(left + from, top, width, 3, WeaponReadoutRules.Mix(colour, White, WeaponReadoutRules.Thirds(flash)));
        }
    }

    // An item that needs no count shows its use along its meter: her beam its charge, an item as its data says, as the
    // grapple beam its line running out and the X-ray its cone opening from the middle; at rest a full bar.
    private void DrawUse(ReadoutPen pen, string item, ReadoutMeterData? use, int held, int left, int top, Color colour)
    {
        const int width = WeaponReadoutRules.Column;
        Color rest = WeaponReadoutRules.Mix(colour, Black, 0.25f), lit = WeaponReadoutRules.Mix(colour, White, 0.45f), hot = WeaponReadoutRules.Mix(colour, White, 0.8f);
        if (item.Length == 0 && held >= 0)
        {
            float charge = Math.Min(1, held / 60f);
            pen.Fill(left, top, width, 3, WeaponReadoutRules.Mix(colour, Black, 0.62f));
            pen.FillWithin(left, top, (int)Math.Round(width * charge), 3, charge >= 1 ? hot : lit);
            return;
        }
        pen.Fill(left, top, width, 3, rest);
        int released = _updates - _releasedAt;
        if (item.Length == 0 && released < ChargeLight)
            pen.FillWithin(left, top, width, 3, WeaponReadoutRules.Mix(_releasedCharged ? hot : lit, rest, WeaponReadoutRules.Thirds(released / (float)ChargeLight)));
        else if (use is { } meter && held >= 0)
        {
            float share = Math.Min(1, held / (float)meter.Updates);
            if (meter.From == ReadoutMeterData.Middle)
            {
                int half = (int)Math.Round((width - 1) / 2 * share);
                pen.FillWithin(left + (width - 1) / 2 - half, top, 2 * half + 1, 3, lit);
            }
            else if (meter.From == ReadoutMeterData.Left)
            {
                pen.FillWithin(left, top, (int)Math.Round(width * share), 3, lit);
            }
            else
            {
                throw new ContentException(ReadoutLook.DataFile, $"says the meter of \"{item}\" fills from \"{meter.From}\", which is neither \"{ReadoutMeterData.Left}\" nor \"{ReadoutMeterData.Middle}\".");
            }
        }
    }
}

/// <summary>Draws a readout on the HUD: what it draws is placed from <paramref name="Corner"/> in its own pixels, each <paramref name="Scale"/> of the HUD's, every colour one the console could show.</summary>
internal readonly record struct ReadoutPen(HudDrawing On, Vector2I Corner, int Scale)
{
    /// <summary>Fills a rectangle, an edge about it.</summary>
    public void Fill(int x, int y, int width, int height, Color colour) => On.Fill(At(x, y, width, height), WeaponReadoutRules.Snap(colour), Scale);

    /// <summary>Fills a rectangle that lies within one filled before it, if it is of any size.</summary>
    public void FillWithin(int x, int y, int width, int height, Color colour)
    {
        if (width > 0)
            On.Fill(At(x, y, width, height), WeaponReadoutRules.Snap(colour));
    }

    /// <summary>The sides alone of a square <paramref name="side"/> pixels across, an edge about it and dark within.</summary>
    public void Hollow(int x, int y, int side, Color colour)
    {
        On.Fill(At(x, y, side, side), On.Edge, Scale);
        FillWithin(x, y, side, 1, colour);
        FillWithin(x, y + side - 1, side, 1, colour);
        FillWithin(x, y + 1, 1, side - 2, colour);
        FillWithin(x + side - 1, y + 1, 1, side - 2, colour);
    }

    private Rect2I At(int x, int y, int width, int height) => new(Corner + new Vector2I(x, y) * Scale, new Vector2I(width, height) * Scale);

    /// <summary>Draws a picture of <paramref name="look"/>'s that has its own edge, by its path, what lies within the edge from that corner, in a tint, with its glow map.</summary>
    public void Picture(ReadoutLook look, string path, int x, int y, Color tint) =>
        On.EdgedPicture(look.Picture(path), Corner + new Vector2I(x, y) * Scale, WeaponReadoutRules.Snap(tint), Scale, look.GlowOf(path, Scale));
}

/// <summary>
/// Her energy at the top left, in the readout's figures: a square for each tank, full or hollow, and what is left over
/// in two figures, a leading nought dimmed, flashing white to red as she is hit. Her reserves stand beside the figures
/// in amber, a square for each reserve tank filling from its bottom with what it holds, and AUTO after them while they
/// refill her energy by themselves, dimmed while they hold nothing, as the cartridge's sign is.
/// </summary>
public sealed class EnergyReadout
{
    private const int HitFlash = 20, TanksInARow = 7, PerTank = 100;

    /// <summary>Where her tanks, the row of them over the first, her figures and her reserves' first square lie on the HUD; each next square is a square and a gap on.</summary>
    public const int Left = 8, TanksY = 16, MoreTanksY = 10, FiguresY = 24, ReservesX = 25, ReservesY = 26, Pitch = 6;

    private const int Square = 5;
    private int _updates, _hitAt = -99;

    /// <summary>An update has passed, in which she was hit or not: energy lost any other way (the room's heat, a drain, a shinespark) flashes nothing.</summary>
    public void Step(bool hit)
    {
        _updates++;
        if (hit)
            _hitAt = _updates;
    }

    /// <summary>The colour of her figures now: white, or on its way from the colour of a hit back to it.</summary>
    public Color FiguresColour(ReadoutLook look)
    {
        ArgumentNullException.ThrowIfNull(look);
        int since = _updates - _hitAt;
        return since < HitFlash ? WeaponReadoutRules.Mix(Colors.White, new Color(look.Data.Hurt), WeaponReadoutRules.Thirds(Math.Max(0, 1 - since / (float)HitFlash))) : Colors.White;
    }

    /// <summary>
    /// Draws <paramref name="energy"/> of <paramref name="tanks"/> tanks' worth, and beside it <paramref name="reserve"/> of
    /// <paramref name="reserveTanks"/> reserve tanks' worth, AUTO after them where <paramref name="auto"/>, the HUD's left edge
    /// at <paramref name="left"/>.
    /// </summary>
    public void Draw(HudDrawing on, ReadoutLook look, Vector2I left, int energy, int tanks, int reserve, int reserveTanks, bool auto)
    {
        ArgumentNullException.ThrowIfNull(on);
        ArgumentNullException.ThrowIfNull(look);
        var pen = new ReadoutPen(on, left, 1);
        for (int tank = 0; tank < tanks; tank++)
        {
            int x = Left + Pitch * (tank % TanksInARow), y = tank < TanksInARow ? TanksY : MoreTanksY;
            if (tank < energy / PerTank)
                pen.Fill(x, y, Square, Square, new Color(look.Data.Tank));
            else
                pen.Hollow(x, y, Square, new Color(look.Data.EmptyTank));
        }

        int over = Math.Max(0, energy) % PerTank;
        Color figures = FiguresColour(look);
        pen.Picture(look, look.Data.Figures[over / 10], Left, FiguresY, over < 10 ? WeaponReadoutRules.Mix(figures, Colors.Black, 0.68f) : figures);
        pen.Picture(look, look.Data.Figures[over % 10], Left + Pitch, FiguresY, figures);

        // Each reserve square fills from its bottom, a row for each fifth it holds; what it does not hold is hollow, as an
        // empty tank is: its edge alone.
        Color full = new(look.Data.Reserve), hollow = new(look.Data.EmptyReserve);
        for (int square = 0; square < reserveTanks; square++)
        {
            int x = ReservesX + Pitch * square, rows = (int)Math.Ceiling(Math.Clamp(reserve - PerTank * square, 0, PerTank) / (PerTank / (float)Square));
            pen.Hollow(x, ReservesY, Square, hollow);
            if (rows > 0)
                pen.FillWithin(x, ReservesY + Square - rows, Square, rows, full);
        }

        if (reserveTanks > 0 && auto)
            pen.Picture(look, look.Data.Auto, ReservesX + Pitch * reserveTanks + 1, ReservesY, reserve > 0 ? full : hollow);
    }
}
