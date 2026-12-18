using SuperMetroid.Core.Assets;

namespace SuperMetroid.Core.Escape.Artwork;

/// <summary>The escape timer's editable layout: where its label and digit pairs sit and how far apart a pair's digits are.</summary>
public sealed partial class EscapeTimerPresentation
{
    /// <summary>Every anchor's extracted screen-relative offset from the timer's origin.</summary>
    internal readonly Dictionary<EscapeTimerAnchor, Offset16<ScreenPixels>> anchors;

    /// <summary>Holds every extracted anchor and the digit spacing the extractor validated.</summary>
    /// <exception cref="InvalidDataException">An anchor has no extracted offset.</exception>
    internal EscapeTimerPresentation(Dictionary<EscapeTimerAnchor, Offset16<ScreenPixels>> anchors, int digitSpacing)
    {
        foreach (EscapeTimerAnchor anchor in Enum.GetValues<EscapeTimerAnchor>())
            if (!anchors.ContainsKey(anchor))
                throw new InvalidDataException($"The escape timer's installed layout has no {anchor} anchor.");
        this.anchors = anchors;
        DigitSpacing = digitSpacing;
    }

    /// <summary>Horizontal pixel displacement from each pair's tens-digit origin to its ones-digit origin; stock spacing is eight pixels.</summary>
    public int DigitSpacing { get; }
}
