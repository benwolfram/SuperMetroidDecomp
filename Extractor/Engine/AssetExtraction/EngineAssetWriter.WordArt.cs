using System.Text;
using Rebirth.Values;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// Words the cartridge draws as pictures more than a letter to a character, often on a box of colour (#4829): the pause
/// screen's buttons, headings and names of equipment. Their letters are cut out of the picture, where a column without
/// their ink parts one from the next; the picture keeps its box, each letter's place filled with the colour beside it;
/// and the letters become a lettering of their own, which the game writes the words in where the cartridge drew them.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>Which of a word's colours its letters are.</summary>
    private enum LetterInk
    {
        /// <summary>The darkest colour, on a lighter box.</summary>
        Darkest,

        /// <summary>Every colour but the darkest, on a dark ground.</summary>
        AllButDarkest,
    }

    /// <summary>
    /// A word a picture draws: the cells it lies in, its text, and which colours its letters are. A word of
    /// <paramref name="Cells"/> has a letter or a space in each cell, the letter the whole of its cell.
    /// </summary>
    /// <param name="Family">
    /// Which of the cartridge's hands the word is drawn in (its buttons', its headings'): words of one family share a
    /// lettering, in each colour they are drawn in, and other families' letters are drawn otherwise.
    /// </param>
    /// <param name="ClearUnder">
    /// Whether each letter's place is left clear, not filled with the colour beside it: for letters in an outline on a
    /// clear ground, which a fade shows through, so that each pixel is drawn once as the cartridge's is. Such letters
    /// take their outline with them (#4834).
    /// </param>
    /// <param name="FromLeft">
    /// Whether the words begin where they begin in every language, as a name after a bullet does, wherever they lie in
    /// their picture; otherwise words the cartridge laid in its middle stay there (<see cref="PlacedWordsData.Centred"/>).
    /// </param>
    private sealed record WordArt(int Column, int Row, int Columns, int Rows, string Text, LetterInk Ink, string Name, string Family, bool Cells = false,
        bool ClearUnder = false, bool FromLeft = false);

    /// <summary>
    /// A cut lettering: its letters' pictures and widths by character, its height, how far apart it lays each pair of
    /// letters and how wide its space is. It writes every word cut into it exactly as the cartridge draws it: a word the
    /// cartridge draws otherwise (GRAVITY SUIT's squeezed T, BOMB's wider B and O) is cut into another lettering of the
    /// same letters (<see cref="CutLetteringFor"/>).
    /// </summary>
    private sealed class CutLettering(string file, int height, string family)
    {
        public string File { get; } = file;
        public int Height { get; } = height;

        /// <summary>The hand its words are drawn in, whose other letterings it takes the letters it lacks from (<see cref="Lettering.Write"/>).</summary>
        public string Family { get; } = family;

        /// <summary>Each letter's picture and width, by character.</summary>
        public Dictionary<char, (RgbaPixel[] Pixels, int Width)> Letters { get; } = [];
        public StringBuilder Order { get; } = new();

        /// <summary>How many pixels apart each pair of letters is, with how many times a word lays it so.</summary>
        public Dictionary<string, (int Gap, int Times)> Gaps { get; } = new(StringComparer.Ordinal);

        /// <summary>How many pixels lie across a space, from the letter before it to the letter after it.</summary>
        public int? Space { get; set; }

        /// <summary>Whether it draws a run's letters, gaps and space as the cartridge draws them, or has yet to draw them.</summary>
        public bool Agrees(IReadOnlyList<(char Character, RgbaPixel[] Pixels, int Width)> letters, IReadOnlyList<(string Pair, int Gap)> gaps) =>
            letters.All(letter => !Letters.TryGetValue(letter.Character, out var drawn)
                || (drawn.Width == letter.Width && drawn.Pixels.AsSpan().SequenceEqual(letter.Pixels)))
            && gaps.All(between => between.Pair == " "
                ? Space is null || Space == between.Gap
                : !Gaps.TryGetValue(between.Pair, out var laid) || laid.Gap == between.Gap)
            && gaps.Where(between => between.Pair == " ").Select(between => between.Gap).Distinct().Count() <= 1
            && gaps.Where(between => between.Pair != " ").GroupBy(between => between.Pair).All(pair => pair.Select(between => between.Gap).Distinct().Count() == 1)
            && letters.GroupBy(letter => letter.Character).All(same => same.All(letter => letter.Width == same.First().Width && letter.Pixels.AsSpan().SequenceEqual(same.First().Pixels)));

        /// <summary>Takes a run's letters, gaps and space in, which it <see cref="Agrees"/> with.</summary>
        public void Add(IReadOnlyList<(char Character, RgbaPixel[] Pixels, int Width)> letters, IReadOnlyList<(string Pair, int Gap)> gaps)
        {
            foreach ((char character, RgbaPixel[] pixels, int width) in letters)
            {
                if (Letters.TryAdd(character, (pixels, width)))
                    Order.Append(character);
            }

            foreach ((string pair, int gap) in gaps)
            {
                if (pair == " ")
                    Space = gap;
                else
                    Gaps[pair] = (gap, Gaps.TryGetValue(pair, out var laid) ? laid.Times + 1 : 1);
            }
        }
    }

    /// <summary>The cut letterings, by their height and their letters' colours: each a list, a word going into the first that agrees with it.</summary>
    private readonly Dictionary<string, List<CutLettering>> _cutLetterings = new(StringComparer.Ordinal);

    private int _cutLetteringCount;

    /// <summary>
    /// Writes the picture <paramref name="frame"/> of <paramref name="sheet"/> to <paramref name="path"/> without the
    /// letters of <paramref name="words"/>, and gives back the words, each a run of letters of one colour, placed from the
    /// picture's corner. The letterings are written by <see cref="WriteCutLetterings"/>.
    /// </summary>
    /// <exception cref="InvalidDataException">A word's letters do not part as its text, or a letter is drawn otherwise than before.</exception>
    private (string Picture, List<PlacedWordsData> Words) CutWords(SpriteSheetId sheet, string frame, string path, IReadOnlyList<WordArt> words,
        params string[] shades)
    {
        (RgbaPixel[] pixels, int width, int height) = _sheets.SpritePixels(sheet, frame, shades);
        var placed = new List<PlacedWordsData>();
        foreach (WordArt word in words)
            placed.AddRange(CutWord(pixels, width, height, word, frame));
        _tree.WritePicture(path, width, height, pixels, EngineSheets.SpriteSource(sheet, frame, shades));
        return (path, placed);
    }

    private IEnumerable<PlacedWordsData> CutWord(RgbaPixel[] pixels, int width, int height, WordArt word, string frame)
    {
        // A word's cells reach no further than its picture does: a sprite need not be whole cells wide.
        int left = word.Column * Cell, top = word.Row * Cell;
        if (left >= width || top >= height)
            throw new InvalidDataException($"The word {word.Text} lies outside the picture {frame}.");
        int across = Math.Min(word.Columns * Cell, width - left), down = Math.Min(word.Rows * Cell, height - top);
        bool Inside(int x, int y) => x >= left && x < left + across && y >= top && y < top + down;
        static int Light(RgbaPixel pixel) => pixel.R * 299 + pixel.G * 587 + pixel.B * 114;
        RgbaPixel[] opaque = [.. Enumerable.Range(top, down).SelectMany(y => Enumerable.Range(left, across).Select(x => pixels[y * width + x])).Where(pixel => pixel.A != 0).Distinct()];
        RgbaPixel darkest = opaque.MinBy(Light);
        bool IsInk(RgbaPixel pixel) => pixel.A != 0 && (word.Ink == LetterInk.Darkest ? pixel == darkest : pixel != darkest);

        // The ink's shapes no wider than a letter are the letters: a box's ring or a bar beside a word is wider.
        var ink = new bool[width * height];
        var seen = new bool[width * height];
        for (int y = top; y < top + down; y++)
        {
            for (int x = left; x < left + across; x++)
            {
                int at = y * width + x;
                if (seen[at] || !IsInk(pixels[at]))
                    continue;
                var shape = new List<int>();
                var next = new Stack<int>([at]);
                seen[at] = true;
                while (next.TryPop(out int pixel))
                {
                    shape.Add(pixel);
                    int px = pixel % width, py = pixel / width;
                    foreach ((int nx, int ny) in new[] { (px - 1, py), (px + 1, py), (px, py - 1), (px, py + 1) })
                    {
                        int n = ny * width + nx;
                        if (Inside(nx, ny) && !seen[n] && IsInk(pixels[n]))
                        {
                            seen[n] = true;
                            next.Push(n);
                        }
                    }
                }

                if (word.Cells || shape.Max(pixel => pixel % width) - shape.Min(pixel => pixel % width) < 2 * Cell - 4)
                    shape.ForEach(pixel => ink[pixel] = true);
            }
        }

        // Each letter is a shape of its ink's pixels joined side to side or corner to corner, in order from the left. Where
        // that finds fewer letters than the word has, two letters meet at a corner (RESERVE TANK's T and A): the widest
        // shape is parted where its columns meet only corner to corner, nearest its middle, until each letter is one.
        var shapes = new List<List<int>>();
        if (word.Cells)
        {
            if (word.Text.Length != word.Columns)
                throw new InvalidDataException($"The word \"{word.Text}\" of {frame} is not a letter or a space to each of its {word.Columns} cells.");
            foreach (int column in Enumerable.Range(0, word.Columns).Where(column => word.Text[column] != ' '))
            {
                shapes.Add([.. Enumerable.Range(top, down).SelectMany(y => Enumerable.Range(left + column * Cell, Cell).Select(x => y * width + x))
                    .Where(pixel => ink[pixel])]);
            }
        }
        else
        {
            var taken = new bool[width * height];
            for (int x = left; x < left + across; x++)
            {
                for (int y = top; y < top + down; y++)
                {
                    int at = y * width + x;
                    if (!ink[at] || taken[at])
                        continue;
                    var shape = new List<int>();
                    var next = new Stack<int>([at]);
                    taken[at] = true;
                    while (next.TryPop(out int pixel))
                    {
                        shape.Add(pixel);
                        for (int dy = -1; dy <= 1; dy++)
                        {
                            for (int dx = -1; dx <= 1; dx++)
                            {
                                int nx = pixel % width + dx, ny = pixel / width + dy, n = ny * width + nx;
                                if (Inside(nx, ny) && ink[n] && !taken[n])
                                {
                                    taken[n] = true;
                                    next.Push(n);
                                }
                            }
                        }
                    }

                    shapes.Add(shape);
                }
            }

            int wanted = word.Text.Count(character => character != ' ');
            // A letter of strokes apart (″) is its nearest shapes taken together.
            shapes.Sort((one, other) => one.Min(pixel => pixel % width).CompareTo(other.Min(pixel => pixel % width)));
            while (shapes.Count > wanted)
            {
                int nearest = Enumerable.Range(0, shapes.Count - 1)
                    .MinBy(index => shapes[index + 1].Min(pixel => pixel % width) - shapes[index].Max(pixel => pixel % width));
                shapes[nearest].AddRange(shapes[nearest + 1]);
                shapes.RemoveAt(nearest + 1);
            }

            while (shapes.Count < wanted)
            {
                List<int> widest = shapes.MaxBy(shape => shape.Max(pixel => pixel % width) - shape.Min(pixel => pixel % width))!;
                int from = widest.Min(pixel => pixel % width), to = widest.Max(pixel => pixel % width);
                var inShape = widest.ToHashSet();
                // A boundary between two columns that no pixel crosses side to side.
                int[] cornersOnly = [.. Enumerable.Range(from, to - from).Where(x => !widest.Any(pixel => pixel % width == x && inShape.Contains(pixel + 1)))];
                if (cornersOnly.Length == 0)
                    throw new InvalidDataException($"The word \"{word.Text}\" of {frame} has letters that run into one another: it parts into {shapes.Count} letters, not {wanted}.");
                int middle = (from + to) / 2;
                int parting = cornersOnly.MinBy(x => Math.Abs(x - middle));
                shapes.Remove(widest);
                shapes.Add([.. widest.Where(pixel => pixel % width <= parting)]);
                shapes.Add([.. widest.Where(pixel => pixel % width > parting)]);
            }

            shapes.Sort((one, other) => one.Min(pixel => pixel % width).CompareTo(other.Min(pixel => pixel % width)));
        }

        var runs = shapes.Select(shape => (Left: shape.Count == 0 ? 0 : shape.Min(pixel => pixel % width), Right: shape.Count == 0 ? 0 : shape.Max(pixel => pixel % width), Shape: shape))
            .ToList();
        if (word.Cells)
        {
            int cellIndex = 0;
            runs = [.. Enumerable.Range(0, word.Columns).Where(column => word.Text[column] != ' ')
                .Select(column => (Left: left + column * Cell, Right: left + column * Cell + Cell - 1, Shape: shapes[cellIndex++]))];
        }

        string letters = word.Text.Replace(" ", "", StringComparison.Ordinal);
        if (runs.Count != letters.Length)
            throw new InvalidDataException($"The word \"{word.Text}\" of {frame} parts into {runs.Count} letters, not {letters.Length}.");

        // Letters in an outline on a clear ground take their outline with them (#4834): each pixel of the outline goes to
        // the letter it is nearest, through the outline, and the picture keeps none of it, so that words of another
        // length are outlined as they are written.
        var outline = new List<int>();
        if (word.ClearUnder && word.Ink == LetterInk.AllButDarkest)
        {
            var nearest = new Queue<(int Pixel, int Run)>();
            var reached = new HashSet<int>();
            for (int run = 0; run < runs.Count; run++)
            {
                foreach (int pixel in runs[run].Shape)
                {
                    nearest.Enqueue((pixel, run));
                    reached.Add(pixel);
                }
            }

            while (nearest.Count > 0)
            {
                (int pixel, int run) = nearest.Dequeue();
                for (int dy = -1; dy <= 1; dy++)
                {
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        int nx = pixel % width + dx, ny = pixel / width + dy, n = ny * width + nx;
                        if (!Inside(nx, ny) || pixels[n].A == 0 || pixels[n] != darkest || !reached.Add(n))
                            continue;
                        runs[run].Shape.Add(n);
                        outline.Add(n);
                        nearest.Enqueue((n, run));
                    }
                }
            }

            runs = [.. runs.Select(run => (Left: Math.Min(run.Left, run.Shape.Min(pixel => pixel % width)), Right: Math.Max(run.Right, run.Shape.Max(pixel => pixel % width)), run.Shape))];
        }

        var outlined = outline.ToHashSet();

        // Each letter is cut out, its colours kept; its place in the box takes the colour beside it.
        var cut = new List<(char Character, int Left, int Width, RgbaPixel[] Pixels, string Inks, bool SpaceBefore)>();
        int index = 0;
        for (int at = 0; at < word.Text.Length; at++)
        {
            if (word.Text[at] == ' ')
                continue;
            (int from, int to, List<int> shape) = runs[index++];
            int letterWidth = to - from + 1;
            var glyph = new RgbaPixel[letterWidth * down];
            var inks = new SortedSet<string>(StringComparer.Ordinal);
            foreach (int pixel in shape)
            {
                glyph[(pixel / width - top) * letterWidth + pixel % width - from] = pixels[pixel];
                // A letter's colours are its own, not its outline's, which a neighbour may have taken the whole of.
                if (!outlined.Contains(pixel))
                    inks.Add($"{pixels[pixel].R:x2}{pixels[pixel].G:x2}{pixels[pixel].B:x2}");
            }

            cut.Add((word.Text[at], from, letterWidth, glyph, string.Join('_', inks), at > 0 && word.Text[at - 1] == ' '));
        }

        foreach (int pixel in outline)
            pixels[pixel] = default;
        for (int y = top; y < top + down; y++)
        {
            for (int x = left; x < left + across; x++)
            {
                if (!ink[y * width + x])
                    continue;
                int beside = x - 1;
                while (beside >= left && ink[y * width + beside])
                    beside--;
                if (beside < left)
                {
                    beside = x + 1;
                    while (beside < left + across && ink[y * width + beside])
                        beside++;
                }

                pixels[y * width + x] = !word.ClearUnder && beside < left + across ? pixels[y * width + beside] : default;
            }
        }

        // The letters of one colour side by side are one run of words; each run is written in its colours' lettering.
        int first = 0;
        int part = 0;
        bool parts = cut.Select(letter => letter.Inks).Distinct().Count() > 1;
        while (first < cut.Count)
        {
            int last = first;
            while (last + 1 < cut.Count && cut[last + 1].Inks == cut[first].Inks)
                last++;
            var text = new StringBuilder();
            var runLetters = new List<(char Character, RgbaPixel[] Pixels, int Width)>();
            var runGaps = new List<(string Pair, int Gap)>();
            for (int letter = first; letter <= last; letter++)
            {
                (char character, int from, _, RgbaPixel[] glyph, _, bool spaceBefore) = cut[letter];
                runLetters.Add((character, glyph, cut[letter].Width));
                if (letter > first)
                {
                    (_, int before, int beforeWidth, _, _, _) = cut[letter - 1];
                    runGaps.Add((spaceBefore ? " " : $"{cut[letter - 1].Character}{character}", from - before - beforeWidth));
                    if (spaceBefore)
                        text.Append(' ');
                }

                text.Append(character);
            }

            CutLettering lettering = CutLetteringFor(word.Family, $"{word.Family}_{cut[first].Inks}", down, runLetters, runGaps);
            string name = parts ? $"{word.Name}_{part++}" : word.Name;
            int extent = cut[last].Left + cut[last].Width - cut[first].Left;
            yield return new PlacedWordsData
            {
                Words = Words(name, text.ToString()), Lettering = lettering.File, X = cut[first].Left, Y = top, Centred = !word.FromLeft && InMiddle(cut[first].Left, extent, width),
            };
            first = last + 1;
        }
    }

    /// <summary>
    /// The cut lettering of letters <paramref name="height"/> pixels high in the colours <paramref name="inks"/> that draws
    /// a run of words as the cartridge does, the run taken into it: the first that agrees with it, or a new one.
    /// </summary>
    /// <remarks>
    /// A run that itself draws one letter two ways (GRAVITY SUIT's T, squeezed in GRAVITY and not in SUIT), or lays one
    /// pair or space two ways, cannot be written exactly by one font (#4831). It is written with the drawing another
    /// lettering of these colours already has, else the one it draws most, the first of those drawn as often.
    /// </remarks>
    private CutLettering CutLetteringFor(string family, string inks, int height, IReadOnlyList<(char Character, RgbaPixel[] Pixels, int Width)> letters,
        IReadOnlyList<(string Pair, int Gap)> gaps)
    {
        string key = $"{height}_{inks}";
        if (!_cutLetterings.TryGetValue(key, out List<CutLettering>? letterings))
            _cutLetterings[key] = letterings = [];

        static bool Same((char Character, RgbaPixel[] Pixels, int Width) one, (char Character, RgbaPixel[] Pixels, int Width) other) =>
            one.Width == other.Width && one.Pixels.AsSpan().SequenceEqual(other.Pixels);
        var kept = new Dictionary<char, (char Character, RgbaPixel[] Pixels, int Width)>();
        foreach (IGrouping<char, (char Character, RgbaPixel[] Pixels, int Width)> same in letters.GroupBy(letter => letter.Character))
        {
            var drawings = same.GroupBy(letter => same.First(first => Same(first, letter)), new LetterDrawing()).ToList();
            if (drawings.Count == 1)
                continue;
            // A drawing another lettering of these colours already has, if any: null where none has (not a default drawing).
            (char Character, RgbaPixel[] Pixels, int Width)? held = drawings.Select(drawing => ((char Character, RgbaPixel[] Pixels, int Width)?)drawing.Key)
                .FirstOrDefault(drawing => letterings.Any(each => each.Letters.TryGetValue(same.Key, out var has) && Same((same.Key, has.Pixels, has.Width), drawing!.Value)));
            kept[same.Key] = held ?? drawings.OrderByDescending(drawing => drawing.Count()).First().Key;
        }

        var laid = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (IGrouping<string, (string Pair, int Gap)> same in gaps.GroupBy(between => between.Pair))
        {
            if (same.Select(between => between.Gap).Distinct().Count() > 1)
                laid[same.Key] = same.GroupBy(between => between.Gap).OrderByDescending(gap => gap.Count()).First().Key;
        }

        letters = [.. letters.Select(letter => kept.TryGetValue(letter.Character, out var drawing) ? drawing : letter)];
        gaps = [.. gaps.Select(between => laid.TryGetValue(between.Pair, out int gap) ? (between.Pair, gap) : between)];

        CutLettering? lettering = letterings.FirstOrDefault(each => each.Agrees(letters, gaps));
        if (lettering is null)
        {
            lettering = new CutLettering($"lettering/cut_{_cutLetteringCount++}.json", height, family);
            letterings.Add(lettering);
        }

        lettering.Add(letters, gaps);
        return lettering;
    }

    /// <summary>Tells two drawings of a letter apart by their pixels and widths.</summary>
    private sealed class LetterDrawing : IEqualityComparer<(char Character, RgbaPixel[] Pixels, int Width)>
    {
        public bool Equals((char Character, RgbaPixel[] Pixels, int Width) one, (char Character, RgbaPixel[] Pixels, int Width) other) =>
            one.Width == other.Width && one.Pixels.AsSpan().SequenceEqual(other.Pixels);

        public int GetHashCode((char Character, RgbaPixel[] Pixels, int Width) drawing) => HashCode.Combine(drawing.Width, drawing.Pixels.Length);
    }

    /// <summary>
    /// Writes each cut lettering: its letters at the left of cells as wide as its widest letter, each as wide as it is to
    /// the next letter of a word (its width and the gap between letters), and a space as wide as the cartridge's.
    /// </summary>
    private void WriteCutLetterings()
    {
        var written = new List<(CutLettering Cut, Lettering Lettering)>();
        foreach (CutLettering lettering in _cutLetterings.Values.SelectMany(letterings => letterings))
        {
            // The gap between letters is the one its words keep most; a pair laid otherwise is kerned so. A space is as
            // wide as the distance across it, less the gap the letter before it keeps.
            int gap = lettering.Gaps.Count > 0
                ? lettering.Gaps.Values.GroupBy(laid => laid.Gap).OrderByDescending(same => same.Sum(laid => laid.Times)).ThenBy(same => same.Key).First().Key
                : 1;
            var kerning = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach ((string pair, (int laidGap, _)) in lettering.Gaps)
            {
                if (laidGap != gap)
                    kerning[pair] = laidGap - gap;
            }

            int? spaceWidth = lettering.Space - gap;
            if (spaceWidth <= 0)
                throw new InvalidDataException($"The space of {lettering.File} is {spaceWidth} pixels wide.");
            string characters = lettering.Order.ToString() + (spaceWidth is not null ? " " : "");
            Dictionary<char, (RgbaPixel[] Pixels, int Width)> letters = lettering.Letters;
            int cell = Math.Max(letters.Values.Max(letter => letter.Width + gap), spaceWidth ?? 0);
            var strip = new RgbaPixel[characters.Length * cell * lettering.Height];
            var widths = new List<int>();
            for (int index = 0; index < characters.Length; index++)
            {
                if (characters[index] == ' ')
                {
                    widths.Add(spaceWidth ?? throw new InvalidOperationException("A space is written with no width."));
                    continue;
                }

                (RgbaPixel[] glyph, int width) = letters[characters[index]];
                for (int y = 0; y < lettering.Height; y++)
                    glyph.AsSpan(y * width, width).CopyTo(strip.AsSpan(y * characters.Length * cell + index * cell, width));
                widths.Add(width + gap);
            }

            Lettering made = Lettering.FromStrip(strip, characters, cell, lettering.Height, widths);
            made.Kerning = kerning;
            written.Add((lettering, made));
        }

        // Each is completed with what the other letterings of its hand draw (#4834).
        foreach ((CutLettering cut, Lettering lettering) in written)
            lettering.Write(_tree, cut.File, [.. written.Where(other => other.Cut.Family == cut.Family).Select(other => other.Lettering)]);
    }
}
