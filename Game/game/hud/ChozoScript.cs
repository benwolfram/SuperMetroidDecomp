using System.Text;
using Godot;

namespace Game;

/// <summary>
/// An item's words on the band as they are first read, with MODERN BANNERS' CHOZO: in the Chozo's script, each letter its
/// own glyph, which then decodes into the player's letters. A caret reads the title's lines one after another, and a wave
/// sweeps the description from left to right, each line a little after the one above. Its clock is the band's, in updates,
/// and draws nothing of the game's own randomness.
/// </summary>
public sealed class ChozoScript
{
    /// <summary>Where the Chozo glyphs are drawn from: a pixel font of ten by ten, one glyph for each letter, either case.</summary>
    private const string FontPath = "res://game/fonts/pixel-chozo/PixelChozo.ttf";

    /// <summary>The size the font is drawn at, where one of its pixels is one pixel, and how tall its glyphs then stand.</summary>
    private const int Native = 16, GlyphPixels = 10;

    /// <summary>The fewest pixels a glyph is drawn across: a letter in a narrower cell is shown as itself.</summary>
    private const int MinGlyphPixels = 4;

    /// <summary>When the caret begins, in updates since the band first showed: once the title's line is typed.</summary>
    private const int Begins = 45;

    /// <summary>How many updates the caret takes over the title's lines together, however many and wide they are.</summary>
    private const int TitleUpdates = 48;

    /// <summary>How many updates the wave takes to cross the description, however wide it is.</summary>
    private const int RestUpdates = 36;

    /// <summary>How many updates each line of the description lags the one above, and the lowest the highest at most.</summary>
    private const int LagPerLine = 6, LagMost = 36;

    private readonly FontFile _font = GD.Load<FontFile>(FontPath);
    private readonly List<CanvasItem> _drawn = [];

    // How each word taken tells what its letters show, and what they all showed as last drawn, then now: the words are drawn
    // again only when that changes.
    private readonly List<Action<List<Shown>>> _shows = [];
    private List<Shown> _showing = [], _showsNow = [];

    // The title's lines, each as how far down it lies and how much of the title is read before it, in pixels, and the caret's
    // speed over them, in pixels an update.
    private (int Top, float Before)[] _titleLines = [];
    private float _titleSpeed;

    private int _since = int.MinValue, _titleEnds, _restBegins, _restAcross, _restTop, _restBottom, _lag;
    private bool _titleTaken, _moves = true, _brief, _stale;

    private int Ends => _restAcross == 0 ? _titleEnds : Math.Max(_titleEnds, _restBegins + RestUpdates + _lag);

    /// <summary>Has <paramref name="item"/> drawn again as the sweeps move, where <paramref name="shows"/> adds what its letters show. Gives whether it is a word of the title.</summary>
    internal bool Take(CanvasItem item, Action<List<Shown>> shows)
    {
        _drawn.Add(item);
        _shows.Add(shows);
        return !_titleTaken;
    }

    /// <summary>Marks the words taken so far as the title's.</summary>
    internal void EndTitle() => _titleTaken = true;

    /// <summary>
    /// Sets the title's <paramref name="lines"/>, read one after another, and the description's: <paramref name="across"/>
    /// pixels wide at the widest, from <paramref name="top"/> to <paramref name="bottom"/> down, in <paramref name="count"/> lines.
    /// </summary>
    internal void Across(IReadOnlyList<Rect2I> lines, int across, int top, int bottom, int count)
    {
        float before = 0;
        _titleLines = new (int, float)[lines.Count];
        for (int line = 0; line < lines.Count; line++)
            (_titleLines[line], before) = ((lines[line].Position.Y, before), before + lines[line].Size.X);
        _titleSpeed = Math.Max(1f, before) / TitleUpdates;
        _titleEnds = TitleUpdates;
        // The description begins as the caret reaches the title's last line.
        _restBegins = (int)Math.Ceiling(_titleLines[^1].Before / _titleSpeed);
        _lag = Math.Min(LagMost, LagPerLine * Math.Max(0, count - 1));
        (_restAcross, _restTop, _restBottom) = (across, top, bottom);
    }

    /// <summary>
    /// Has the words shown in the player's letters from the first where the message holds only <paramref name="updates"/>
    /// before it can be dismissed, too few for the sweeps to end in: told as the message is shown, before it opens, and
    /// counted as though from the band's first showing, so a message that opens slowly may be read so a little too soon.
    /// </summary>
    public void Holds(int updates)
    {
        bool brief = updates < Begins + Ends;
        (_stale, _brief) = (_stale || brief != _brief, brief);
    }

    /// <summary>
    /// Moves to <paramref name="updates"/> since the band first showed, all at once where the player asked for less motion
    /// (<paramref name="moves"/> false), having its words drawn again where what they show changed. Gives whether it did.
    /// </summary>
    public bool At(int updates, bool moves)
    {
        moves &= !_brief;
        int since = updates - Begins;
        bool live = moves && since >= 0 && since <= Ends;
        bool crossed = (since >= 0) != (_since >= 0) || moves != _moves;
        (_since, _moves) = (since, moves);
        bool changed = crossed || _stale;
        if (live || changed)
        {
            _showsNow.Clear();
            _shows.ForEach(shows => shows(_showsNow));
            changed |= !_showsNow.SequenceEqual(_showing);
            (_showing, _showsNow) = (_showsNow, _showing);
        }

        _stale = false;
        if (changed)
            _drawn.ForEach(item => item.QueueRedraw());
        return changed;
    }

    /// <summary>Where the sweep over the line at <paramref name="at"/> stands, in pixels; unbounded, so it runs on past the line.</summary>
    private float Front(Vector2 at, bool title)
    {
        if (_brief)
            return float.PositiveInfinity;
        if (_since < 0)
            return float.NegativeInfinity;
        if (!_moves)
            return float.PositiveInfinity;
        if (title)
            return _since * _titleSpeed - _titleLines.MinBy(line => Math.Abs(line.Top - at.Y)).Before;
        int lag = (int)(Math.Max(0, at.Y - _restTop) * _lag / Math.Max(1, _restBottom - _restTop));
        int since = _since - _restBegins - lag;
        return since < 0 ? float.NegativeInfinity : (float)since * _restAcross / RestUpdates;
    }

    /// <summary>How the letter in the cell from <paramref name="at"/>, <paramref name="advance"/> wide, shows now: in the <paramref name="title"/> or the description.</summary>
    internal Shown StateOf(Vector2 at, int advance, bool title)
    {
        float front = Front(at, title);
        if (front >= at.X + advance)
            return Shown.Letter;
        return title && front >= at.X ? Shown.Caret : Shown.Glyph;
    }

    /// <summary>
    /// Draws <paramref name="character"/> as a Chozo glyph on <paramref name="on"/> in the cell from <paramref name="x"/> that is
    /// <paramref name="advance"/> wide, the letters' ink <paramref name="inkTop"/> down the cell and <paramref name="inkHeight"/>
    /// tall. Gives false, drawing nothing, for a character the script has no glyph for, even without its accent.
    /// </summary>
    internal bool Draw(CanvasItem on, char character, int x, int advance, int inkTop, int inkHeight)
    {
        // An accented letter is written as its letter without the accent: the script has none.
        if (!_font.HasChar(character) && character.ToString().Normalize(NormalizationForm.FormD) is { Length: > 1 } parts)
            character = parts[0];
        if (!_font.HasChar(character))
            return false;
        // Square glyphs in the letters' cells, a pixel apart: as tall as the letters' ink, or as wide as a cell lets them be,
        // and none in a cell too narrow for one to be read.
        float side = Math.Min(inkHeight, advance - 1), scale = side / GlyphPixels;
        if (side < MinGlyphPixels)
            return false;
        on.DrawSetTransform(new Vector2(x + (advance - side) / 2, inkTop + (inkHeight - side) / 2), 0, new Vector2(scale, scale));
        on.DrawChar(_font, new Vector2(0, GlyphPixels), character.ToString(), Native);
        on.DrawSetTransformMatrix(Transform2D.Identity);
        return true;
    }

    /// <summary>How a letter shows.</summary>
    internal enum Shown
    {
        /// <summary>As its glyph.</summary>
        Glyph,

        /// <summary>Under the title's caret.</summary>
        Caret,

        /// <summary>As its letter.</summary>
        Letter,
    }
}
