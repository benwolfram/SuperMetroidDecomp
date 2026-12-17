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
        Large.WidthOf(working) <= 2 * Data.Bar.Half && Large.WidthOf(finished) <= 2 * Data.Bar.Half ? Large : Small;
}

/// <summary>
/// A station's work as the visor shows it, where the escape's countdown stands: what it does on a row of its own, and under
/// it a bar filling a whole cell at a time, its percentage just after it. Where it tells that the work is done, in place of the
/// station's message, the bar flashes, its other words stand at 100% a while, and then it powers off.
/// </summary>
public sealed partial class StationBar : Node2D
{
    /// <summary>Where its percentage begins, from its middle: three pixels past its bar's last cell.</summary>
    private static int FiguresX(HudStationBarData bar) => -bar.Half + bar.Cells * (bar.CellWidth + 1) - 1 + 3;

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
    private readonly HudStationBarData _bar;

    /// <summary>Its clock: how far along the work is, and how far it has come on, flashed, held and powered off.</summary>
    public StationBarClock Clock { get; private set; }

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
        (_bar, Clock) = (data.Bar, new StationBarClock(data.Bar));
        (_working, _finished) = (text.Get(words.Working), text.Get(words.Finished));
        (_colour, _bright) = (new Color(data.Colour), new Color(data.Bright));
        (_sign, _figures) = (look.Sign, look.Figures);
        PixelFont letters = look.LettersFor(_working, _finished);
        _scrambled = new string([.. "0123456789ABCDEFXZ".Where(letters.Has)]);
        // Every letter's ink is drawn in the one colour, so a lettering whose letters are coloured takes it whole.
        var tinted = new ShaderMaterial { Shader = KeptShaders.Of(TintCode) };
        _words = new PixelText { Name = "Words", Font = letters, Modulate = _colour, Material = tinted, Position = new Vector2(-_bar.Half, 0) };
        _percent = new PixelText { Name = "Percent", Font = _figures, Modulate = _bright, Material = tinted, Position = new Vector2(FiguresX(_bar), _bar.FiguresY) };
        AddChild(_words);
        AddChild(_percent);
    }

    /// <summary>Where the percentage of <paramref name="bar"/> ends at 100, in <paramref name="figures"/>: the figures, a pixel, then the sign.</summary>
    internal static int FiguresEnd(HudStationBarData bar, PixelFont figures) => FiguresX(bar) + figures.WidthOf("100") + 1 + 5;

    /// <summary>What it covers, from its place: the middle of the top of its words.</summary>
    public Rect2I Covers => new(-_bar.Half, 0, 2 * _bar.Half, _bar.Foot);

    /// <summary>
    /// One update has passed, its station <paramref name="done"/> so far, or at no work now; where it
    /// <paramref name="tells"/> that the work is done, it plays its finish. Its words are typed and its bar flashes where the
    /// visor <paramref name="moves"/>.
    /// </summary>
    public void Step(float? done, bool tells, bool moves)
    {
        Clock = Clock.Step(done, tells, moves);
        Write(_words, Clock.Finished ? _finished : moves ? Typed(_working, Clock.Updates - 6, 3) : _working);
        Write(_percent, moves && Clock.Updates < _bar.PowerOn + 2 ? "" : $"{Clock.Percent}");
        _flashes = moves && Clock.Flashing;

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
            var area = new Rect2I(at + new Vector2I(-_bar.Half + cell * (_bar.CellWidth + 1), _bar.BarY), new Vector2I(_bar.CellWidth, _bar.CellHeight));
            on.Fill(area, _flashes ? Colors.White : cell == lit - 1 && !Clock.Ending ? _bright : cell < lit ? _colour : _colour.Darkened(0.8f));
            if (cell % 5 == 0)
                on.Fill(new Rect2I(area.Position + new Vector2I(0, 5), Vector2I.One), _colour.Darkened(0.6f));
        }

        if (_percent.Text.Length > 0)
            on.EdgedPicture(_sign, at + new Vector2I(FiguresX(_bar) + _figures.WidthOf(_percent.Text) + 1, _bar.FiguresY + 2), _bright);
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
    /// <summary>The bar's cells and timing (<see cref="HudStationBarData"/>).</summary>
    private readonly HudStationBarData _bar;

    /// <summary>A clock not yet stepped, of a bar of <paramref name="bar"/>'s cells and timing.</summary>
    public StationBarClock(HudStationBarData bar)
    {
        ArgumentNullException.ThrowIfNull(bar);
        _bar = bar;
    }

    /// <summary>Updates it has been stepped.</summary>
    public int Updates { get; init; }

    /// <summary>How far along the work is, from nought to one.</summary>
    public float Done { get; init; }

    /// <summary>Updates since it began to tell that the work is done, or -1 before.</summary>
    public int DoneSince { get; init; } = -1;

    /// <summary>Updates since it began to power off, or -1 before.</summary>
    public int OffSince { get; init; } = -1;

    /// <summary>Whether it moves: it comes on cell by cell and powers off, unless the player asked for less motion, when it is whole at once and gone as it ends.</summary>
    public bool Moves { get; init; } = true;

    /// <summary>
    /// One update on: the station is <paramref name="done"/> so far, 1 as it finishes, or none at no work now; the bar
    /// <paramref name="moves"/> or not. Where the bar <paramref name="tells"/> that the work is done it flashes and holds
    /// before it powers off; else it powers off as the work is done, the station's own message telling of it (#5151).
    /// </summary>
    public StationBarClock Step(float? done, bool tells, bool moves)
    {
        StationBarClock next = this with { Updates = Updates + 1, Moves = moves };
        if (OffSince >= 0)
            return next with { OffSince = OffSince + 1 };
        if (DoneSince >= 0)
            return DoneSince + 1 >= _bar.Flash + _bar.Hold ? next with { DoneSince = DoneSince + 1, OffSince = 0 } : next with { DoneSince = DoneSince + 1 };
        if (done is not { } going)
            return next with { OffSince = 0 };
        if (going < 1)
            return next with { Done = going };
        return tells ? next with { Done = 1, DoneSince = 0 } : next with { Done = 1, OffSince = 0 };
    }

    /// <summary>Whether it tells that its work is done, or powers off: work that begins now has a new bar in its place.</summary>
    public bool Ending => DoneSince >= 0 || OffSince >= 0;

    /// <summary>Whether its bar flashes, as the work is done.</summary>
    public bool Flashing => DoneSince >= 0 && DoneSince < _bar.Flash;

    /// <summary>Whether it says the work is done, after the flash.</summary>
    public bool Finished => DoneSince >= _bar.Flash;

    /// <summary>Whether it has powered off, and is gone: at once where it does not move.</summary>
    public bool Gone => OffSince >= (Moves ? _bar.Off : 0);

    /// <summary>The percentage it shows: of whole cells done.</summary>
    public int Percent => CellsLit * 100 / _bar.Cells;

    /// <summary>The cells of the bar shown, three more each update from powering on, or all of them where it does not move; and those lit.</summary>
    public int CellsShown => Moves ? Math.Clamp((Updates - _bar.PowerOn) * 3, 0, _bar.Cells) : _bar.Cells;

    /// <inheritdoc cref="CellsShown"/>
    public int CellsLit => (int)(Done * _bar.Cells);
}
