using Engine.Actors.Components;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Ui;
using Game.Data;
using Godot;
using Rebirth.Values;

namespace Game.Menus;

/// <summary>
/// What the title shows at rest, over its backdrop (<see cref="TitleRest"/>): PRESS START centred over the copyright
/// (TAP TO START, played by touch), unseen as the title comes to rest, then fading in and blinking slowly; MODS, SETTINGS and
/// QUIT in the bottom right corner of the display, wherever its edges lie on a display wider than the standard screen,
/// and UPDATE in its top right once a newer full release is known, the settings' red dot pulsing before it, fading in with the prompt, each marked in white by the glyph of the game's own button it is taken by, as the game's
/// messages mark them (<see cref="TitleRest.MarkOf"/>); and the box that asks whether to quit, in the cartridge's
/// heading frame, YES or NO marked by the settings' red bullet, which hides the rest while it asks. Its words are laid a
/// letter at a time, each as wide as it is drawn (<see cref="Tight"/>), and outlined in black so that they read over
/// the lab. It says which of these the pointer stands over.
/// </summary>
public partial class TitleRestLook : Node2D
{
    /// <summary>
    /// Where PRESS START stands down: in the quiet dark band between the lab's consoles and its floor, where the
    /// cartridge's copyright stood, its letters three pixels clear of each.
    /// </summary>
    private const int PromptY = 191;

    /// <summary>
    /// How far the corner's buttons stand in from the display's edges, the room between two of them and between a
    /// button's glyph and its words, and how far round one it is taken.
    /// </summary>
    private const int CornerInset = 6, CornerGap = 12, MarkGap = 4, Reach = 3;

    /// <summary>How far round the corner's buttons a press takes none of them and does not begin either: a near miss.</summary>
    private const int NearMiss = 6;

    /// <summary>
    /// How long PRESS START (and the corner with it) waits unseen as the title comes to rest, how long it then takes to
    /// fade in, and how long it shows and is hidden as it blinks after that.
    /// </summary>
    public const int PromptWait = 20, PromptFadeIn = 40, PromptShown = 48, PromptHidden = 16;

    /// <summary>The box that asks whether to quit: its size, and where its question and its choices stand down within it.</summary>
    private const int BoxWidth = 176, BoxHeight = 60, QuestionY = 11, ChoicesY = 32, FrameCorner = 8;

    /// <summary>How far left of a choice's words the bullet that marks it chosen stands.</summary>
    private const int CursorLeft = 10;

    private static readonly Color BoxFill = new(0, 0, 0, 0.85f);

    private static readonly Vector2[] Around = [new(-1, -1), new(0, -1), new(1, -1), new(-1, 0), new(1, 0), new(-1, 1), new(0, 1), new(1, 1)];
    private static readonly int SmallHeight = OptionsMenuLook.CellHeight(OptionsMenuLook.Lettering.Small);

    private readonly GameSession _session;
    private readonly OptionsMenuData _data;

    /// <summary>The lettering of the game's messages, whose glyphs of its buttons mark the corner; none for a game that names no message style.</summary>
    private readonly MessageLettering? _lettering;

    /// <summary>
    /// The lettering of the corner's words: the pause screen's equipment headings', narrower and lighter than the menus';
    /// the menus' small where the pause screen has none.
    /// </summary>
    private readonly PixelFont? _cornerFont;

    /// <summary>What the pause screen shows, whose options page's bullet marks the box's choice and UPDATE.</summary>
    private readonly PauseData _pause;
    private readonly Node2D _prompt = new() { Name = "Prompt" };
    private readonly Node2D _corner = new() { Name = "Corner" };
    private readonly Node2D _box = new() { Name = "QuitBox", Visible = false };
    private readonly Dictionary<TitleSpot, Rect2> _spots = [];

    /// <summary>Where the corner's buttons lie, which a press near them, missing, does nothing for.</summary>
    private readonly List<Rect2> _buttons = [];
    private Vector2 _yesAt, _noAt;
    private int _bulletDown;
    private Sprite2D? _cursor;
    private TitleMark? _mark;
    private bool _updateShown;

    private Rect2 _display;
    private int _age;

    /// <summary>How far the lit entrance has brought PRESS START and the corner in, while it plays (<see cref="TitleEntrance"/>).</summary>
    private TitleEntranceLook? _entering;

    /// <summary>The look of the title at rest, hidden until <see cref="Show"/>, with the options' data, whose heading frame its box has.</summary>
    public TitleRestLook(GameSession session, OptionsMenuData data)
    {
        _session = session ?? throw new ArgumentNullException(nameof(session));
        _data = data ?? throw new ArgumentNullException(nameof(data));
        string style = session.Definition.MessageBoxFile;
        _lettering = style.Length == 0 ? null : MessageBoxStyle.Read(session.Content, style).Lettering;
        _pause = PauseScreen.DataOf(session.Content);
        _cornerFont = _pause.Equipment.Base.Words.FirstOrDefault() is { Lettering.Length: > 0 } heading ? PixelFont.Read(session.Content, heading.Lettering) : null;
        Name = "Rest";
        Visible = false;
        AddChild(_prompt);
        AddChild(_corner);
        AddChild(_box);
        LayBox();
    }

    /// <summary>Shows the title's rest as <paramref name="rest"/> has it, UPDATE in the top right where <paramref name="updateOffered"/>.</summary>
    public void Show(TitleRest rest, bool updateOffered)
    {
        // PRESS START and the corner are unseen as the title first comes to rest, and fade in from there.
        if (!Visible)
            _age = 0;
        Visible = true;
        Fade();
        // Laid only once on screen, where the display's edges are known; the next update lays it if not yet.
        if (IsInsideTree() && Stale(updateOffered))
            Lay(MarkNow(), updateOffered);
        _prompt.Visible = !rest.Asking;
        _corner.Visible = !rest.Asking;
        _box.Visible = rest.Asking;
        Sprite2D cursor = _cursor ?? throw NotLaid();
        Vector2 chosen = rest.YesChosen ? _yesAt : _noAt;
        cursor.Position = new Vector2(chosen.X - CursorLeft, chosen.Y + _bulletDown);
    }

    /// <summary>
    /// Plays an update: PRESS START and the corner fade in, then PRESS START blinks; and the rest is laid anew if a
    /// controller came or went, a release came to be known or the display changed its size.
    /// </summary>
    public void Step(TitleRest rest, bool updateOffered)
    {
        _age++;
        Fade();
        if (Stale(updateOffered))
            Show(rest, updateOffered);
    }

    /// <summary>
    /// Shows PRESS START and the corner as far as the lit entrance has brought them in, <paramref name="look"/>: PRESS
    /// START rising into its place as it fades in, then the corner, then UPDATE; nothing blinks until it ends.
    /// </summary>
    public void Entering(TitleEntranceLook look)
    {
        _entering = look;
        Fade();
    }

    /// <summary>
    /// Ends the lit entrance's look: PRESS START and the corner show whole, as they do once faded in at rest, and PRESS
    /// START blinks from here.
    /// </summary>
    public void Entered()
    {
        _entering = null;
        _age = PromptWait + PromptFadeIn;
        _prompt.Position = Vector2.Zero;
        foreach (Node child in _corner.GetChildren())
        {
            if (child is CanvasItem shown)
                shown.Modulate = Colors.White;
        }

        Fade();
    }

    /// <summary>Whether the rest was laid for another mark, another offer or another display than now.</summary>
    private bool Stale(bool updateOffered) =>
        MarkNow() != _mark || updateOffered != _updateShown || ScreenLayer.WholeDisplayAround(this) != _display;

    /// <summary>
    /// Where <paramref name="picture"/> stands, by its corner, in the bottom left corner of <paramref name="display"/>:
    /// its ink as far in from the display's left edge as the corner's buttons' from its right, and sitting on the line
    /// their words sit on. The copyright, at rest.
    /// </summary>
    public PixelPosition BottomLeftOf(Rect2 display, Texture2D picture)
    {
        ArgumentNullException.ThrowIfNull(picture);
        // Read back once per picture: reading a picture's pixels from the screen's memory stalls the frame.
        if (_inkOf?.Picture != picture)
            _inkOf = (picture, picture.GetImage().GetUsedRect());
        Rect2I ink = _inkOf.Value.Ink;
        int line = CornerWordsY(display) + WordsInk.End;
        return PixelPosition.FromWhole(Mathf.CeilToInt(display.Position.X) + CornerInset - ink.Position.X, line - ink.End.Y);
    }

    /// <summary>Where the words of the corner's buttons at the foot of <paramref name="display"/> stand down: their cells' tops.</summary>
    private static int CornerWordsY(Rect2 display) => Mathf.FloorToInt(display.End.Y) - CornerInset - SmallHeight;

    /// <summary>
    /// The rows of the corner's words' cells their letters are drawn in, from the top: from the top of an H to the row
    /// under its foot, the line the words sit on.
    /// </summary>
    private (int Top, int End) WordsInk
    {
        get
        {
            if (_cornerFont is not { } font || font.RegionOf('H') is not { } region)
                return (0, SmallHeight);
            if (_wordsInkOf?.Font != font)
            {
                Image picture = font.Picture.GetImage();
                picture.Decompress();
                Rect2I ink = picture.GetRegion((Rect2I)region).GetUsedRect();
                _wordsInkOf = (font, (ink.Position.Y, ink.End.Y));
            }

            return _wordsInkOf.Value.Ink;
        }
    }

    /// <summary>The ink last read from a picture and from the corner's font, kept so neither is read back every update.</summary>
    private (Texture2D Picture, Rect2I Ink)? _inkOf;
    private (PixelFont Font, (int Top, int End) Ink)? _wordsInkOf;

    /// <summary>
    /// How many bars of the title's theme have passed, while it plays (<see cref="TitleEntrance.BarsAt"/>): PRESS
    /// START blinks on its half bars, not its own time, once it has faded in.
    /// </summary>
    public double? Bars { get; set; }

    /// <summary>How much PRESS START shows <paramref name="bars"/> bars into the theme: on for the first three quarters of each half bar.</summary>
    public static float PromptOnTheBeat(double bars)
    {
        double half = bars * 2 - Math.Floor(bars * 2);
        return half < 0.75 ? 1 : 0;
    }

    /// <summary>How much PRESS START shows <paramref name="age"/> updates into the rest: none while it waits, rising as it fades in, then all or none as it blinks.</summary>
    public static float PromptAlpha(int age)
    {
        int since = age - PromptWait;
        if (since < PromptFadeIn)
            return CornerAlpha(age);
        return (since - PromptFadeIn) % (PromptShown + PromptHidden) < PromptShown ? 1 : 0;
    }

    /// <summary>How much the corner shows <paramref name="age"/> updates into the rest: as PRESS START fades in, and all of it after.</summary>
    public static float CornerAlpha(int age) => Math.Clamp((float)(age - PromptWait) / PromptFadeIn, 0, 1);

    /// <summary>
    /// The spot the pointer stands over: while the box asks, YES or NO, if either; otherwise a corner button, nothing
    /// for a near miss of one, or anywhere else. None while it has not been seen.
    /// </summary>
    public TitleSpot? SpotOf(Pointer pointer)
    {
        ArgumentNullException.ThrowIfNull(pointer);
        if (!IsVisibleInTree() || pointer.On(this) is not { } at)
            return null;
        bool asking = _box.Visible;
        foreach ((TitleSpot spot, Rect2 area) in _spots)
        {
            bool inBox = spot is TitleSpot.Yes or TitleSpot.No;
            if (inBox == asking && area.HasPoint(at))
                return spot;
        }

        if (asking || _buttons.Any(button => button.Grow(NearMiss).HasPoint(at)))
            return null;
        return TitleSpot.Elsewhere;
    }

    /// <summary>Flashes <paramref name="spot"/>, which a tap took (#4838).</summary>
    public void Flash(TitleSpot spot)
    {
        if (_spots.TryGetValue(spot, out Rect2 area))
            TapFlash.Over(this, area);
    }

    /// <summary>
    /// Words in <paramref name="lettering"/>, outlined in black, their first letter's cell's corner at
    /// (<paramref name="x"/>, <paramref name="y"/>), laid a letter at a time: each letter takes the room it is drawn in,
    /// as wide as the font's widest letters take less of their cell, so that a narrow letter, as I is, leaves no gap
    /// about it. Says how wide they are.
    /// </summary>
    public static (Node2D Words, int Width) Tight(string name, string words, OptionsMenuLook.Lettering lettering, int x, int y)
    {
        ArgumentNullException.ThrowIfNull(words);
        var laid = new Node2D { Name = name, Position = new Vector2(x, y) };
        var letters = new Node2D { Name = "Letters" };
        Font font = OptionsMenuLook.Words("Sample", "H", lettering, 0, 0).LabelSettings.Font;
        int size = OptionsMenuLook.CellHeight(lettering);
        (float wideLeft, float wideRight) = InkOf(font, size, 'H') ?? (0, OptionsMenuLook.CellWidth);
        float pen = 0;
        foreach (string letter in words.ToUpperInvariant().EnumerateRunes().Select(rune => rune.ToString()))
        {
            if (letter == " " || InkOf(font, size, letter[0]) is not { } ink)
            {
                pen += OptionsMenuLook.CellWidth / 2f;
                continue;
            }

            Label drawn = OptionsMenuLook.Words("Letter", letter, lettering, 0, 0);
            drawn.Position += new Vector2(Mathf.Round(pen - ink.Left + wideLeft), 0);
            letters.AddChild(drawn);
            pen += OptionsMenuLook.CellWidth - ((wideRight - wideLeft) - (ink.Right - ink.Left));
        }

        Outline(laid, letters);
        return (laid, Mathf.RoundToInt(pen));
    }

    /// <summary>
    /// Words in <paramref name="font"/>, one of the game's own fonts of cells, outlined in black, their first letter's
    /// cell's corner at (<paramref name="x"/>, <paramref name="y"/>), laid a letter at a time a pixel apart, each as wide
    /// as it is drawn in the font's picture. Says how wide they are.
    /// </summary>
    public static (Node2D Words, int Width) Tight(string name, string words, PixelFont font, int x, int y)
    {
        ArgumentNullException.ThrowIfNull(words);
        ArgumentNullException.ThrowIfNull(font);
        var laid = new Node2D { Name = name, Position = new Vector2(x, y) };
        var letters = new Node2D { Name = "Letters" };
        Image picture = font.Picture.GetImage();
        picture.Decompress();
        int pen = 0;
        foreach (char letter in words.ToUpperInvariant())
        {
            if (!font.Has(letter) || font.RegionOf(letter) is not { } region
                || picture.GetRegion((Rect2I)region).GetUsedRect() is not { Size.X: > 0 } ink)
            {
                pen += font.Cell.X / 2;
                continue;
            }

            letters.AddChild(new Sprite2D
            {
                Name = "Letter", Texture = font.Picture, Centered = false, RegionEnabled = true, TextureFilter = TextureFilterEnum.Nearest,
                RegionRect = new Rect2(region.Position + new Vector2(ink.Position.X, 0), ink.Size.X, font.Cell.Y),
                Position = new Vector2(pen, 0),
            });
            pen += ink.Size.X + 1;
        }

        Outline(laid, letters);
        return (laid, Math.Max(0, pen - 1));
    }

    /// <summary>Where a letter of <paramref name="font"/> at <paramref name="size"/> is drawn across its cell, from its left; none for one it draws nothing of.</summary>
    private static (float Left, float Right)? InkOf(Font font, int size, char letter)
    {
        TextServer server = TextServerManager.GetPrimaryInterface();
        foreach (Rid rid in font.GetRids())
        {
            if (!server.FontHasChar(rid, letter))
                continue;
            long glyph = server.FontGetGlyphIndex(rid, size, letter, 0);
            Godot.Collections.Dictionary contours = server.FontGetGlyphContours(rid, size, glyph);
            Vector3[] points = contours.TryGetValue("points", out Variant found) ? found.AsVector3Array() : [];
            return points.Length == 0 ? null : (points.Min(point => point.X), points.Max(point => point.X));
        }

        return null;
    }

    /// <summary>Puts <paramref name="drawn"/> in <paramref name="parent"/>, over copies of it in black a pixel round it each way: its outline.</summary>
    private static void Outline(Node parent, CanvasItem drawn)
    {
        foreach (Vector2 way in Around)
        {
            var copy = (CanvasItem)drawn.Duplicate();
            copy.Name = drawn.Name + "Outline";
            copy.Modulate = Colors.Black;
            if (copy is Node2D node)
                node.Position += way;
            else if (copy is Control control)
                control.Position += way;
            parent.AddChild(copy);
        }

        parent.AddChild(drawn);
    }

    /// <summary>Puts PRESS START and the corner out at once, as the lab powers down with the title left.</summary>
    public void PutOut()
    {
        _prompt.Modulate = new Color(1, 1, 1, 0);
        _corner.Modulate = new Color(1, 1, 1, 0);
    }

    /// <summary>Fades PRESS START and the corner as far as they have come.</summary>
    private void Fade()
    {
        if (_entering is { } entering)
        {
            FadeEntering(entering);
            return;
        }

        _prompt.Modulate = new Color(1, 1, 1, Bars is { } bars && _age - PromptWait >= PromptFadeIn ? PromptOnTheBeat(bars) : PromptAlpha(_age));
        _corner.Modulate = new Color(1, 1, 1, CornerAlpha(_age));
    }

    /// <summary>Fades PRESS START and the corner as far as the lit entrance has brought them in, <paramref name="look"/>.</summary>
    private void FadeEntering(TitleEntranceLook look)
    {
        _prompt.Modulate = new Color(1, 1, 1, look.Prompt);
        _prompt.Position = new Vector2(0, Mathf.Round(look.PromptDown));
        _corner.Modulate = Colors.White;
        foreach (Node child in _corner.GetChildren())
        {
            if (child is CanvasItem shown)
                shown.Modulate = new Color(1, 1, 1, child.Name == nameof(TitleSpot.Update) ? look.Update : look.Corners);
        }

    }

    /// <summary>How the corner is marked now: a controller may have come or gone.</summary>
    private static TitleMark MarkNow() => TitleRest.MarkOf(Godot.Input.GetConnectedJoypads().Count > 0, OS.HasFeature("mobile"));

    /// <summary>
    /// Lays the prompt, TAP TO START where there are no buttons to mark the corner by; and the corner's buttons in the
    /// display's bottom right corner, from the right: QUIT, SETTINGS before it, and MODS before that; and UPDATE in its top right corner where
    /// it is offered, the settings' red dot before it, as a notice of something new. Each is its glyph, if any, then its words, and is taken anywhere along it, a little
    /// round it.
    /// </summary>
    private void Lay(TitleMark mark, bool updateOffered)
    {
        (_mark, _updateShown, _display) = (mark, updateOffered, ScreenLayer.WholeDisplayAround(this));
        Clear(_prompt);
        Clear(_corner);
        _buttons.Clear();
        _spots.Remove(TitleSpot.Mods);
        _spots.Remove(TitleSpot.Settings);
        _spots.Remove(TitleSpot.Quit);
        _spots.Remove(TitleSpot.Update);

        string start = _session.Text.Get(mark == TitleMark.None ? "title_menu_tap" : "title_menu_start");
        (Node2D prompt, int width) = Tight("Words", start, OptionsMenuLook.Lettering.Large, 0, PromptY);
        prompt.Position = prompt.Position with { X = (OptionsMenuLook.ScreenWidth - width) / 2 };
        _prompt.AddChild(prompt);

        int right = Mathf.FloorToInt(_display.End.X) - CornerInset;
        int bottom = CornerWordsY(_display);
        Rect2 quit = LayButton(TitleSpot.Quit, Controls.Select, "title_menu_quit", mark, right, bottom);
        Rect2 settings = LayButton(TitleSpot.Settings, Controls.X, "title_menu_options", mark, (int)quit.Position.X - CornerGap, bottom);
        LayButton(TitleSpot.Mods, Controls.L, "title_menu_mods", mark, (int)settings.Position.X - CornerGap, bottom);
        if (updateOffered)
            LayButton(TitleSpot.Update, Controls.Y, "title_menu_update", mark, right, Mathf.CeilToInt(_display.Position.Y) + CornerInset);
    }

    /// <summary>
    /// Lays one of the corner's buttons, its glyph and words, ending at <paramref name="edge"/>, its words
    /// <paramref name="y"/> down, and says where its glyph and words lie.
    /// </summary>
    private Rect2 LayButton(TitleSpot spot, string control, string words, TitleMark mark, int edge, int y)
    {
        var holder = new Node2D { Name = spot.ToString() };
        _corner.AddChild(holder);
        (Node2D laid, int wordsWidth) = _cornerFont is { } font
            ? Tight("Words", _session.Text.Get(words), font, 0, y)
            : Tight("Words", _session.Text.Get(words), OptionsMenuLook.Lettering.Small, 0, y);
        Texture2D? glyph = mark == TitleMark.Glyph && _lettering?.GlyphOf(_session.Options.ControlOf(control)) is { } picture
            ? Keycap(Fitted(White(_session.Content.LoadTexture(picture)), WordsInk.End - WordsInk.Top))
            : null;
        int markWidth = glyph is null ? 0 : glyph.GetWidth() + MarkGap;
        int left = edge - wordsWidth - markWidth;
        if (glyph is not null)
        {
            var marked = new Node2D { Name = spot + "Glyph" };
            Rect2I ink = glyph.GetImage().GetUsedRect();
            Outline(marked, new TextureRect
            {
                Name = "Glyph", Texture = glyph, MouseFilter = Control.MouseFilterEnum.Ignore,
                // The glyph stands in the middle of the words' letters, from their tops to the line they sit on.
                Position = new Vector2(left, y + (WordsInk.Top + WordsInk.End - ink.Position.Y - ink.End.Y) / 2),
            });
            holder.AddChild(marked);
        }

        laid.Position = laid.Position with { X = left + markWidth };
        holder.AddChild(laid);
        var area = new Rect2(left, y, markWidth + wordsWidth, SmallHeight);
        _buttons.Add(area);
        _spots[spot] = area.Grow(Reach);
        return area;
    }

    /// <summary>
    /// <paramref name="glyph"/> as tall as the words' letters, <paramref name="height"/>, where its letters stand a pixel
    /// taller, as SEL's do: a row just above their middle taken out, so it stands centred on the words' line, which half
    /// a pixel cannot do. Any other glyph as it is.
    /// </summary>
    internal static ImageTexture Fitted(ImageTexture glyph, int height)
    {
        Image image = glyph.GetImage();
        Rect2I ink = image.GetUsedRect();
        if (ink.Size.Y != height + 1)
            return glyph;
        int dropped = ink.Position.Y + (ink.Size.Y - 1) / 2 - 1;
        Image fitted = Image.CreateEmpty(image.GetWidth(), image.GetHeight() - 1, false, image.GetFormat());
        for (int y = 0; y < fitted.GetHeight(); y++)
            fitted.BlitRect(image, new Rect2I(0, y < dropped ? y : y + 1, image.GetWidth(), 1), new Vector2I(0, y));
        return ImageTexture.CreateFromImage(fitted);
    }

    /// <summary>
    /// <paramref name="glyph"/>'s letters as a key: a white key with its corners cut round, a pixel taller than the letters
    /// above and below and two wider each side, the letters cut out of it, so a button reads apart from the words
    /// beside it, which stand plain.
    /// </summary>
    internal static ImageTexture Keycap(ImageTexture glyph)
    {
        Image image = glyph.GetImage();
        Rect2I ink = image.GetUsedRect();
        int width = ink.Size.X + 2 * KeySide, height = ink.Size.Y + 2 * KeyTop;
        Image key = Image.CreateEmpty(width, height, false, Image.Format.Rgba8);
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                bool corner = (x == 0 || x == width - 1) && (y == 0 || y == height - 1);
                // In range before reading: a release build's GetPixel does not check, and reads past the image.
                bool letter = x >= KeySide && x < width - KeySide && y >= KeyTop && y < height - KeyTop
                    && image.GetPixel(ink.Position.X + x - KeySide, ink.Position.Y + y - KeyTop) is { A: > 0 };
                key.SetPixel(x, y, corner || letter ? Colors.Transparent : Colors.White);
            }
        }

        return ImageTexture.CreateFromImage(key);
    }

    /// <summary>How far a key stands out from its letters: at each side, and above and below.</summary>
    private const int KeySide = 2, KeyTop = 1;

    /// <summary>
    /// <paramref name="picture"/>, a glyph's letters in colour on black, as its letters in white on nothing: a glyph in
    /// the white of the words beside it, outlined as they are.
    /// </summary>
    private static ImageTexture White(Texture2D picture)
    {
        Image image = picture.GetImage();
        image.Decompress();
        image.Convert(Image.Format.Rgba8);
        for (int y = 0; y < image.GetHeight(); y++)
            for (int x = 0; x < image.GetWidth(); x++)
                image.SetPixel(x, y, image.GetPixel(x, y) is { A: > 0 } ink && ink.Luminance > 0 ? Colors.White : Colors.Transparent);
        return ImageTexture.CreateFromImage(image);
    }

    private static void Clear(Node parent)
    {
        foreach (Node laid in parent.GetChildren())
        {
            parent.RemoveChild(laid);
            laid.QueueFree();
        }
    }

    /// <summary>
    /// Lays the box that asks whether to quit, in the middle of the screen, in the cartridge's heading frame: its
    /// question, and YES and NO under it, the settings' red bullet beside the one chosen.
    /// </summary>
    private void LayBox()
    {
        _box.Position = new Vector2((OptionsMenuLook.ScreenWidth - BoxWidth) / 2, (OptionsMenuLook.ScreenHeight - BoxHeight) / 2);
        _box.AddChild(new ColorRect { Name = "Fill", Color = BoxFill, Position = new Vector2(2, 2), Size = new Vector2(BoxWidth - 4, BoxHeight - 4), MouseFilter = Control.MouseFilterEnum.Ignore });
        _box.AddChild(new NinePatchRect
        {
            Name = "Frame", Texture = _session.Content.LoadTexture(_data.HeadingFrame), TextureFilter = TextureFilterEnum.Nearest,
            MouseFilter = Control.MouseFilterEnum.Ignore, Size = new Vector2(BoxWidth, BoxHeight),
            PatchMarginLeft = FrameCorner, PatchMarginTop = FrameCorner, PatchMarginRight = FrameCorner, PatchMarginBottom = FrameCorner,
        });
        (Node2D question, int questionWidth) = Tight("Question", _session.Text.Get("title_menu_quit_ask"), OptionsMenuLook.Lettering.Large, 0, QuestionY);
        question.Position = question.Position with { X = (BoxWidth - questionWidth) / 2 };
        _box.AddChild(question);
        (Node2D yes, int yesWidth) = Tight("Yes", _session.Text.Get("title_menu_yes"), OptionsMenuLook.Lettering.Large, 0, ChoicesY);
        (Node2D no, int noWidth) = Tight("No", _session.Text.Get("title_menu_no"), OptionsMenuLook.Lettering.Large, 0, ChoicesY);
        int high = OptionsMenuLook.CellHeight(OptionsMenuLook.Lettering.Large);
        int third = BoxWidth / 3;
        _yesAt = new Vector2(third - yesWidth / 2, ChoicesY);
        _noAt = new Vector2(2 * third - noWidth / 2, ChoicesY);
        yes.Position = _yesAt;
        no.Position = _noAt;
        _box.AddChild(yes);
        _box.AddChild(no);
        // The options page's red bullet, as the settings mark the row chosen, its dot centred on the choices' line.
        Texture2D bullet = _session.Content.LoadTexture(_pause.OptionsPage.Label.Lit.Bullet);
        Rect2I dot = bullet.GetImage().GetUsedRect();
        _bulletDown = (high - dot.Size.Y) / 2 - dot.Position.Y;
        _cursor = new Sprite2D { Name = "Cursor", Texture = bullet, Centered = false, TextureFilter = TextureFilterEnum.Nearest };
        _box.AddChild(_cursor);
        _spots[TitleSpot.Yes] = new Rect2(_box.Position + _yesAt - new Vector2(2 * OptionsMenuLook.CellWidth, 6), yesWidth + 3 * OptionsMenuLook.CellWidth, high + 12);
        _spots[TitleSpot.No] = new Rect2(_box.Position + _noAt - new Vector2(2 * OptionsMenuLook.CellWidth, 6), noWidth + 3 * OptionsMenuLook.CellWidth, high + 12);
    }

    private static InvalidOperationException NotLaid() => new("The title's rest has not been laid.");
}
