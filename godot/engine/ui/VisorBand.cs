using Engine.Content;
using Godot;

namespace Engine.Ui;

/// <summary>
/// A written message shown on the glass of Samus's visor: a band across the whole display, the room behind it darkened.
/// In it the item, in the pause screen's options box, beside its title; under it how the item is used, and its
/// description smaller under a faint rule. The glass's shader (<see cref="VisorGlass"/>) draws it all in the visor's cyan.
/// </summary>
/// <remarks>
/// It powers on as the box's window first opens, pulls into focus and types its lines out; it shuts as the window closes
/// (<see cref="Open"/>), within the cartridge's updates for closing.
/// </remarks>
public partial class VisorBand : Control
{
    private const int Pad = 10, ModuleSize = 24, ModuleGap = 8, Inset = 4, ParagraphGap = 5, RowGap = 2;
    // The words' letters are six pixels tall (Ink); each part six pixels of ink from the next (the rule from both).
    private const int Ink = 6, TitleGap = 5, UseGap = 3, RuleAbove = 4, RuleGap = 6, KeySide = 2, KeyTop = 1;

    /// <summary>The pause screen's options box, the item's frame.</summary>
    private const string BoxPicture = "pause/options_box.png";

    /// <summary>How wide the words' column is, in pixels: a column and the module fit on the standard screen with an edge.</summary>
    private const int WordsWidth = 184;

    // The pause screen's own colours, which the glass turns to the visor's: its panels' grey, its lit labels' amber, its
    // item names' light grey.
    private static readonly Color Rim = Color.Color8(99, 99, 99), Amber = Color.Color8(255, 181, 0), DescriptionGrey = Color.Color8(189, 189, 189);

    private readonly Control _inside = new() { Name = "Inside", MouseFilter = MouseFilterEnum.Ignore };
    private readonly Control _content = new() { Name = "Content", MouseFilter = MouseFilterEnum.Ignore };
    private readonly Control _words = new() { Name = "Words", MouseFilter = MouseFilterEnum.Ignore };
    private PixelText _title = null!;
    private Texture2D? _item, _box;
    private int _top, _height;
    private Vector2I _module;

    // The band's clock, in updates from the window's first showing (none before), and the update its window began to close.
    private int _frame = -1, _closedAt = -1, _lastRadius;

    // The words drawn at the screen's own size off screen, the room copied, and the glass drawn over it.
    private readonly SubViewport _view = new()
    {
        Name = "Words", TransparentBg = true, Disable3D = true, RenderTargetUpdateMode = SubViewport.UpdateMode.Always,
        CanvasItemDefaultTextureFilter = Viewport.DefaultCanvasItemTextureFilter.Nearest,
    };
    private readonly ColorRect _glass = new() { Name = "Glass", MouseFilter = MouseFilterEnum.Ignore, Visible = false };
    private readonly List<Rect2> _rows = [];
    private readonly AudioStreamPlayer _sound = new() { Name = "Sound" };

    private VisorBand()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        TextureFilter = TextureFilterEnum.Nearest;
    }

    /// <summary>
    /// Lays <paramref name="message"/> out as a band about the line <paramref name="centreY"/> pixels down the screen,
    /// kept below <paramref name="dimTop"/> (the HUD's strip): the module of its picture, if it has one, beside its
    /// words, the two centred on the standard screen. The words are the title in white; under it how the item is used,
    /// in the visor's cyan, each button its glyph's letters cut from a solid key as the title screen draws one; then,
    /// under a faint rule, the description in the pause screen's small letters, dimmed (in the words' own letters where
    /// those lack a character).
    /// </summary>
    /// <exception cref="InvalidOperationException">A word, or a picture with the words joined to it, is wider than the band's line.</exception>
    /// <param name="loudness">How loud the band's closing sound (<see cref="VisorSounds"/>) is heard, from nought to one.</param>
    public static VisorBand Lay(WrittenMessage message, MessageLettering lettering, ContentLibrary content, int centreY, int dimTop, float loudness)
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(lettering);
        ArgumentNullException.ThrowIfNull(content);
        Vector2I screen = Engine.Core.GameSession.StandardScreen;
        PixelFont text = PixelFont.Read(content, lettering.TextFont);
        var band = new VisorBand { Name = "VisorBand", Size = screen };
        band._item = message.Picture;
        band._box = band._item is not null && content.Has(BoxPicture) ? content.LoadTexture(BoxPicture) : null;
        band._title = new PixelText { Name = "Title", Font = text, Text = message.Title, Modulate = Amber };

        // The words from their own top-left corner: the title, how the item is used, then the rule and the description.
        int described = Math.Clamp(message.Described, 0, message.Lines.Count);
        var description = message.Lines.Take(described).Select(paragraph => Keyed(paragraph, lettering, content)).ToList();
        var placed = new List<(Control Node, Vector2I At)>();
        int y = text.Cell.Y + TitleGap, bottom = text.Cell.Y;
        foreach (IReadOnlyList<WrittenPiece> paragraph in message.Lines.Skip(described))
        {
            bottom = MessageLettering.LayRows(Keyed(paragraph, lettering, content), text, content, new Vector2I(0, y), WordsWidth, centred: false, placed, UseGap, Ink);
            y = bottom + UseGap;
        }

        int width = Math.Min(WordsWidth, Math.Max(message.Title.Length * text.Cell.X, placed.Count == 0 ? 0 : placed.Max(piece => piece.At.X + (int)piece.Node.GetCombinedMinimumSize().X)));
        var described8 = new List<(Control Node, Vector2I At)>();
        var inked = new List<Rect2> { new(0, 0, message.Title.Length * text.Cell.X, text.Cell.Y) };
        var small = new Control { Name = "Description", MouseFilter = MouseFilterEnum.Ignore };
        if (description.Count > 0)
        {
            int rule = placed.Count > 0 ? bottom + RuleAbove : y;
            y = rule + RuleGap;
            if (SmallLetters.Read(content) is { } letters && description.All(letters.Writes))
            {
                (int smallBottom, int smallWidth) = letters.Lay(small, description, content, new Vector2I(0, y), WordsWidth, inked);
                (bottom, width) = (smallBottom, Math.Max(width, smallWidth));
            }
            else
            {
                foreach (IReadOnlyList<WrittenPiece> paragraph in description)
                {
                    bottom = MessageLettering.LayRows(paragraph, text, content, new Vector2I(0, y), WordsWidth, centred: false, described8, RowGap);
                    y = bottom + ParagraphGap;
                }

                width = Math.Max(width, described8.Select(piece => piece.At.X + (int)piece.Node.GetCombinedMinimumSize().X).DefaultIfEmpty(0).Max());
            }

            width = Math.Min(width, WordsWidth);
            int ruleWidth = width;
            small.Draw += () => small.DrawRect(new Rect2(0, rule, ruleWidth, 1), Rim);
            inked.Add(new Rect2(0, rule, ruleWidth, 1));
        }

        int moduleWidth = band._item is null ? 0 : ModuleSize + ModuleGap;
        int inner = Math.Max(band._item is null ? 0 : ModuleSize, bottom);
        band._height = Pad + inner + Pad;
        // A band taller than the room under the HUD keeps its top in that room and runs off the foot of the screen.
        band._top = Math.Max(dimTop + Inset, Math.Min(centreY - band._height / 2, screen.Y - Inset - band._height));
        int left = (screen.X - moduleWidth - width) / 2, top = band._top + (band._height - inner) / 2;
        band._module = new Vector2I(left, top);
        var words = new Vector2I(left + moduleWidth, top);

        band._title.Position = words;
        band._words.Position = words;
        band._words.AddChild(small);
        foreach ((Control node, Vector2I at, Color colour) in placed.Select(piece => (piece.Node, piece.At, Colors.White))
                     .Concat(described8.Select(piece => (piece.Node, piece.At, DescriptionGrey))))
        {
            node.Position = at;
            if (node is PixelText)
                node.Modulate = colour;
            band._words.AddChild(node);
        }

        band._content.AddChild(band._title);
        band._content.AddChild(band._words);
        band._content.Draw += band.DrawModule;
        band._inside.AddChild(band._content);
        inked.AddRange(placed.Concat(described8).Select(piece => new Rect2(piece.At, piece.Node.GetCombinedMinimumSize())));
        band._rows.AddRange(Rows(inked.Select(rect => new Rect2(rect.Position + words, rect.Size)), VisorGlass.MostRows));
        band.OnGlass();
        (band._sound.Stream, band._sound.VolumeLinear) = (VisorSounds.Closing, loudness);
        band.AddChild(band._sound);
        band._inside.Visible = false;
        return band;
    }

    // TRIAL notice looks (REBIRTH_NOTICE_LOOK): 1 the band, 2 a panel as wide as the words, 3 a strip low on the screen,
    // 4 the band with its station's name over a rule. All orange.
    private float _acrossMost = 1, _warm;
    private (PixelText Yes, PixelText No, Control Arrow, int YesAt, int NoAt)? _answers;

    // TRIAL: whether its answers can be chosen in place, and choosing one: the arrow moves to it and it lights.
    public bool Chooses => _answers is not null;

    public void Choose(bool yes)
    {
        if (_answers is not { } answers)
            return;
        answers.Arrow.Position = answers.Arrow.Position with { X = yes ? answers.YesAt : answers.NoAt };
        (answers.Yes.Modulate, answers.No.Modulate) = yes ? (Colors.White, new Color(0.5f, 0.5f, 0.5f)) : (new Color(0.5f, 0.5f, 0.5f), Colors.White);
    }

    /// <summary>TRIAL: where the answer <paramref name="yes"/> is written in the band, for a pointer to take it; none where it asks nothing.</summary>
    public Rect2? AnswerArea(bool yes) =>
        _answers is { } answers && (yes ? answers.Yes : answers.No) is var words
            // The words are in the band's own viewport, whose canvas is laid as the band is, so where they stand in it is
            // where they stand in the band.
            ? new Rect2(words.GlobalPosition, words.GetCombinedMinimumSize())
            : null;

    private static readonly int NoticeLook = int.TryParse(System.Environment.GetEnvironmentVariable("REBIRTH_NOTICE_LOOK"), out int chosen) ? chosen : 1;

    public static VisorBand LayNotice(WrittenMessage message, MessageLettering lettering, ContentLibrary content, int centreY, int dimTop, float loudness)
    {
        int look = NoticeLook;
        Vector2I screen = Engine.Core.GameSession.StandardScreen;
        PixelFont text = PixelFont.Read(content, lettering.TextFont);
        if (look >= 5)
            return LayLeft(look, message, lettering, content, centreY, dimTop, loudness);
        var band = new VisorBand { Name = "VisorBand", Size = screen, _warm = 1 };
        band._title = new PixelText { Name = "Title", Font = text, Text = "" };
        var placed = new List<(Control Node, Vector2I At)>();
        var inked = new List<Rect2>();
        var small = new Control { Name = "Label", MouseFilter = MouseFilterEnum.Ignore };
        int y = 0;
        if (look == 4 && message.Label is { } label && SmallLetters.Read(content) is { } letters)
        {
            var labelled = new List<Rect2>();
            (int labelBottom, int labelWidth) = letters.Lay(small, [[WrittenPiece.Of(label)]], content, Vector2I.Zero, WordsWidth, labelled);
            int shift = (WordsWidth - labelWidth) / 2;
            small.Position = new Vector2I(shift, 0);
            inked.AddRange(labelled.Select(rect => new Rect2(rect.Position + new Vector2(shift, 0), rect.Size)));
            int rule = labelBottom + RuleAbove;
            var line = new ColorRect { Color = Rim, Position = new Vector2(WordsWidth / 2 - 30, rule), Size = new Vector2(60, 1), MouseFilter = MouseFilterEnum.Ignore };
            band._words.AddChild(line);
            inked.Add(new Rect2(WordsWidth / 2 - 30, rule, 60, 1));
            y = rule + RuleGap;
        }

        int bottom = y;
        foreach (IReadOnlyList<WrittenPiece> paragraph in message.Lines)
        {
            bottom = MessageLettering.LayRows(Keyed(paragraph, lettering, content), text, content, new Vector2I(0, y), WordsWidth, centred: true, placed, 0, Ink);
            y = bottom + RowGap;
        }

        int answersFrom = placed.Count;
        if (message.Asks)
        {
            var answers = new List<WrittenPiece> { WrittenPiece.Of("YES      NO") };
            bottom = MessageLettering.LayRows(answers, text, content, new Vector2I(0, y + UseGap + 2), WordsWidth, centred: true, placed, 0, Ink);
        }

        var pieces = placed.Select(piece => new Rect2(piece.At, piece.Node.GetCombinedMinimumSize())).ToList();
        inked.AddRange(pieces);
        float inkLeft = inked.Count == 0 ? 0 : inked.Min(rect => rect.Position.X), inkRight = inked.Count == 0 ? 0 : inked.Max(rect => rect.End.X);
        band._height = Pad + bottom + Pad - (look == 3 ? 4 : 0);
        band._top = look == 3
            ? screen.Y - Inset - band._height - 6
            : Math.Max(dimTop + Inset, Math.Min(centreY - band._height / 2, screen.Y - Inset - band._height));
        if (look == 2)
            band._acrossMost = ((inkRight - inkLeft) / 2f + 14) / screen.X;
        var words = new Vector2I((screen.X - WordsWidth) / 2, band._top + Pad - (look == 3 ? 2 : 0));
        band._words.Position = words;
        band._words.AddChild(small);
        foreach ((Control node, Vector2I at) in placed)
        {
            node.Position = at;
            band._words.AddChild(node);
        }

        if (message.Asks && placed.Count > answersFrom)
        {
            // YES lit with an arrow before it, NO dim: drawn over the laid line.
            foreach ((Control node, _) in placed.Skip(answersFrom))
                node.Visible = false;
            int cell = text.Cell.X;
            Vector2I at = new((WordsWidth - 11 * cell) / 2 + cell, placed[answersFrom].At.Y);
            inked.Add(new Rect2(at - new Vector2I(cell, 0), new Vector2(12 * cell, text.Cell.Y)));
            var yes = new PixelText { Font = text, Text = "YES", Position = at, Modulate = Colors.White };
            var no = new PixelText { Font = text, Text = "NO", Position = at + new Vector2I(cell * 9, 0), Modulate = new Color(0.55f, 0.55f, 0.55f) };
            var arrow = new Control { Position = at - new Vector2I(cell, 0), MouseFilter = MouseFilterEnum.Ignore };
            arrow.Draw += () => arrow.DrawColoredPolygon([new Vector2(1, 1), new Vector2(6, 4), new Vector2(1, 7)], Amber);
            band._words.AddChild(yes);
            band._words.AddChild(no);
            band._words.AddChild(arrow);
            band._answers = (yes, no, arrow, (int)arrow.Position.X, (int)arrow.Position.X + cell * 9);
        }

        band._content.AddChild(band._title);
        band._content.AddChild(band._words);
        band._inside.AddChild(band._content);
        band._rows.AddRange(Rows(inked.Select(rect => new Rect2(rect.Position + words, rect.Size)), VisorGlass.MostRows));
        band.OnGlass();
        (band._sound.Stream, band._sound.VolumeLinear) = (VisorSounds.Closing, loudness);
        band.AddChild(band._sound);
        band._inside.Visible = false;
        return band;
    }

    // TRIAL left-aligned notice looks: 5 the band's words left, 6 a small station label over a rule, 7 the station's
    // name as the title (as an item's), 8 that with a status line under a rule (as an item's description).
    private static VisorBand LayLeft(int look, WrittenMessage message, MessageLettering lettering, ContentLibrary content, int centreY, int dimTop, float loudness)
    {
        Vector2I screen = Engine.Core.GameSession.StandardScreen;
        PixelFont text = PixelFont.Read(content, lettering.TextFont);
        SmallLetters? letters = SmallLetters.Read(content);
        var band = new VisorBand { Name = "VisorBand", Size = screen, _warm = 1 };
        band._title = new PixelText { Name = "Title", Font = text, Text = "" };
        var inked = new List<Rect2>();
        var placed = new List<(Control Node, Vector2I At, Color Colour)>();
        var small = new Control { Name = "Small", MouseFilter = MouseFilterEnum.Ignore };
        int y = 0, width = 0;
        var rules = new List<int>();

        if (look == 6 && message.Label is { } tag && letters is not null)
        {
            (int tagBottom, int tagWidth) = letters.Lay(small, [[WrittenPiece.Of(tag)]], content, Vector2I.Zero, WordsWidth, inked);
            width = tagWidth;
            rules.Add(tagBottom + RuleAbove);
            y = tagBottom + RuleAbove + RuleGap;
        }
        else if (look >= 7 && message.Label is { } name)
        {
            band._title.Text = name;
            band._title.Modulate = Amber;
            inked.Add(new Rect2(0, 0, name.Length * text.Cell.X, text.Cell.Y));
            width = name.Length * text.Cell.X;
            y = text.Cell.Y + TitleGap;
        }

        int bottom = y;
        foreach (IReadOnlyList<WrittenPiece> paragraph in message.Lines)
        {
            var laid = new List<(Control Node, Vector2I At)>();
            bottom = MessageLettering.LayRows(Keyed(paragraph, lettering, content), text, content, new Vector2I(0, y), WordsWidth, centred: false, laid, 0, Ink);
            placed.AddRange(laid.Select(piece => (piece.Node, piece.At, look == 5 || look == 6 ? Amber : Colors.White)));
            y = bottom + UseGap;
        }

        if (message.Asks)
        {
            int cell = text.Cell.X, at = bottom + UseGap + 3;
            var arrow = new Control { Position = new Vector2I(0, at), MouseFilter = MouseFilterEnum.Ignore };
            arrow.Draw += () => arrow.DrawColoredPolygon([new Vector2(1, 1), new Vector2(6, 4), new Vector2(1, 7)], Amber);
            var yes = new PixelText { Font = text, Text = "YES" };
            var no = new PixelText { Font = text, Text = "NO" };
            placed.Add((arrow, new Vector2I(0, at), Amber));
            placed.Add((yes, new Vector2I(cell, at), Colors.White));
            placed.Add((no, new Vector2I(cell * 7, at), new Color(0.5f, 0.5f, 0.5f)));
            band._answers = (yes, no, arrow, 0, cell * 6);
            inked.Add(new Rect2(0, at, cell * 9, text.Cell.Y));
            bottom = at + text.Cell.Y;
        }

        foreach ((Control node, Vector2I at, _) in placed)
            if (node is PixelText laidWords)
            {
                inked.Add(new Rect2(at, laidWords.GetCombinedMinimumSize()));
                width = Math.Max(width, at.X + (int)laidWords.GetCombinedMinimumSize().X);
            }

        if (look == 8 && letters is not null && Status(message) is { } status)
        {
            int rule = bottom + RuleAbove;
            rules.Add(rule);
            var described = new List<Rect2>();
            var under = new Control { MouseFilter = MouseFilterEnum.Ignore };
            (int statusBottom, int statusWidth) = letters.Lay(under, [[WrittenPiece.Of(status)]], content, new Vector2I(0, rule + RuleGap), WordsWidth, described);
            under.Modulate = DescriptionGrey;
            small.AddChild(under);
            inked.AddRange(described);
            width = Math.Max(width, statusWidth);
            bottom = statusBottom;
        }

        width = Math.Min(width, WordsWidth);
        foreach (int rule in rules)
        {
            int ruleWidth = look == 6 ? Math.Max(width, 40) : width, at = rule;
            small.Draw += () => small.DrawRect(new Rect2(0, at, ruleWidth, 1), Rim);
            inked.Add(new Rect2(0, rule, ruleWidth, 1));
        }

        band._height = Pad + bottom + Pad;
        band._top = Math.Max(dimTop + Inset, Math.Min(centreY - band._height / 2, screen.Y - Inset - band._height));
        var words = new Vector2I((screen.X - width) / 2, band._top + Pad);
        band._title.Position = words;
        band._words.Position = words;
        band._words.AddChild(small);
        foreach ((Control node, Vector2I at, Color colour) in placed)
        {
            node.Position = at;
            if (node is PixelText)
                node.Modulate = colour;
            band._words.AddChild(node);
        }

        band._content.AddChild(band._title);
        band._content.AddChild(band._words);
        band._inside.AddChild(band._content);
        band._rows.AddRange(Rows(inked.Select(rect => new Rect2(rect.Position + words, rect.Size)), VisorGlass.MostRows));
        band.OnGlass();
        (band._sound.Stream, band._sound.VolumeLinear) = (VisorSounds.Closing, loudness);
        band.AddChild(band._sound);
        band._inside.Visible = false;
        return band;
    }

    private static string? Status(WrittenMessage message) => message.Label switch
    {
        "SAVE STATION" or "GUNSHIP" => "SAMUS WILL RETURN HERE.",
        "ENERGY STATION" => "ENERGY TANKS FULL.",
        "MISSILE STATION" => "MISSILES FULL.",
        "MAP STATION" => "THIS AREA IS ON THE MAP.",
        _ => null,
    };

    /// <summary><paramref name="paragraph"/> with each button's glyph drawn as its key and each item's icon cut to what it draws.</summary>
    internal static List<WrittenPiece> Keyed(IReadOnlyList<WrittenPiece> paragraph, MessageLettering lettering, ContentLibrary content) =>
        paragraph.Select(piece =>
        {
            if (piece.Picture.Length == 0)
                return piece;
            Texture2D picture = content.LoadTexture(piece.Picture);
            (Control drawn, Vector2I size) = lettering.IsIcon(piece.Picture) ? Icon(picture) : Keycap(picture);
            return WrittenPiece.Of(drawn, size);
        }).ToList();

    /// <summary>
    /// The lines <paramref name="inked"/> stand on, top to bottom: what overlaps from top to bottom, one line; past
    /// <paramref name="most"/> lines, the last ones are taken as one, so every word is still among them.
    /// </summary>
    internal static List<Rect2> Rows(IEnumerable<Rect2> inked, int most)
    {
        var rows = new List<Rect2>();
        foreach (Rect2 rect in inked.Where(rect => rect.Size.X > 0 && rect.Size.Y > 0).OrderBy(rect => rect.Position.Y))
        {
            if (rows.Count > 0 && rect.Position.Y < rows[^1].End.Y)
                rows[^1] = rows[^1].Merge(rect);
            else
                rows.Add(rect);
        }

        if (rows.Count > most)
        {
            Rect2 last = rows.Skip(most - 1).Aggregate((above, below) => above.Merge(below));
            rows.RemoveRange(most - 1, rows.Count - most + 1);
            rows.Add(last);
        }

        return rows;
    }

    /// <summary>
    /// Has the band drawn on the visor's glass: its words drawn off screen at the screen's own size, which the glass's
    /// shader lays over the room it copies.
    /// </summary>
    private void OnGlass()
    {
        _view.AddChild(_inside);
        AddChild(_view);
        AddChild(new BackBufferCopy { Name = "Room", CopyMode = BackBufferCopy.CopyModeEnum.Viewport });
        var glass = new ShaderMaterial { Shader = new Shader { Code = VisorGlass.Code } };
        glass.SetShaderParameter("hud", _view.GetTexture());
        _glass.Material = glass;
        AddChild(_glass);
    }

    /// <summary>
    /// An item's icon as the cartridge draws it, cut to what it draws (so the words beside it stand as far from what
    /// shows) and drawn at <see cref="IconScale"/> of its size, on the screen's own pixels: smaller beside the words.
    /// </summary>
    private static (Control Icon, Vector2I Size) Icon(Texture2D picture)
    {
        Image image = ContentLibrary.PixelsOf(picture);
        Rect2I drawn = image.GetUsedRect();
        if (drawn.Size == Vector2I.Zero)
            drawn = new Rect2I(Vector2I.Zero, image.GetSize());
        var size = new Vector2I((int)Math.Ceiling(drawn.Size.X * IconScale), (int)Math.Ceiling(drawn.Size.Y * IconScale));
        var holder = new Control { Name = "Icon", Size = size, MouseFilter = MouseFilterEnum.Ignore };
        holder.AddChild(new TextureRect
        {
            Texture = ImageTexture.CreateFromImage(image.GetRegion(drawn)), Size = drawn.Size, Scale = new Vector2(IconScale, IconScale),
            MouseFilter = MouseFilterEnum.Ignore,
        });
        return (holder, size);
    }

    /// <summary>How large an item's icon is drawn in the band's words, of its own size.</summary>
    private const float IconScale = 2f / 3;

    /// <summary>
    /// A button's glyph as the title screen draws a button: a solid white key, its letters (the glyph's
    /// pixels that are not black) cut out of it, two pixels of key either side of them and one above and below, its
    /// corners cut. It stands in a line of words centred on their letters.
    /// </summary>
    private static (Control Key, Vector2I Size) Keycap(Texture2D glyph)
    {
        Image image = ContentLibrary.PixelsOf(glyph);
        int left = int.MaxValue, top = int.MaxValue, right = -1, bottom = -1;
        for (int y = 0; y < image.GetHeight(); y++)
        {
            for (int x = 0; x < image.GetWidth(); x++)
            {
                if (!Ink(image.GetPixel(x, y)))
                    continue;
                (left, top, right, bottom) = (Math.Min(left, x), Math.Min(top, y), Math.Max(right, x), Math.Max(bottom, y));
            }
        }

        if (right < 0)
            (left, top, right, bottom) = (0, 0, image.GetWidth() - 1, image.GetHeight() - 1);
        int width = right - left + 1 + 2 * KeySide, height = bottom - top + 1 + 2 * KeyTop;
        Image key = Image.CreateEmpty(width, height, false, Image.Format.Rgba8);
        key.Fill(Colors.White);
        foreach ((int x, int y) in new[] { (0, 0), (width - 1, 0), (0, height - 1), (width - 1, height - 1) })
            key.SetPixel(x, y, Colors.Transparent);
        for (int y = top; y <= bottom; y++)
        {
            for (int x = left; x <= right; x++)
            {
                if (Ink(image.GetPixel(x, y)))
                    key.SetPixel(x - left + KeySide, y - top + KeyTop, Colors.Transparent);
            }
        }

        var cap = new TextureRect { Name = "Key", Texture = ImageTexture.CreateFromImage(key), Size = new Vector2(width, height), MouseFilter = MouseFilterEnum.Ignore };
        return (cap, new Vector2I(width, height));

        static bool Ink(Color pixel) => pixel.A > 0 && pixel.Luminance > 0.05f;
    }

    /// <summary>
    /// Has the band follow the box's window, opened to <paramref name="radius"/> of <paramref name="fullRadius"/> lines:
    /// the window's first opening starts the band's clock, and the window closing from its fullest shuts the band.
    /// </summary>
    public void Open(int radius, int fullRadius)
    {
        if (_frame < 0 && radius > 0)
            _frame = 0;

        if (radius < _lastRadius && _closedAt < 0)
        {
            if (_sound.IsInsideTree())
                _sound.Play();
            _closedAt = _frame;
        }

        _lastRadius = radius;
        QueueRedraw();
    }

    /// <summary>One update of the band's own clock, once its window has begun to open.</summary>
    public void Step()
    {
        if (_frame < 0)
            return;
        _frame++;
        QueueRedraw();
    }

    /// <inheritdoc/>
    public override void _Draw() => DrawGlass();

    /// <summary>Sets the glass's shader to where the band's clock stands, and the words where the screen now has them.</summary>
    private void DrawGlass()
    {
        (SubViewport view, ColorRect glass) = (_view, _glass);
        float? closing = _closedAt < 0 ? null : (_frame - _closedAt) / 60f;
        GlassState state = VisorGlass.At(_frame / 60f, closing, _rows);
        glass.Visible = _frame >= 0 && (state.Shown || state.Ghost > 0.01f || state.Dot > 0.01f);
        _inside.Visible = glass.Visible;
        if (!glass.Visible)
            return;

        // The words are drawn at the screen's own size, placed as the band is on it, so the glass reads them pixel for pixel.
        Rect2 whole = ScreenLayer.WholeDisplayAround(this);
        (glass.Position, glass.Size) = (whole.Position, whole.Size);
        Viewport screen = GetViewport();
        Vector2 target = screen.GetTexture().GetSize();
        Transform2D toScreen = screen.GetFinalTransform() * GetGlobalTransformWithCanvas();
        (view.Size, view.CanvasTransform) = ((Vector2I)target, toScreen);
        Vector2 At(Vector2 point) => toScreen * point / target;
        Vector4 Span(Rect2 rect) { Vector2 from = At(rect.Position), to = At(rect.End); return new Vector4(from.X, from.Y, to.X, to.Y); }

        var material = (ShaderMaterial)glass.Material;
        int count = Math.Min(_rows.Count, VisorGlass.MostRows);
        var rows = new Vector4[VisorGlass.MostRows];
        var typed = new float[VisorGlass.MostRows];
        for (int row = 0; row < count; row++)
            (rows[row], typed[row]) = (Span(_rows[row]), state.Typed[row]);
        float middle = _top + _height / 2f, half = _height / 2f + 7;
        Vector2 pixel = At(Vector2.One) - At(Vector2.Zero);
        foreach ((string name, Variant value) in new (string, Variant)[]
                 {
                     ("open_y", state.Open), ("across", state.Across * _acrossMost), ("warm", _warm), ("gain", state.Gain), ("blur", state.Blur),
                     ("pull", state.Scale), ("picture", _item is null ? 1f : state.Picture), ("ghost", state.Ghost), ("dot_glow", state.Dot),
                     ("presence", state.Presence), ("shown", state.Shown ? 1f : 0f), ("jolt", state.Jolt), ("breath", state.Breath), ("rim", state.Rim), ("roll", state.Roll), ("grain", state.Grain),
                     ("spark", state.Letters.Turn), ("spark_glow", state.Letters.Glow), ("spark_share", VisorGlass.SparkShare),
                     ("flare", state.Letters.Flare), ("flare_glow", state.Letters.FlareGlow), ("flare_fading", state.Letters.Fading),
                     ("flare_share", VisorGlass.FlareShare),
                     ("pixel", pixel),
                     ("centre_y", At(new Vector2(0, middle)).Y), ("half_height", half * pixel.Y),
                     ("picture_rect", _item is null ? new Vector4(-1, -1, -1, -1) : Span(new Rect2(_module, new Vector2(ModuleSize, ModuleSize)))),
                     ("rows", rows), ("typed", typed), ("row_count", count),
                 })
            material.SetShaderParameter(name, value);
    }

    /// <summary>The module: the item as it lay in the room, in the pause screen's options box.</summary>
    private void DrawModule()
    {
        if (_item is not { } item)
            return;
        if (_box is { } box)
            _content.DrawTexture(box, _module);
        _content.DrawTexture(item, _module + (new Vector2I(ModuleSize, ModuleSize) - (Vector2I)item.GetSize()) / 2);
    }

    /// <summary>
    /// The pause screen's small letters (those it names items in), for a description: each letter white, drawn in the
    /// description's colour, with the few marks a description needs that the pause screen never writes drawn in their style.
    /// </summary>
    private sealed class SmallLetters
    {
        private const string File = "lettering/cut_7.json";

        /// <summary>A space's width, a line's pitch, the gap a paragraph leaves, and where a letter's ink lies in its cell.</summary>
        private const int Space = 3, Pitch = 8, ParagraphGap = 3, InkTop = 2, InkHeight = 5;

        /// <summary>The marks the pause screen's letters lack, each its rows of ink from the letters' top down.</summary>
        private static readonly (char Mark, string[] Rows)[] Marks =
        [
            ('.', ["", "", "", "", "#"]),
            (',', ["", "", "", "", "#", "#"]),
            ('\'', ["#", "#"]),
            ('9', [".##.", "#..#", ".###", "...#", ".##."]),
        ];

        private readonly ImageTexture _sheet;
        private readonly Vector2I _cell;
        private readonly Dictionary<char, (Rect2 Region, int Advance)> _letters = [];

        private SmallLetters(PixelFont font)
        {
            Image picture = ContentLibrary.PixelsOf(font.Picture);
            _cell = font.Cell;
            Image sheet = Image.CreateEmpty(picture.GetWidth() + Marks.Length * _cell.X, _cell.Y, false, Image.Format.Rgba8);
            for (int y = 0; y < Math.Min(picture.GetHeight(), _cell.Y); y++)
            {
                for (int x = 0; x < picture.GetWidth(); x++)
                {
                    if (picture.GetPixel(x, y).A > 0)
                        sheet.SetPixel(x, y, Colors.White);
                }
            }

            for (char character = '!'; character < '\u0250'; character++)
            {
                if (font.Has(character) && font.RegionOf(character) is { } region)
                    _letters[character] = (region, font.Advance(character));
            }

            int at = picture.GetWidth();
            foreach ((char mark, string[] rows) in Marks)
            {
                if (_letters.ContainsKey(mark))
                    continue;
                for (int row = 0; row < rows.Length; row++)
                {
                    for (int column = 0; column < rows[row].Length; column++)
                    {
                        if (rows[row][column] == '#')
                            sheet.SetPixel(at + column, InkTop + row, Colors.White);
                    }
                }

                _letters[mark] = (new Rect2(at, 0, _cell.X, _cell.Y), rows.Max(row => row.Length) + 1);
                at += _cell.X;
            }

            _sheet = ImageTexture.CreateFromImage(sheet);
        }

        /// <summary>The letters, or none where the assets have not the pause screen's.</summary>
        public static SmallLetters? Read(ContentLibrary content) => content.Has(File) ? new SmallLetters(PixelFont.Read(content, File)) : null;

        /// <summary>Whether every character of <paramref name="paragraph"/>'s words is one of the letters.</summary>
        public bool Writes(IReadOnlyList<WrittenPiece> paragraph) =>
            paragraph.All(piece => piece.Words.All(character => character == ' ' || _letters.ContainsKey(character)));

        /// <summary>
        /// Lays <paramref name="paragraphs"/> out on <paramref name="on"/> from <paramref name="at"/>, broken to
        /// <paramref name="line"/> pixels; a key or a picture among the words stands on its line, centred on the letters.
        /// </summary>
        /// <returns>The bottom of the last line's letters, and the widest line's width; each line's letters are added to <paramref name="lines"/>.</returns>
        public (int Bottom, int Width) Lay(Control on, IReadOnlyList<IReadOnlyList<WrittenPiece>> paragraphs, ContentLibrary content, Vector2I at, int line, List<Rect2> lines)
        {
            var drawn = new List<(Rect2 To, Rect2 From)>();
            int y = at.Y, widest = 0;
            foreach (IReadOnlyList<WrittenPiece> paragraph in paragraphs)
            {
                int x = 0;
                bool first = true;
                foreach (List<(string? Text, Control? Node, int Width)> word in Words(paragraph, content))
                {
                    int width = word.Sum(part => part.Width);
                    if (!first && x + Space + width > line)
                    {
                        lines.Add(new Rect2(at.X, y + InkTop, x, InkHeight));
                        (y, x, first) = (y + Pitch, 0, true);
                    }

                    if (!first)
                        x += Space;
                    foreach ((string? text, Control? node, int partWidth) in word)
                    {
                        if (node is not null)
                        {
                            node.Position = new Vector2(at.X + x, y + 1);
                            on.AddChild(node);
                            x += partWidth;
                            continue;
                        }

                        foreach (char character in text!)
                        {
                            (Rect2 region, int advance) = _letters[character];
                            drawn.Add((new Rect2(at.X + x, y, _cell.X, _cell.Y), region));
                            x += advance;
                        }
                    }

                    widest = Math.Max(widest, x);
                    first = false;
                }

                lines.Add(new Rect2(at.X, y + InkTop, x, InkHeight));
                y += Pitch + ParagraphGap;
            }

            on.Draw += () =>
            {
                foreach ((Rect2 to, Rect2 from) in drawn)
                    on.DrawTextureRectRegion(_sheet, to, from, DescriptionGrey);
            };
            return (y - Pitch - ParagraphGap + InkTop + InkHeight, widest);
        }

        /// <summary><paramref name="paragraph"/>'s words, broken at its spaces, each its parts: runs of letters, and keys and pictures joined to them.</summary>
        private List<List<(string? Text, Control? Node, int Width)>> Words(IReadOnlyList<WrittenPiece> paragraph, ContentLibrary content)
        {
            var words = new List<List<(string? Text, Control? Node, int Width)>>();
            List<(string? Text, Control? Node, int Width)>? current = null;
            void End()
            {
                if (current is { Count: > 0 })
                    words.Add(current);
                current = null;
            }

            foreach (WrittenPiece piece in paragraph)
            {
                if (piece.Drawn is { } node)
                {
                    (current ??= []).Add((null, node, piece.Size.X));
                }
                else if (piece.Picture.Length > 0)
                {
                    Texture2D picture = content.LoadTexture(piece.Picture);
                    (current ??= []).Add((null, new TextureRect { Texture = picture, MouseFilter = MouseFilterEnum.Ignore }, picture.GetWidth()));
                }
                else
                {
                    string[] parts = piece.Words.Split(' ');
                    for (int index = 0; index < parts.Length; index++)
                    {
                        if (index > 0)
                            End();
                        if (parts[index].Length > 0)
                            (current ??= []).Add((parts[index], null, parts[index].Sum(character => _letters[character].Advance)));
                    }
                }
            }

            End();
            return words;
        }
    }
}
