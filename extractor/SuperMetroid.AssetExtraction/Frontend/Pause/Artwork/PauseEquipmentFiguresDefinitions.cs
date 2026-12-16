namespace SuperMetroid.AssetExtraction.Frontend.Pause.Artwork;

/// <summary>
/// The characters and inks of the marks between the figures of the equipment page's lettering that no stock page shows
/// (#4806).
/// </summary>
public static partial class PauseEquipmentFiguresDefinitions
{
    /// <summary>The page's character of a percent sign, which no stock page shows (character 2 of $B6:8000).</summary>
    public const int PercentCharacter = 0x02;

    /// <summary>The palette the page's grey ink lies in, the percent sign's: BG palette 3.</summary>
    public const int MarksPalette = 3;

    /// <summary>The colours of that palette a stop between the figures is drawn in: its white on its black.</summary>
    public const int MarkInk = 13, MarkGround = 4;
}
