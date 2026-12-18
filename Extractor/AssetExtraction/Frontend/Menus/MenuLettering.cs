using System.Text;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Menus;

/// <summary>
/// The words the menus' pages spell in the cartridge's own letters (#4829), read from the pages' tiles: a cell whose tile
/// is one of the small letters' characters is that letter, and a cell whose tile and the tile under it are one of the
/// large letters' halves is that letter. The pages are drawn without them, and the game writes them in a lettering of
/// those letters, each where the cartridge spelt it.
/// </summary>
internal static class MenuLettering
{
    /// <summary>The menus' blank character, which lies between words.</summary>
    internal const int Blank = 0x00F;

    /// <summary>The small letters, one cell each: the capitals in order from 0x6A, the figures from 0x60, and the stops.</summary>
    internal static readonly IReadOnlyDictionary<int, char> Small = SmallLetters();

    /// <summary>
    /// The large letters, two cells each: the character of the top half and of the bottom half. Letters that look alike
    /// share a half (I and T their bottoms, P, R and D their tops); the Japanese pages' kana and kanji are large letters too.
    /// </summary>
    internal static readonly IReadOnlyDictionary<(int Top, int Bottom), char> Large = new Dictionary<(int, int), char>
    {
        [(0x00A, 0x01A)] = 'A', [(0x00B, 0x01B)] = 'B', [(0x00C, 0x01C)] = 'C', [(0x00D, 0x01D)] = 'D', [(0x00E, 0x01E)] = 'E',
        [(0x00E, 0x01F)] = 'F', [(0x00C, 0x030)] = 'G', [(0x021, 0x031)] = 'H', [(0x022, 0x011)] = 'I', [(0x023, 0x033)] = 'J',
        [(0x024, 0x034)] = 'K', [(0x025, 0x035)] = 'L', [(0x026, 0x036)] = 'M', [(0x027, 0x037)] = 'N', [(0x000, 0x010)] = 'O',
        [(0x00D, 0x038)] = 'P', [(0x00D, 0x03A)] = 'R', [(0x02B, 0x03B)] = 'S', [(0x02C, 0x011)] = 'T', [(0x02D, 0x010)] = 'U',
        [(0x02D, 0x03E)] = 'V', [(0x02F, 0x03F)] = 'W', [(0x040, 0x050)] = 'X', [(0x041, 0x017)] = 'Y',
        [(0x047, 0x057)] = '(', [(0x048, 0x058)] = ')', [(0x045, 0x055)] = '+',
        [(0x0F8, 0x108)] = 'シ', [(0x0FA, 0x10A)] = 'ョ', [(0x0F4, 0x104)] = 'ッ', [(0x0F1, 0x101)] = 'ト', [(0x115, 0x125)] = 'ジ',
        [(0x0F9, 0x109)] = 'ャ', [(0x0D2, 0x0E2)] = 'ン', [(0x0FD, 0x10D)] = 'プ', [(0x116, 0x10B)] = 'ダ', [(0x117, 0x127)] = 'ュ',
        [(0x118, 0x128)] = 'ア', [(0x0FC, 0x10C)] = 'イ', [(0x0D4, 0x0E4)] = 'テ', [(0x119, 0x129)] = 'ム', [(0x0F3, 0x103)] = 'セ',
        [(0x0D5, 0x0E5)] = 'レ', [(0x11A, 0x12A)] = 'ク', [(0x11B, 0x12B)] = 'キ', [(0x0DA, 0x0EA)] = 'ル', [(0x11C, 0x12C)] = 'な',
        [(0x11D, 0x12D)] = 'め', [(0x11E, 0x12E)] = '上', [(0x0DD, 0x0ED)] = '射', [(0x0DE, 0x0EE)] = 'ち', [(0x11F, 0x12F)] = '下',
        [(0x0F0, 0x100)] = 'コ', [(0x0FE, 0x10E)] = '後', [(0x0FF, 0x195)] = 'ず', [(0x110, 0x120)] = 'さ', [(0x111, 0x121)] = 'り',
        [(0x112, 0x122)] = '逆', [(0x113, 0x123)] = '方', [(0x114, 0x124)] = '向', [(0x162, 0x172)] = 'カ', [(0x046, 0x056)] = 'ー',
        [(0x163, 0x173)] = 'ソ', [(0x0D7, 0x0E7)] = 'モ', [(0x0D3, 0x101)] = 'ド', [(0x164, 0x174)] = '切', [(0x165, 0x175)] = 'り',
        [(0x166, 0x176)] = '替', [(0x167, 0x177)] = 'え', [(0x160, 0x170)] = '又', [(0x161, 0x171)] = 'は', [(0x049, 0x059)] = '日',
        [(0x04A, 0x05A)] = '本', [(0x04B, 0x05B)] = '語', [(0x04C, 0x05C)] = '字', [(0x04D, 0x05D)] = '幕', [(0x04E, 0x05E)] = 'ス',
        [(0x04F, 0x05F)] = 'パ', [(Blank, 0x056)] = 'ー',
    };

    private static Dictionary<int, char> SmallLetters()
    {
        var letters = new Dictionary<int, char>();
        for (int letter = 0; letter < 26; letter++)
            letters[0x06A + letter] = (char)('A' + letter);
        for (int figure = 0; figure < 10; figure++)
            letters[0x060 + figure] = (char)('0' + figure);
        foreach ((int tile, char stop) in new[] { (0x084, '!'), (0x085, '?'), (0x088, '.'), (0x08A, '('), (0x08B, ')'), (0x08C, ':') })
            letters[tile] = stop;
        return letters;
    }

    /// <summary>
    /// The words the cartridge spells in letters narrower than a cell, more than one to a character: each word by its
    /// characters in order. Its letters are cut apart where a column of nothing lies between them.
    /// </summary>
    internal static readonly IReadOnlyDictionary<string, int[]> Tiny = new Dictionary<string, int[]>(StringComparer.Ordinal)
    {
        ["TIME"] = [0x0AD, 0x0AE, 0x0AF],
        ["ENERGY"] = [0x09D, 0x09E, 0x09F, 0x0CC],
    };

    /// <summary>Which of the menus' letterings a word is spelt in.</summary>
    internal enum Letters
    {
        /// <summary>The small letters, a cell high.</summary>
        Small,

        /// <summary>The large letters, two cells high.</summary>
        Large,

        /// <summary>The tiny letters, narrower than a cell, a cell high (<see cref="Tiny"/>).</summary>
        Tiny,
    }

    /// <summary>Words a page spells: their letters, the cell their first letter's top lies on, and their lettering and colours.</summary>
    internal sealed record Words(string Text, int Column, int Row, Letters Letters, int ColourVariant);

    /// <summary>
    /// The words <paramref name="page"/> spells, row by row and left to right, and the cells its letters lie on: letters of
    /// one lettering and colours with at most a blank cell between them are one run of words.
    /// </summary>
    internal static (IReadOnlyList<Words> Words, IReadOnlySet<int> Cells) Read(ScreenPictureSubject page)
    {
        int width = page.Size.X, height = page.Size.Y;
        var letters = new (char Character, Letters Letters, int Variant)?[page.Tiles.Length];
        var cells = new HashSet<int>();
        var words = new List<Words>();
        for (int row = 0; row < height; row++)
        {
            for (int column = 0; column < width; column++)
            {
                int cell = row * width + column;
                if (cells.Contains(cell) || page.Tiles[cell] is not { } tile || tile.FlipHorizontally || tile.FlipVertically)
                    continue;
                if (TinyAt(page, cell, width) is { } tiny)
                {
                    words.Add(new Words(tiny, column, row, Letters.Tiny, tile.ColourVariant));
                    for (int at = 0; at < Tiny[tiny].Length; at++)
                        cells.Add(cell + at);
                    continue;
                }

                if (row + 1 < height && page.Tiles[cell + width] is { } under && under.ColourVariant == tile.ColourVariant
                    && !under.FlipHorizontally && !under.FlipVertically && Large.TryGetValue((tile.Tile, under.Tile), out char large))
                {
                    letters[cell] = (large, Letters.Large, tile.ColourVariant);
                    cells.Add(cell);
                    cells.Add(cell + width);
                }
                else if (Small.TryGetValue(tile.Tile, out char small))
                {
                    letters[cell] = (small, Letters.Small, tile.ColourVariant);
                    cells.Add(cell);
                }
            }
        }

        for (int row = 0; row < height; row++)
        {
            StringBuilder? text = null;
            int start = 0, end = 0;
            Letters kind = Letters.Small;
            int variant = 0;
            for (int column = 0; column < width; column++)
            {
                if (letters[row * width + column] is not { } letter)
                    continue;
                bool joins = text is not null && letter.Letters == kind && letter.Variant == variant && column - end <= 2
                    && (column - end == 1 || IsBlank(page, row * width + end + 1, kind, width));
                if (joins)
                {
                    text!.Append(' ', column - end - 1).Append(letter.Character);
                    end = column;
                    continue;
                }

                if (text is not null)
                    words.Add(new Words(text.ToString(), start, row, kind, variant));
                (text, start, end, kind, variant) = (new StringBuilder().Append(letter.Character), column, column, letter.Letters, letter.Variant);
            }

            if (text is not null)
                words.Add(new Words(text.ToString(), start, row, kind, variant));
        }

        words.Sort((one, other) => one.Row != other.Row ? one.Row.CompareTo(other.Row) : one.Column.CompareTo(other.Column));
        return (words, cells);
    }

    /// <summary>The tiny word whose characters begin at <paramref name="cell"/> on its row, or null.</summary>
    private static string? TinyAt(ScreenPictureSubject page, int cell, int width)
    {
        foreach ((string word, int[] tiles) in Tiny)
        {
            if (cell % width + tiles.Length > width)
                continue;
            bool spells = true;
            for (int at = 0; at < tiles.Length && spells; at++)
                spells = page.Tiles[cell + at] is { } tile && tile.Tile == tiles[at] && !tile.FlipHorizontally && !tile.FlipVertically;
            if (spells)
                return word;
        }

        return null;
    }

    /// <summary>The picture of the tiny word <paramref name="word"/> in <paramref name="variant"/>'s colours, its characters side by side.</summary>
    internal static ScreenPictureSubject TinyPicture(string word, int variant)
    {
        int[] tiles = Tiny[word];
        return new ScreenPictureSubject($"Lettering.Tiny.{word}.{variant}", default, new(checked((ushort)tiles.Length), 1),
            [.. tiles.Select(tile => (BackgroundTile?)new BackgroundTile(tile, variant, highPriority: true))]);
    }

    /// <summary>Whether the cell between two letters shows nothing of its own: a blank, or no tile, down the letters' height.</summary>
    private static bool IsBlank(ScreenPictureSubject page, int cell, Letters kind, int width)
    {
        bool Empty(int at) => page.Tiles[at] is not { } tile || tile.Tile == Blank;
        return Empty(cell) && (kind == Letters.Small || Empty(cell + width));
    }

    /// <summary><paramref name="page"/> without the letters of its words: their cells paint nothing.</summary>
    internal static ScreenPictureSubject WithoutWords(ScreenPictureSubject page)
    {
        IReadOnlySet<int> cells = Read(page).Cells;
        BackgroundTile?[] tiles = [.. page.Tiles];
        foreach (int cell in cells)
            tiles[cell] = null;
        return page with { Tiles = tiles };
    }

    /// <summary>The characters a lettering of a cell's letters has, in the order its picture holds them: each character once.</summary>
    internal static string Characters(Letters letters) => letters switch
    {
        Letters.Small => new string([.. Small.Values.Distinct()]),
        Letters.Large => new string([.. Large.Values.Distinct()]),
        _ => throw new ArgumentOutOfRangeException(nameof(letters), letters, "The tiny letters are cut from their words, not laid a character to a cell."),
    };

    /// <summary>
    /// The picture of a lettering in <paramref name="variant"/>'s colours, as the menus' sheet paints it: each character
    /// of <see cref="Characters"/> in a column of its own, its halves one over the other for the large letters. Each
    /// character is drawn by the first of its tiles the table lists.
    /// </summary>
    internal static ScreenPictureSubject Picture(Letters letters, int variant)
    {
        string characters = Characters(letters);
        int rows = letters == Letters.Small ? 1 : 2;
        var tiles = new BackgroundTile?[characters.Length * rows];
        for (int index = 0; index < characters.Length; index++)
        {
            char character = characters[index];
            if (letters == Letters.Small)
                tiles[index] = new BackgroundTile(Small.First(entry => entry.Value == character).Key, variant, highPriority: true);
            else
            {
                (int top, int bottom) = Large.First(entry => entry.Value == character).Key;
                tiles[index] = new BackgroundTile(top, variant, highPriority: true);
                tiles[characters.Length + index] = new BackgroundTile(bottom, variant, highPriority: true);
            }
        }

        return new ScreenPictureSubject(PictureName(letters, variant), default, new(checked((ushort)characters.Length), (ushort)rows), tiles);
    }

    /// <summary>The frame name of a lettering's picture in the menus' sheet.</summary>
    internal static string PictureName(Letters letters, int variant) => $"Lettering.{letters}.{variant}";
}
