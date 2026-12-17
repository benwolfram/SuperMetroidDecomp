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

    /// <summary>How tall the column is, from the glyph's top to the dots' bottom.</summary>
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

/// <summary>
/// A small picture drawn a pixel at a time and shown <see cref="Scale"/> times its size, each of its pixels a square of
/// the screen's. Its dark edge is the HUD light's, as the rest of the HUD's is.
/// </summary>
public sealed class PixelSheet
{
    private readonly Color?[] _pixels;
    private readonly byte[] _bytes;
    private readonly Image _image;

    /// <summary>A sheet <paramref name="width"/> by <paramref name="height"/>, clear, shown <paramref name="scale"/> times its size.</summary>
    public PixelSheet(int width, int height, int scale = 1)
    {
        (Width, Height, Scale) = (width, height, scale);
        _pixels = new Color?[width * height];
        _bytes = new byte[width * height * scale * scale * 4];
        _image = Image.CreateEmpty(width * scale, height * scale, false, Image.Format.Rgba8);
        Texture = ImageTexture.CreateFromImage(_image);
    }

    public int Width { get; }

    public int Height { get; }

    /// <summary>How many screen pixels each way each of its pixels is shown as.</summary>
    public int Scale { get; }

    /// <summary>The picture, as it stood when last shown.</summary>
    public ImageTexture Texture { get; }

    /// <summary>The colour drawn at a pixel; null where nothing is.</summary>
    public Color? At(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height ? _pixels[y * Width + x] : null;

    public void Clear() => Array.Clear(_pixels);

    /// <summary>Fills a rectangle, as the console's colours have it; what falls off the sheet is lost.</summary>
    public void Fill(int x, int y, int width, int height, Color colour)
    {
        Color snapped = WeaponReadoutRules.Snap(colour);
        for (int row = Math.Max(0, y); row < Math.Min(Height, y + height); row++)
        {
            for (int column = Math.Max(0, x); column < Math.Min(Width, x + width); column++)
                _pixels[row * Width + column] = snapped;
        }
    }

    /// <summary>Draws rows of characters, each in the colour <paramref name="tones"/> gives it; a character it gives none is clear.</summary>
    public void Rows(IReadOnlyList<string> rows, int x, int y, Func<char, Color?> tones)
    {
        for (int row = 0; row < rows.Count; row++)
        {
            for (int column = 0; column < rows[row].Length; column++)
            {
                if (tones(rows[row][column]) is { } colour)
                    Fill(x + column, y + row, 1, 1, colour);
            }
        }
    }

    /// <summary>Shows what is drawn, with a solid dark pixel about it wherever nothing is drawn beside or across from it.</summary>
    public ImageTexture Show()
    {
        Texture.Update(Picture());
        return Texture;
    }

    /// <summary>The picture of what is drawn, at its shown size.</summary>
    public Image Picture()
    {
        Array.Clear(_bytes);
        int width = Width * Scale, height = Height * Scale;
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int at = (y * width + x) * 4;
                if (Shown(x, y) is { } colour)
                {
                    (_bytes[at], _bytes[at + 1], _bytes[at + 2], _bytes[at + 3]) = ((byte)colour.R8, (byte)colour.G8, (byte)colour.B8, 255);
                }
            }
        }
        _image.SetData(width, height, false, Image.Format.Rgba8, _bytes);
        return _image;
    }

    // The colour at a screen pixel of the shown picture.
    private Color? Shown(int x, int y) => x < 0 || y < 0 ? null : At(x / Scale, y / Scale);
}

/// <summary>What the weapon readout reads from play each update.</summary>
/// <param name="Selected">What she has selected: an item, or "" for her beam.</param>
/// <param name="Ring">What Select steps through: "" for her beam, then each item she has, in order.</param>
/// <param name="Ammo">For each item with a count she has, its count and how many she can carry.</param>
/// <param name="Beam">Which of her beams colours the beam's glyph: "power", "ice", "wave", "spazer" or "plasma".</param>
/// <param name="Firings">How many times a weapon has fired, and the last that did.</param>
/// <param name="Charge">How far her beam is charged, nought to one; below nought while it is not charging.</param>
/// <param name="GrappleOut">Whether her grapple beam is out.</param>
/// <param name="XrayOpen">Whether her X-ray scope is open.</param>
public readonly record struct ReadoutInput(
    string Selected, IReadOnlyList<string> Ring, IReadOnlyDictionary<string, (int Amount, int Capacity)> Ammo, string Beam,
    (int Count, string Last) Firings, float Charge, bool GrappleOut, bool XrayOpen);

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
/// From the top: the item's glyph, its count (or ∞ for one that needs none), a meter, and a dot for each thing Select
/// steps through, the one selected lit. It reads play each update (<see cref="Step"/>) and draws itself on a sheet
/// (<see cref="Paint"/>); it changes nothing of play.
/// </summary>
/// <remarks>
/// It answers what happens: a count climbs to a new one as a station counts, a shot kicks the count down a pixel, a
/// count reaching nought flashes white to red and shakes, and the last shot's nought shows for a while before the beam
/// does. Her beam's meter is its charge, the grapple beam's runs out along its meter, the X-ray's opens from the middle.
/// Every colour is one the console could show, every move a whole pixel, and every fade a step of a third.
/// </remarks>
public sealed class WeaponReadout
{
    /// <summary>How far the sheet reaches past the column each way, for the light's edge, the shake and the kick.</summary>
    public const int Margin = 4;

    /// <summary>A readout shown <paramref name="scale"/> screen pixels each way for each of its pixels (<see cref="Game.Settings.PlayerSettings.Weapon"/>).</summary>
    public WeaponReadout(int scale = 1) =>
        Sheet = new PixelSheet(WeaponReadoutRules.Column + 2 * Margin, WeaponReadoutRules.Height + 2 * Margin, scale);

    /// <summary>How many screen pixels each way each of its pixels is shown as.</summary>
    public int Scale => Sheet.Scale;

    /// <summary>How many updates a count that has just reached nought shows before the beam's readout does.</summary>
    public const int PutAwayUpdates = 30;

    private const int ChargeLight = 10, GlyphLit = 3, KickUpdates = 5, PickupFlash = 50, EmptyFlash = 24, ReleaseLight = 8;
    private static readonly int[] Shake = [0, 2, -2, 2, -1, 1, -1, 0];

    private static readonly Color White = Colors.White, Black = Colors.Black;
    private static readonly Color Low = Color.FromHtml("#ffb500"), Empty = Color.FromHtml("#ff4a3a");
    private static readonly Color Dot = Color.FromHtml("#4a4e5c"), DeadDot = Color.FromHtml("#8a3a34");

    /// <summary>Each item's colour, by the name Select knows it by; "" is her beam.</summary>
    public static readonly IReadOnlyDictionary<string, Color> ItemColours = new Dictionary<string, Color>(StringComparer.Ordinal)
    {
        [""] = Color.FromHtml("#cfe9ff"),
        [Amounts.Missiles] = Color.FromHtml("#ff5c6c"),
        [Amounts.SuperMissiles] = Color.FromHtml("#5fdc4c"),
        [Amounts.PowerBombs] = Color.FromHtml("#ffc83a"),
        [Equipment.GrappleBeam] = Color.FromHtml("#58c4ff"),
        [Equipment.XrayScope] = Color.FromHtml("#c49cff"),
    };

    /// <summary>The weapon each item fires, whose shots kick its count: "" is her beam.</summary>
    private static readonly IReadOnlyDictionary<string, string> WeaponOf = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [""] = Arsenal.Beam,
        [Amounts.Missiles] = Arsenal.Missile,
        [Amounts.SuperMissiles] = Arsenal.SuperMissile,
        [Amounts.PowerBombs] = Arsenal.PowerBomb,
    };

    /// <summary>The colour of her beam's glyph's core, by the beam she carries.</summary>
    public static readonly IReadOnlyDictionary<string, Color> BeamColours = new Dictionary<string, Color>(StringComparer.Ordinal)
    {
        ["power"] = Color.FromHtml("#ffe9a8"),
        ["ice"] = Color.FromHtml("#7fe6ff"),
        ["wave"] = Color.FromHtml("#e08cff"),
        ["spazer"] = Color.FromHtml("#fff06a"),
        ["plasma"] = Color.FromHtml("#7dffb0"),
    };

    /// <summary>
    /// Each glyph, 11 by 10, standing on its bottom row: '#' is the item's colour, '+' lighter, '-' shaded, 'o' dark,
    /// '*' hot.
    /// </summary>
    public static readonly IReadOnlyDictionary<string, string[]> Glyphs = new Dictionary<string, string[]>(StringComparer.Ordinal)
    {
        [""] = ["...........", "...........", "...........", "....###....", "...#+++#...", "..#++*++#..", "..#+++++#..", "..#++--+#..", "...#---#...", "....###...."],
        [Amounts.Missiles] = [".....#.....", "....+#-....", "....+#-....", "...++#--...", "...ooooo...", "...+##--...", "..#+##--#..", ".##+##--##.", "##.+##--.##", "#..ooooo..#"],
        [Amounts.SuperMissiles] = ["....###....", "...+###-...", "...+###-...", "...ooooo...", "...+###-...", "...ooooo...", "..#+###-#..", ".##+###-##.", "##.+###-.##", "#..ooooo..#"],
        [Amounts.PowerBombs] = ["...........", "...#####...", "..#++*++#..", ".#+++++++#.", ".#+++++++#.", ".ooooooooo.", ".#-------#.", ".#-------#.", "..#-----#..", "...#####..."],
        [Equipment.GrappleBeam] = [".##.....##.", ".#+.....-#.", ".#+.....-#.", ".##.....##.", "..##...##..", "...##o##...", "....#o#....", "....+#-....", "....+#-....", "....+#-...."],
        [Equipment.XrayScope] = ["...........", "...........", "...........", "...#####...", ".##.....##.", "#...ooo...#", "#..o***o..#", "#...ooo...#", ".##.....##.", "...#####..."],
    };

    /// <summary>The figures, 5 by 7 a row each, with two-pixel uprights.</summary>
    public static readonly string[][] Figures =
    [
        [".###.", "##.##", "##.##", "##.##", "##.##", "##.##", ".###."],
        [".##..", "###..", ".##..", ".##..", ".##..", ".##..", "####."],
        [".###.", "##.##", "...##", "..##.", ".##..", "##...", "#####"],
        ["####.", "...##", "...##", ".###.", "...##", "...##", "####."],
        ["##.##", "##.##", "##.##", "#####", "...##", "...##", "...##"],
        ["#####", "##...", "####.", "...##", "...##", "##.##", ".###."],
        [".###.", "##...", "##...", "####.", "##.##", "##.##", ".###."],
        ["#####", "...##", "...##", "..##.", "..##.", ".##..", ".##.."],
        [".###.", "##.##", "##.##", ".###.", "##.##", "##.##", ".###."],
        [".###.", "##.##", "##.##", ".####", "...##", "...##", ".###."],
    ];

    /// <summary>∞, 11 by 5, for an item that needs no count, standing on the figures' bottom row.</summary>
    public static readonly string[] Unlimited = [".###...###.", "##..#.#..##", "##...#...##", "##..#.#..##", ".###...###."];

    /// <summary>The sheet it draws on: the column, with <see cref="Margin"/> about it.</summary>
    public PixelSheet Sheet { get; }

    private int _updates;
    private ReadoutInput? _last;
    private string _shown = "";
    private int _selectedAt = -99, _firedAt = -99, _releasedAt = -99, _grappleAt = -1, _xrayAt = -1;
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
            if (WeaponOf.GetValueOrDefault(_shown) == input.Firings.Last)
                _firedAt = _updates;
            if (input.Firings.Last == Arsenal.Beam)
                (_releasedAt, _releasedCharged) = (_updates, last.Charge >= 1);
        }
        _grappleAt = input.GrappleOut ? _grappleAt < 0 ? _updates : _grappleAt : -1;
        _xrayAt = input.XrayOpen ? _xrayAt < 0 ? _updates : _xrayAt : -1;
        _last = input;
        return cues;

        int ShownCountBefore(string item, int amount) =>
            _climbs.TryGetValue(item, out var climb) ? WeaponReadoutRules.Climbing(climb.From, Math.Max(0, amount), _updates - 1 - climb.At) : Math.Max(0, amount);
    }

    /// <summary>Draws the column on its sheet, as it stands after the last update read, and shows it.</summary>
    public ImageTexture Paint()
    {
        PixelSheet sheet = Sheet;
        sheet.Clear();
        if (_last is not { } input)
            return sheet.Show();
        int left = Margin, bottom = Margin + WeaponReadoutRules.Height;
        string item = _shown;
        Color colour = ItemColours.GetValueOrDefault(item, White);
        bool counted = input.Ammo.TryGetValue(item, out var ammo);

        // The dots: one for each thing Select steps through, the shown one lit, an item with none left hollow.
        int dotsFrom = left + WeaponReadoutRules.DotsFrom(input.Ring.Count);
        for (int index = 0; index < input.Ring.Count; index++)
        {
            string each = input.Ring[index];
            int x = dotsFrom + index * 3;
            if (each == item)
                sheet.Fill(x, bottom - 2, 2, 2, ItemColours.GetValueOrDefault(each, White));
            else if (input.Ammo.TryGetValue(each, out var other) && other.Amount <= 0)
            {
                sheet.Fill(x, bottom - 2, 2, 1, DeadDot);
                sheet.Fill(x, bottom - 1, 1, 1, DeadDot);
            }
            else
                sheet.Fill(x, bottom - 2, 2, 2, Dot);
        }

        // A count reaching nought flashes white to red and shakes; the dots keep still.
        int sinceEmptied = _emptied.Item == item ? _updates - _emptied.At : 99;
        int shake = sinceEmptied < Shake.Length ? Shake[sinceEmptied] : 0;
        int kick = _updates - _firedAt < KickUpdates ? 1 : 0;
        left += shake;
        int meterTop = bottom - 8, valueTop = bottom - 17, glyphBottom = valueTop - 4;
        int held = item switch
        {
            "" => input.Charge >= 0 ? (int)Math.Round(input.Charge * 60) : -1,
            Equipment.GrappleBeam => _grappleAt < 0 ? -1 : _updates - _grappleAt,
            Equipment.XrayScope => _xrayAt < 0 ? -1 : _updates - _xrayAt,
            _ => -1,
        };
        bool charged = item == "" && input.Charge >= 1;

        if (counted)
        {
            int amount = Math.Max(0, ammo.Amount), shown = ShownCount(item);
            WeaponReadoutRules.Level level = WeaponReadoutRules.LevelOf(amount, ammo.Capacity);
            Color figures = level switch { WeaponReadoutRules.Level.Low => Low, WeaponReadoutRules.Level.Empty => Empty, _ => White };
            Color meter = level switch { WeaponReadoutRules.Level.Low => Low, WeaponReadoutRules.Level.Empty => Empty, _ => colour };
            if (sinceEmptied < EmptyFlash)
                figures = WeaponReadoutRules.Mix(White, Empty, WeaponReadoutRules.Thirds(Math.Clamp((sinceEmptied - 3) / 18f, 0, 1)));
            PaintCount(sheet, shown, ammo.Capacity, left, valueTop + kick, figures);
            PaintMeter(sheet, item, shown, ammo.Capacity, left, meterTop, meter);
        }
        else
        {
            bool lit = held >= 0 || _updates - _releasedAt < ReleaseLight;
            sheet.Rows(Unlimited, left + 3, valueTop + 2 + kick, c => c == '#' ? WeaponReadoutRules.Mix(colour, White, lit ? 0.7f : 0.35f) : null);
            PaintUse(sheet, item, held, left, meterTop, colour);
        }

        bool glyphLit = _updates - _selectedAt < GlyphLit || (held >= 0 && (item != "" || charged));
        PaintGlyph(sheet, item, input.Beam, left + 3, glyphBottom + 1, glyphLit);
        return sheet.Show();
    }

    private static void PaintGlyph(PixelSheet sheet, string item, string beam, int x, int bottom, bool lit)
    {
        if (!Glyphs.TryGetValue(item, out string[]? rows))
            return;
        Color body = ItemColours.GetValueOrDefault(item, White);
        if (lit)
            body = WeaponReadoutRules.Mix(body, White, 0.55f);
        Color light = WeaponReadoutRules.Mix(body, White, 0.5f), hot = WeaponReadoutRules.Mix(body, White, 0.85f);
        if (item == "" && BeamColours.TryGetValue(beam, out Color core))
            (light, hot) = (core, WeaponReadoutRules.Mix(core, White, 0.6f));
        Color shade = WeaponReadoutRules.Mix(body, Black, 0.45f), dark = WeaponReadoutRules.Mix(body, Black, 0.72f);
        sheet.Rows(rows, x, bottom - rows.Length, c => c switch { '#' => body, '+' => light, '-' => shade, 'o' => dark, '*' => hot, _ => null });
    }

    private static void PaintCount(PixelSheet sheet, int shown, int capacity, int left, int top, Color colour)
    {
        shown = Math.Min(shown, WeaponReadoutRules.MostShown);
        string figures = shown.ToString(System.Globalization.CultureInfo.InvariantCulture);
        int slots = WeaponReadoutRules.Slots(shown, capacity), from = left + WeaponReadoutRules.FiguresFrom(slots);
        Color dim = shown == 0 ? colour : WeaponReadoutRules.Mix(colour, Black, 0.68f);
        for (int slot = 0; slot < slots; slot++)
        {
            int pad = slots - figures.Length;
            int figure = slot < pad ? 0 : figures[slot - pad] - '0';
            sheet.Rows(Figures[figure], from + slot * WeaponReadoutRules.FigurePitch, top, c => c == '#' ? slot < pad ? dim : colour : null);
        }
    }

    private void PaintMeter(PixelSheet sheet, string item, int shown, int capacity, int left, int top, Color colour)
    {
        Color track = WeaponReadoutRules.Mix(colour, Black, 0.72f);
        int per = WeaponReadoutRules.PerSection(capacity);
        (int From, int Width)[] sections = WeaponReadoutRules.Sections(capacity);
        float flash = _picked.Item == item ? Math.Max(0, 1 - (_updates - _picked.At) / (float)PickupFlash) : 0;
        for (int index = 0; index < sections.Length; index++)
        {
            (int from, int width) = sections[index];
            float full = Math.Clamp((shown - index * per) / (float)per, 0, 1);
            sheet.Fill(left + from, top, width, 3, track);
            if (full > 0)
                sheet.Fill(left + from, top, Math.Max(1, (int)Math.Floor(width * full + 0.5f)), 3, colour);
            if (index == sections.Length - 1 && WeaponReadoutRules.Thirds(flash) > 0)
                sheet.Fill(left + from, top, width, 3, WeaponReadoutRules.Mix(colour, White, WeaponReadoutRules.Thirds(flash)));
        }
    }

    // An item that needs no count shows its use along its meter: her beam its charge, the grapple beam its line running
    // out, the X-ray its cone opening from the middle; at rest a full bar.
    private void PaintUse(PixelSheet sheet, string item, int held, int left, int top, Color colour)
    {
        const int width = WeaponReadoutRules.Column;
        Color rest = WeaponReadoutRules.Mix(colour, Black, 0.25f), lit = WeaponReadoutRules.Mix(colour, White, 0.45f), hot = WeaponReadoutRules.Mix(colour, White, 0.8f);
        if (item == "" && held >= 0)
        {
            float charge = Math.Min(1, held / 60f);
            sheet.Fill(left, top, width, 3, WeaponReadoutRules.Mix(colour, Black, 0.62f));
            sheet.Fill(left, top, (int)Math.Round(width * charge), 3, charge >= 1 ? hot : lit);
            return;
        }
        sheet.Fill(left, top, width, 3, rest);
        int released = _updates - _releasedAt;
        if (item == "" && released < ChargeLight)
            sheet.Fill(left, top, width, 3, WeaponReadoutRules.Mix(_releasedCharged ? hot : lit, rest, WeaponReadoutRules.Thirds(released / (float)ChargeLight)));
        else if (item == Equipment.GrappleBeam && held >= 0)
            sheet.Fill(left, top, (int)Math.Round(width * Math.Min(1, held / 10f)), 3, lit);
        else if (item == Equipment.XrayScope && held >= 0)
        {
            int half = (int)Math.Round((width - 1) / 2 * Math.Min(1, held / 16f));
            sheet.Fill(left + (width - 1) / 2 - half, top, 2 * half + 1, 3, lit);
        }
    }
}

/// <summary>
/// Her energy at the top left, in the readout's figures: a square for each tank, full or hollow, and what is left over
/// in two figures, a leading nought dimmed, flashing white to red as she is hit. Her reserves stand beside the figures
/// in amber, a square for each reserve tank filling from its bottom with what it holds, and AUTO after them while they
/// refill her energy by themselves, dimmed while they hold nothing, as the cartridge's sign is.
/// </summary>
public sealed class EnergyReadout
{
    /// <summary>Where the sheet's corner lies on the HUD, and how big it is: tanks from (8, 10), figures at (8, 24).</summary>
    public static readonly Vector2I Corner = new(4, 6);

    private const int HitFlash = 20, TanksInARow = 7;
    private static readonly Color Tank = Color.FromHtml("#f070b0"), Hollow = Color.FromHtml("#5a2a44"), Red = Color.FromHtml("#ff4a3a");
    private static readonly Color Reserve = Color.FromHtml("#ffb500"), ReserveHollow = Color.FromHtml("#5a4010");

    /// <summary>Where the reserves' first square lies on the HUD, after the figures; each next is a square and a gap on.</summary>
    public const int ReservesFrom = 25;

    /// <summary>The most reserve tanks there are, and so the most squares drawn.</summary>
    public const int MostReserves = 4;

    /// <summary>AUTO, in letters three by five.</summary>
    public static readonly string[] Auto = [".#..#.#.###.###", "#.#.#.#..#..#.#", "###.#.#..#..#.#", "#.#.#.#..#..#.#", "#.#.###..#..###"];

    public PixelSheet Sheet { get; } = new(74, 30);

    private int _updates, _hitAt = -99;

    /// <summary>
    /// Draws <paramref name="energy"/> of <paramref name="tanks"/> tanks' worth (each a hundred) and shows it; where
    /// <paramref name="stepped"/>, as a new update, which a hit on it flashes (<paramref name="hit"/>): energy lost any
    /// other way (the room's heat, a drain, a shinespark) does not. Beside it go <paramref name="reserve"/> of
    /// <paramref name="reserveTanks"/> reserve tanks' worth, AUTO after them where <paramref name="auto"/>.
    /// </summary>
    public ImageTexture Paint(int energy, int tanks, bool stepped = true, bool hit = false, int reserve = 0, int reserveTanks = 0, bool auto = false)
    {
        if (stepped)
        {
            _updates++;
            if (hit)
                _hitAt = _updates;
        }
        PixelSheet sheet = Sheet;
        sheet.Clear();
        int since = _updates - _hitAt;
        Color figures = since < HitFlash ? WeaponReadoutRules.Mix(Colors.White, Red, WeaponReadoutRules.Thirds(Math.Max(0, 1 - since / (float)HitFlash))) : Colors.White;
        for (int tank = 0; tank < tanks; tank++)
        {
            int x = 8 + 6 * (tank % TanksInARow) - Corner.X, y = (tank < TanksInARow ? 16 : 10) - Corner.Y;
            if (tank < energy / 100)
                sheet.Fill(x, y, 5, 5, Tank);
            else
                Edge(sheet, x, y, Hollow);
        }
        int left = Math.Max(0, energy) % 100;
        for (int place = 0; place < 2; place++)
        {
            int figure = place == 0 ? left / 10 : left % 10;
            Color colour = place == 0 && left < 10 ? WeaponReadoutRules.Mix(figures, Colors.Black, 0.68f) : figures;
            sheet.Rows(WeaponReadout.Figures[figure], 8 + 6 * place - Corner.X, 24 - Corner.Y, c => c == '#' ? colour : null);
        }

        // Each reserve square stands on the figures' bottom row and fills from its bottom, a row for each fifth it holds.
        int shown = Math.Min(reserveTanks, MostReserves), bottom = 30 - Corner.Y;
        for (int square = 0; square < shown; square++)
        {
            int x = ReservesFrom + 6 * square - Corner.X, y = bottom - 5;
            int rows = (int)Math.Ceiling(Math.Clamp(reserve - 100 * square, 0, 100) / 20f);
            // What it does not hold is hollow, as an empty tank is: its edge alone.
            Edge(sheet, x, y, ReserveHollow);
            sheet.Fill(x, y + 5 - rows, 5, rows, Reserve);
        }
        if (shown > 0 && auto)
            sheet.Rows(Auto, ReservesFrom + 6 * shown + 1 - Corner.X, bottom - 5, c => c == '#' ? reserve > 0 ? Reserve : ReserveHollow : null);
        return sheet.Show();
    }

    /// <summary>The edge of a square five by five at (<paramref name="x"/>, <paramref name="y"/>): a tank that holds nothing.</summary>
    private static void Edge(PixelSheet sheet, int x, int y, Color colour)
    {
        sheet.Fill(x, y, 5, 1, colour);
        sheet.Fill(x, y + 4, 5, 1, colour);
        sheet.Fill(x, y + 1, 1, 3, colour);
        sheet.Fill(x + 4, y + 1, 1, 3, colour);
    }
}

/// <summary>
/// The weapon readout's own sounds, made as the console's sound chip would play them: short square-wave tones that die
/// away. Each is a list of tones, each its pitch, when it starts and how long it lasts, in seconds.
/// </summary>
public static class ReadoutSounds
{
    private const int Rate = 32000;

    /// <summary>A step of a count climbing: a soft high tick.</summary>
    public static AudioStreamWav Tick() => Tones(0.1f, (2349, 0, 0.012f));

    /// <summary>A count reaching nought: a note and the note an octave under it.</summary>
    public static AudioStreamWav Emptied() => Tones(0.24f, (988, 0, 0.07f), (494, 0.08f, 0.2f));

    /// <summary>The tones given, each falling away from <paramref name="loudness"/> to nothing as it ends.</summary>
    public static AudioStreamWav Tones(float loudness, params (float Pitch, float Start, float Lasts)[] tones)
    {
        int length = (int)Math.Ceiling(tones.Max(tone => tone.Start + tone.Lasts) * Rate);
        var mixed = new float[length];
        foreach ((float pitch, float start, float lasts) in tones)
        {
            int from = (int)(start * Rate), samples = (int)(lasts * Rate);
            for (int sample = 0; sample < samples && from + sample < length; sample++)
            {
                float seconds = sample / (float)Rate;
                float wave = seconds * pitch % 1 < 0.5f ? 1 : -1;
                mixed[from + sample] += wave * loudness * MathF.Pow(0.0008f / 0.06f, seconds / lasts);
            }
        }
        var bytes = new byte[length * 2];
        for (int sample = 0; sample < length; sample++)
            BitConverter.TryWriteBytes(bytes.AsSpan(sample * 2), (short)Math.Clamp(mixed[sample] * short.MaxValue, short.MinValue, short.MaxValue));
        return new AudioStreamWav { Format = AudioStreamWav.FormatEnum.Format16Bits, MixRate = Rate, Stereo = false, Data = bytes };
    }
}
