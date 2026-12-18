using SuperMetroid.Core.Progression;

namespace SuperMetroid.Core.Frontend.Ending;

/// <summary>
/// Where the post-credits text shows on the screen (#1416, #1467, #1555), in screen pixels before the text is moved down,
/// the items the item percentage counts, and the clear-time digit positions.
/// </summary>
public static partial class EndingResultTextLayout
{
    /// <summary>The side of one glyph of the ending's fixed-width text in pixels; a typed character's column and row count glyphs.</summary>
    public const int GlyphPixels = 8;

    /// <summary>The upper-left corner of the Japanese subtitle, at the left edge near the screen's bottom.</summary>
    public static Position16<ScreenPixels> JapaneseSubtitleCorner { get; } = new(0, 23 * GlyphPixels);

    /// <summary>The upper-left corner of the item percentage's hundreds digit; tens, units and the percent sign follow to its right.</summary>
    public static Position16<ScreenPixels> PercentageHundredsCorner { get; } = new(14 * GlyphPixels, 14 * GlyphPixels);
}
