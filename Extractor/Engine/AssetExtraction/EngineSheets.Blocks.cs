using System.Collections.Concurrent;
using SuperMetroid.Core.Assets;

namespace SuperMetroid.AssetExtraction.Engine;

internal sealed partial class EngineSheets
{
    /// <summary>A block-sized picture of a set of graphics as a room draws it: the picture, which of its parts, and its mirroring.</summary>
    /// <param name="GraphicsSet">The set of graphics.</param>
    /// <param name="Frame">The picture, by its name on the set's sheet (<see cref="EngineRoomObjects.BlockFrame"/> for a block).</param>
    /// <param name="InFront">Whether it is the part drawn in front of the room's things alone, or the whole picture.</param>
    /// <param name="Across">Whether it is mirrored across.</param>
    /// <param name="Down">Whether it is mirrored down.</param>
    internal readonly partial record struct BlockDrawing(string GraphicsSet, string Frame, bool InFront, bool Across, bool Down);

    /// <summary>The pixels of each block-sized picture drawn so far (<see cref="BlockPixels"/>).</summary>
    private readonly ConcurrentDictionary<BlockDrawing, Lazy<RgbaPixel[]?>> _blockPixels = new();

    /// <summary>The regions of each block-sized picture drawn so far (<see cref="BlockRegions"/>).</summary>
    private readonly ConcurrentDictionary<BlockDrawing, Lazy<int[]?>> _blockRegions = new();

    /// <summary>
    /// The pixels of a block-sized picture, as <see cref="EngineRoomObjects"/> draws them: drawn the first time any
    /// thread asks and kept, as a room's blocks repeat over its cells and every room of a set of graphics draws the
    /// same ones. Shared by every caller, so read and never changed.
    /// </summary>
    internal RgbaPixel[]? BlockPixels(BlockDrawing drawing) =>
        _blockPixels.GetOrAdd(drawing, static (drawing, sheets) => new Lazy<RgbaPixel[]?>(() => drawing.InFront
            ? EngineRoomObjects.DrawFrontPixels(sheets, drawing.GraphicsSet, drawing.Frame, drawing.Across, drawing.Down)
            : EngineRoomObjects.DrawPixels(sheets, drawing.GraphicsSet, drawing.Frame, drawing.Across, drawing.Down)), this).Value;

    /// <summary>
    /// The region of each pixel of a block-sized picture, as <see cref="EngineRoomObjects"/> finds them: found the first
    /// time any thread asks and kept, as <see cref="BlockPixels"/> keeps its pixels. Shared by every caller, so read and
    /// never changed.
    /// </summary>
    internal int[]? BlockRegions(BlockDrawing drawing) =>
        _blockRegions.GetOrAdd(drawing, static (drawing, sheets) => new Lazy<int[]?>(() => drawing.InFront
            ? EngineRoomObjects.DrawFrontRegions(sheets, drawing.GraphicsSet, drawing.Frame, drawing.Across, drawing.Down)
            : EngineRoomObjects.DrawRegions(sheets, drawing.GraphicsSet, drawing.Frame, drawing.Across, drawing.Down)), this).Value;
}
