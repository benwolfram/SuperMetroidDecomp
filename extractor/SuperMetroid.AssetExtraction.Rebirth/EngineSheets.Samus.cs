using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>What cutting Samus's sheets needs beyond what an enemy's does: frames picked by name and written under names given for them.</summary>
internal sealed partial class EngineSheets
{
    /// <summary>The names of the frames one sheet holds.</summary>
    /// <exception cref="InvalidDataException">The family has no such sheet.</exception>
    internal IReadOnlyCollection<string> FramesOf(string family, string sheet) => Document(family, sheet).Frames.Keys;

    /// <summary>Whether a sheet lists <paramref name="frame"/> as one that shows nothing.</summary>
    internal bool ShowsNothing(string family, string sheet, string frame) =>
        Document(family, sheet).Blank?.Contains(frame) == true;

    /// <summary>The point of a frame that is the place of the thing it shows, from the frame's top-left corner, and the frame's size.</summary>
    /// <exception cref="InvalidDataException">The sheet has no such frame.</exception>
    internal (int OriginX, int OriginY, int Width, int Height) FramePlace(string family, string sheet, string frame) =>
        Document(family, sheet).Frames.TryGetValue(frame, out ConvertedSheetFrameDocument? placed)
            ? (placed.Origin.X, placed.Origin.Y, placed.Size.X, placed.Size.Y)
            : throw new InvalidDataException($"The sheet {sheet} has no frame {frame}.");

    /// <summary>
    /// Cuts named frames of one sheet onto one canvas of their own, as one of the sheet's shades shows them or, with no
    /// shade named, as they are; each is written under the file name <paramref name="fileName"/> gives for it. With
    /// <paramref name="regionMaps"/>, a picture some of whose pixels the sheet tells apart by region has its map of
    /// regions written beside it, for a thing whose colours are changed where it is drawn.
    /// </summary>
    /// <exception cref="InvalidDataException">The sheet has no such frame or shade.</exception>
    internal EngineSheetPictures CutNamed(
        EngineAssetTree tree, string family, string folder, string sheet, IEnumerable<string> frames, string? shade, Func<string, string> fileName,
        bool regionMaps = false)
    {
        _ = Document(family, sheet);
        return CutFrames(tree, family, folder, [.. frames.Select(frame => (frame, sheet))], shade is null ? null : [shade], fileName, regionMaps);
    }

    /// <summary>
    /// The pixels of one frame of a sheet as they lie on the canvas its frames were cut onto (<paramref name="cut"/>),
    /// row by row, as the frame's picture was written; null for a frame that shows nothing.
    /// </summary>
    /// <exception cref="InvalidDataException">The sheet has no such frame, or the frame lies off the canvas.</exception>
    internal RgbaPixel[]? CanvasPixels(string family, string sheet, string frame, EngineSheetPictures cut)
    {
        ConvertedSheetDocument document = Document(family, sheet);
        if (!document.Frames.TryGetValue(frame, out ConvertedSheetFrameDocument? placed))
            throw new InvalidDataException($"The sheet {sheet} has no frame {frame}.");
        if (!placed.Picture.ShowsAnything)
            return null;
        int across = -placed.Origin.X - cut.OffsetX, down = -placed.Origin.Y - cut.OffsetY;
        if (across < 0 || down < 0 || across + placed.Size.X > cut.Width || down + placed.Size.Y > cut.Height)
            throw new InvalidDataException($"The frame {frame} of the sheet {sheet} lies off the canvas its sheet was cut onto.");
        var canvas = new RgbaPixel[cut.Width * cut.Height];
        LayOn<RgbaPixel>(placed.Picture.Pixels(), placed.Size, canvas, cut.Width, across, down);
        return canvas;
    }

    /// <summary>Whether a sheet has a shade of the name given.</summary>
    /// <exception cref="InvalidDataException">The family has no such sheet.</exception>
    internal bool HasShade(string family, string sheet, string shade) =>
        Document(family, sheet).Shades is { } shades && shades.ContainsKey(shade);

    /// <summary>One sheet's document.</summary>
    private ConvertedSheetDocument Document(string family, string sheet) =>
        _composed.TryGetValue((family, sheet), out ConvertedSheetDocument? found)
            ? found
            : throw new InvalidDataException($"The installation has no sheet {sheet} in {family}.");
}
