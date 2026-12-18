using SuperMetroid.Core.Escape.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Areas.Escape;

/// <summary>The escape timer's layout: its anchors and digit spacing, the cartridge renderer's immediates.</summary>
public static partial class EscapeTimerPresentationExtractor
{
    /// <summary>The label's and each digit pair's place from the timer's origin, and the eight pixels from a pair's tens to its ones.</summary>
    internal static EscapeTimerPresentation Layout() => new(new Dictionary<EscapeTimerAnchor, Offset16<ScreenPixels>>
    {
        [EscapeTimerAnchor.Label] = new(0, 0),
        [EscapeTimerAnchor.Minutes] = new(-28, 0),
        [EscapeTimerAnchor.Seconds] = new(-4, 0),
        [EscapeTimerAnchor.Centiseconds] = new(20, 0),
    }, 8);
}
