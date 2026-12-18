namespace Fonts;

/// <summary>
/// Adds the accented capitals of the western languages, and the stops either lacks, to the Godot game's own two fonts (#4834).
/// </summary>
/// <remarks>
/// The options menu and the other screens of the Godot game's own draw their words in Game/game/fonts'
/// super-metroid-snes.ttf and super-metroid-large-snes.ttf, FontStruct fonts of square bricks a pixel each. Each accented
/// capital is made of the font's own letter and a mark, by the rules the asset extractor completes the cartridge's
/// letterings by (Extractor/Engine/AssetExtraction/LetteringCompletion.cs): a mark of two rows where three
/// lie clear above the letter within the font's height, else of one row, the letter made shorter to leave the mark and a
/// row between clear; the cedilla below; a mark as wide a stroke as the font's letters. A font without an apostrophe gets the
/// top two rows of its exclamation mark, and one without a colon its full stop and the full stop again half a capital
/// higher. One without a slash gets a diagonal of its stroke across its capital E's height and width, rising to the right,
/// and one without an underscore its E's bottom bar: a GitHub repository is typed and named with them on the page of mods
/// (#4860). One without square brackets gets, for an opening one, its E's upright stroke and its top and bottom bars cut
/// to three strokes wide, and the same turned about for a closing one: the page of mods shows a mod's game versions as
/// NuGet writes a range of them (#4860). One without an upward arrow gets a shaft of its stroke up the middle of its E's
/// box and a head widening a pixel each side a row from the top to its E's width: the page of mods marks a mod with a
/// newer version so (#4904). A character the font already has is left as it is, so the tool may be run again.
/// <code>dotnet run --project Tools/Fonts -- add-accents</code>
/// </remarks>
internal static class AddAccents
{
    private static readonly string[] Fonts =
    [
        "Game/game/fonts/super-metroid-snes/super-metroid-snes.ttf",
        "Game/game/fonts/super-metroid-large-snes/super-metroid-large-snes.ttf",
    ];

    private static readonly (char Accented, char Letter, string Mark)[] Accented =
    [
        ('À', 'A', "grave"), ('Á', 'A', "acute"), ('Â', 'A', "circumflex"), ('Ã', 'A', "tilde"), ('Ä', 'A', "diaeresis"),
        ('Ç', 'C', "cedilla"),
        ('È', 'E', "grave"), ('É', 'E', "acute"), ('Ê', 'E', "circumflex"), ('Ë', 'E', "diaeresis"),
        ('Ì', 'I', "grave"), ('Í', 'I', "acute"), ('Î', 'I', "circumflex"), ('Ï', 'I', "diaeresis"),
        ('Ñ', 'N', "tilde"),
        ('Ò', 'O', "grave"), ('Ó', 'O', "acute"), ('Ô', 'O', "circumflex"), ('Õ', 'O', "tilde"), ('Ö', 'O', "diaeresis"),
        ('Ù', 'U', "grave"), ('Ú', 'U', "acute"), ('Û', 'U', "circumflex"), ('Ü', 'U', "diaeresis"),
        ('Ý', 'Y', "acute"),
    ];

    /// <summary>Each mark's pixels, two rows high and one: a step across from the letter's middle, a stroke wide, and its row.</summary>
    private static readonly Dictionary<string, ((int Across, int Row)[] Two, (int Across, int Row)[] One)> Marks = new()
    {
        ["grave"] = ([(-1, 0), (0, 1)], [(-1, 0)]),
        ["acute"] = ([(1, 0), (0, 1)], [(1, 0)]),
        ["circumflex"] = ([(0, 0), (-1, 1), (1, 1)], [(0, 0)]),
        ["tilde"] = ([(0, 0), (1, 0), (-1, 1), (0, 1)], [(-1, 0), (0, 0), (1, 0)]),
        ["diaeresis"] = ([(-1, 0), (1, 0)], [(-1, 0), (1, 0)]),
        ["cedilla"] = ([(0, 0), (-1, 1)], [(0, 0)]),
    };

    private const string Capitals = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

    /// <summary>Which rows keep a letter <paramref name="height"/> rows high: as the extractor's Shape.Rows chooses them.</summary>
    private static List<int> KeptRows(List<string> rows, int height)
    {
        List<int> kept = [.. Enumerable.Range(0, rows.Count)];
        while (kept.Count > height)
        {
            double middle = (kept.Count - 1) / 2.0;
            List<int> order = [.. Enumerable.Range(1, Math.Max(0, kept.Count - 2)).OrderBy(at => Math.Abs(at - middle)).ThenBy(at => at)];
            List<int> same = [.. order.Where(at => rows[kept[at]] == rows[kept[at - 1]])];
            kept.RemoveAt(same.Count > 0 ? same[0] : order.Count > 0 ? order[0] : kept.Count - 1);
        }
        return kept;
    }

    private static int FloorDivide(int a, int b) => (int)Math.Floor((double)a / b);

    public static void Run(string root)
    {
        foreach (string path in Fonts)
        {
            TrueTypeFont font = TrueTypeFont.Read(Path.Combine(root, path));
            IReadOnlyDictionary<int, int> characters = font.Characters;
            // A brick is the greatest measure the capitals' outlines and advances share: a pixel.
            int[] capitals = [.. Capitals.Select(letter => characters[letter])];
            int brick = capitals
                .SelectMany(glyph => Outline.Of(font, glyph, 1).Contours.SelectMany(contour => contour).SelectMany(point => new[] { point.X, point.Y }))
                .Select(value => (int)Math.Abs(Math.Round(value, MidpointRounding.ToEven))).Where(value => value != 0)
                .Concat(capitals.Select(glyph => font.Metrics[glyph].Advance))
                .Aggregate(0, Outline.Gcd);
            int ascent = FloorDivide(font.Ascent, brick);
            int descent = FloorDivide(-font.Descent, brick);

            HashSet<(int X, int Row)> Pixels(int glyph)
            {
                List<List<(double X, double Y)>> contours = Outline.Of(font, glyph, 1).Contours;
                int advance = FloorDivide(font.Metrics[glyph].Advance, brick);
                var drawn = new HashSet<(int X, int Row)>();
                for (int row = 0; row < ascent + descent; row++)
                {
                    for (int x = 0; x < advance; x++)
                    {
                        if (Outline.Inside(contours, (x + 0.5) * brick, (ascent - row - 0.5) * brick))
                            drawn.Add((x, row));
                    }
                }
                return drawn;
            }

            var runs = new List<(int Run, int Count)>();
            foreach (char letter in Capitals)
            {
                HashSet<(int X, int Row)> drawn = Pixels(characters[letter]);
                foreach (int row in drawn.Select(pixel => pixel.Row).Distinct().Order())
                {
                    int run = 0;
                    for (int x = -1; x < 20; x++)
                    {
                        if (drawn.Contains((x, row)))
                            run++;
                        else if (run > 0)
                        {
                            int at = runs.FindIndex(counted => counted.Run == run);
                            if (at < 0)
                                runs.Add((run, 1));
                            else
                                runs[at] = (run, runs[at].Count + 1);
                            run = 0;
                        }
                    }
                }
            }
            int mostCommon = runs.OrderByDescending(counted => counted.Count).First().Run;
            int stroke = Math.Min(2, Math.Max(1, mostCommon));
            var added = new List<string>();

            void AddGlyph(int character, int advanceOf, HashSet<(int X, int Row)> drawn)
            {
                var glyph = new Glyph();
                foreach ((int x, int row) in drawn.OrderBy(pixel => pixel.X).ThenBy(pixel => pixel.Row))
                {
                    int x0 = x * brick, y0 = (ascent - row - 1) * brick;
                    glyph.Contours.Add([new(x0, y0, true), new(x0, y0 + brick, true), new(x0 + brick, y0 + brick, true), new(x0 + brick, y0, true)]);
                }
                font.Add(character, glyph, font.Metrics[advanceOf].Advance, drawn.Min(pixel => pixel.X) * brick);
                added.Add($"uni{character:X4}");
            }

            foreach ((char accented, char letter, string mark) in Accented)
            {
                if (characters.ContainsKey(accented))
                    continue;
                int glyphOfBase = characters[letter];
                HashSet<(int X, int Row)> drawn = Pixels(glyphOfBase);
                int top = drawn.Min(pixel => pixel.Row), bottom = drawn.Max(pixel => pixel.Row);
                int left = drawn.Min(pixel => pixel.X), right = drawn.Max(pixel => pixel.X);
                List<string> rows = [.. Enumerable.Range(top, bottom - top + 1)
                    .Select(row => string.Concat(Enumerable.Range(left, right - left + 1).Select(x => drawn.Contains((x, row)) ? '#' : '.')))];
                (int Across, int Row)[] shape;
                int first;
                if (mark == "cedilla")
                {
                    int below = ascent + descent - 1 - bottom;
                    if (below < 1)
                    {
                        List<int> keep = KeptRows(rows, rows.Count - 1);
                        drawn = [.. keep.SelectMany((at, index) => Enumerable.Range(left, right - left + 1).Where(x => rows[at][x - left] == '#').Select(x => (x, top + index)))];
                        bottom -= 1;
                        below = 1;
                    }
                    (shape, first) = (below >= 2 ? Marks[mark].Two : Marks[mark].One, bottom + 1);
                }
                else
                {
                    bool tall = top >= 3 && mark != "diaeresis";
                    int need = tall ? 3 : 2;
                    if (top < need)
                    {
                        int by = need - top;
                        List<int> keep = KeptRows(rows, rows.Count - by);
                        int from = top;
                        drawn = [.. keep.SelectMany((at, index) => Enumerable.Range(left, right - left + 1).Where(x => rows[at][x - left] == '#').Select(x => (x, from + by + index)))];
                        top = need;
                    }
                    (shape, first) = (tall ? Marks[mark].Two : Marks[mark].One, top - need);
                }
                int middle = left + FloorDivide(right - left, 2) - FloorDivide(stroke - 1, 2);
                foreach ((int across, int row) in shape)
                {
                    for (int wide = 0; wide < stroke; wide++)
                        drawn.Add((middle + across * stroke + wide, first + row));
                }
                AddGlyph(accented, glyphOfBase, drawn);
            }

            HashSet<(int X, int Row)> letterE = Pixels(characters['E']);
            int capital = letterE.Max(pixel => pixel.Row) - letterE.Min(pixel => pixel.Row) + 1;
            var stops = new List<(int Character, char Base, HashSet<(int X, int Row)> Drawn)>();
            if (!characters.ContainsKey('\'') && characters.TryGetValue('!', out int exclamation))
            {
                HashSet<(int X, int Row)> mark = Pixels(exclamation);
                int top = mark.Min(pixel => pixel.Row);
                stops.Add(('\'', '!', [.. mark.Where(pixel => pixel.Row < top + 2)]));
            }
            if (!characters.ContainsKey(':') && characters.TryGetValue('.', out int fullStop))
            {
                HashSet<(int X, int Row)> stop = Pixels(fullStop);
                stops.Add((':', '.', [.. stop, .. stop.Select(pixel => (pixel.X, pixel.Row - FloorDivide(capital + 1, 2)))]));
            }
            int eTop = letterE.Min(pixel => pixel.Row), eBottom = letterE.Max(pixel => pixel.Row);
            int eLeft = letterE.Min(pixel => pixel.X), eRight = letterE.Max(pixel => pixel.X);
            if (!characters.ContainsKey('/'))
            {
                int span = Math.Max(1, eBottom - eTop);
                HashSet<(int X, int Row)> slash = [.. Enumerable.Range(eTop, eBottom - eTop + 1).SelectMany(row => Enumerable.Range(0, stroke)
                    .Select(wide => (eLeft + FloorDivide((eBottom - row) * (eRight - eLeft - (stroke - 1)), span) + wide, row)))];
                stops.Add(('/', 'E', slash));
            }
            if (!characters.ContainsKey('_'))
                stops.Add(('_', 'E', [.. letterE.Where(pixel => pixel.Row == eBottom)]));
            if (!characters.ContainsKey('[') || !characters.ContainsKey(']'))
            {
                // E's upright is its leftmost stroke; its top and bottom bars are the rows of its top and bottom half that
                // reach its right edge.
                double middle = (eTop + eBottom) / 2.0;
                HashSet<int> reach = [.. letterE.Where(pixel => pixel.X == eRight).Select(pixel => pixel.Row)];
                HashSet<int> bars = [.. reach.Where(row => row < middle), .. reach.Where(row => row > middle)];
                int wide = 3 * stroke;
                HashSet<(int X, int Row)> opening = [.. letterE.Where(pixel => pixel.X < eLeft + stroke),
                    .. bars.SelectMany(row => Enumerable.Range(eLeft, wide).Select(x => (x, row)))];
                if (!characters.ContainsKey('['))
                    stops.Add(('[', 'E', opening));
                if (!characters.ContainsKey(']'))
                    stops.Add((']', 'E', [.. opening.Select(pixel => (eLeft + wide - 1 - (pixel.X - eLeft), pixel.Row))]));
            }
            if (!characters.ContainsKey('↑'))
            {
                // An upward arrow in E's box: a shaft of its stroke up the middle, and a head from its top whose rows widen a
                // pixel each side a row, to E's width.
                int middle = eLeft + FloorDivide(eRight - eLeft, 2) - FloorDivide(stroke - 1, 2);
                HashSet<(int X, int Row)> arrow = [.. Enumerable.Range(eTop, eBottom - eTop + 1).SelectMany(row => Enumerable.Range(0, stroke).Select(wide => (middle + wide, row)))];
                for (int row = eTop; row <= eBottom; row++)
                {
                    int spread = row - eTop;
                    if (middle - spread < eLeft || middle + stroke - 1 + spread > eRight)
                        break;
                    for (int x = middle - spread; x < middle + stroke + spread; x++)
                        arrow.Add((x, row));
                }
                stops.Add(('↑', 'E', arrow));
            }
            foreach ((int character, char baseCharacter, HashSet<(int X, int Row)> drawn) in stops)
                AddGlyph(character, characters[baseCharacter], drawn);
            font.Write(Path.Combine(root, path));
            Console.WriteLine($"{path}: {added.Count} characters added, a stroke {stroke} wide");
        }
    }
}
