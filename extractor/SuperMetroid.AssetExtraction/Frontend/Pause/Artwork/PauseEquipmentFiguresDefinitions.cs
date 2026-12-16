namespace SuperMetroid.AssetExtraction.Frontend.Pause.Artwork;

/// <summary>
/// The cells of the equipment page ($B6:E800, 32 cells across) that the boxes of figures no stock page shows are drawn
/// from and placed by (#4806), and the characters and inks of the marks between the figures.
/// </summary>
public static partial class PauseEquipmentFiguresDefinitions
{
    /// <summary>The supply box's first and last columns, and its top row: its left corner, its notch's edges either side of its heading, and its right corner lie there.</summary>
    public const int SupplyLeft = 2, SupplyRight = 11, SupplyTop = 9;

    /// <summary>The columns of the supply box's top row where its notch begins and ends, either side of its heading.</summary>
    public const int SupplyNotchStart = 4, SupplyNotchEnd = 9;

    /// <summary>A row inside the supply box, with its left and right sides, and a cell of its black fill.</summary>
    public const int SupplyInside = 10, SupplyFillColumn = 3;

    /// <summary>The supply box's bottom row.</summary>
    public const int SupplyBottom = 13;

    /// <summary>
    /// The box of the items found: one line, as wide as the supply box and in its columns, its bottom on the row above
    /// the supply box's top; its heading three cells from its fourth column.
    /// </summary>
    public const int ItemsTop = SupplyTop - 3, ItemsHeadingStart = 3, ItemsHeadingCells = 3;

    /// <summary>The column the figures of the items found begin at, the third inside their box.</summary>
    public const int ItemsFiguresColumn = SupplyLeft + 2;

    /// <summary>The suit box's first column, the right side's, and its top row.</summary>
    public const int SuitLeft = 20, SuitTop = 8;

    /// <summary>
    /// The box of the time played: one line, as wide as the suit box and in its columns, its top as high as the items'
    /// box's; its heading three cells from its fifth column. The right side, from the suit box's top down, goes a row
    /// lower to make room for it.
    /// </summary>
    public const int TimeWidth = 11, TimeHeadingStart = 4, TimeHeadingCells = 3;

    /// <summary>The column the figures of the time played begin at, the third inside their box.</summary>
    public const int TimeFiguresColumn = SuitLeft + 2;

    /// <summary>How many rows of the right side go down a row for the box of the time played: the suit box's top to the boots box's bottom.</summary>
    public const int LoweredRows = 15;

    /// <summary>The page's character of a percent sign, which no stock page shows (character 2 of $B6:8000).</summary>
    public const int PercentCharacter = 0x02;

    /// <summary>The palette the page's grey ink lies in, the percent sign's: BG palette 3.</summary>
    public const int MarksPalette = 3;

    /// <summary>The colours of that palette a stop between the figures is drawn in: its white on its black.</summary>
    public const int MarkInk = 13, MarkGround = 4;
}
