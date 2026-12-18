using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The pieces the Godot game's options page over the pause screen is drawn with (#4692), cut from the pause screen's
/// own pictures: the page's frame and one of the equipment page's boxes as pictures of nine cells with plain edges, the
/// ends of the frame's name, the field of a box's heading, the bullets of the equipment page's labels lit and dim with
/// the colours of their fields and letters, the brackets about the reserves' mode, a slider's knob made of the two
/// brackets side by side, and the selector: the equipment page's outline without the lamp it lights in its left cell,
/// which the options page's rows have bullets and marks of their own in place of (#4745).
/// </summary>
public sealed partial class EngineAssetWriter
{
    // The pause screen's frame in an area's backdrop, as the cartridge lays it out in characters: its corner cells,
    // a cell of its top edge clear of the area's name, and the cells holding the ends of the name's gap, the bar's end
    // and three marks each, with a column between the bar and the marks that shows nothing.
    private const int FrameLeft = 0, FrameTop = 5 * Cell, FrameRight = 31 * Cell, FrameBottom = 24 * Cell, FramePlainTop = Cell;
    private const int TitleLeftEnd = 9 * Cell, TitleRightEnd = 22 * Cell, TitleBlankColumn = TitleLeftEnd + 2;

    // The equipment page's SUIT box in its base picture, in characters: its corner cells and a cell of its top edge
    // clear of its heading; and a column of its heading's field, clear of the heading's letters.
    private const int BoxLeft = 20 * Cell, BoxTop = 8 * Cell, BoxRight = 30 * Cell, BoxBottom = 11 * Cell, BoxPlainTop = BoxLeft + Cell;
    private const int BoxHeadingColumn = 24 * Cell + 1;

    /// <summary>
    /// Writes the options page's pieces and gives the data that names them: from the area's <paramref name="backdrop"/>,
    /// the equipment page's <paramref name="equipmentBase"/>, a label <paramref name="lit"/> and <paramref name="dim"/>,
    /// the reserves' <paramref name="mode"/> line, and the equipment page's <paramref name="selector"/>, its outline alone;
    /// with the colour of the reserves' mode's letters, which the page's words and a slider's line are drawn in,
    /// and the lit label's field's, which the lines that join a row to those under it are.
    /// </summary>
    /// <exception cref="InvalidDataException">A picture is not laid out as the cartridge's is.</exception>
    private OptionsPageData OptionsPagePieces(string backdrop, string equipmentBase, string lit, string dim, string mode, string selector)
    {
        const string folder = "pause";
        // Cut from the pictures as the cartridge draws them, words and all: the screen's own are written without their words (#4829).
        CutPicture Drawn(string frame)
        {
            (RgbaPixel[] pixels, int width, int height) = _sheets.SpritePixels(SpriteSheetId.PausePictures, frame);
            return CutPicture.Of(pixels, width, height);
        }

        CutPicture frame = Drawn(backdrop), box = Drawn(equipmentBase);
        CutPicture litLabel = Drawn(lit), dimLabel = Drawn(dim), modeLine = Drawn(mode);

        // The frame's middle is the grid beside its corner, which repeats every cell.
        var frameParts = new CutPicture(3 * Cell, 3 * Cell);
        frameParts.NineCells(frame, FrameLeft, FrameTop, FrameRight, FrameBottom, FramePlainTop, frame.Cut(FrameLeft + Cell, FrameTop + Cell, Cell, Cell));

        // The name's gap: its two ends, and between them a cell of the column that shows nothing.
        var title = new CutPicture(3 * Cell, Cell);
        title.Paste(frame.Cut(TitleLeftEnd, FrameTop, Cell, Cell), 0, 0);
        title.Paste(frame.Cut(TitleBlankColumn, FrameTop, 1, Cell).Widened(Cell), Cell, 0);
        title.Paste(frame.Cut(TitleRightEnd, FrameTop, Cell, Cell), 2 * Cell, 0);

        // A box's middle is the black of the inside of its rim, the last column of its left edge's cell; the cartridge
        // leaves it clear past the rim.
        RgbaPixel inside = box.At(BoxLeft + Cell - 1, BoxTop + Cell);
        if (inside.A != byte.MaxValue)
            throw new InvalidDataException($"The rim of the SUIT box in {equipmentBase} is not opaque inside its left edge.");
        var boxParts = new CutPicture(3 * Cell, 3 * Cell);
        boxParts.NineCells(box, BoxLeft, BoxTop, BoxRight, BoxBottom, BoxPlainTop, CutPicture.Filled(Cell, Cell, inside));
        CutPicture heading = box.Cut(BoxHeadingColumn, BoxTop, 1, Cell);
        if (Enumerable.Range(0, Cell).Any(y => heading.At(0, y) != inside))
            throw new InvalidDataException($"The column of the SUIT box's heading in {equipmentBase} is not the box's black throughout.");

        (string litBullet, RgbaPixel litLetters, RgbaPixel litField) = LabelParts(litLabel, lit, $"{folder}/options_bullet_lit.png");
        (string dimBullet, RgbaPixel dimLetters, RgbaPixel dimField) = LabelParts(dimLabel, dim, $"{folder}/options_bullet_dim.png");

        (CutPicture open, CutPicture close, RgbaPixel letters) = Brackets(modeLine, mode);

        // A slider's knob: the open bracket and the close bracket side by side.
        var knob = new CutPicture(open.Width + close.Width, Cell);
        knob.Paste(open, 0, 0);
        knob.Paste(close, open.Width, 0);
        return new OptionsPageData
        {
            Frame = WriteCut(frameParts, $"{folder}/options_frame.png"),
            Title = WriteCut(title, $"{folder}/options_title.png"),
            Letters = Hex(letters),
            Box = WriteCut(boxParts, $"{folder}/options_box.png"),
            Heading = WriteCut(heading.Widened(Cell), $"{folder}/options_heading.png"),
            Label = new OptionsLabelsData
            {
                Lit = new OptionsLabelData { Bullet = litBullet, Letters = Hex(litLetters), Field = Hex(litField) },
                Dim = new OptionsLabelData { Bullet = dimBullet, Letters = Hex(dimLetters), Field = Hex(dimField) },
            },
            Brackets = new OptionsBracketsData
            {
                Open = WriteCut(open, $"{folder}/options_bracket_open.png"),
                Close = WriteCut(close, $"{folder}/options_bracket_close.png"),
            },
            Knob = WriteCut(knob, $"{folder}/options_knob.png"),
            Selector = WriteCut(Outline(CutPicture.Read(_tree, selector), selector), $"{folder}/options_selector.png"),
        };
    }

    /// <summary>
    /// Writes at <paramref name="path"/> the bullet of the label <paramref name="label"/> (read from <paramref name="file"/>),
    /// its first cell with the field cleared, and gives the colour of its letters and of its field, which is one colour.
    /// </summary>
    private (string Bullet, RgbaPixel Letters, RgbaPixel Field) LabelParts(CutPicture label, string file, string path)
    {
        // The bullet's cell ends in a column of the field alone.
        RgbaPixel field = label.At(Cell - 1, 0);
        if (Enumerable.Range(0, Cell).Any(y => label.At(Cell - 1, y) != field))
            throw new InvalidDataException($"The label {file} has more than its field in the last column of its bullet's cell.");
        RgbaPixel[] letters = [.. label.Colours(Cell, 0, label.Width - Cell, label.Height).Where(colour => colour != field)];
        if (letters.Length != 1)
            throw new InvalidDataException($"The label {file} has {letters.Length} colours of letters on its field, where one was looked for.");
        return (WriteCut(label.Cut(0, 0, Cell, Cell).Cleared(field), path), letters[0], field);
    }

    /// <summary>
    /// The outline of the equipment page's <paramref name="selector"/> (read from <paramref name="file"/>), the colour of its
    /// corner, with everything else in it cleared: the lamp in its left cell.
    /// </summary>
    private static CutPicture Outline(CutPicture selector, string file)
    {
        RgbaPixel outline = selector.At(0, 0);
        if (outline.A != byte.MaxValue)
            throw new InvalidDataException($"The selector {file} has no opaque outline at its corner.");
        return selector.Kept(outline);
    }

    /// <summary>
    /// The two brackets about the setting in the reserves' mode line <paramref name="line"/> (read from
    /// <paramref name="file"/>), MODE [ AUTO ]: the runs of columns holding a colour that is neither its field's nor its
    /// letters', the colour most of what is not field is; and that colour.
    /// </summary>
    private static (CutPicture Open, CutPicture Close, RgbaPixel Letters) Brackets(CutPicture line, string file)
    {
        RgbaPixel field = line.At(0, 0);
        RgbaPixel letters = line.Colours(0, 0, line.Width, line.Height, distinct: false).Where(colour => colour != field)
            .GroupBy(colour => colour).OrderByDescending(group => group.Count()).First().Key;
        bool[] bracket = [.. Enumerable.Range(0, line.Width).Select(x => Enumerable.Range(0, line.Height).Any(y => line.At(x, y) != field && line.At(x, y) != letters))];
        var runs = new List<(int Start, int Width)>();
        for (int x = 0; x < line.Width; x++)
        {
            if (!bracket[x])
                continue;
            if (runs.Count > 0 && runs[^1].Start + runs[^1].Width == x)
                runs[^1] = (runs[^1].Start, runs[^1].Width + 1);
            else
                runs.Add((x, 1));
        }

        if (runs.Count != 2)
            throw new InvalidDataException($"The reserves' mode line {file} has {runs.Count} runs of bracket columns, where two were looked for.");
        return (line.Cut(runs[0].Start, 0, runs[0].Width, line.Height), line.Cut(runs[1].Start, 0, runs[1].Width, line.Height), letters);
    }

    private string WriteCut(CutPicture picture, string path)
    {
        _tree.WritePicture(path, picture.Width, picture.Height, picture.Pixels, PictureSource.Made("a part cut from a picture of the pause screen's options page"));
        return path;
    }

    private static string Hex(RgbaPixel colour) => $"#{colour.R:x2}{colour.G:x2}{colour.B:x2}";

    /// <summary>A picture held as its pixels, row by row, to cut cells from and paste them into.</summary>
    private sealed partial class CutPicture(int width, int height)
    {
        public int Width { get; } = width;

        public int Height { get; } = height;

        public RgbaPixel[] Pixels { get; } = new RgbaPixel[width * height];

        public static CutPicture Of(RgbaPixel[] pixels, int width, int height)
        {
            var picture = new CutPicture(width, height);
            pixels.CopyTo(picture.Pixels, 0);
            return picture;
        }

        public static CutPicture Read(EngineAssetTree tree, string path)
        {
            RgbaPixel[] pixels = tree.ReadPicture(path, out Extent16<ImagePixels> size);
            var picture = new CutPicture(size.X, size.Y);
            pixels.CopyTo(picture.Pixels, 0);
            return picture;
        }

        public static CutPicture Filled(int width, int height, RgbaPixel colour)
        {
            var picture = new CutPicture(width, height);
            Array.Fill(picture.Pixels, colour);
            return picture;
        }

        public RgbaPixel At(int x, int y) => x >= 0 && x < Width && y >= 0 && y < Height
            ? Pixels[y * Width + x]
            : throw new InvalidDataException($"The pixel ({x}, {y}) lies outside a picture of {Width} by {Height}.");

        public CutPicture Cut(int x, int y, int width, int height)
        {
            var cut = new CutPicture(width, height);
            for (int row = 0; row < height; row++)
            {
                for (int column = 0; column < width; column++)
                    cut.Pixels[row * width + column] = At(x + column, y + row);
            }

            return cut;
        }

        public void Paste(CutPicture part, int x, int y)
        {
            for (int row = 0; row < part.Height; row++)
            {
                for (int column = 0; column < part.Width; column++)
                    Pixels[(y + row) * Width + x + column] = part.At(column, row);
            }
        }

        /// <summary>This picture, one column wide, repeated to <paramref name="width"/> columns.</summary>
        public CutPicture Widened(int width)
        {
            if (Width != 1)
                throw new InvalidOperationException("Only a single column is widened.");
            var wide = new CutPicture(width, Height);
            for (int x = 0; x < width; x++)
                wide.Paste(this, x, 0);
            return wide;
        }

        /// <summary>This picture with every pixel of <paramref name="colour"/> made clear.</summary>
        public CutPicture Cleared(RgbaPixel colour)
        {
            var cleared = new CutPicture(Width, Height);
            for (int index = 0; index < Pixels.Length; index++)
                cleared.Pixels[index] = Pixels[index] == colour ? default : Pixels[index];
            return cleared;
        }

        /// <summary>This picture with every pixel not of <paramref name="colour"/> made clear.</summary>
        public CutPicture Kept(RgbaPixel colour)
        {
            var kept = new CutPicture(Width, Height);
            for (int index = 0; index < Pixels.Length; index++)
                kept.Pixels[index] = Pixels[index] == colour ? colour : default;
            return kept;
        }

        public IEnumerable<RgbaPixel> Colours(int x, int y, int width, int height, bool distinct = true)
        {
            IEnumerable<RgbaPixel> all = Enumerable.Range(y, height).SelectMany(row => Enumerable.Range(x, width).Select(column => At(column, row)));
            return distinct ? all.Distinct() : all;
        }

        /// <summary>
        /// Fills this picture, three cells each way, with a frame of <paramref name="source"/>: the corner cells at
        /// (<paramref name="left"/>, <paramref name="top"/>) and (<paramref name="right"/>, <paramref name="bottom"/>),
        /// the top edge's cell at <paramref name="plainTop"/> across, the cells beside the corners for the other edges,
        /// and <paramref name="middle"/> between.
        /// </summary>
        public void NineCells(CutPicture source, int left, int top, int right, int bottom, int plainTop, CutPicture middle)
        {
            Paste(source.Cut(left, top, Cell, Cell), 0, 0);
            Paste(source.Cut(plainTop, top, Cell, Cell), Cell, 0);
            Paste(source.Cut(right, top, Cell, Cell), 2 * Cell, 0);
            Paste(source.Cut(left, top + Cell, Cell, Cell), 0, Cell);
            Paste(middle, Cell, Cell);
            Paste(source.Cut(right, top + Cell, Cell, Cell), 2 * Cell, Cell);
            Paste(source.Cut(left, bottom, Cell, Cell), 0, 2 * Cell);
            Paste(source.Cut(left + Cell, bottom, Cell, Cell), Cell, 2 * Cell);
            Paste(source.Cut(right, bottom, Cell, Cell), 2 * Cell, 2 * Cell);
        }
    }
}
