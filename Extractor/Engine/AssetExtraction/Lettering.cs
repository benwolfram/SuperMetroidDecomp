using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// A lettering as its writer makes it, before it is written (#4834): its characters in order, each a cell of pixels, all
/// cells one size; for a lettering whose letters are as wide as each is, how far each takes the next; and how far apart
/// its lines lie and how it kerns its pairs, where it says. Every lettering the extractor writes is completed before it is
/// written (<see cref="LetteringCompletion"/>), so that it draws every letter a language needs.
/// </summary>
internal sealed class Lettering
{
    private readonly List<char> _characters = [];
    private readonly Dictionary<char, RgbaPixel[]> _cells = [];
    private readonly Dictionary<char, int>? _widths;

    /// <summary>A lettering of no characters yet, of cells <paramref name="cellWidth"/> by <paramref name="cellHeight"/>; each as wide as it is where <paramref name="proportional"/>.</summary>
    public Lettering(int cellWidth, int cellHeight, bool proportional)
    {
        if (cellWidth <= 0 || cellHeight <= 0)
            throw new ArgumentOutOfRangeException(nameof(cellWidth), $"A lettering's cell is {cellWidth} by {cellHeight}.");
        CellWidth = cellWidth;
        CellHeight = cellHeight;
        _widths = proportional ? [] : null;
    }

    /// <summary>The lettering of <paramref name="characters"/> drawn side by side in <paramref name="strip"/>, each a cell, as wide as <paramref name="widths"/> give where they are given.</summary>
    public static Lettering FromStrip(ReadOnlySpan<RgbaPixel> strip, string characters, int cellWidth, int cellHeight, IReadOnlyList<int>? widths = null)
    {
        ArgumentNullException.ThrowIfNull(characters);
        if (strip.Length != characters.Length * cellWidth * cellHeight)
            throw new InvalidDataException($"A strip of {strip.Length} pixels is not {characters.Length} cells of {cellWidth} by {cellHeight}.");
        if (widths is not null && widths.Count != characters.Length)
            throw new InvalidDataException($"A lettering of {characters.Length} characters is given {widths.Count} widths.");
        var lettering = new Lettering(cellWidth, cellHeight, widths is not null);
        for (int index = 0; index < characters.Length; index++)
        {
            var cell = new RgbaPixel[cellWidth * cellHeight];
            for (int y = 0; y < cellHeight; y++)
                strip.Slice((y * characters.Length + index) * cellWidth, cellWidth).CopyTo(cell.AsSpan(y * cellWidth, cellWidth));
            lettering.Add(characters[index], cell, widths?[index]);
        }

        return lettering;
    }

    /// <summary>How wide each cell is.</summary>
    public int CellWidth { get; private set; }

    /// <summary>How high each cell is.</summary>
    public int CellHeight { get; }

    /// <summary>Its characters, in order.</summary>
    public IReadOnlyList<char> Characters => _characters;

    /// <summary>Whether each letter is as wide as it is, not a cell.</summary>
    public bool IsProportional => _widths is not null;

    /// <summary>How far apart its lines lie, where not a cell's height.</summary>
    public int? LineHeight { get; set; }

    /// <summary>How much more or less each pair it kerns lies apart, where it kerns any.</summary>
    public Dictionary<string, int>? Kerning { get; set; }

    /// <summary>Whether it has <paramref name="character"/>.</summary>
    public bool Has(char character) => _cells.ContainsKey(character);

    /// <summary>The cell of <paramref name="character"/>.</summary>
    public RgbaPixel[] CellOf(char character) =>
        _cells.TryGetValue(character, out RgbaPixel[]? cell) ? cell : throw new KeyNotFoundException($"The lettering has no {character}.");

    /// <summary>How far <paramref name="character"/> takes the next: its width, or a cell's.</summary>
    public int WidthOf(char character) => _widths is null ? CellWidth : _widths[character];

    /// <summary>Adds <paramref name="character"/>, drawn as <paramref name="cell"/>, as wide as <paramref name="width"/> where its letters are as wide as each is.</summary>
    public void Add(char character, RgbaPixel[] cell, int? width = null)
    {
        ArgumentNullException.ThrowIfNull(cell);
        if (cell.Length != CellWidth * CellHeight)
            throw new InvalidDataException($"The cell of {character} is not {CellWidth} by {CellHeight}.");
        if ((_widths is null) != (width is null))
            throw new InvalidDataException($"The character {character} is given {(width is null ? "no width" : "a width")}, and the lettering's letters are {(_widths is null ? "a cell wide" : "as wide as each is")}.");
        if (!_cells.TryAdd(character, cell))
            throw new InvalidDataException($"The lettering is given {character} twice.");
        _characters.Add(character);
        if (_widths is not null && width is { } wide)
            _widths[character] = wide;
    }

    /// <summary>Makes every cell <paramref name="width"/> wide, each drawing kept at its left.</summary>
    public void Widen(int width)
    {
        if (width < CellWidth)
            throw new ArgumentOutOfRangeException(nameof(width), $"A lettering's cells are not narrowed, from {CellWidth} to {width}.");
        if (_widths is null)
            throw new InvalidOperationException("A lettering whose letters are a cell wide is not widened.");
        foreach (char character in _characters)
        {
            RgbaPixel[] old = _cells[character];
            var wider = new RgbaPixel[width * CellHeight];
            for (int y = 0; y < CellHeight; y++)
                old.AsSpan(y * CellWidth, CellWidth).CopyTo(wider.AsSpan(y * width, CellWidth));
            _cells[character] = wider;
        }

        CellWidth = width;
    }

    /// <summary>Its cells side by side, in the order of its characters.</summary>
    public RgbaPixel[] Strip()
    {
        var strip = new RgbaPixel[_characters.Count * CellWidth * CellHeight];
        for (int index = 0; index < _characters.Count; index++)
        {
            RgbaPixel[] cell = _cells[_characters[index]];
            for (int y = 0; y < CellHeight; y++)
                cell.AsSpan(y * CellWidth, CellWidth).CopyTo(strip.AsSpan((y * _characters.Count + index) * CellWidth, CellWidth));
        }

        return strip;
    }

    /// <summary>Where its capitals stand in their cells, as its H's ink does; none for a lettering with no H.</summary>
    private Rebirth.Values.CapitalsData? Capitals()
    {
        if (!_cells.TryGetValue('H', out RgbaPixel[]? cell))
            return null;
        int[] inked = [.. Enumerable.Range(0, CellHeight).Where(y => cell.AsSpan(y * CellWidth, CellWidth).ToArray().Any(pixel => pixel.A != 0))];
        if (inked.Length == 0)
            throw new InvalidDataException("The lettering's H has no ink.");
        return new Rebirth.Values.CapitalsData { Top = inked[0], Height = inked[^1] + 1 - inked[0] };
    }

    /// <summary>
    /// Completes it (<see cref="LetteringCompletion"/>), with what <paramref name="family"/>, letterings of the same hand,
    /// draw, and writes it to <paramref name="file"/>, its data file, with its picture beside it; gives back the file.
    /// </summary>
    public string Write(EngineAssetTree tree, string file, IReadOnlyList<Lettering>? family = null)
    {
        ArgumentNullException.ThrowIfNull(tree);
        ArgumentException.ThrowIfNullOrWhiteSpace(file);
        LetteringCompletion.Complete(this, family ?? []);
        string picture = file[..file.LastIndexOf('.')] + ".png";
        tree.WritePicture(picture, _characters.Count * CellWidth, CellHeight, Strip(), PictureSource.Made("a lettering's characters in a strip, completed from the letterings of its hand"));
        tree.WriteData(file, new Rebirth.Values.PixelFontData
        {
            Picture = picture,
            Cell = new Rebirth.Values.CellSizeData { Width = CellWidth, Height = CellHeight },
            Characters = new string([.. _characters]),
            Capitals = Capitals(),
            LineHeight = LineHeight,
            Widths = _widths is null ? null : [.. _characters.Select(character => _widths[character])],
            Kerning = Kerning is { Count: > 0 } ? Kerning : null,
        }.Serialize());
        return file;
    }
}
