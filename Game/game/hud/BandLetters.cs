using Engine.Content;
using Engine.Core;
using Engine.Ui;
using Godot;

namespace Game;

/// <summary>
/// The letters of a size of words on the visor's band, and how they are laid: a lettering, and another with the marks it has
/// not; how wide a space is; and how far one line lies from the next. Their ink lies in their cells where the lettering's
/// capitals stand (<see cref="PixelFont.Capitals"/>).
/// </summary>
/// <param name="Font">The lettering.</param>
/// <param name="Marks">The lettering of the marks it has not; none where it lacks none.</param>
/// <param name="Space">How wide a space is.</param>
/// <param name="LineGap">How far apart a line's letters are from the next line's.</param>
public sealed record BandLetters(PixelFont Font, PixelFont? Marks, int Space, int LineGap)
{
    /// <summary>Where the lettering's capitals stand in their cells.</summary>
    private (int Top, int Height) Capitals => Font.Capitals ?? throw new InvalidOperationException("A lettering of the visor's band does not say where its capitals stand.");

    /// <summary>How far down a cell its letters begin, an accent over them aside.</summary>
    public int InkTop => Capitals.Top;

    /// <summary>How tall its letters are.</summary>
    public int InkHeight => Capitals.Height;

    private PixelFont FontOf(char character) => Marks is { } marks && !Font.Has(character) ? marks : Font;

    /// <summary>How wide <paramref name="word"/> is.</summary>
    public int WidthOf(string word)
    {
        ArgumentNullException.ThrowIfNull(word);
        return word.Sum(character => FontOf(character).Advance(character));
    }

    /// <summary>
    /// Lays <paramref name="paragraphs"/> on <paramref name="on"/> from <paramref name="at"/>, the top left of the first line's
    /// letters, each broken between its words where <paramref name="width"/> needs, <paramref name="paragraphGap"/> further
    /// between two of them, the words in <paramref name="colour"/>, first read in <paramref name="chozo"/>'s glyphs where it is
    /// given. What is drawn among the words is centred on its line's letters, and makes the line as tall as it is. Gives each
    /// line's place.
    /// </summary>
    /// <exception cref="InvalidOperationException">A word is wider than a line.</exception>
    public List<Rect2I> Lay(Control on, IReadOnlyList<IReadOnlyList<BandPiece>> paragraphs, Vector2I at, int width, int paragraphGap, Color colour, ChozoScript? chozo = null)
    {
        ArgumentNullException.ThrowIfNull(on);
        ArgumentNullException.ThrowIfNull(paragraphs);
        var lines = new List<Rect2I>();
        int y = at.Y;
        foreach (IReadOnlyList<BandPiece> paragraph in paragraphs)
        {
            foreach (List<List<BandPiece>> line in Lines(Words(paragraph), width))
            {
                int tall = Math.Max(InkHeight, line.SelectMany(word => word).Max(piece => piece.Size.Y));
                int x = at.X;
                foreach (List<BandPiece> word in line)
                {
                    foreach (BandPiece piece in word)
                    {
                        Control node = piece.Drawn ?? new BandWord(this, piece.Words, colour, chozo);
                        node.Position = new Vector2(x, piece.Drawn is null ? y + (tall - InkHeight) / 2 - InkTop : y + (tall - piece.Size.Y) / 2);
                        on.AddChild(node);
                        x += WidthOf(piece);
                    }

                    x += Space;
                }

                lines.Add(new Rect2I(at.X, y, x - Space - at.X, tall));
                y += tall + LineGap;
            }

            y += paragraphGap;
        }

        return lines;
    }

    private int WidthOf(BandPiece piece) => piece.Drawn is null ? WidthOf(piece.Words) : piece.Size.X;

    /// <summary>
    /// The row under the lowest its letters' ink can reach on <paramref name="line"/>, a line <see cref="Lay"/> gave: the foot
    /// of their cells, which a comma's tail reaches below the letters; or the line's own foot, where that is lower.
    /// </summary>
    public int InkFoot(Rect2I line) =>
        Math.Max(line.End.Y, line.Position.Y + (line.Size.Y - InkHeight) / 2 - InkTop + Math.Max(Font.Cell.Y, Marks?.Cell.Y ?? 0));

    /// <summary><paramref name="paragraph"/>'s words, broken at its spaces, each its pieces: what is drawn is joined to the words beside it with none between.</summary>
    private static List<List<BandPiece>> Words(IReadOnlyList<BandPiece> paragraph)
    {
        var words = new List<List<BandPiece>>();
        bool open = false;
        void Add(BandPiece piece)
        {
            if (!open)
                words.Add([]);
            words[^1].Add(piece);
            open = true;
        }

        foreach (BandPiece piece in paragraph)
        {
            if (piece.Drawn is not null)
            {
                Add(piece);
                continue;
            }

            string[] parts = piece.Words.Split(' ');
            for (int part = 0; part < parts.Length; part++)
            {
                open &= part == 0;
                if (parts[part].Length > 0)
                    Add(new BandPiece(parts[part]));
            }
        }

        return words;
    }

    private List<List<List<BandPiece>>> Lines(List<List<BandPiece>> words, int width)
    {
        var lines = new List<List<List<BandPiece>>>();
        int x = 0;
        foreach (List<BandPiece> word in words)
        {
            int wide = word.Sum(WidthOf);
            if (wide > width)
                throw new InvalidOperationException($"A word of a message on the visor is {wide} pixels wide, wider than its line of {width}.");
            if (lines.Count == 0 || x + Space + wide > width)
            {
                lines.Add([]);
                x = -Space;
            }

            lines[^1].Add(word);
            x += Space + wide;
        }

        return lines;
    }

    /// <summary>Where the ink of each letter of <paramref name="word"/> lies, from its first letter's cell's corner, accents and all.</summary>
    internal IEnumerable<Rect2I> Inked(string word)
    {
        int x = 0;
        foreach (char character in word)
        {
            PixelFont font = FontOf(character);
            if (font.RegionOf(character) is { } region)
            {
                Rect2I used = font.Picture.GetImage().GetRegion((Rect2I)region).GetUsedRect();
                if (used.Size != Vector2I.Zero)
                    yield return new Rect2I(used.Position + new Vector2I(x, 0), used.Size);
            }

            x += font.Advance(character);
        }
    }

    /// <summary>Adds to <paramref name="shows"/> what each letter of <paramref name="word"/> shows now under <paramref name="chozo"/>, as <see cref="Draw"/> would draw it.</summary>
    internal void Shows(string word, ChozoScript chozo, Vector2 at, bool title, List<ChozoScript.Shown> shows)
    {
        int x = 0;
        foreach (char character in word)
        {
            int advance = FontOf(character).Advance(character);
            shows.Add(chozo.StateOf(at + new Vector2(x, 0), advance, title));
            x += advance;
        }
    }

    /// <summary>
    /// Draws <paramref name="word"/> on <paramref name="on"/>, its first letter's cell at its corner; each letter
    /// <paramref name="chozo"/> still hides as its glyph, and its caret, the word lying at <paramref name="at"/> among the words, in the <paramref name="title"/> or not.
    /// </summary>
    internal void Draw(CanvasItem on, string word, ChozoScript? chozo = null, Vector2 at = default, bool title = false)
    {
        int x = 0;
        for (int index = 0; index < word.Length; index++)
        {
            char character = word[index];
            PixelFont font = FontOf(character);
            Vector2 cell = at + new Vector2(x, 0);
            ChozoScript.Shown shown = chozo?.StateOf(cell, font.Advance(character), title) ?? ChozoScript.Shown.Letter;
            if (shown == ChozoScript.Shown.Caret)
            {
                // The caret: a block over the letter being decoded, a pixel short of the next.
                on.DrawRect(new Rect2(x, InkTop, font.Advance(character) - 1, InkHeight), Colors.White);
                x += font.Advance(character);
                continue;
            }

            bool hidden = shown == ChozoScript.Shown.Glyph && chozo!.Draw(on, character, x, font.Advance(character), InkTop, InkHeight);
            if (!hidden && font.RegionOf(character) is { } region)
                on.DrawTextureRectRegion(font.Picture, new Rect2(x, 0, region.Size), region);
            x += font.Advance(character);
        }
    }
}

/// <summary>A word on the visor's band, every letter's ink in one colour, whatever colours its lettering has.</summary>
public sealed partial class BandWord : Control
{
    private const string InkCode = """
        shader_type canvas_item;
        uniform vec4 ink : source_color;
        void fragment() { COLOR = vec4(ink.rgb, texture(TEXTURE, UV).a); }
        """;

    private readonly BandLetters _letters;
    private readonly string _word;
    private readonly ChozoScript? _chozo;
    private readonly bool _title;
    private readonly ShaderMaterial _look = new() { Shader = KeptShaders.Of(InkCode) };

    /// <summary><paramref name="word"/> in <paramref name="letters"/>, first read in <paramref name="chozo"/>'s glyphs where it is given.</summary>
    public BandWord(BandLetters letters, string word, Color colour, ChozoScript? chozo = null)
    {
        ArgumentNullException.ThrowIfNull(letters);
        (_letters, _word, Material, MouseFilter) = (letters, word, _look, MouseFilterEnum.Ignore);
        (_chozo, _title) = (chozo, chozo?.Take(this, shows => letters.Shows(word, chozo, Position, _title, shows)) ?? false);
        Size = new Vector2(letters.WidthOf(word), letters.Font.Cell.Y);
        Ink = colour;
    }

    /// <summary>The colour of its ink.</summary>
    public Color Ink
    {
        get => _look.GetShaderParameter("ink").AsColor();
        set => _look.SetShaderParameter("ink", value);
    }

    /// <summary>Where the ink of each of its letters lies, from its corner.</summary>
    internal IEnumerable<Rect2I> Inked => _letters.Inked(_word);

    /// <inheritdoc/>
    public override void _Draw() => _letters.Draw(this, _word, _chozo, Position, _title);
}
