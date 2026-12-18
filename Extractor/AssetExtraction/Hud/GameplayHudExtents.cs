using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Hud;

/// <summary>
/// The gameplay HUD's cell extents (#1502, #1638): its rows, the static top row and the AUTO indicator's block.
/// </summary>
public static partial class GameplayHudExtents
{
    /// <summary>Cells across each of the HUD's rows.</summary>
    public const int Columns = 32;
    /// <summary>Rows of cells the HUD's values are drawn over, below the static top row.</summary>
    public const int DrawnRows = 3;
    /// <summary>Ninety-six cells in the three rows the HUD's values are drawn over; the static top row is excluded.</summary>
    public const int CellCount = Columns * DrawnRows;
    /// <summary>The drawn rows' size in cells.</summary>
    public static Extent16<CharacterCells> Size => new(Columns, DrawnRows);
    /// <summary>Thirty-two cells in the static minimap-border row.</summary>
    public const int TopRowCellCount = Columns;
    /// <summary>The AUTO indicator's block of cells: its label and arrows, two columns across and three rows down.</summary>
    public static Extent16<CharacterCells> AutoReserveSize => new(2, 3);
    /// <summary>The cells in the AUTO indicator's block, counted left to right and then top to bottom.</summary>
    public const int AutoReserveCellCount = 6;
}
