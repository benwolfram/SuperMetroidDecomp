using System.Text;
using Rebirth.Values;
using SuperMetroid.AssetExtraction.Frontend;
using SuperMetroid.AssetExtraction.Frontend.Menus;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The words of the menus' pages (#4829): the cartridge spells them in its own letters on the pages' tiles, and the game
/// writes them in those letters over the pages, which are drawn without them. Each lettering, in each set of colours a
/// page spells in, is written once as a font of the cartridge's letters.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The folder of the menus' letterings.</summary>
    private const string MenuLetteringFolder = "menus/lettering";

    /// <summary>The letterings written, by their letters and colours.</summary>
    private readonly Dictionary<(MenuLettering.Letters Letters, int Variant), string> _menuLetterings = [];

    /// <summary>Each tiny letter's left edge within its word's picture, by the tiny word and its colours.</summary>
    private readonly Dictionary<(string Word, int Variant), int[]> _tinyLetterEdges = [];

    /// <summary>The menus' pictures as the cartridge lays them out, with their words, by name.</summary>
    private Dictionary<string, ScreenPictureSubject>? _menuSubjects;

    /// <summary>The menus' pictures the sheet holds, by name.</summary>
    private HashSet<string>? _heldMenuPictures;

    /// <summary>
    /// <paramref name="frame"/>, a page of the menus, written to <paramref name="path"/> without its words, with its words
    /// to write over it; a page that shows nothing but its words has no picture.
    /// </summary>
    private WordedPictureData MenuPage(string frame, string path, Func<string, List<PlacedWordsData>> words)
    {
        _heldMenuPictures ??= [.. MenuPictureSheet.Composed(_cartridge.Maps).Select(subject => subject.Name)];
        return new WordedPictureData
        {
            Picture = _heldMenuPictures.Contains(frame) ? _sheets.WriteSprite(_tree, SpriteSheetId.MenuPictures, frame, path) : "",
            Words = words(frame),
        };
    }

    /// <summary>The menus' picture of <paramref name="name"/> as the cartridge lays it out, with its words.</summary>
    private ScreenPictureSubject MenuSubject(string name)
    {
        _menuSubjects ??= MenuPictureSheet.Subjects(_cartridge.Maps).ToDictionary(subject => subject.Name, StringComparer.Ordinal);
        return _menuSubjects.TryGetValue(name, out ScreenPictureSubject? subject) ? subject
            : throw new InvalidDataException($"The menus have no picture {name}.");
    }

    /// <summary>
    /// The words the menus' picture <paramref name="frame"/> spells, each where it lies on the screen when the picture is
    /// placed at the page's corner, given as the game's words by a name made of <paramref name="prefix"/> and the words.
    /// </summary>
    private List<PlacedWordsData> MenuWords(string frame, string prefix) =>
        MenuWords(frame, words => Words($"{prefix}_{Slug(words.Text)}", words.Text));

    /// <summary>The words the menus' picture <paramref name="frame"/> spells, each given as the game's words by <paramref name="name"/>.</summary>
    private List<PlacedWordsData> MenuWords(string frame, Func<MenuLettering.Words, string> name) =>
        [.. MenuWordRuns(frame).Select(run => new PlacedWordsData
        {
            Words = name(run.Words), Lettering = run.Lettering, X = run.X, Y = run.Y, Centred = OnScreensMiddle(run.Words, run.X),
        })];

    /// <summary>The width of the screen the menus' pages fill.</summary>
    private const int MenuScreenWidth = 32 * Cell;

    /// <summary>Whether <paramref name="words"/>, a cell a letter, at <paramref name="left"/> lie in the middle of the screen (#4834).</summary>
    private static bool OnScreensMiddle(MenuLettering.Words words, int left) =>
        words.Letters != MenuLettering.Letters.Tiny && InMiddle(left, words.Text.Length * Cell, MenuScreenWidth);

    /// <summary>
    /// Whether words <paramref name="width"/> wide at <paramref name="left"/> lie in the middle of something
    /// <paramref name="across"/> wide, to half a cell, as the cartridge's cells let it lay them (#4834): they stay in its
    /// middle in a language of words of other widths (<see cref="PlacedWordsData.Centred"/>).
    /// </summary>
    private static bool InMiddle(int left, int width, int across) => Math.Abs(2 * left + width - across) <= Cell;

    /// <summary>Each run of words the menus' picture <paramref name="frame"/> spells, in its lettering, where it lies on the screen.</summary>
    private List<(MenuLettering.Words Words, string Lettering, int X, int Y)> MenuWordRuns(string frame)
    {
        ScreenPictureSubject subject = MenuSubject(frame);
        var runs = new List<(MenuLettering.Words, string, int, int)>();
        foreach (MenuLettering.Words words in MenuLettering.Read(subject).Words)
        {
            int indent = words.Letters == MenuLettering.Letters.Tiny ? TinyIndent(words.Text, words.ColourVariant) : 0;
            runs.Add((words, MenuLetteringOf(words), (subject.Offset.X + words.Column) * Cell + indent, (subject.Offset.Y + words.Row) * Cell));
        }

        return runs;
    }

    /// <summary>
    /// The words the menus' picture <paramref name="frame"/> spells, as <see cref="MenuWords(string, string)"/> gives them,
    /// but those on the row of <paramref name="blanks"/> joined, with the blanks, into one sentence given as the game's
    /// words named <paramref name="name"/> (#4834): what the game writes in a blank, a saved game's letter, is a placeholder
    /// in it, so that a language puts it where its sentence has it. The cartridge lays the pieces and the blanks a cell
    /// apart on one grid, so the sentence, written from the first, lies where they did.
    /// </summary>
    /// <exception cref="InvalidDataException">The blanks are not on one row, no words are, or the row's pieces and blanks are not on one grid of cells of one lettering.</exception>
    private List<PlacedWordsData> MenuWords(string frame, string prefix, string name, IReadOnlyList<(string Placeholder, int X, int Y)> blanks)
    {
        if (blanks.Count == 0 || blanks.Any(blank => blank.Y != blanks[0].Y))
            throw new InvalidDataException($"The blanks of the sentence {name} are not on one row of {frame}.");
        int row = blanks[0].Y;
        var runs = MenuWordRuns(frame);
        var pieces = runs.Where(run => run.Y == row).ToList();
        if (pieces.Count == 0 || pieces.Any(piece => piece.Lettering != pieces[0].Lettering || piece.Words.Letters == MenuLettering.Letters.Tiny))
            throw new InvalidDataException($"The sentence {name} of {frame} has no words on its row, or words in more than one lettering of cells.");
        int left = Math.Min(pieces.Min(piece => piece.X), blanks.Min(blank => blank.X));
        var cells = new SortedDictionary<int, string>();
        foreach (var piece in pieces)
        {
            if ((piece.X - left) % Cell != 0)
                throw new InvalidDataException($"The words {piece.Words.Text} of {frame} are not on the grid of the sentence {name}.");
            for (int at = 0; at < piece.Words.Text.Length; at++)
                cells[(piece.X - left) / Cell + at] = piece.Words.Text[at].ToString();
        }

        foreach ((string placeholder, int x, _) in blanks)
        {
            if ((x - left) % Cell != 0)
                throw new InvalidDataException($"The blank {placeholder} of the sentence {name} is not on its grid.");
            cells[(x - left) / Cell] = "{" + placeholder + "}";
        }

        var text = new StringBuilder();
        for (int column = 0; column <= cells.Keys.Max(); column++)
            text.Append(cells.TryGetValue(column, out string? cell) ? cell : " ");
        return
        [
            .. runs.Where(run => run.Y != row).Select(run => new PlacedWordsData
            {
                Words = Words($"{prefix}_{Slug(run.Words.Text)}", run.Words.Text), Lettering = run.Lettering, X = run.X, Y = run.Y,
                Centred = OnScreensMiddle(run.Words, run.X),
            }),
            new PlacedWordsData
            {
                Words = Words(name, text.ToString()), Lettering = pieces[0].Lettering, X = left, Y = row,
                Centred = InMiddle(left, (cells.Keys.Max() + 1) * Cell, MenuScreenWidth),
            },
        ];
    }

    /// <summary>The lettering <paramref name="words"/> are spelt in, written when first asked for.</summary>
    private string MenuLetteringOf(MenuLettering.Words words) => words.Letters == MenuLettering.Letters.Tiny
        ? TinyLettering(words.ColourVariant)
        : CellLettering(words.Letters, words.ColourVariant);

    /// <summary>The lettering of a cell's letters, <paramref name="letters"/>, in <paramref name="variant"/>'s colours.</summary>
    private string CellLettering(MenuLettering.Letters letters, int variant)
    {
        if (_menuLetterings.TryGetValue((letters, variant), out string? file))
            return file;
        string name = $"{MenuLetteringFolder}/{letters.ToString().ToLowerInvariant()}_{variant}";
        string characters = MenuLettering.Characters(letters);
        int height = letters == MenuLettering.Letters.Large ? 2 * Cell : Cell;
        (int width, int tall, _, _) = _sheets.SpriteSize(SpriteSheetId.MenuPictures, MenuLettering.PictureName(letters, variant));
        if (width != characters.Length * Cell || tall != height)
            throw new InvalidDataException($"The menus' {letters} lettering is {width} by {tall} pixels, not {characters.Length} cells of {Cell} by {height}.");
        (RgbaPixel[] strip, _, _) = _sheets.SpritePixels(SpriteSheetId.MenuPictures, MenuLettering.PictureName(letters, variant));
        file = Lettering.FromStrip(strip, characters, Cell, height).Write(_tree, name + ".json");
        _menuLetterings[(letters, variant)] = file;
        return file;
    }

    /// <summary>
    /// The lettering of the tiny letters in <paramref name="variant"/>'s colours: each letter of the tiny words, cut apart
    /// where a column of nothing lies between it and the next, at the left of a cell of its own, as wide as it is to the
    /// next letter of its word.
    /// </summary>
    /// <exception cref="InvalidDataException">A word's letters do not part where its characters do, or a letter is drawn otherwise in two words.</exception>
    private string TinyLettering(int variant)
    {
        if (_menuLetterings.TryGetValue((MenuLettering.Letters.Tiny, variant), out string? file))
            return file;
        var glyphs = new Dictionary<char, (RgbaPixel[] Pixels, int Width)>();
        var order = new StringBuilder();
        foreach (string word in MenuLettering.Tiny.Keys)
        {
            (RgbaPixel[] pixels, int width, int height) = _sheets.SpritePixels(SpriteSheetId.MenuPictures, MenuLettering.TinyPicture(word, variant).Name);
            if (height != Cell)
                throw new InvalidDataException($"The tiny word {word} is {height} pixels high, not a cell.");
            var runs = new List<(int Left, int Right)>();
            for (int x = 0; x < width; x++)
            {
                bool inked = Enumerable.Range(0, height).Any(y => pixels[y * width + x].A != 0);
                if (inked && (runs.Count == 0 || runs[^1].Right != x - 1))
                    runs.Add((x, x));
                else if (inked)
                    runs[^1] = (runs[^1].Left, x);
            }

            if (runs.Count != word.Length)
                throw new InvalidDataException($"The tiny word {word} parts into {runs.Count} letters, not {word.Length}.");
            _tinyLetterEdges[(word, variant)] = [.. runs.Select(run => run.Left)];
            for (int letter = 0; letter < word.Length; letter++)
            {
                (int left, int right) = runs[letter];
                int advance = letter + 1 < runs.Count ? runs[letter + 1].Left - left : right - left + 2;
                if (advance > Cell)
                    throw new InvalidDataException($"The tiny letter {word[letter]} of {word} takes {advance} pixels, more than a cell.");
                var glyph = new RgbaPixel[Cell * Cell];
                for (int y = 0; y < Cell; y++)
                {
                    for (int x = left; x <= right; x++)
                        glyph[y * Cell + x - left] = pixels[y * width + x];
                }

                if (glyphs.TryGetValue(word[letter], out var known))
                {
                    if (!known.Pixels.AsSpan().SequenceEqual(glyph))
                        throw new InvalidDataException($"The tiny letter {word[letter]} is drawn otherwise in {word} than before it.");
                    continue;
                }

                glyphs[word[letter]] = (glyph, advance);
                order.Append(word[letter]);
            }
        }

        string characters = order.ToString();
        var strip = new RgbaPixel[characters.Length * Cell * Cell];
        for (int index = 0; index < characters.Length; index++)
        {
            RgbaPixel[] glyph = glyphs[characters[index]].Pixels;
            for (int y = 0; y < Cell; y++)
                glyph.AsSpan(y * Cell, Cell).CopyTo(strip.AsSpan(y * characters.Length * Cell + index * Cell, Cell));
        }

        string name = $"{MenuLetteringFolder}/tiny_{variant}";
        file = Lettering.FromStrip(strip, characters, Cell, Cell, [.. characters.Select(character => glyphs[character].Width)]).Write(_tree, name + ".json");
        _menuLetterings[(MenuLettering.Letters.Tiny, variant)] = file;
        return file;
    }

    /// <summary>How far right of its first cell the tiny word <paramref name="word"/>'s first letter begins.</summary>
    private int TinyIndent(string word, int variant)
    {
        TinyLettering(variant);
        return _tinyLetterEdges[(word, variant)][0];
    }

    /// <summary>
    /// A name made of <paramref name="words"/>: their letters and figures, lower case, joined by underscores; or, for words
    /// of stops alone, the stops' names.
    /// </summary>
    /// <exception cref="InvalidDataException">The words have no letter, figure or stop to name them by.</exception>
    private static string Slug(string words)
    {
        var slug = new StringBuilder();
        foreach (char character in words.ToLowerInvariant())
        {
            if (character is >= 'a' and <= 'z' or >= '0' and <= '9')
                slug.Append(character);
            else if (slug.Length > 0 && slug[^1] != '_')
                slug.Append('_');
        }

        string name = slug.ToString().Trim('_');
        if (name.Length > 0)
            return name;
        // Words of stops alone are named by their stops.
        string[] marks = [.. words.Where(character => character != ' ').Select(character => Marks.TryGetValue(character, out string? mark) ? mark
            : throw new InvalidDataException($"The words \"{words}\" have no letter, figure or stop to be named by."))];
        return string.Join('_', marks);
    }

    /// <summary>The name of each stop the menus spell.</summary>
    private static readonly IReadOnlyDictionary<char, string> Marks = new Dictionary<char, string>
    {
        ['('] = "open", [')'] = "close", ['.'] = "stop", ['!'] = "bang", ['?'] = "question", [':'] = "colon", ['+'] = "plus",
        ['['] = "open_bracket", [']'] = "close_bracket", ['\u2032'] = "minutes", ['\u2033'] = "seconds",
    };
}
