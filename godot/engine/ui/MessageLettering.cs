using Engine.Content;
using Godot;

namespace Engine.Ui;

/// <summary>
/// What a written message (<see cref="WrittenMessage"/>) is drawn with, and how it is laid out: its title in the title's
/// font, centred on the box's first line; under it, after a line left empty, each paragraph broken into lines between
/// its words, as many as the box's width holds, each centred, a line left empty between paragraphs; a picture or
/// something the game drew among the words lying on the line's foot, and the line as tall as the tallest of them. The box is as wide as the style says and
/// as tall as its words, its edge all round them; its ground is a cell of the box's picture, repeated.
/// </summary>
/// <remarks>
/// It is read from the message style's <c>written</c> group: <c>title_font</c> and <c>text_font</c>, the fonts'
/// data files; <c>box</c>, the picture of a cell of the box; <c>width</c>, the box's width, and <c>margin</c>, its edge
/// about the words, in pixels; <c>glyphs</c>, the picture of each control's glyph by the control's name; and
/// <c>icons</c>, the picture of each message's item's icon by the message's name.
/// </remarks>
public sealed class MessageLettering
{
    private readonly Dictionary<string, string> _glyphs = [];
    private readonly Dictionary<string, string> _icons = [];

    private MessageLettering()
    {
    }

    /// <summary>The title's font's data file.</summary>
    public string TitleFont { get; private init; } = "";

    /// <summary>The words' font's data file.</summary>
    public string TextFont { get; private init; } = "";

    /// <summary>The picture of a cell of the box.</summary>
    public string BoxCell { get; private init; } = "";

    /// <summary>The box's width, in pixels.</summary>
    public int Width { get; private init; }

    /// <summary>The box's edge about its words, in pixels.</summary>
    public int Margin { get; private init; }

    /// <summary>Reads the lettering from its group of the message style.</summary>
    /// <exception cref="ContentException">A value is missing or cannot be what it must be.</exception>
    public static MessageLettering From(MessageLetteringData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        var lettering = new MessageLettering
        {
            TitleFont = data.TitleFont,
            TextFont = data.TextFont,
            BoxCell = data.Box,
            Width = data.Width,
            Margin = data.Margin,
        };
        if (lettering.Margin < 0 || lettering.Width <= 2 * lettering.Margin)
            throw new InvalidDataException("A message box's lettering has a box with no room within its edge for words.");
        foreach ((string control, string picture) in data.Glyphs)
            lettering._glyphs.Add(control, picture);
        foreach ((string message, string picture) in data.Icons)
            lettering._icons.Add(message, picture);
        return lettering;
    }

    /// <summary>The picture of the glyph of <paramref name="control"/>; null for a control the lettering draws none of.</summary>
    public string? GlyphOf(string control) => _glyphs.GetValueOrDefault(control);

    /// <summary>Whether <paramref name="picture"/> is an item's icon, not a button's glyph.</summary>
    public bool IsIcon(string picture) => _icons.ContainsValue(picture);

    /// <summary>The picture of the icon of the item <paramref name="message"/> announces.</summary>
    /// <exception cref="InvalidOperationException">The lettering has no icon for the message.</exception>
    public string IconOf(string message) =>
        _icons.TryGetValue(message, out string? icon) ? icon : throw new InvalidOperationException($"The lettering has no icon for the message \"{message}\".");

    /// <summary>
    /// Lays <paramref name="message"/> out in its box: the box, its size its own, with the words and pictures in it.
    /// </summary>
    /// <param name="message">The message.</param>
    /// <param name="content">Where the fonts and the pictures are loaded from.</param>
    /// <exception cref="InvalidOperationException">A word, or a picture with the words joined to it, is wider than the box's line.</exception>
    public Control Lay(WrittenMessage message, ContentLibrary content)
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(content);
        PixelFont title = PixelFont.Read(content, TitleFont), text = PixelFont.Read(content, TextFont);
        int line = Width - 2 * Margin;
        var placed = new List<(Control Node, Vector2I At)>();
        int y = Margin;

        var titleText = new PixelText { Font = title, Text = message.Title };
        placed.Add((titleText, new Vector2I((Width - message.Title.Length * title.Cell.X) / 2, y)));
        y += title.Cell.Y;
        foreach (IReadOnlyList<WrittenPiece> paragraph in message.Lines)
        {
            // A line left empty before each paragraph.
            y += text.Cell.Y;
            y = LayRows(paragraph, text, content, new Vector2I(Margin, y), line, centred: true, placed);
        }

        y += Margin;
        var box = new Control { Name = "WrittenMessage", Size = new Vector2(Width, y), MouseFilter = Control.MouseFilterEnum.Ignore, TextureFilter = CanvasItem.TextureFilterEnum.Nearest };
        box.AddChild(new TextureRect
        {
            Name = "Box", Texture = content.LoadTexture(BoxCell), StretchMode = TextureRect.StretchModeEnum.Tile, Size = box.Size,
            MouseFilter = Control.MouseFilterEnum.Ignore,
        });
        foreach ((Control node, Vector2I at) in placed)
        {
            node.Position = at;
            box.AddChild(node);
        }

        return box;
    }

    /// <summary>
    /// Lays <paramref name="paragraph"/> in rows from <paramref name="at"/> down, each as wide as <paramref name="line"/>
    /// at most, centred on it or from its left, <paramref name="rowGap"/> apart, adding each piece's node and where it
    /// lies to <paramref name="placed"/>; a picture or something drawn lies on its row's foot, the row as tall as the
    /// tallest of its pieces. Says how far down the last row ends.
    /// <para>
    /// Given the height of the words' <paramref name="ink"/> (their letters, not the rows under them), the rows are
    /// the words' height instead and keep one pitch, and a picture is centred on the letters, reaching into the gaps
    /// about its row; a gap widens only where it would leave less than <see cref="Clearance"/> pixels between a
    /// picture and the row beside it.
    /// </para>
    /// </summary>
    /// <exception cref="InvalidOperationException">A word, or a picture with the words joined to it, is wider than the line.</exception>
    internal static int LayRows(IReadOnlyList<WrittenPiece> paragraph, PixelFont text, ContentLibrary content, Vector2I at, int line, bool centred,
        List<(Control Node, Vector2I At)> placed, int rowGap = 0, int ink = 0)
    {
        int y = at.Y, lastBottom = 0;
        bool first = true;
        List<List<Word>> rows = Rows(Words(paragraph, text, content), line, text.Cell.X);

        foreach (List<Word> row in rows)
        {
            int width = row.Sum(word => word.Width) + (row.Count - 1) * text.Cell.X;
            List<Piece> pieces = row.SelectMany(word => word.Pieces).ToList();
            int height = ink > 0 ? text.Cell.Y : pieces.Max(piece => piece.Height);
            int Offset(Piece piece) => ink > 0
                ? piece.Node is PixelText ? 0 : (int)Math.Floor((ink - piece.Height) / 2f)
                : height - piece.Height;

            if (ink > 0)
            {
                // The ink of this row and the row above it, each from its own top: letters from nought to the ink's
                // height, a picture as far as it reaches.
                int top = pieces.Min(piece => Math.Min(0, Offset(piece)));
                int bottom = pieces.Max(piece => piece.Node is PixelText ? ink : Offset(piece) + piece.Height);
                int gap = (first ? text.Cell.Y + rowGap - ink : text.Cell.Y + rowGap - lastBottom) + top;
                y += Math.Max(0, Clearance - gap);
                lastBottom = Math.Max(ink, bottom);
                first = false;
            }

            int x = at.X + (centred ? (line - width) / 2 : 0);
            for (int index = 0; index < row.Count; index++)
            {
                Piece? previous = null;
                foreach (Piece piece in row[index].Pieces)
                {
                    // Letters joined to a picture ("X." after a key) keep a clear pixel from it, beyond their own blank columns.
                    if (ink > 0 && previous is not null && (previous.Node is PixelText) != (piece.Node is PixelText))
                    {
                        int blank = previous.Node is PixelText { Text: var last } ? text.BlankBeside(last[^1]).After
                            : piece.Node is PixelText { Text: var next } ? text.BlankBeside(next[0]).Before : 0;
                        x += Math.Max(0, Joined - blank);
                    }

                    placed.Add((piece.Node, new Vector2I(x, y + Offset(piece))));
                    x += piece.Width;
                    previous = piece;
                }

                // Words centred on their letters stand half a cell of clear space from a picture beside them, counted
                // from the letters' lit pixels (a letter carries blank columns of its own) to the picture's edge.
                if (index + 1 < row.Count)
                {
                    Control before = row[index].Pieces[^1].Node, after = row[index + 1].Pieces[0].Node;
                    x += ink > 0 && (before is not PixelText || after is not PixelText)
                        ? text.Cell.X / 2 - (before is PixelText { Text: var last } ? text.BlankBeside(last[^1]).After : 0)
                            - (after is PixelText { Text: var next } ? text.BlankBeside(next[0]).Before : 0)
                        : text.Cell.X;
                }
            }

            y += height + rowGap;
        }

        // A last row's picture reaching below it pushes its end down as far, keeping the rows' own room under it.
        return y - rowGap + (ink > 0 ? Math.Max(0, lastBottom - ink) : 0);
    }

    /// <summary>The fewest pixels left between a picture and the ink of the row beside it, when rows keep one pitch.</summary>
    private const int Clearance = 2;

    /// <summary>The fewest clear pixels between a picture and the letters joined to it with no space.</summary>
    private const int Joined = 1;

    /// <summary>A piece of a line as it is drawn: its node, its width and its height.</summary>
    private sealed record Piece(Control Node, int Width, int Height);

    /// <summary>A word: pieces with no space between them (words and the pictures joined to them), and its width.</summary>
    private sealed record Word(List<Piece> Pieces)
    {
        public int Width => Pieces.Sum(piece => piece.Width);
    }

    /// <summary>The words of <paramref name="paragraph"/>, broken at its spaces; a picture, or something the game drew, is joined to the words beside it with none between.</summary>
    private static List<Word> Words(IReadOnlyList<WrittenPiece> paragraph, PixelFont font, ContentLibrary content)
    {
        var words = new List<Word>();
        Word? current = null;
        void Add(Piece piece)
        {
            current ??= new Word([]);
            current.Pieces.Add(piece);
        }

        void End()
        {
            if (current is { Pieces.Count: > 0 })
                words.Add(current);
            current = null;
        }

        foreach (WrittenPiece piece in paragraph)
        {
            if (piece.Drawn is { } drawn)
            {
                Add(new Piece(drawn, piece.Size.X, piece.Size.Y));
                continue;
            }

            if (piece.Picture.Length > 0)
            {
                Texture2D picture = content.LoadTexture(piece.Picture);
                Add(new Piece(new TextureRect { Texture = picture, MouseFilter = Control.MouseFilterEnum.Ignore }, picture.GetWidth(), picture.GetHeight()));
                continue;
            }

            string[] parts = piece.Words.Split(' ');
            for (int index = 0; index < parts.Length; index++)
            {
                if (index > 0)
                    End();
                if (parts[index].Length > 0)
                    Add(new Piece(new PixelText { Font = font, Text = parts[index] }, parts[index].Length * font.Cell.X, font.Cell.Y));
            }
        }

        End();
        return words;
    }

    /// <summary>The words laid in rows as wide as <paramref name="line"/>, a space of <paramref name="space"/> between each two of a row.</summary>
    private static List<List<Word>> Rows(List<Word> words, int line, int space)
    {
        var rows = new List<List<Word>>();
        var row = new List<Word>();
        int width = 0;
        foreach (Word word in words)
        {
            if (word.Width > line)
                throw new InvalidOperationException($"A word of a written message is {word.Width} pixels wide, wider than its box's line of {line}.");
            if (row.Count > 0 && width + space + word.Width > line)
            {
                rows.Add(row);
                (row, width) = ([], 0);
            }

            width += (row.Count > 0 ? space : 0) + word.Width;
            row.Add(word);
        }

        if (row.Count > 0)
            rows.Add(row);
        return rows;
    }
}
