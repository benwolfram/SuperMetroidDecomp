using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.SheetFamilies;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The extracted sheets of what is shown outside play and over it: the cinematics' sprites and pictures, the menus,
/// the map, the HUD. Their frames are cut by name, in one of the sheet's shades where the old game drew them in one.
/// </summary>
internal sealed partial class EngineSheets
{
    /// <summary>The name of the sheets' family that holds everything that is neither an enemy, a boss's body nor a room's blocks.</summary>
    internal const string SpriteFamily = AssetFamilyNames.SpriteSheetDirectoryName;

    /// <summary>The written name of one of the old game's sprite sheets.</summary>
    internal static string SheetOf(SpriteSheetId sheet) => SpriteSheetDefinitions.FileNames[sheet];

    /// <summary>Where the frame <paramref name="frame"/> of the sprite sheet <paramref name="sheet"/>, in <paramref name="shades"/>, comes from (#4755).</summary>
    internal static PictureSource SpriteSource(SpriteSheetId sheet, string frame, params string[] shades) => PictureSource.Cut(SpriteFamily, SheetOf(sheet), frame, shades);

    /// <summary>The frame of a sprite sheet named <paramref name="frame"/>.</summary>
    /// <exception cref="InvalidDataException">The assets have no such sheet, or the sheet no such frame.</exception>
    private (ConvertedSheetDocument Document, ConvertedSheetFrameDocument Frame) SpriteFrame(SpriteSheetId sheet, string frame)
    {
        string name = SheetOf(sheet);
        ConvertedSheetDocument document = _composed.TryGetValue((SpriteFamily, name), out ConvertedSheetDocument? found)
            ? found
            : throw new InvalidDataException($"The installation has no sheet {name} in {SpriteFamily}.");
        return document.Frames.TryGetValue(frame, out ConvertedSheetFrameDocument? placed)
            ? (document, placed)
            : throw new InvalidDataException($"The sheet {name} has no frame {frame}.");
    }

    /// <summary>Whether a sprite sheet has a frame named <paramref name="frame"/>.</summary>
    internal bool HasSprite(SpriteSheetId sheet, string frame) =>
        _composed.TryGetValue((SpriteFamily, SheetOf(sheet)), out ConvertedSheetDocument? document) && document.Frames.ContainsKey(frame);

    /// <summary>Whether a sprite sheet's frame named <paramref name="frame"/> shows anything.</summary>
    internal bool SpriteShows(SpriteSheetId sheet, string frame) => SpriteFrame(sheet, frame).Frame.Picture.ShowsAnything;

    /// <summary>Whether the assets list <paramref name="frame"/> among the pictures of a sprite sheet that show nothing.</summary>
    internal bool SpriteIsBlank(SpriteSheetId sheet, string frame) =>
        _composed.TryGetValue((SpriteFamily, SheetOf(sheet)), out ConvertedSheetDocument? document) && document.Blank is { } blank && blank.Contains(frame);

    /// <summary>The names of a sprite sheet's frames, in the sheet's order.</summary>
    internal IReadOnlyList<string> SpriteNames(SpriteSheetId sheet) =>
        _composed.TryGetValue((SpriteFamily, SheetOf(sheet)), out ConvertedSheetDocument? document)
            ? [.. document.Frames.Keys]
            : throw new InvalidDataException($"The installation has no sheet {SheetOf(sheet)} in {SpriteFamily}.");

    /// <summary>The names of a sprite sheet's shades that begin with <paramref name="prefix"/>, in the sheet's order.</summary>
    internal IReadOnlyList<string> SpriteShades(SpriteSheetId sheet, string prefix) =>
        _composed.TryGetValue((SpriteFamily, SheetOf(sheet)), out ConvertedSheetDocument? document)
            ? [.. (document.Shades?.Keys.AsEnumerable() ?? []).Where(shade => shade.StartsWith(prefix, StringComparison.Ordinal))]
            : throw new InvalidDataException($"The installation has no sheet {SheetOf(sheet)} in {SpriteFamily}.");

    /// <summary>Whether a sheet of any family has a frame named <paramref name="frame"/> that shows something.</summary>
    internal bool Shows(string family, string sheet, string frame) =>
        _composed.TryGetValue((family, sheet), out ConvertedSheetDocument? document)
        && document.Frames.TryGetValue(frame, out ConvertedSheetFrameDocument? placed) && placed.Picture.ShowsAnything;

    /// <summary>The pixels of one frame of a sheet of any family, row by row, at the frame's own size and in the sheet's own colours.</summary>
    /// <exception cref="InvalidDataException">The sheet or the frame is not there, or the frame shows nothing.</exception>
    internal (RgbaPixel[] Pixels, int Width, int Height) PictureOf(string family, string sheet, string frame)
    {
        ConvertedSheetDocument document = _composed.TryGetValue((family, sheet), out ConvertedSheetDocument? found)
            ? found
            : throw new InvalidDataException($"The installation has no sheet {sheet} in {family}.");
        if (!document.Frames.TryGetValue(frame, out ConvertedSheetFrameDocument? placed) || !placed.Picture.ShowsAnything)
            throw new InvalidDataException($"The sheet {sheet} has no frame {frame} that shows anything.");
        RgbaPixel[] pixels = FramePixels(family, sheet, frame, placed.Size.X, placed.Size.Y)
            ?? throw new InvalidDataException($"The frame {frame} of the sheet {sheet} shows nothing.");
        return (pixels, placed.Size.X, placed.Size.Y);
    }

    /// <summary>The size of a sprite sheet's frame, and the point of it that is the place of what it shows.</summary>
    internal (int Width, int Height, int OriginX, int OriginY) SpriteSize(SpriteSheetId sheet, string frame)
    {
        ConvertedSheetFrameDocument placed = SpriteFrame(sheet, frame).Frame;
        return (placed.Size.X, placed.Size.Y, placed.Origin.X, placed.Origin.Y);
    }

    /// <summary>
    /// The pixels of one frame of a sprite sheet, row by row, at the frame's own size; as the shades named show it,
    /// one laid over another, where any are named.
    /// </summary>
    /// <exception cref="InvalidDataException">The frame is not there or shows nothing, or the sheet lacks a shade.</exception>
    internal (RgbaPixel[] Pixels, int Width, int Height) SpritePixels(SpriteSheetId sheet, string frame, params string[] shades)
    {
        (ConvertedSheetDocument document, ConvertedSheetFrameDocument placed) = SpriteFrame(sheet, frame);
        string name = SheetOf(sheet);
        if (!placed.Picture.ShowsAnything)
            throw new InvalidDataException($"The frame {frame} of the sheet {name} shows nothing.");
        return (shades.Length == 0 ? placed.Picture.Pixels() : placed.Picture.Pixels(ShadesOf(name, document, shades)), placed.Size.X, placed.Size.Y);
    }

    /// <summary>
    /// Cuts named frames of a sprite sheet into one picture each under <paramref name="folder"/>, all on one canvas
    /// with the place of what they show at the same point of each; in the shades named, where any are. A picture
    /// some of whose pixels the sheet tells apart by region has its map of regions beside it, so that a change of
    /// colours that reaches only one region of it can be shown on it.
    /// </summary>
    internal EngineSheetPictures CutSprites(EngineAssetTree tree, SpriteSheetId sheet, string folder, IEnumerable<string> frames, params string[] shades) =>
        CutSprites(tree, sheet, folder, frames, null, shades);

    /// <summary>As <see cref="CutSprites(EngineAssetTree, SpriteSheetId, string, IEnumerable{string}, string[])"/>, each picture changed by <paramref name="beforeWriting"/> before it is written.</summary>
    internal EngineSheetPictures CutSprites(
        EngineAssetTree tree, SpriteSheetId sheet, string folder, IEnumerable<string> frames, Action<string, RgbaPixel[], int, int>? beforeWriting, params string[] shades)
    {
        string name = SheetOf(sheet);
        if (!_composed.ContainsKey((SpriteFamily, name)))
            throw new InvalidDataException($"The installation has no sheet {name} in {SpriteFamily}.");
        return CutFrames(
            tree, SpriteFamily, folder, [.. frames.Distinct(StringComparer.Ordinal).Select(frame => (frame, name))], shades.Length == 0 ? null : shades,
            fileName: null, regionMaps: true, beforeWriting);
    }

    /// <summary>
    /// Writes one frame of a sprite sheet as the picture <paramref name="path"/>, at the frame's own size, and gives
    /// the path back: a whole picture, such as a card or a floor.
    /// </summary>
    internal string WriteSprite(EngineAssetTree tree, SpriteSheetId sheet, string frame, string path, params string[] shades) =>
        SpriteOnce(path, $"{sheet} {frame} in [{string.Join(", ", shades)}]", () =>
        {
            (RgbaPixel[] pixels, int width, int height) = SpritePixels(sheet, frame, shades);
            tree.WritePicture(path, width, height, pixels, PictureSource.Cut(SpriteFamily, SheetOf(sheet), frame, shades));
            return path;
        });

    /// <summary>
    /// Writes one frame of a sprite sheet as <see cref="WriteSprite"/> does, in the sheet's own colours, with its map
    /// of regions beside it where the sheet tells regions apart: a picture whose colours are changed where it is
    /// drawn.
    /// </summary>
    internal string WriteSpriteWithRegions(EngineAssetTree tree, SpriteSheetId sheet, string frame, string path) =>
        SpriteOnce(path, $"{sheet} {frame} with its regions", () =>
        {
            (RgbaPixel[] pixels, int width, int height) = SpritePixels(sheet, frame);
            tree.WritePicture(path, width, height, pixels, PictureSource.Cut(SpriteFamily, SheetOf(sheet), frame));
            string name = SheetOf(sheet);
            if (HasRegions(SpriteFamily, name))
                tree.WriteRegionMap(path, width, height, FrameRegions(SpriteFamily, name, frame), PictureSource.Cut(SpriteFamily, SheetOf(sheet), frame));
            return path;
        });

    /// <summary>
    /// Writes a font: the frames given, each one character's cell and all of one size, side by side in one picture,
    /// with the data file that lists the characters in that order.
    /// </summary>
    /// <param name="tree">The tree the font is written to.</param>
    /// <param name="file">The font's data file; its picture is written beside it under the same name.</param>
    /// <param name="sheet">The sheet the characters' frames are on.</param>
    /// <param name="characters">Each character and the frame that shows it.</param>
    /// <param name="lineHeight">How far apart the font's lines lie, where that is not a cell's height.</param>
    /// <param name="shades">The shades the frames are cut in, where any are named.</param>
    /// <exception cref="InvalidDataException">There are no characters, one is listed twice, or the frames are not all of one size.</exception>
    internal void WriteFont(
        EngineAssetTree tree, string file, SpriteSheetId sheet, IReadOnlyList<(char Character, string Frame)> characters, int? lineHeight = null, params string[] shades)
    {
        if (characters.Count == 0)
            throw new InvalidDataException($"The font {file} is given no characters.");
        if (characters.Select(character => character.Character).Distinct().Count() != characters.Count)
            throw new InvalidDataException($"The font {file} is given a character twice.");
        (RgbaPixel[] first, int width, int height) = SpritePixels(sheet, characters[0].Frame, shades);
        var strip = new RgbaPixel[width * characters.Count * height];
        for (int index = 0; index < characters.Count; index++)
        {
            (RgbaPixel[] pixels, int cellWidth, int cellHeight) = index == 0 ? (first, width, height) : SpritePixels(sheet, characters[index].Frame, shades);
            if (cellWidth != width || cellHeight != height)
                throw new InvalidDataException($"The font {file} has characters of different sizes: {characters[index].Frame} is {cellWidth} by {cellHeight}, not {width} by {height}.");
            for (int y = 0; y < height; y++)
                pixels.AsSpan(y * width, width).CopyTo(strip.AsSpan((y * characters.Count + index) * width, width));
        }

        Lettering lettering = Lettering.FromStrip(strip, new string([.. characters.Select(character => character.Character)]), width, height);
        lettering.LineHeight = lineHeight;
        lettering.Write(tree, file);
    }
}
