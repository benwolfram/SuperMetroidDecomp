using Engine.Content;
using Godot;

namespace Engine.Ui;

/// <summary>
/// A font of pictures: every character it has is one cell of a picture, all cells the same size, side by side in
/// one row in the order the font lists its characters. A space is a cell that shows nothing.
/// </summary>
/// <remarks>
/// <code>
/// { "picture": "text/fonts/small.png", "cell": { "width": 8, "height": 8 }, "characters": "ABCDEFG0123.,'!" }
/// </code>
/// A font may give "line_height", how far apart its lines lie, when that is not its cell's height.
/// </remarks>
public sealed class PixelFont
{
    private readonly string _file;
    private readonly Dictionary<char, int> _cells;
    private readonly Dictionary<char, int>? _widths;
    private readonly Dictionary<string, int> _kerning;
    private readonly Dictionary<char, (int Before, int After)> _blanks = [];
    private Image? _pixels;

    private PixelFont(string file, Texture2D picture, Vector2I cell, int lineHeight, Dictionary<char, int> cells, Dictionary<char, int>? widths,
        Dictionary<string, int> kerning)
    {
        _file = file;
        Picture = picture;
        Cell = cell;
        LineHeight = lineHeight;
        _cells = cells;
        _widths = widths;
        _kerning = kerning;
        Image image = picture.GetImage();
        if (image.GetFormat() != Image.Format.Rgba8)
            image.Convert(Image.Format.Rgba8);
        Lettering = new LabelSettings { Font = Bitmap(image), FontSize = cell.Y, FontColor = Colors.White };
    }

    /// <summary>Whether every letter is a cell wide, so that words lie on the grid of the font's cells.</summary>
    public bool IsMonospaced => _widths is null && _kerning.Count == 0;

    /// <summary>How far along a line <paramref name="character"/> takes the next one: its width, or a cell's.</summary>
    public int Advance(char character) => _widths is not null && _widths.TryGetValue(character, out int width) ? width : Cell.X;

    /// <summary>How wide <paramref name="line"/> is, in pixels.</summary>
    public int WidthOf(string line)
    {
        ArgumentNullException.ThrowIfNull(line);
        int width = 0;
        for (int index = 0; index < line.Length; index++)
        {
            width += Advance(line[index]);
            if (index > 0 && _kerning.TryGetValue(line.Substring(index - 1, 2), out int kerned))
                width += kerned;
        }

        return width;
    }

    /// <summary>
    /// How a text node draws in this font (#4829): a bitmap font of its cells, at their size. Its glyphs are drawn as the
    /// picture has them, colours and all, and a space is a cell's width of nothing.
    /// </summary>
    public LabelSettings Lettering { get; }

    /// <summary>The picture its characters are cells of.</summary>
    public Texture2D Picture { get; }

    /// <summary>The width and height of one character's cell, in pixels.</summary>
    public Vector2I Cell { get; }

    /// <summary>How far below one line the next begins, in pixels.</summary>
    public int LineHeight { get; }

    /// <summary>Reads the font in the data file at <paramref name="file"/>, a path within the assets tree.</summary>
    /// <exception cref="ContentException">The file is missing something, or its picture is not as wide as its characters need.</exception>
    public static PixelFont Read(ContentLibrary content, string file)
    {
        ArgumentNullException.ThrowIfNull(content);
        var data = new PixelFontData();
        content.ReadData(file, data.Deserialize);
        var cell = new Vector2I(data.Cell.Width, data.Cell.Height);
        if (cell.X <= 0 || cell.Y <= 0)
            throw new ContentException(file, "gives a cell that is not a positive number of pixels each way.");
        string characters = data.Characters;
        var cells = new Dictionary<char, int>();
        for (int index = 0; index < characters.Length; index++)
        {
            if (!cells.TryAdd(characters[index], index))
                throw new ContentException(file, $"lists the character \"{characters[index]}\" twice.");
        }

        Texture2D picture = content.LoadTexture(data.Picture);
        if (picture.GetWidth() < cell.X * characters.Length || picture.GetHeight() < cell.Y)
            throw new ContentException(file, $"lists {characters.Length} characters of {cell.X} by {cell.Y}, which its picture is too small to hold.");
        int lineHeight = data.LineHeight ?? cell.Y;
        if (lineHeight <= 0)
            throw new ContentException(file, "gives a line height that is not a positive number of pixels.");
        Dictionary<char, int>? widths = null;
        if (data.Widths is { } given)
        {
            if (given.Count != characters.Length || given.Any(width => width <= 0 || width > cell.X))
                throw new ContentException(file, $"gives {given.Count} widths for {characters.Length} characters, or a width that is not within a cell.");
            widths = [];
            for (int index = 0; index < characters.Length; index++)
                widths[characters[index]] = given[index];
        }

        var kerning = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach ((string pair, int pixels) in data.Kerning ?? [])
        {
            if (pair.Length != 2 || !cells.ContainsKey(pair[0]) || !cells.ContainsKey(pair[1]))
                throw new ContentException(file, $"kerns \"{pair}\", which is not a pair of its characters.");
            kerning[pair] = pixels;
        }

        return new PixelFont(file, picture, cell, lineHeight, cells, widths, kerning);
    }

    /// <summary>
    /// The font as one colour the text drawn in it gives, whatever colours its picture draws it in: each pixel the picture
    /// shows is white, as much as it shows, which the text server tints as it tints any font. A character it has no cell
    /// for is drawn in <paramref name="fallback"/>, if one is given.
    /// </summary>
    public FontFile Tintable(Font? fallback = null)
    {
        Image image = Picture.GetImage();
        if (image.GetFormat() != Image.Format.Rgba8)
            image.Convert(Image.Format.Rgba8);
        var tinted = Image.CreateEmpty(image.GetWidth(), image.GetHeight(), false, Image.Format.La8);
        for (int y = 0; y < image.GetHeight(); y++)
        {
            for (int x = 0; x < image.GetWidth(); x++)
                tinted.SetPixel(x, y, new Color(1, 1, 1, image.GetPixel(x, y).A));
        }

        FontFile font = Bitmap(tinted);
        if (fallback is not null)
            font.Fallbacks = [fallback];
        return font;
    }

    /// <summary>
    /// The cells as a bitmap font, built as Godot builds one from a BMFont file: each character's glyph is its cell of
    /// <paramref name="image"/>, the glyph's index its character, its top at the line's top and its advance its width,
    /// kerned as the font is. An image in RGBA the text server draws as it is, not tinted.
    /// </summary>
    private FontFile Bitmap(Image image)
    {
        Vector2I cell = Cell;
        var font = new FontFile
        {
            FixedSize = cell.Y,
            FixedSizeScaleMode = TextServer.FixedSizeScaleMode.Disable,
            Antialiasing = TextServer.FontAntialiasing.None,
            Hinting = TextServer.Hinting.None,
            SubpixelPositioning = TextServer.SubpixelPositioning.Disabled,
            GenerateMipmaps = false,
            MultichannelSignedDistanceField = false,
            AllowSystemFallback = false,
        };
        var size = new Vector2I(cell.Y, 0);
        font.SetTextureImage(0, size, 0, image);
        font.SetCacheAscent(0, cell.Y, cell.Y);
        font.SetCacheDescent(0, cell.Y, 0);
        foreach ((char character, int index) in _cells)
        {
            font.SetGlyphAdvance(0, cell.Y, character, new Vector2(Advance(character), 0));
            font.SetGlyphOffset(0, size, character, new Vector2(0, -cell.Y));
            font.SetGlyphSize(0, size, character, new Vector2(cell.X, cell.Y));
            font.SetGlyphUVRect(0, size, character, new Rect2(index * cell.X, 0, cell.X, cell.Y));
            font.SetGlyphTextureIdx(0, size, character, 0);
        }

        if (!_cells.ContainsKey(' '))
        {
            font.SetGlyphAdvance(0, cell.Y, ' ', new Vector2(Advance(' '), 0));
            font.SetGlyphTextureIdx(0, size, ' ', -1);
        }

        foreach ((string pair, int pixels) in _kerning)
            font.SetKerning(0, cell.Y, new Vector2I(pair[0], pair[1]), new Vector2(pixels, 0));
        return font;
    }

    /// <summary>Whether the font can show <paramref name="character"/>: it has a cell for it, or it is a space.</summary>
    public bool Has(char character) => character == ' ' || _cells.ContainsKey(character);

    /// <summary>
    /// How many of <paramref name="character"/>'s columns are blank before its first lit pixel and after its last:
    /// the room a letter carries beside it. A space, or a letter with nothing lit, is blank all through its cell.
    /// </summary>
    /// <exception cref="ContentException">The font has no such character.</exception>
    public (int Before, int After) BlankBeside(char character)
    {
        if (_blanks.TryGetValue(character, out (int Before, int After) known))
            return known;
        if (RegionOf(character) is not { } region)
            return _blanks[character] = (Cell.X, Cell.X);
        _pixels ??= ContentLibrary.PixelsOf(Picture);

        int left = (int)region.Position.X, first = Cell.X, last = -1;
        for (int x = 0; x < Cell.X; x++)
        {
            for (int y = 0; y < Cell.Y; y++)
            {
                Color pixel = _pixels.GetPixel(left + x, y);
                if (pixel.A > 0 && pixel.Luminance > 0.05f)
                    (first, last) = (Math.Min(first, x), x);
            }
        }

        return _blanks[character] = last < 0 ? (Cell.X, Cell.X) : (first, Cell.X - 1 - last);
    }

    /// <summary>The part of the picture that is <paramref name="character"/>; null for a space, which shows nothing.</summary>
    /// <exception cref="ContentException">The font has no such character.</exception>
    public Rect2? RegionOf(char character)
    {
        if (character == ' ')
            return null;
        if (!_cells.TryGetValue(character, out int cell))
            throw new ContentException(_file, $"has no character \"{character}\" (U+{(int)character:X4}).");
        return new Rect2(cell * Cell.X, 0, Cell.X, Cell.Y);
    }
}
