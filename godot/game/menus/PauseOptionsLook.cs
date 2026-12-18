using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Ui;
using Game.Settings;
using Godot;

namespace Game.Menus;

/// <summary>
/// The row of tabs of the pause screen's CONFIGURATION page, as the options menu shows it: the tabs' names, a kind of
/// setting each, and QUIT TO TITLE at the row's end where the page has it (null where it has none, as at home, where
/// B BACK leaves); the tab shown, and whether QUIT TO TITLE is chosen; whether the cursor is on the row, rather than on
/// a setting; and whether the row turns, as it does on a tab and not on a page a tab opens.
/// </summary>
public sealed record OptionsTabs(IReadOnlyList<string> Names, string? Quit, int Shown, bool QuitChosen, bool OnRow, bool Turns);

/// <summary>
/// The options menu's pages as a page of the pause screen (#4692), and from the title as the same page, drawn with the
/// pieces the pause screen's own pictures are cut into and written in its own letterings, the equipment page's
/// (<see cref="OptionsDress"/>): the pause screen's frame and grid, as wide as the display lets it be and down to the bar
/// of buttons at the foot, or where there is no bar, as at home, down to the buttons in the display's corner; the page's
/// name in the gap of the frame's top as an area's is; under it a row of tabs, a kind of setting each, with QUIT TO TITLE
/// at its end in game; and the tab's rows in a box joined to its tab, in two columns where they fit, a group of rows
/// under its heading with room above it. The row chosen is lit across its column on a band, as the mods' lists are; a
/// setting on or off shows ON in green and OFF dim, a level a slider, any other its words; a row held is dim. Under the
/// rows, what the row chosen does; the buttons, saying what they do on it, stand in the display's bottom right corner
/// (<see cref="CornerButtons"/>). Nothing of it is the cartridge's.
/// </summary>
public sealed class PauseOptionsLook : IOptionsLook
{
    /// <summary>A character's cell, which the frame and its pieces are laid out in.</summary>
    private const int Cell = 8;

    /// <summary>The middle of the standard screen across, which the frame and its name stand about.</summary>
    private const int Middle = OptionsMenuLook.ScreenWidth / 2;

    /// <summary>How tall the frame is, in cells, from the screen's top: its last row lies under the bar.</summary>
    private const int FrameCells = 25;

    /// <summary>The room between the frame's inside and the tabs and box.</summary>
    private const int Gap = 4;

    /// <summary>The room between the frame's name and the ends of its gap, as an area's name has.</summary>
    private const int TitleRoom = Cell;

    /// <summary>
    /// A box's edge, as its picture draws it, to where its black begins; and the room inside that to the rows. A tab is
    /// a box as tall as its name and edges, its name the edge in from its sides, and reaches into the box below it.
    /// </summary>
    private const int Edge = 6, Inside = 3;

    /// <summary>
    /// How far in from the box's sides the row of tabs stands, clear of its corners; how tall a tab is, its foot hidden behind the box's edge; how far down it the box's top lies; the room between
    /// tabs; and how far down a tab its name is written.
    /// </summary>
    private const int TabInset = Edge + 2, TabHeight = TabJoin + Edge, TabJoin = 13, TabGap = 3, TabWords = 5;

    /// <summary>
    /// The room a tab's two sides take beside its name: a pixel past its edge either side; and the least, where tabs are
    /// short of room, the name against the black inside each edge's lines.
    /// </summary>
    private const int TabSides = 2 * (Edge + 1), TightSides = 2 * (Edge - 1);

    /// <summary>How far tabs short of room may overlap, by their edges' lines and no further.</summary>
    private const int TabOverlap = Edge - 2;

    /// <summary>How far apart rows lie, and the room a group's heading has above it, but at the top of a column.</summary>
    private const int Pitch = 11, GroupRoom = 6;

    /// <summary>How far apart the lines about the row chosen lie, closer than rows, and how far under their rule the first stands.</summary>
    private const int AboutPitch = 9, AboutRoom = 4;

    /// <summary>The room around a page's notice within its band, in pixels.</summary>
    private const int NoticeInset = 3;

    /// <summary>The room between the two columns of rows, and where a row's name starts within its band.</summary>
    private const int Gutter = 10, NameIndent = 6;

    /// <summary>With no bar, the room between the frame's foot and the corner's words.</summary>
    private const int FootRoom = 3;

    /// <summary>
    /// Over a backing, what the frame's inside is laid on, black that lets a little of the backing through, as the mods'
    /// pages lay theirs; and how far in from the frame's sides it starts.
    /// </summary>
    private static readonly Color Ground = new(0, 0, 0, 0.8f);
    private const int GroundInset = 4;

    /// <summary>The least room between a row's name and its setting; and how long a slider is.</summary>
    private const int SettingRoom = 8, SliderLength = 40;

    /// <summary>How wide a level's figure may be, as 100 is: the column a slider's figure is written in, at its right.</summary>
    private int FigureWidth => OptionsPieces.WidthOf(_rowsFont, "100");

    /// <summary>
    /// What a column split within a group, rather than between groups, counts for, in pixels of height, when the rows
    /// are split between the columns: a split between groups is taken unless it leaves a column this much taller.
    /// </summary>
    private const int SplitInGroup = 2 * Pitch;

    /// <summary>
    /// Small pictures as rows of pixels, 1 their colour: the arrows either side of a choice chosen, and the lock before
    /// why a row is held.
    /// </summary>
    private static readonly string[] ChoiceBack = ["001", "011", "111", "011", "001"], ChoiceNext = ["100", "110", "111", "110", "100"],
        Lock = ["01110", "10001", "10001", "11111", "11011", "11111"];

    /// <summary>How many updates each bob of the scroll marks holds.</summary>
    private const int BobUpdates = 30;

    /// <summary>The room between a chosen choice's words and its arrows.</summary>
    private const int ChoiceRoom = 3;

    private readonly GameSession _session;
    private readonly OptionsPieces _pieces;
    private readonly Func<Node2D>? _bar;
    private readonly OptionsPageData _pictures;
    private readonly Font _rowsFont, _headingFont;

    /// <summary>The rows' lettering as its picture draws it, whose letters' ink a flag is set level with.</summary>
    private readonly PixelFont _rowsLetters;
    private readonly Color _white, _lit, _dim;
    private readonly ScreenLayer _layer;
    private readonly ScreenCover _backdrop;

    /// <summary>Whether the page stands over a backing that shows through its frame, as at home.</summary>
    private readonly bool _seeThrough;
    private readonly List<Node> _parts = [];
    private readonly List<Control> _rows = [];
    private readonly List<Rect2I> _rowPlaces = [];
    private readonly List<Rect2I> _tabPlaces = [];
    private OptionsPage? _page;
    private OptionsTabs? _tabs;
    private IReadOnlyList<OptionsRow> _shown = [];
    private Control? _view;
    private Control? _plane;

    /// <summary>The lines at the box's foot, saying what the row chosen does, or why it is held; null where there are none.</summary>
    private Control? _hint;
    private int _row;
    private int _scroll;
    private int _viewHeight;
    private int _hintWidth, _aboutLines = 1;
    private Image? _boxPixels;
    private int _planeHeight;

    /// <summary>How far either side of the middle the frame reaches, which the display's width decides.</summary>
    private int _reach;

    /// <summary>Where the frame's top stood and how tall it was as the page was last laid out, before its foot came up.</summary>
    private (int Top, int Height) _span;

    /// <summary>How far up the frame's foot comes to fit the tab shown, in pixels, whole cells.</summary>
    private int _fitted;

    /// <summary>The page last laid in two columns, the row its second column began with, and whether at that row's group heading.</summary>
    private (string Page, string Row, bool AtHeading)? _split;

    /// <summary>The marks on the lines over and under the rows while rows are hidden that way; null where all show.</summary>
    private Control? _upMark, _downMark;

    /// <summary>Where the scroll marks stand, still.</summary>
    private int _upTop, _downTop;

    /// <summary>The updates the page has stepped, which the scroll marks bob by.</summary>
    private int _beat;

    /// <summary>
    /// The look laid over <paramref name="owner"/> at <paramref name="depth"/> among the screen's layers, drawn with
    /// <paramref name="dress"/>, above the bar <paramref name="bar"/> makes where there is one: a page of the pause screen
    /// shows its bar, the page at home none. Over <paramref name="behind"/>, where given, as the title's planet and stars
    /// at home, the frame shows it through its inside; with none, the dress's backdrop covers what is under the page.
    /// </summary>
    public PauseOptionsLook(Node owner, GameSession session, OptionsDress dress, Func<Node2D>? bar, int depth, Node2D? behind = null)
    {
        ArgumentNullException.ThrowIfNull(owner);
        ArgumentNullException.ThrowIfNull(dress);
        _session = session ?? throw new ArgumentNullException(nameof(session));
        _bar = bar;
        _pieces = new OptionsPieces(session, dress);
        _pictures = _pieces.Pictures;
        (_white, _lit, _dim) = (_pieces.White, _pieces.Lit, _pieces.Dim);
        (_rowsLetters, _rowsFont, _headingFont) = (_pieces.RowsLetters, _pieces.Rows, _pieces.Headings);
        _layer = new ScreenLayer { Name = "Screen", Layer = depth };
        owner.AddChild(_layer);
        _backdrop = new ScreenCover { Name = "Backdrop", Color = dress.Backdrop };
        _layer.AddChild(_backdrop);
        if (behind is not null)
        {
            _layer.AddChild(behind);
            _seeThrough = true;
        }
        Corner = new CornerButtons(session, goesBack: true);
        _layer.AddChild(Corner);
    }

    /// <summary>The buttons in the display's bottom right corner, which the menu shows as they do something on the row chosen.</summary>
    public CornerButtons Corner { get; }

    /// <summary>Shows <paramref name="tabs"/> as the row of tabs, the page laid out again with it where <paramref name="lay"/> and one is shown.</summary>
    public void ShowTabs(OptionsTabs tabs, bool lay = true)
    {
        _tabs = tabs ?? throw new ArgumentNullException(nameof(tabs));
        if (lay && _page is not null)
            Lay();
    }

    /// <summary>The tab the pointer stands over, by its place in the row; QUIT TO TITLE after the last; null for none.</summary>
    public int? TabAt(Pointer pointer)
    {
        ArgumentNullException.ThrowIfNull(pointer);
        if (_view is not { } view || !view.IsVisibleInTree() || pointer.On(view) is not { } at)
            return null;
        int found = _tabPlaces.FindIndex(place => ((Rect2)place).HasPoint(at));
        return found >= 0 ? found : null;
    }

    /// <inheritdoc/>
    public void Show(OptionsPage page, IReadOnlyList<OptionsRow> rows, int row)
    {
        _page = page ?? throw new ArgumentNullException(nameof(page));
        _shown = rows ?? throw new ArgumentNullException(nameof(rows));
        (_row, _scroll) = (row, 0);
        Lay();
    }

    /// <inheritdoc/>
    public void ShowValues()
    {
        for (int row = 0; row < _rows.Count; row++)
            ShowRow(_rows[row], _shown[row], _rowPlaces[row].Size.X, chosen: row == _row && !OnRow);
        ShowHint();
    }

    /// <inheritdoc/>
    public void Choose(int row)
    {
        int was = _row;
        _row = row;
        Rect2I place = _rowPlaces[row];

        // The rows move no further than it takes to show the row chosen.
        _scroll = Math.Clamp(Math.Clamp(_scroll, Math.Min(place.End.Y - _viewHeight, place.Position.Y), place.Position.Y), 0, Math.Max(0, _planeHeight - _viewHeight));
        (_plane ?? throw NotShown()).Position = new Vector2(0, -_scroll);
        ShowScrollMarks();

        // Only the row the cursor left and the row it came to change as it moves.
        foreach (int changed in was == row ? [row] : new[] { was, row })
        {
            if (changed >= 0 && changed < _rows.Count)
                ShowRow(_rows[changed], _shown[changed], _rowPlaces[changed].Size.X, chosen: changed == _row && !OnRow);
        }

        ShowHint();
    }

    /// <inheritdoc/>
    public void Step(int row)
    {
        // A window set to another shape gives the frame another width, or at home another height: the page is laid out
        // again for it.
        if (Reach() != _reach || Span() != _span)
            Lay();
        _beat++;
        ShowScrollMarks();
    }

    /// <inheritdoc/>
    /// <remarks>A row stands where its band would: its place in its column, as far as the view shows it.</remarks>
    public int? RowAt(Pointer pointer)
    {
        ArgumentNullException.ThrowIfNull(pointer);
        Control plane = _plane ?? throw NotShown();
        if (!plane.IsVisibleInTree() || pointer.On(plane) is not { } at || at.Y < _scroll || at.Y >= _scroll + _viewHeight)
            return null;
        int found = _rowPlaces.FindIndex(place => ((Rect2)place).HasPoint(at));
        return found >= 0 ? found : null;
    }

    /// <inheritdoc/>
    public bool Scrolls => _planeHeight > _viewHeight;

    /// <inheritdoc/>
    /// <remarks>Over the row's place in its column, where its band stands.</remarks>
    public void Flash(int row) => TapFlash.Over(_plane ?? throw NotShown(), (Rect2)_rowPlaces[row]);

    /// <summary>Whether the cursor is on the row of tabs, rather than on a setting.</summary>
    private bool OnRow => _tabs is { OnRow: true };

    /// <summary>How far either side of the middle the frame reaches on the display as it is: whole cells, within it.</summary>
    private int Reach() => Math.Max(Middle, (int)((Middle - ScreenLayer.WholeDisplayAround(_backdrop).Position.X) / Cell) * Cell);

    /// <summary>
    /// Where the frame's top stands and how tall it is: over the pause screen, <see cref="FrameCells"/> from the standard
    /// screen's top, above the bar; with no bar, as at the title, from the display's top, the band a whole-number scale
    /// leaves above the standard screen included, down to the corner's words, in whole cells, as the mods' pages are.
    /// </summary>
    private (int Top, int Height) Span()
    {
        if (_bar is not null)
            return (0, FrameCells * Cell);
        Rect2 display = ScreenLayer.WholeDisplayAround(_backdrop);
        int top = (int)Math.Floor(Math.Min(0, display.Position.Y));
        return (top, (CornerButtons.FootWordsY(display) - FootRoom - top) / Cell * Cell);
    }

    /// <summary>Lays out the page shown: the frame and its name, the row of tabs, the box and its rows, the line at its foot and the bar.</summary>
    private void Lay()
    {
        // The frame's top and tabs never move; over the pause screen, its foot comes up, in whole cells, to fit a tab whose
        // rows leave room under them, with room for the tab's longest words, so it holds still as the cursor goes down the
        // rows. With no bar, as at the title, the frame is the screen's whole height whatever the tab holds.
        _fitted = 0;
        LayOnce();
        if (_bar is not null && _planeHeight < _viewHeight && (_viewHeight - _planeHeight) / Cell * Cell is > 0 and int spare)
        {
            _fitted = spare;
            LayOnce();
        }
    }

    /// <summary>Lays out the page shown once, the frame's foot <see cref="_fitted"/> up from where it would stand.</summary>
    private void LayOnce()
    {
        OptionsPage page = _page ?? throw NotShown();
        foreach (Node part in _parts)
            part.QueueFree();
        _parts.Clear();
        _rows.Clear();
        _rowPlaces.Clear();
        _tabPlaces.Clear();
        _hint = null;

        _reach = Reach();
        int left = Middle - _reach, width = 2 * _reach;
        (int frameTop, int height) = _span = Span();
        // Over a backing, the frame is its edges alone on a ground the backing shows through: the grid its middle holds
        // would show through behind every row.
        NinePatchRect frame = _pieces.Frame(new Rect2I(left, frameTop, width, height - _fitted));
        if (_seeThrough)
        {
            Add(OptionsPieces.Rect("Ground", new Rect2I(left + GroundInset, frameTop + GroundInset, width - 2 * GroundInset, height - _fitted - 2 * GroundInset), Ground));
            frame.DrawCenter = false;
        }

        Add(frame);
        AddTitle(page.Heading, frameTop);

        // The tabs and the box stand within the frame's edges, above the bar, which lies over the frame's last row; with
        // no bar, the frame's last row is the screen's.
        Node2D? bar = _bar is { } makeBar ? Add(makeBar()) : null;
        int barTop = bar is null ? frameTop + height - Cell : (int)bar.Position.Y;
        var view = new Control
        {
            Name = "View", MouseFilter = Control.MouseFilterEnum.Ignore,
            Position = new Vector2(left + Cell, frameTop + Cell), Size = new Vector2(width - 2 * Cell, barTop - frameTop - Cell - (bar is null ? 0 : Cell) - _fitted),
        };
        Add(view);
        if (bar is not null)
            _layer.MoveChild(view, bar.GetIndex());
        _view = view;
        int viewWidth = (int)view.Size.X;
        var box = new Rect2I(Gap, Gap + TabJoin, viewWidth - 2 * Gap, (int)view.Size.Y - 2 * Gap - TabJoin);

        // The tabs behind the one shown stand behind the box, which hides their feet; the one shown stands over it.
        bool quitAtFoot = LayTabs(view, box, behind: true);
        AddBox(view, box);
        LayTabs(view, box, behind: false);

        // At the box's foot, under a rule, the lines about the row chosen, in grey, closer than rows and in line with the
        // rows' names, as many as the page's longest words take, so
        // that nothing moves as the cursor goes down the rows; and QUIT TO TITLE at its end where the row of tabs has no
        // room for it.
        int inner = box.Position.X + Edge + Inside, innerWidth = box.Size.X - 2 * (Edge + Inside);
        int bottom = box.End.Y - Edge - 1;
        _hintWidth = innerWidth;
        // Where the bar lies over the display's foot, as on a screen no taller than the standard one, the corner's buttons
        // stand at the box's foot instead, at its end or before QUIT TO TITLE there.
        bool cornerInside = bar is not null && CornerButtons.FootWordsY(ScreenLayer.WholeDisplayAround(_backdrop)) < OptionsMenuLook.ScreenHeight;
        if (quitAtFoot || cornerInside)
            bottom -= Pitch + 2;
        int foot = bottom + 3;
        _aboutLines = _shown.Select(row => Math.Max(AboutLines(row.About, 0).Count, AboutLines(row.HeldWhy, LockRoom).Count)).Append(0).Max();
        if (_aboutLines > 0)
        {
            bottom -= _aboutLines * AboutPitch + AboutRoom;
            view.AddChild(OptionsPieces.Rect("AboutRule", new Rect2I(inner, bottom + 1, innerWidth, 1), OptionsPieces.GroupLine));
            _hint = new Control { Name = "Hint", Position = new Vector2(inner + NameIndent, bottom + 1 + AboutRoom), MouseFilter = Control.MouseFilterEnum.Ignore };
            view.AddChild(_hint);
        }

        int cornerEnd = inner + innerWidth;
        if (quitAtFoot && _tabs is { } tabs)
        {
            Rect2I quit = AddQuit(view, tabs, cornerEnd, foot);
            _tabPlaces.Add(quit);
            cornerEnd = quit.Position.X - CornerButtons.Gap;
        }

        Corner.At = cornerInside ? new Vector2I((int)view.Position.X + cornerEnd, (int)view.Position.Y + foot) : null;
        _layer.MoveChild(Corner, -1);

        int top = box.Position.Y + Edge + Inside;
        // What the page says, in the rows' own lettering, under the rows and over the foot, so that the rows stand where
        // they stood when it comes, as after a change that takes effect from the next start.
        // It stands on a band ruled above and below, its words in the groups' colour, so that it is not taken for a row.
        IReadOnlyList<string> notice = OptionsPieces.Wrapped(_rowsFont, page.Notice ?? "", innerWidth - 2 * NoticeInset);
        if (notice.Count > 0)
        {
            int noticeHeight = (notice.Count - 1) * (Pitch + 2) + Cell + 2 * NoticeInset;
            bottom -= noticeHeight + 2 * Inside;
            int noticeTop = bottom + Inside;
            view.AddChild(OptionsPieces.Rect("NoticeBand", new Rect2I(inner, noticeTop, innerWidth, noticeHeight), OptionsPieces.Band));
            view.AddChild(OptionsPieces.Rect("NoticeOver", new Rect2I(inner, noticeTop, innerWidth, 1), OptionsPieces.GroupLine));
            view.AddChild(OptionsPieces.Rect("NoticeUnder", new Rect2I(inner, noticeTop + noticeHeight - 1, innerWidth, 1), OptionsPieces.GroupLine));
            for (int line = 0; line < notice.Count; line++)
                view.AddChild(_pieces.Written($"Notice{line}", notice[line], _rowsFont, OptionsPieces.GroupWords, inner + NoticeInset, noticeTop + NoticeInset + line * (Pitch + 2)));
        }

        var clip = new Control
        {
            Name = "Rows", ClipContents = true, MouseFilter = Control.MouseFilterEnum.Ignore,
            Position = new Vector2(inner, top), Size = new Vector2(innerWidth, bottom - top),
        };
        view.AddChild(clip);
        _viewHeight = bottom - top;
        _plane = new Control { Name = "Plane", MouseFilter = Control.MouseFilterEnum.Ignore };
        clip.AddChild(_plane);
        LayRows(_plane, innerWidth);

        // Where the rows are more than the box shows, it ends under the last row it shows whole, not through one, and
        // what stands under it comes up with it.
        if (Scrolls && _rowPlaces.Select(place => place.End.Y).Where(end => end <= _viewHeight).DefaultIfEmpty(_viewHeight).Max() is var whole
            && _viewHeight - whole is > 0 and int cut)
        {
            (_viewHeight, bottom) = (whole, bottom - cut);
            clip.Size = clip.Size with { Y = whole };
            foreach (Control under in view.GetChildren().OfType<Control>().Where(part => part.Position.Y > clip.Position.Y + whole
                && (part == _hint || part.Name.ToString() is "AboutRule" || part.Name.ToString().StartsWith("Notice", StringComparison.Ordinal))))
                under.Position = under.Position with { Y = under.Position.Y - cut };
        }

        AddScrollMarks(view, inner, innerWidth, top, bottom, hasRule: _hint is not null);
        if (_shown.Count > 0)
        {
            Choose(Math.Clamp(_row, 0, _shown.Count - 1));
            ShowValues();
        }
    }

    /// <summary>
    /// Where the rows are more than the box shows, a line over them to match the one under them, and a white mark on
    /// each, in its middle, while rows are hidden that way: drawn last, over everything, the line cut where it stands.
    /// </summary>
    private void AddScrollMarks(Control view, int inner, int innerWidth, int top, int bottom, bool hasRule)
    {
        (_upMark, _downMark) = (null, null);
        if (!Scrolls)
            return;
        view.AddChild(OptionsPieces.Rect("ScrollRule", new Rect2I(inner, top - 2, innerWidth, 1), OptionsPieces.GroupLine));
        int middle = inner + innerWidth / 2 - OptionsPieces.ScrollUp[0].Length / 2;
        (_upTop, _downTop) = (top - 3, (hasRule ? bottom + 1 : bottom) - 1);
        _upMark = ScrollMark("ScrollUp", OptionsPieces.ScrollUp, middle, _upTop);
        _downMark = ScrollMark("ScrollDown", OptionsPieces.ScrollDown, middle, _downTop);
        view.AddChild(_upMark);
        view.AddChild(_downMark);
    }

    /// <summary>A scroll mark of <paramref name="rows"/> at (<paramref name="x"/>, <paramref name="y"/>), on black that cuts the line under it.</summary>
    private Control ScrollMark(string name, string[] rows, int x, int y)
    {
        var mark = new Control { Name = name, Position = new Vector2(x, y), MouseFilter = Control.MouseFilterEnum.Ignore, Visible = false };
        mark.AddChild(OptionsPieces.Rect("Cut", new Rect2I(-2, 0, rows[0].Length + 4, rows.Length), Colors.Black));
        mark.AddChild(_pieces.Dots("Mark", rows, 0, 0, _white));
        return mark;
    }

    /// <summary>Shows each scroll mark while rows are hidden its way, a pixel out every other half second unless motion is reduced.</summary>
    private void ShowScrollMarks()
    {
        if (_upMark is null || _downMark is null)
            return;
        _upMark.Visible = _scroll > 0;
        _downMark.Visible = _scroll < _planeHeight - _viewHeight;
        int bob = !PlayerSettings.ReducedMotion.In(_session.Settings) && _beat / BobUpdates % 2 == 1 ? 1 : 0;
        _upMark.Position = _upMark.Position with { Y = _upTop - bob };
        _downMark.Position = _downMark.Position with { Y = _downTop + bob };
    }

    /// <summary>The frame's name in the gap of its top, between the gap's ends, in the middle, in the headings' lettering.</summary>
    private void AddTitle(string heading, int top)
    {
        int words = OptionsPieces.WidthOf(_headingFont, heading);
        int width = 2 * (Cell + TitleRoom) + words;
        int x = Middle - width / 2;
        Add(new NinePatchRect
        {
            Name = "Title", Texture = _pieces.Picture(_pictures.Title), Position = new Vector2(x, top), Size = new Vector2(width, Cell),
            PatchMarginLeft = Cell, PatchMarginRight = Cell, AxisStretchHorizontal = NinePatchRect.AxisStretchMode.Tile,
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest, MouseFilter = Control.MouseFilterEnum.Ignore,
        });
        Add(_pieces.Written("TitleWords", heading, _headingFont, _white, x + Cell + TitleRoom, top));
    }

    /// <summary>A box, framed as the equipment page frames its own, at <paramref name="box"/>.</summary>
    private void AddBox(Control parent, Rect2I box) => parent.AddChild(BoxPicture("Box", box, _pictures.Box, whole: true));

    /// <summary>
    /// The box's picture at <paramref name="place"/>: whole, or its top and sides alone, open at its foot, as the tab
    /// shown is, joined to the box below it.
    /// </summary>
    private NinePatchRect BoxPicture(string name, Rect2I place, string picture, bool whole)
    {
        Texture2D texture = _pieces.Picture(picture);
        return new NinePatchRect
        {
            Name = name, Texture = texture, Position = place.Position, Size = place.Size,
            RegionRect = whole ? new Rect2(Vector2.Zero, texture.GetSize()) : new Rect2(0, 0, texture.GetWidth(), texture.GetHeight() / 2),
            PatchMarginLeft = Cell, PatchMarginTop = Cell, PatchMarginRight = Cell, PatchMarginBottom = whole ? Cell : 0,
            AxisStretchHorizontal = NinePatchRect.AxisStretchMode.Tile, AxisStretchVertical = NinePatchRect.AxisStretchMode.Tile,
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest, MouseFilter = Control.MouseFilterEnum.Ignore,
            DrawCenter = !_seeThrough,
        };
    }

    /// <summary>
    /// Lays the row of tabs along the top of <paramref name="box"/>: those behind the one shown, dim, where
    /// <paramref name="behind"/>; or the one shown, open into the box, with QUIT TO TITLE at the row's end. Says whether
    /// QUIT TO TITLE has no room there, and stands at the box's foot instead.
    /// </summary>
    private bool LayTabs(Control view, Rect2I box, bool behind)
    {
        if (_tabs is not { } tabs)
            return false;
        int quitWidth = tabs.Quit is { } quit ? OptionsPieces.WidthOf(_rowsFont, quit) : 0;
        int[] names = [.. tabs.Names.Select(name => OptionsPieces.WidthOf(_rowsFont, name))];
        int room = box.Size.X - 2 * TabInset;
        int Across(int sides, int between) => names.Sum() + sides * names.Length + between * (names.Length - 1);
        bool quitAtFoot = tabs.Quit is not null && Across(TabSides, TabGap) + 2 * TabGap + quitWidth > room;

        // Where there is no room for the tabs as they are, as at 8:7, they close up to one another, their sides come in to
        // the black inside their edges, they overlap by their edges as a folder's tabs do, each over the one before it,
        // and their sides close in on their names; only then the widest behind the one shown narrow, cutting their names
        // short, so the one shown keeps its whole name while it can.
        int gap = Across(TabSides, TabGap) > room ? 1 : TabGap;
        int sides = TabSides;
        while (sides > 2 * Edge && Across(sides, gap) > room)
            sides--;
        while (gap > -TabOverlap && Across(sides, gap) > room)
            gap--;
        while (sides > TightSides && Across(sides, gap) > room)
            sides--;
        int[] widths = [.. names.Select(name => name + sides)];
        int over = widths.Sum() + gap * (widths.Length - 1) - room;
        int narrowest = 2 * Edge + OptionsMenuLook.CellWidth;
        for (; over > 0; over--)
        {
            int widest = Enumerable.Range(0, widths.Length).Where(tab => tab != tabs.Shown && widths[tab] > narrowest)
                .DefaultIfEmpty(Math.Clamp(tabs.Shown, 0, widths.Length - 1)).MaxBy(tab => widths[tab]);
            if (widths[widest] <= narrowest)
                break;
            widths[widest]--;
        }

        int x = box.Position.X + TabInset;
        for (int tab = 0; tab < widths.Length; tab++)
        {
            int width = widths[tab];
            string name = Fitting(tabs.Names[tab], width - 2 * (Edge - 1));
            int nameX = x + (width - OptionsPieces.WidthOf(_rowsFont, name)) / 2;
            var place = new Rect2I(x, box.Position.Y - TabJoin, width, TabHeight);
            bool shown = tab == tabs.Shown;
            if (!behind)
                _tabPlaces.Add(place);
            if (shown && !behind)
            {
                // Open into the box: down to the box's top, where each line of its sides turns into the same line of
                // the box's edge, outward, and the box's edge between them is gone.
                view.AddChild(BoxPicture($"Tab{tab}", new Rect2I(place.Position, new Vector2I(width, TabJoin)), _pictures.Box, whole: false));
                view.AddChild(OptionsPieces.Rect("Opening", new Rect2I(x + Edge - 1, box.Position.Y, width - 2 * (Edge - 1), Edge), Colors.Black));
                Image edge = _boxPixels ??= ContentLibrary.PixelsOf(_pieces.Picture(_pictures.Box));
                for (int line = 1; line < Edge - 1; line++)
                {
                    Color colour = edge.GetPixel(line, edge.GetHeight() / 2);
                    int y = box.Position.Y;
                    view.AddChild(OptionsPieces.Rect($"Turn{line}", new Rect2I(x + line, y, 1, line + 1), colour));
                    view.AddChild(OptionsPieces.Rect($"Turn{line}", new Rect2I(x + width - 1 - line, y, 1, line + 1), colour));
                    view.AddChild(OptionsPieces.Rect($"Opened{line}", new Rect2I(x + line + 1, y + line, width - 2 * line - 2, 1), Colors.Black));
                }
                bool focused = tabs.OnRow && !tabs.QuitChosen;
                if (focused)
                    view.AddChild(OptionsPieces.Rect("Band", new Rect2I(x + Edge - 1, place.Position.Y + Edge - 1, width - 2 * (Edge - 1), TabJoin - Edge + 3), OptionsPieces.Band));
                view.AddChild(_pieces.Written($"TabWords{tab}", name, _rowsFont, focused ? _lit : _white, nameX, place.Position.Y + TabWords));
            }
            else if (!shown && behind)
            {
                NinePatchRect back = BoxPicture($"Tab{tab}", place, _pictures.Box, whole: true);
                back.Modulate = _dim;
                view.AddChild(back);
                view.AddChild(_pieces.Written($"TabWords{tab}", name, _rowsFont, _dim, nameX, place.Position.Y + TabWords));
            }

            x += width + gap;
        }

        if (!behind && !quitAtFoot && tabs.Quit is not null)
            _tabPlaces.Add(AddQuit(view, tabs, box.End.X - TabInset, box.Position.Y - TabJoin + TabWords));
        return quitAtFoot;
    }

    /// <summary>QUIT TO TITLE, ending at <paramref name="end"/>, its top at <paramref name="y"/>, on a band while it is chosen; gives where it can be pressed.</summary>
    private Rect2I AddQuit(Control view, OptionsTabs tabs, int end, int y)
    {
        string quit = tabs.Quit ?? "";
        int width = OptionsPieces.WidthOf(_rowsFont, quit);
        bool chosen = tabs.OnRow && tabs.QuitChosen;
        int x = end - width;
        if (chosen)
            view.AddChild(OptionsPieces.Rect("QuitBand", new Rect2I(x - NameIndent - 1, y - 1, width + NameIndent + 2, Cell + 2), OptionsPieces.Band));

        view.AddChild(_pieces.Written("Quit", quit, _rowsFont, chosen ? _lit : tabs.Turns ? _white : _dim, x, y));
        return new Rect2I(x - NameIndent, y - TabWords, width + NameIndent, TabJoin);
    }

    /// <summary>
    /// Lays the rows on <paramref name="plane"/>, <paramref name="width"/> across: in two columns where every row fits
    /// one, the rows split between them where the taller column is least tall, a split between groups taken before one
    /// within a group; a group's heading above its rows, with room above it but at the top of a column.
    /// </summary>
    private void LayRows(Control plane, int width)
    {
        // The lines in order: a heading (its group's first row, negated less one), or a row.
        var lines = new List<int>();
        for (int row = 0; row < _shown.Count; row++)
        {
            if (_shown[row].Group is not null && (row == 0 || _shown[row].Group != _shown[row - 1].Group))
                lines.Add(-row - 1);
            lines.Add(row);
        }

        int columnWidth = (width - Gutter) / 2;
        // Two columns for a page of groups, or one too long to show whole in one; a plain short list, as the languages, reads down one.
        bool two = _shown.Count > 3 && (_shown.Any(row => row.Group is not null) || lines.Count * Pitch > _viewHeight)
            && _shown.All(row => LeastWidth(row) <= columnWidth);
        int split = lines.Count;
        if (two && KeptSplit(lines) is { } kept)
            split = kept;
        else if (two)
        {
            int best = int.MaxValue;
            for (int at = 1; at < lines.Count; at++)
            {
                if (lines[at - 1] < 0)
                    continue;
                int cost = Math.Max(Height(lines, 0, at), Height(lines, at, lines.Count)) + (lines[at] < 0 ? 0 : SplitInGroup);
                if (cost < best)
                    (best, split) = (cost, at);
            }
        }
        else
            columnWidth = width;
        if (two && split < lines.Count)
        {
            int first = lines[split] < 0 ? -lines[split] - 1 : lines[split];
            _split = (_page!.Name, _shown[first].Name, lines[split] < 0);
        }
        else
            _split = null;

        _planeHeight = 0;
        for (int column = 0; column < (two ? 2 : 1); column++)
        {
            int x = column * (columnWidth + Gutter), y = 1;
            (int from, int to) = column == 0 ? (0, split) : (split, lines.Count);
            for (int at = from; at < to; at++)
            {
                if (lines[at] < 0)
                {
                    if (at > from)
                        y += GroupRoom;
                    AddGroupHeading(plane, _shown[-lines[at] - 1].Group!, x, y, columnWidth);
                    y += Pitch + 2;
                    continue;
                }

                var place = new Rect2I(x, y - 1, columnWidth, Cell + 2);
                var holder = new Control { Name = $"Row{lines[at] + 1}", Position = new Vector2(x, y), MouseFilter = Control.MouseFilterEnum.Ignore };
                plane.AddChild(holder);
                _rows.Add(holder);
                _rowPlaces.Add(place);
                y += Pitch;
            }

            _planeHeight = Math.Max(_planeHeight, y);
        }

        // The rows were laid out by column: they are kept in the page's order.
        int[] order = [.. lines.Where(line => line >= 0)];
        Control[] rows = [.. _rows];
        Rect2I[] places = [.. _rowPlaces];
        for (int at = 0; at < order.Length; at++)
            (_rows[order[at]], _rowPlaces[order[at]]) = (rows[at], places[at]);
    }

    /// <summary>
    /// Where the second column began when this page was last laid, while the row it began with is still shown: a row
    /// that comes or goes as a setting changes (RESTART after a new renderer) moves no row between the columns.
    /// </summary>
    private int? KeptSplit(List<int> lines)
    {
        if (_split is not { } split || split.Page != _page?.Name)
            return null;
        int row = _shown.ToList().FindIndex(shown => shown.Name == split.Row);
        int at = lines.IndexOf(split.AtHeading ? -row - 1 : row);
        return row < 0 || at <= 0 || lines[at - 1] < 0 ? null : at;
    }

    /// <summary>How tall the lines <paramref name="from"/> up to <paramref name="to"/> of <paramref name="lines"/> stand as a column.</summary>
    private static int Height(List<int> lines, int from, int to)
    {
        int height = 0;
        for (int at = from; at < to; at++)
            height += lines[at] < 0 ? Pitch + 2 + (at > from ? GroupRoom : 0) : Pitch;
        return height;
    }

    /// <summary>A group's heading: its name, and a line after it to the column's end.</summary>
    private void AddGroupHeading(Control plane, string heading, int x, int y, int width) => _pieces.AddGroupHeading(plane, heading, x + NameIndent, y, x + width);

    /// <summary>The least <paramref name="row"/> takes across: its name, and its setting as it now stands, or a slider.</summary>
    private int LeastWidth(OptionsRow row) =>
        NameIndent + OptionsPieces.WidthOf(_rowsFont, row.ShownName) + SettingRoom + Trailing + (row.Level is not null ? SliderLength + SettingRoom / 2 + FigureWidth
            : OptionsPieces.WidthOf(_rowsFont, row.Shows()) + (IsChoice(row) ? ChoiceArrows : 0));

    /// <summary>
    /// Shows <paramref name="row"/> in <paramref name="holder"/>, <paramref name="width"/> across, as it now stands: the
    /// band where it is <paramref name="chosen"/>, its name, and at its right its setting: ON in green or OFF
    /// dim, a level as a slider, or its words; held, dim.
    /// </summary>
    private void ShowRow(Control holder, OptionsRow row, int width, bool chosen)
    {
        foreach (Node part in holder.GetChildren())
        {
            holder.RemoveChild(part);
            part.QueueFree();
        }

        // A row that only reports, as a filter's STATUS, is dim as a held one is, the cursor passing over it.
        bool held = row.Locked?.Invoke() == true || row.Reports;
        Color ink = held ? _dim : chosen ? _lit : _white;
        if (chosen)
            holder.AddChild(OptionsPieces.Rect("Band", new Rect2I(0, -1, width, Cell + 2), OptionsPieces.Band));

        holder.AddChild(_pieces.Written("Name", row.ShownName, _rowsFont, ink, NameIndent, 0));
        // Every setting ends short of the right edge by a choice's next arrow, which hangs in that gutter when shown, so
        // no setting moves as the cursor comes and goes and all of them keep one right edge.
        int end = width - 2 - Trailing;
        if (row.Level is { } level)
        {
            // The level's figure at the right, in a column as wide as the widest a level can be, and the slider before it.
            string figure = row.Shows();
            holder.AddChild(_pieces.Written("Setting", figure, _rowsFont, ink, end - OptionsPieces.WidthOf(_rowsFont, figure), 0));
            int from = end - FigureWidth - SettingRoom / 2 - SliderLength;
            holder.AddChild(OptionsPieces.Rect("Line", new Rect2I(from, 4, SliderLength, 1), held ? _dim : _white));
            Texture2D knob = _pieces.Picture(_pictures.Knob);
            int travel = SliderLength - knob.GetWidth();
            holder.AddChild(new Sprite2D
            {
                Name = "Knob", Texture = knob, Centered = false, TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
                Position = new Vector2(from + (int)MathF.Round(Math.Clamp(level(), 0, 1) * travel), 1), Modulate = held ? _dim : Colors.White,
            });
            return;
        }

        string setting = row.Shows();
        if (setting.Length == 0)
            return;
        Color colour = held ? _dim : row.IsOn is { } isOn ? isOn() ? OptionsPieces.On : _dim : ink;

        // A choice from a list, chosen, stands between arrows, which say that left and right turn through the list.
        bool between = chosen && !held && IsChoice(row);
        if (between)
            holder.AddChild(_pieces.Dots("Next", ChoiceNext, end + ChoiceRoom, 2, _lit));

        // A flag after the words, as a language's, is no letter of the font: it stands apart from them by a space, as a
        // letter would, its middle level with the middle of the words' letters, where the font it falls back on would set
        // it otherwise.
        (string words, string? flag) = Flagged(setting);
        int flagWidth = flag is null ? 0 : OptionsPieces.WidthOf(_rowsFont, " ") + OptionsPieces.WidthOf(_rowsFont, flag);
        int x = end - flagWidth - OptionsPieces.WidthOf(_rowsFont, words);
        holder.AddChild(_pieces.Written("Setting", words, _rowsFont, colour, x, 0));
        if (flag is not null)
        {
            Label shown = _pieces.Written("Flag", flag, _rowsFont, Colors.White, end - OptionsPieces.WidthOf(_rowsFont, flag), 0);
            shown.Position += new Vector2(0, FlagShift(words, flag));
            holder.AddChild(shown);
        }

        if (between)
            holder.AddChild(_pieces.Dots("Back", ChoiceBack, x - ChoiceRoom - ChoiceBack[0].Length, 2, _lit));
    }

    /// <summary>A setting's words and the flag after them, a run of characters past the font's own (as Unicode's regional indicators are); null for none.</summary>
    private static (string Words, string? Flag) Flagged(string setting)
    {
        int space = setting.LastIndexOf(' ');
        return space > 0 && setting[(space + 1)..] is { Length: > 0 } tail && tail.All(char.IsSurrogate) ? (setting[..space], tail) : (setting, null);
    }

    /// <summary>
    /// How far down <paramref name="flag"/> is moved from where a label sets it so that the middle of its ink is level
    /// with the middle of <paramref name="words"/>' letters: its glyphs, from the font it falls back on, as the text
    /// server shapes them, and the letters' rows of the lettering's picture that hold any of their ink.
    /// </summary>
    private int FlagShift(string words, string flag)
    {
        if (_flagShifts.TryGetValue((words, flag), out int shift))
            return shift;
        TextServer server = TextServerManager.GetPrimaryInterface();
        Rid shaped = server.CreateShapedText();
        server.ShapedTextAddString(shaped, flag, _rowsFont.GetRids(), Cell);
        float ascent = (float)server.ShapedTextGetAscent(shaped);
        float top = float.MaxValue, bottom = float.MinValue;
        var size = new Vector2I(Cell, 0);
        foreach (Godot.Collections.Dictionary glyph in server.ShapedTextGetGlyphs(shaped))
        {
            Rid font = (Rid)glyph["font_rid"];
            long index = (long)glyph["index"];
            Vector2 offset = server.FontGetGlyphOffset(font, size, index), extent = server.FontGetGlyphSize(font, size, index);
            top = Math.Min(top, ascent + offset.Y);
            bottom = Math.Max(bottom, ascent + offset.Y + extent.Y);
        }

        server.FreeRid(shaped);
        (int First, int Last)? ink = LettersInk(words);
        float middle = ink is { } rows ? (rows.First + rows.Last + 1) / 2f : Cell / 2f;
        shift = top > bottom ? 0 : (int)MathF.Round(middle - (top + bottom) / 2);
        _flagShifts[(words, flag)] = shift;
        return shift;
    }

    /// <summary>The first and last rows of a cell that any of <paramref name="words"/>' letters inks in the rows' lettering; null for none.</summary>
    private (int First, int Last)? LettersInk(string words)
    {
        Image picture = _rowsLetters.Picture.GetImage();
        int first = int.MaxValue, last = -1;
        foreach (char letter in words.ToUpperInvariant().Distinct().Where(letter => letter != ' ' && _rowsLetters.Has(letter)))
        {
            Rect2I region = (Rect2I)_rowsLetters.RegionOf(letter)!.Value;
            for (int y = 0; y < region.Size.Y; y++)
            {
                for (int x = 0; x < region.Size.X; x++)
                {
                    if (picture.GetPixel(region.Position.X + x, region.Position.Y + y).A > 0)
                        (first, last) = (Math.Min(first, y), Math.Max(last, y));
                }
            }
        }

        return last < 0 ? null : (first, last);
    }

    private readonly Dictionary<(string Words, string Flag), int> _flagShifts = [];

    /// <summary>Whether <paramref name="row"/> is a choice from a list: a setting stepped through, neither on or off nor a level.</summary>
    private static bool IsChoice(OptionsRow row) => row.Steps && row.IsOn is null && row.Level is null;

    /// <summary>The gutter right of every setting, where a chosen choice's next arrow hangs.</summary>
    private static int Trailing => ChoiceNext[0].Length + ChoiceRoom;

    /// <summary>What a chosen choice's back arrow takes before its words, kept for every choice so its name never crowds it.</summary>
    private static int ChoiceArrows => ChoiceBack[0].Length + ChoiceRoom;

    /// <summary>
    /// Shows what the lines at the box's foot say: why the row chosen is held, where it is and its words say, else what
    /// it does, where its words say.
    /// </summary>
    private void ShowHint()
    {
        if (_hint is not { } line)
            return;
        foreach (Node part in line.GetChildren())
        {
            line.RemoveChild(part);
            part.QueueFree();
        }

        OptionsRow? chosen = !OnRow && _row < _shown.Count ? _shown[_row] : null;
        if (chosen is { HeldWhy: { } why } && chosen.Locked?.Invoke() == true)
        {
            line.AddChild(_pieces.Dots("Lock", Lock, 0, 1, _white));
            IReadOnlyList<string> held = AboutLines(why, LockRoom);
            for (int at = 0; at < held.Count; at++)
                line.AddChild(_pieces.Written($"Held{at}", held[at], _rowsFont, _dim, LockRoom, at * AboutPitch));
        }
        else if (chosen?.About is { } about)
        {
            IReadOnlyList<string> lines = AboutLines(about, 0);
            for (int at = 0; at < lines.Count; at++)
                line.AddChild(_pieces.Written($"About{at}", lines[at], _rowsFont, _dim, 0, at * AboutPitch));
        }
    }

    /// <summary><paramref name="words"/> cut short, letter by letter from their end, until they are no wider than <paramref name="most"/>.</summary>
    private string Fitting(string words, int most)
    {
        while (words.Length > 1 && OptionsPieces.WidthOf(_rowsFont, words) > most)
            words = words[..^1].TrimEnd();
        return words;
    }

    /// <summary>What the lock before held words takes.</summary>
    private static int LockRoom => Lock[0].Length + 4;

    /// <summary><paramref name="words"/> broken between words into lines that fit the foot's width, in by the rows' names' indent on either side, after <paramref name="indent"/>; none where there are no words.</summary>
    private IReadOnlyList<string> AboutLines(string? words, int indent) => OptionsPieces.Wrapped(_rowsFont, words ?? "", _hintWidth - 2 * NameIndent - indent);

    /// <summary>Adds a part of the page shown to its layer, which goes as the page is laid out again.</summary>
    private T Add<T>(T part)
        where T : Node
    {
        _layer.AddChild(part);
        _parts.Add(part);
        return part;
    }

    private static InvalidOperationException NotShown() => new("The options page has not been shown.");
}
