using System.Text;
using Rebirth.Values;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// Words written a whole cell a character (#4829): each character's cell is taken out of the picture that shows it
/// into a lettering, and the words are given back to be written in a text node where the picture showed them.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>
    /// A lettering of a cell a character, gathered from wherever pictures show its characters. Where the cartridge draws
    /// one character otherwise in different places (the ending's Japanese subtitle's two テ), the drawing it shows most
    /// often is kept, the first of those shown as often: a font draws a character one way.
    /// </summary>
    /// <param name="name">Where it is written, without its extension.</param>
    /// <param name="tall">How many pixels high each character's cell is.</param>
    /// <param name="advance">How far one character lies from the next, when not a cell.</param>
    private sealed class LetteringCells(string name, int tall, int? advance = null)
    {
        private readonly Dictionary<char, List<(RgbaPixel[] Cell, int Shown)>> _cells = [];
        private readonly StringBuilder _order = new();

        /// <summary>Its data file.</summary>
        public string File => name + ".json";

        /// <summary>How many pixels high each character's cell is.</summary>
        public int Tall => tall;

        /// <summary>Adds the cell <paramref name="cell"/>, a cell wide, drawing <paramref name="character"/>, as <paramref name="from"/> shows it.</summary>
        /// <exception cref="InvalidDataException">The cell is not a cell.</exception>
        public void Add(char character, RgbaPixel[] cell, string from)
        {
            if (cell.Length != Cell * tall)
                throw new InvalidDataException($"The picture of {character} that {from} gives for {name} is not a cell wide and {tall} high.");
            if (!_cells.TryGetValue(character, out List<(RgbaPixel[] Cell, int Shown)>? drawings))
            {
                _cells[character] = drawings = [];
                _order.Append(character);
            }

            int known = drawings.FindIndex(drawing => drawing.Cell.AsSpan().SequenceEqual(cell));
            if (known < 0)
                drawings.Add((cell, 1));
            else
                drawings[known] = (drawings[known].Cell, drawings[known].Shown + 1);
        }

        /// <summary>The drawing of <paramref name="character"/> kept: the one shown most often, the first of those shown as often.</summary>
        private RgbaPixel[] Kept(char character)
        {
            List<(RgbaPixel[] Cell, int Shown)> drawings = _cells[character];
            int most = drawings.Max(drawing => drawing.Shown);
            return drawings.First(drawing => drawing.Shown == most).Cell;
        }

        /// <summary>
        /// Takes the words <paramref name="text"/> out of <paramref name="pixels"/>, <paramref name="width"/> wide, its first
        /// character's cell at (<paramref name="left"/>, <paramref name="top"/>): each character's cell is added to the
        /// lettering and left clear. The words are named <paramref name="words"/>, and placed where they were.
        /// </summary>
        /// <exception cref="InvalidDataException">The words reach past the picture.</exception>
        public PlacedWordsData Take(RgbaPixel[] pixels, int width, int left, int top, string text, string words, string from)
        {
            if (left < 0 || top < 0 || left + text.Length * Cell > width || (top + tall) * width > pixels.Length)
                throw new InvalidDataException($"The words {text} at ({left}, {top}) reach past {from}.");
            for (int index = 0; index < text.Length; index++)
            {
                var cell = new RgbaPixel[Cell * tall];
                for (int y = 0; y < tall; y++)
                {
                    Span<RgbaPixel> row = pixels.AsSpan((top + y) * width + left + index * Cell, Cell);
                    row.CopyTo(cell.AsSpan(y * Cell, Cell));
                    row.Clear();
                }

                Add(text[index], cell, from);
            }

            return new PlacedWordsData { Words = words, Lettering = File, X = left, Y = top, Centred = InMiddle(left, text.Length * (advance ?? Cell), width) };
        }

        /// <summary>Writes it, completed (<see cref="Lettering"/>), and gives back its data file.</summary>
        public string Write(EngineAssetTree tree)
        {
            var lettering = new Lettering(Cell, tall, proportional: advance is not null);
            foreach (char character in _order.ToString())
                lettering.Add(character, Kept(character), advance);
            return lettering.Write(tree, File);
        }
    }

    /// <summary>
    /// Takes the lines of words <paramref name="lines"/> out of a picture made only of them, each a row of cells from the
    /// first cell with anything drawn in its row, into the lettering <paramref name="cells"/>, and gives back the words,
    /// placed as the picture showed them.
    /// </summary>
    /// <param name="lines">Each line's words, its name and the cell row its top is on.</param>
    /// <exception cref="InvalidDataException">The picture shows anything besides the words.</exception>
    private List<PlacedWordsData> CellWordsOnly(
        RgbaPixel[] pixels, int width, LetteringCells cells, IReadOnlyList<(string Text, string Name, int Row)> lines, string from)
    {
        int tall = cells.Tall;
        var words = new List<PlacedWordsData>();
        foreach ((string text, string name, int row) in lines)
        {
            int top = row * Cell;
            int left = Enumerable.Range(0, width / Cell).FirstOrDefault(column => CellShows(pixels, width, column * Cell, top, tall), -1);
            if (left < 0)
                throw new InvalidDataException($"{from} shows nothing on the row of its words {text}.");
            words.Add(cells.Take(pixels, width, left * Cell, top, text, Words(name, text), from));
        }

        RequireClear(pixels, from);
        return words;
    }

    /// <summary>Whether the cell of <paramref name="pixels"/>, <paramref name="width"/> wide, at (<paramref name="left"/>, <paramref name="top"/>) shows anything.</summary>
    private static bool CellShows(RgbaPixel[] pixels, int width, int left, int top, int tall)
    {
        for (int y = top; y < top + tall; y++)
        {
            for (int x = left; x < left + Cell; x++)
            {
                if (pixels[y * width + x].A != 0)
                    return true;
            }
        }

        return false;
    }

    /// <summary>Requires that nothing is left of a picture once its words have been taken out.</summary>
    /// <exception cref="InvalidDataException">Something is left.</exception>
    private static void RequireClear(RgbaPixel[] pixels, string from)
    {
        if (pixels.Any(pixel => pixel.A != 0))
            throw new InvalidDataException($"{from} shows more than its words, which this does not take for words.");
    }
}
