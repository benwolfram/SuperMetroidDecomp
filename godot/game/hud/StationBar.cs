using Engine.Content;
using Engine.Core;
using Engine.Shared;
using Engine.Ui;
using Godot;

namespace Game;

/// <summary>What a station's bar is drawn with: its data, its words' letters, large and small, its figures and its sign.</summary>
public sealed record StationBarLook(HudStationData Data, PixelFont Large, PixelFont Small, PixelFont Figures, Texture2D Sign)
{
    /// <summary>Reads what <paramref name="data"/> names.</summary>
    public static StationBarLook Read(ContentLibrary content, HudStationData data)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentNullException.ThrowIfNull(data);
        return new StationBarLook(data, PixelFont.Read(content, data.Letters), PixelFont.Read(content, data.SmallLetters), PixelFont.Read(content, data.Figures), content.LoadTexture(data.Percent));
    }

    /// <summary>The letters words are in: the large ones where both fit across the bar in them, else the small ones, so that one bar keeps to one size of letters.</summary>
    internal PixelFont LettersFor(string working, string finished) =>
        Large.WidthOf(working) <= 2 * StationBar.Half && Large.WidthOf(finished) <= 2 * StationBar.Half ? Large : Small;
}

/// <summary>
/// A station's work as the visor shows it, where the escape's countdown stands: what it does on a row of its own, and under
/// it a bar filling a whole cell at a time, its percentage just after it. Where it tells that the work is done, in place of the
/// station's message, the bar flashes, its other words stand at 100% a while, and then it powers off.
/// </summary>
public sealed partial class StationBar : Node2D
{
    /// <summary>Its half width; its bar's cells, each so wide and a gap apart; and how far down its figures, its bar and its foot lie.</summary>
    public const int Half = 52, CellWidth = 3, FiguresY = 10, BarY = 12, Foot = 18;

    private const int Across = StationBarClock.Cells * (CellWidth + 1) - 1, FiguresX = -Half + Across + 3;

    private const string TintCode = """
        shader_type canvas_item;
        varying vec4 tint;
        void vertex() { tint = COLOR; }
        void fragment() { COLOR = vec4(tint.rgb, tint.a * texture(TEXTURE, UV).a); }
        """;

    private readonly PixelText _words, _percent;
    private readonly PixelFont _figures;
    private readonly Texture2D _sign;
    private readonly string _working, _finished, _scrambled;
    private readonly Color _colour, _bright;

    /// <summary>Its clock: how far along the work is, and how far it has come on, flashed, held and powered off.</summary>
    public StationBarClock Clock { get; private set; } = new();

    /// <summary>The bar of the station whose message that its work is done is <paramref name="doneMessage"/>.</summary>
    /// <exception cref="ContentException">The HUD's data gives it no words.</exception>
    public StationBar(GameText text, StationBarLook look, string doneMessage)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(look);
        HudStationData data = look.Data;
        if (!data.Works.TryGetValue(doneMessage, out HudStationWordsData? words))
            throw new ContentException(Hud.StylesFile, $"has no words for the work of a station that says \"{doneMessage}\".");
        Name = "StationBar";
        (_working, _finished) = (text.Get(words.Working), text.Get(words.Finished));
        (_colour, _bright) = (new Color(data.Colour), new Color(data.Bright));
        (_sign, _figures) = (look.Sign, look.Figures);
        PixelFont letters = look.LettersFor(_working, _finished);
        _scrambled = new string([.. "0123456789ABCDEFXZ".Where(letters.Has)]);
        // Every letter's ink is drawn in the one colour, so a lettering whose letters are coloured takes it whole.
        var tinted = new ShaderMaterial { Shader = KeptShaders.Of(TintCode) };
        _words = new PixelText { Name = "Words", Font = letters, Modulate = _colour, Material = tinted, Position = new Vector2(-Half, 0) };
        _percent = new PixelText { Name = "Percent", Font = _figures, Modulate = _bright, Material = tinted, Position = new Vector2(FiguresX, FiguresY) };
        AddChild(_words);
        AddChild(_percent);
    }

    /// <summary>The letters its words are in: the large ones where both its words fit across it in them, else the small ones, so that one bar keeps to one size of letters.</summary>
    internal static PixelFont Letters(ContentLibrary content, HudStationData data, string working, string finished)
    {
        PixelFont large = PixelFont.Read(content, data.Letters);
        return large.WidthOf(working) <= 2 * Half && large.WidthOf(finished) <= 2 * Half ? large : PixelFont.Read(content, data.SmallLetters);
    }

    /// <summary>Where its percentage ends at 100, in <paramref name="figures"/>: the figures, a pixel, then the sign.</summary>
    internal static int FiguresEnd(PixelFont figures) => FiguresX + figures.WidthOf("100") + 1 + 5;

    /// <summary>What it covers, from its place: the middle of the top of its words.</summary>
    public static Rect2I Covers => new(-Half, 0, 2 * Half, Foot);

    /// <summary>
    /// One update has passed, its station <paramref name="done"/> so far, or at no work now; where it
    /// <paramref name="tells"/> that the work is done, it plays its finish. Its words are typed and its bar flashes where the
    /// visor <paramref name="moves"/> and <paramref name="flickers"/>.
    /// </summary>
    public void Step(float? done, bool tells, bool moves, bool flickers)
    {
        Clock = Clock.Step(done, tells);
        Write(_words, Clock.Finished ? _finished : moves ? Typed(_working, Clock.Updates - 6, 3) : _working);
        Write(_percent, Clock.Updates < StationBarClock.PowerOn + 2 ? "" : $"{Clock.Percent}");
        _flashes = flickers && Clock.Flashing;

        void Write(PixelText on, string text)
        {
            if (on.Text == text)
                return;
            on.Text = text;
            foreach (CanvasItem line in on.GetChildren().OfType<CanvasItem>())
                line.UseParentMaterial = true;
        }
    }

    private bool _flashes;

    /// <summary>Draws its bar and the sign of its percentage, its place at <paramref name="at"/>, which its words are put at too.</summary>
    public void DrawOn(HudDrawing on, Vector2I at)
    {
        ArgumentNullException.ThrowIfNull(on);
        Position = at;
        on.Fill(new Rect2I(Covers.Position + at - new Vector2I(2, 2), Covers.Size + new Vector2I(4, 4)), on.Edge);
        int shown = Clock.CellsShown, lit = Clock.CellsLit;
        for (int cell = 0; cell < shown; cell++)
        {
            var area = new Rect2I(at + new Vector2I(-Half + cell * (CellWidth + 1), BarY), new Vector2I(CellWidth, 4));
            on.Fill(area, _flashes ? Colors.White : cell == lit - 1 && !Clock.Ending ? _bright : cell < lit ? _colour : _colour.Darkened(0.8f));
            if (cell % 5 == 0)
                on.Fill(new Rect2I(area.Position + new Vector2I(0, 5), Vector2I.One), _colour.Darkened(0.6f));
        }

        if (_percent.Text.Length > 0)
            on.EdgedPicture(_sign, at + new Vector2I(FiguresX + _figures.WidthOf(_percent.Text) + 1, FiguresY + 2), _bright);
    }

    /// <summary>The words as they are typed: each letter a scrambled one a moment, then itself, left to right.</summary>
    private string Typed(string words, int updates, int apart)
    {
        var shown = new System.Text.StringBuilder(words.Length);
        for (int index = 0; index < words.Length; index++)
        {
            int at = index * apart;
            char letter = words[index];
            if (letter == ' ' || updates >= at + 4 || _scrambled.Length == 0)
                shown.Append(letter);
            else if (updates < at)
                shown.Append(' ');
            else
                shown.Append(_scrambled[(int)((uint)(index * 374761393 + updates / 2 * 668265263) % (uint)_scrambled.Length)]);
        }

        return shown.ToString();
    }
}

/// <summary>The clock of a station's bar (<see cref="StationBar"/>), one step an update of play: how far along the work is, and how far the bar has come on, flashed, held and powered off.</summary>
public readonly record struct StationBarClock
{
    /// <summary>The cells of its bar.</summary>
    public const int Cells = 18;

    /// <summary>Updates it takes to power on, the bar's cells appearing from the last of them; the flash as it is done; the hold after; the power off.</summary>
    public const int PowerOn = 12, Flash = 4, Hold = 150, Off = 6;

    /// <summary>A clock not yet stepped.</summary>
    public StationBarClock()
    {
    }

    /// <summary>Updates it has been stepped.</summary>
    public int Updates { get; init; }

    /// <summary>How far along the work is, from nought to one.</summary>
    public float Done { get; init; }

    /// <summary>Updates since it began to tell that the work is done, or -1 before.</summary>
    public int DoneSince { get; init; } = -1;

    /// <summary>Updates since it began to power off, or -1 before.</summary>
    public int OffSince { get; init; } = -1;

    /// <summary>
    /// One update on: the station is <paramref name="done"/> so far, 1 as it finishes, or none at no work now. Where the bar
    /// <paramref name="tells"/> that the work is done it flashes and holds before it powers off; else it powers off as the work is gone.
    /// </summary>
    public StationBarClock Step(float? done, bool tells)
    {
        StationBarClock next = this with { Updates = Updates + 1 };
        if (OffSince >= 0)
            return next with { OffSince = OffSince + 1 };
        if (DoneSince >= 0)
            return DoneSince + 1 >= Flash + Hold ? next with { DoneSince = DoneSince + 1, OffSince = 0 } : next with { DoneSince = DoneSince + 1 };
        if (done is not { } going)
            return next with { OffSince = 0 };
        return going >= 1 && tells ? next with { Done = 1, DoneSince = 0 } : next with { Done = going };
    }

    /// <summary>Whether it tells that its work is done, or powers off: work that begins now has a new bar in its place.</summary>
    public bool Ending => DoneSince >= 0 || OffSince >= 0;

    /// <summary>Whether its bar flashes, as the work is done.</summary>
    public bool Flashing => DoneSince is >= 0 and < Flash;

    /// <summary>Whether it says the work is done, after the flash.</summary>
    public bool Finished => DoneSince >= Flash;

    /// <summary>Whether it has powered off, and is gone.</summary>
    public bool Gone => OffSince >= Off;

    /// <summary>The percentage it shows: of whole cells done.</summary>
    public int Percent => CellsLit * 100 / Cells;

    /// <summary>The cells of the bar shown, three more each update from powering on, and those lit.</summary>
    public int CellsShown => Math.Clamp((Updates - PowerOn) * 3, 0, Cells);

    /// <inheritdoc cref="CellsShown"/>
    public int CellsLit => (int)(Done * Cells);
}
