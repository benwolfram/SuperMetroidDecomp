using System.Globalization;

namespace SuperMetroid.Core.Rendering;

/// <summary>
/// How bright a displayed frame is (#1462, #2556): a step of the display's fade from <c>Black</c> to
/// <c>Full</c>, which the backend applies as the fraction of full light it stands for
/// (<c>FractionOfFull</c>). A frame has exactly one brightness. Where several dimmings apply to the same frame,
/// such as a scene's own fade under the session's screen fade, they are combined into that one brightness where the
/// frame is made, by <c>Combine</c>. Fades step it by whole steps (<c>Brighter</c>, <c>Darker</c>).
/// </summary>
public readonly partial record struct DisplayBrightness
{
    /// <summary>The steps of the fade from black to full light.</summary>
    private const int StepsToFull = 15;

    /// <summary>How many whole steps the fade takes from black to full light.</summary>
    public static int StepsFromBlackToFull => StepsToFull;

    /// <summary>How many whole fade steps this brightness lies above black.</summary>
    public int StepsAboveBlack { get; }

    /// <summary>The brightness spelled as its steps above black, as diagnostics and phase names show it.</summary>
    public override string ToString() => StepsAboveBlack.ToString(CultureInfo.InvariantCulture);
}
