using Engine.Content;
using Engine.Core;
using Engine.Ui;
using Godot;

namespace Game.Menus;

/// <summary>
/// The pieces the pause screen's options page is drawn with, which its CONFIGURATION page (<see cref="PauseOptionsLook"/>)
/// and the pages under MODS (<see cref="ModsMode"/>) both draw with (<see cref="OptionsDress"/>): its frame, cut from the
/// pause screen's pictures; its rows' and headings' letterings, with the figures and marks drawn for them; its words'
/// white, lit and dim; the band behind a row chosen; and a group's heading with the line after it. Nothing of it is the
/// cartridge's.
/// </summary>
public sealed class OptionsPieces
{
    /// <summary>A character's cell, which the frame and its pieces are laid out in.</summary>
    public const int Cell = 8;

    /// <summary>
    /// The colours that are not the pause screen's own: an ON's green; the band behind the row chosen; a group's
    /// heading, the box's own lilac, and the line after it; and the rule under a page's rows, a grey darker than its words.
    /// </summary>
    public static readonly Color On = new("#58e858"), Band = new("#2c1e58"), GroupWords = new("#d69cde"), GroupLine = new("#4a3a78"), Rule = new("#636363");

    /// <summary>The marks saying rows are hidden above, and below.</summary>
    public static readonly string[] ScrollUp = ["00100", "01110", "11111"], ScrollDown = ["11111", "01110", "00100"];

    /// <summary>
    /// The figures and marks drawn for the equipment page's letterings, as rows of pixels from the top of their letters,
    /// which stand on a cell's third to seventh rows; a comma reaches the row under them.
    /// </summary>
    private static readonly Dictionary<char, string[]> Drawn = new()
    {
        ['0'] = ["0110", "1001", "1001", "1001", "0110"], ['1'] = ["0010", "0110", "0010", "0010", "0111"],
        ['2'] = ["1110", "0001", "0110", "1000", "1111"], ['3'] = ["1110", "0001", "0110", "0001", "1110"],
        ['4'] = ["1010", "1010", "1111", "0010", "0010"], ['5'] = ["1111", "1000", "1110", "0001", "1110"],
        ['6'] = ["0110", "1000", "1110", "1001", "0110"], ['7'] = ["1111", "0001", "0010", "0100", "0100"],
        ['8'] = ["0110", "1001", "0110", "1001", "0110"], ['9'] = ["0110", "1001", "0111", "0001", "0110"],
        ['>'] = ["100", "110", "111", "110", "100"], ['+'] = ["000", "010", "111", "010", "000"],
        [':'] = ["0", "1", "0", "1", "0"], ['.'] = ["0", "0", "0", "0", "1"], ['/'] = ["0001", "0001", "0010", "0100", "1000"],
        ['('] = ["01", "10", "10", "10", "01"], [')'] = ["10", "01", "01", "01", "10"], ['%'] = ["1001", "0010", "0100", "1001", "0000"],
        [','] = ["0", "0", "0", "0", "1", "1"], ['\''] = ["1", "1", "0", "0", "0"], ['"'] = ["101", "101", "000", "000", "000"],
        ['!'] = ["1", "1", "1", "0", "1"], ['?'] = ["110", "001", "010", "000", "010"], [';'] = ["0", "1", "0", "1", "1"],
    };

    private readonly GameSession _session;
    private readonly Dictionary<(Font, Color), LabelSettings> _letterings = [];

    /// <summary>
    /// The pieces of <paramref name="dress"/>, for <paramref name="session"/>: the equipment page's letterings, which have no
    /// figures, nor marks but the hyphen and the full stop; those are drawn to stand with their letters, and any other
    /// character they lack is written in the menus' small lettering.
    /// </summary>
    public OptionsPieces(GameSession session, OptionsDress dress)
    {
        ArgumentNullException.ThrowIfNull(dress);
        _session = session ?? throw new ArgumentNullException(nameof(session));
        Pictures = dress.Pictures;
        White = new Color(Pictures.Letters);
        Lit = new Color(Pictures.Label.Lit.Field);
        Dim = new Color(Pictures.Label.Dim.Field);
        RowsLetters = PixelFont.Read(session.Content, dress.RowsLettering);
        Rows = WithDrawn(RowsLetters.Tintable(OptionsMenuLook.SmallFont));
        Headings = WithDrawn(PixelFont.Read(session.Content, dress.HeadingsLettering).Tintable(OptionsMenuLook.SmallFont));
    }

    /// <summary>The pause screen's pictures of its options page.</summary>
    public OptionsPageData Pictures { get; }

    /// <summary>The rows' lettering as its picture draws it, and as a font; and the headings' lettering as a font.</summary>
    public PixelFont RowsLetters { get; }

    /// <inheritdoc cref="RowsLetters"/>
    public Font Rows { get; }

    /// <inheritdoc cref="RowsLetters"/>
    public Font Headings { get; }

    /// <summary>The words' colours: white, lit as a row chosen's, and dim.</summary>
    public Color White { get; }

    /// <inheritdoc cref="White"/>
    public Color Lit { get; }

    /// <inheritdoc cref="White"/>
    public Color Dim { get; }

    /// <summary>The picture at <paramref name="file"/>.</summary>
    public Texture2D Picture(string file) => _session.Content.LoadTexture(file);

    /// <summary>The pause screen's frame at <paramref name="place"/>, its edges tiled.</summary>
    public NinePatchRect Frame(Rect2I place) => new()
    {
        Name = "Frame", Texture = Picture(Pictures.Frame), Position = place.Position, Size = place.Size,
        PatchMarginLeft = Cell, PatchMarginTop = Cell, PatchMarginRight = Cell, PatchMarginBottom = Cell,
        AxisStretchHorizontal = NinePatchRect.AxisStretchMode.Tile, AxisStretchVertical = NinePatchRect.AxisStretchMode.Tile,
        TextureFilter = CanvasItem.TextureFilterEnum.Nearest, MouseFilter = Control.MouseFilterEnum.Ignore,
    };

    /// <summary>How wide <paramref name="words"/> are in <paramref name="font"/>, in capitals, as they are written.</summary>
    public static int WidthOf(Font font, string words) => (int)font.GetStringSize(words.ToUpperInvariant(), HorizontalAlignment.Left, -1, Cell).X;

    /// <summary><paramref name="words"/> broken between words into lines no wider than <paramref name="width"/> in <paramref name="font"/>; a word wider than a line has one to itself.</summary>
    public static IReadOnlyList<string> Wrapped(Font font, string words, int width)
    {
        ArgumentNullException.ThrowIfNull(words);
        var lines = new List<string>();
        foreach (string word in words.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (lines.Count > 0 && WidthOf(font, $"{lines[^1]} {word}") <= width)
                lines[^1] += " " + word;
            else
                lines.Add(word);
        }

        return lines;
    }

    /// <summary>Words in <paramref name="font"/> and <paramref name="colour"/>, in capitals, their top left at (<paramref name="x"/>, <paramref name="y"/>).</summary>
    public Label Written(string name, string words, Font font, Color colour, int x, int y)
    {
        ArgumentNullException.ThrowIfNull(words);
        if (!_letterings.TryGetValue((font, colour), out LabelSettings? lettering))
            _letterings[(font, colour)] = lettering = new LabelSettings { Font = font, FontSize = Cell, FontColor = colour };
        return new Label
        {
            Name = name, Text = words.ToUpperInvariant(), LabelSettings = lettering, Position = new Vector2(x, y),
            MouseFilter = Control.MouseFilterEnum.Ignore, TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
        };
    }

    /// <summary>A rectangle of <paramref name="colour"/> at <paramref name="place"/>.</summary>
    public static ColorRect Rect(string name, Rect2I place, Color colour) => new()
    {
        Name = name, Color = colour, Position = place.Position, Size = place.Size, MouseFilter = Control.MouseFilterEnum.Ignore,
    };

    /// <summary>Where a page's heading in the large lettering stands down, and the short rule under it, as wide as it is.</summary>
    public const int HeadingY = 14, HeadingRuleY = 34, HeadingRuleWidth = 48;

    /// <summary>
    /// Lays <paramref name="words"/> in <paramref name="parent"/> as a page's heading where the menus have no frame about
    /// it: in the large lettering, outlined, across the middle of the standard screen, over a short lilac rule.
    /// </summary>
    public static void AddPageHeading(Node parent, string words)
    {
        ArgumentNullException.ThrowIfNull(parent);
        (Node2D headed, int width) = TitleRestLook.Tight("Heading", words, OptionsMenuLook.Lettering.Large, 0, HeadingY);
        headed.Position = headed.Position with { X = (OptionsMenuLook.ScreenWidth - width) / 2 };
        parent.AddChild(headed);
        parent.AddChild(Rect("HeadingRule", new Rect2I((OptionsMenuLook.ScreenWidth - HeadingRuleWidth) / 2, HeadingRuleY, HeadingRuleWidth, 1), GroupWords));
    }

    /// <summary>A group's heading in <paramref name="parent"/>: its name, its left at <paramref name="x"/>, and a line after it to <paramref name="end"/>.</summary>
    public void AddGroupHeading(Control parent, string heading, int x, int y, int end)
    {
        ArgumentNullException.ThrowIfNull(parent);
        int words = WidthOf(Rows, heading);
        parent.AddChild(Written($"Group{heading}", heading, Rows, GroupWords, x, y));
        parent.AddChild(Rect("GroupLine", new Rect2I(x + words + 4, y + 4, Math.Max(0, end - x - words - 6), 1), GroupLine));
    }

    /// <summary>A small picture drawn from rows of pixels (1 <paramref name="colour"/>, white where none is given), its top left at (<paramref name="x"/>, <paramref name="y"/>).</summary>
    public Sprite2D Dots(string name, string[] rows, int x, int y, Color? colour = null)
    {
        ArgumentNullException.ThrowIfNull(rows);
        var image = Image.CreateEmpty(rows.Max(row => row.Length), rows.Length, false, Image.Format.Rgba8);
        for (int line = 0; line < rows.Length; line++)
        {
            for (int at = 0; at < rows[line].Length; at++)
            {
                if (rows[line][at] != '0')
                    image.SetPixel(at, line, colour ?? White);
            }
        }

        return new Sprite2D
        {
            Name = name, Texture = ImageTexture.CreateFromImage(image), Centered = false, Position = new Vector2(x, y),
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
        };
    }

    /// <summary>
    /// <paramref name="font"/> with the figures and marks drawn for the equipment page's letterings (<see cref="Drawn"/>)
    /// that it lacks, each a pixel wider than its picture, on a picture of their own. They are the font's own, not a
    /// font it falls back on: Godot writes a character a font lacks among its letters in the last font it falls back on.
    /// </summary>
    private static FontFile WithDrawn(FontFile font)
    {
        // The equipment page's letterings kern the pairs its own words were laid with (BOMB's O and M a pixel apart);
        // these fonts write other words, which keep the lettering's one gap between every pair.
        font.ClearKerningMap(0, font.FixedSize);
        // The font's own characters, not those of the fonts it falls back on, which it says it has too.
        Rid own = font.GetRids()[0];
        char[] characters = [.. Drawn.Keys.Where(character => !TextServerManager.GetPrimaryInterface().FontHasChar(own, character))];
        var image = Image.CreateEmpty(Math.Max(1, characters.Length) * Cell, Cell, false, Image.Format.La8);
        var size = new Vector2I(Cell, 0);
        int picture = font.GetTextureCount(0, size);
        for (int index = 0; index < characters.Length; index++)
        {
            char character = characters[index];
            string[] rows = Drawn[character];
            for (int row = 0; row < rows.Length; row++)
            {
                for (int column = 0; column < rows[row].Length; column++)
                    image.SetPixel(index * Cell + column, row + 2, new Color(1, 1, 1, rows[row][column] == '1' ? 1 : 0));
            }

            font.SetGlyphAdvance(0, Cell, character, new Vector2(rows[0].Length + 1, 0));
            font.SetGlyphOffset(0, size, character, new Vector2(0, -Cell));
            font.SetGlyphSize(0, size, character, new Vector2(Cell, Cell));
            font.SetGlyphUVRect(0, size, character, new Rect2(index * Cell, 0, Cell, Cell));
            font.SetGlyphTextureIdx(0, size, character, picture);
        }

        font.SetTextureImage(0, size, picture, image);
        return font;
    }
}
