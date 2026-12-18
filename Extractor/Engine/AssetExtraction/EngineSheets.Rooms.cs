using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>What the rooms' own pictures need of the sheets: a frame's pixels as shades show them, and spawned pictures in several shades.</summary>
internal sealed partial class EngineSheets
{
    /// <summary>
    /// The pixels of one frame of a sheet, row by row, with its width and height, as the shades named show it: each
    /// laid over the one before. With none named, as the sheet has it.
    /// </summary>
    /// <exception cref="InvalidDataException">The sheet has no such frame or shade, or the frame shows nothing.</exception>
    internal (RgbaPixel[] Pixels, int Width, int Height) FrameShown(string family, string sheet, string frame, params string[] shades)
    {
        ConvertedSheetDocument document = Document(family, sheet);
        if (!document.Frames.TryGetValue(frame, out ConvertedSheetFrameDocument? placed) || !placed.Picture.ShowsAnything)
            throw new InvalidDataException($"The sheet {sheet} has no picture for the frame {frame}.");
        return (shades.Length == 0 ? placed.Picture.Pixels() : placed.Picture.Pixels(ShadesOf(sheet, document, shades)), placed.Size.X, placed.Size.Y);
    }

    /// <summary>Whether a sheet has a frame of the name given.</summary>
    internal bool HasFrame(string family, string sheet, string frame) => Document(family, sheet).Frames.ContainsKey(frame);

    /// <summary>
    /// Cuts named pictures of what an enemy spawns, as <see cref="CutSpawned"/> does, as the shades named show them, each
    /// laid over the one before.
    /// </summary>
    internal EngineSheetPictures CutSpawnedShades(EngineAssetTree tree, string folder, string spawner, IEnumerable<string> frames, params string[] shades)
    {
        var placed = new List<(string Name, string Sheet)>();
        foreach (string frame in frames.Distinct(StringComparer.Ordinal))
            placed.Add((frame, SheetHolding(spawner, frame)));
        return CutFrames(tree, EnemyFamily, folder, placed, shades);
    }
}
