using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>
/// Turns a decoded character grid's cells into the pixels the game places pictures at: a cell's corner lies one
/// character's width per column right of the grid's origin and one character's height per row below it.
/// </summary>
public static partial class CharacterCellConversions
{
    /// <summary>Pixels across and down one character.</summary>
    public const int CellPixels = 8;

    /// <summary>The pixel of <typeparamref name="TSpace"/> the cell's upper-left corner lies on, the grid's origin at that space's origin.</summary>
    /// <typeparam name="TSpace">The pixel space the grid is shown in.</typeparam>
    /// <param name="cell">The cell.</param>
    public static Position16<TSpace> CornerPixel<TSpace>(this Position16<CharacterCells> cell) where TSpace : ISpatialSpace =>
        new(cell.X * CellPixels, cell.Y * CellPixels);

}
