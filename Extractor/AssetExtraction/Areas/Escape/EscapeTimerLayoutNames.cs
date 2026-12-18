using SuperMetroid.Core;
using SuperMetroid.Core.Escape.Artwork;

namespace SuperMetroid.AssetExtraction.Areas.Escape;

/// <summary>
/// Names the escape timer layout document's parts (<see cref="EscapeTimerLayoutDefinitions"/>) for the extractor (#1502):
/// the value a digit glyph draws and each anchor's JSON key.
/// </summary>
public static partial class EscapeTimerLayoutNames
{
    /// <summary>The decimal value a digit glyph draws.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="glyph"/> is the label.</exception>
    public static int DigitValue(EscapeTimerGlyph glyph) => Ensure.Listed(EscapeTimerLayoutDefinitions.DigitValues, glyph);

}
