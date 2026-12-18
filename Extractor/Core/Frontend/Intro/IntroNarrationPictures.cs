using System.Collections.Immutable;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Frontend.Intro.Artwork;
using SuperMetroid.Core.Rendering;

namespace SuperMetroid.Core.Frontend.Intro;

/// <summary>
/// The opening narration's pictures (#1467): the first card, the final line, and each letter of the narration's alphabet,
/// whose colour variants its glow shows are shades (#1512), which the extractor composes once from the narration font under the cinematic's
/// colours. The cinematic places them at the screen pixels its text scene shows them at.
/// </summary>
public static partial class IntroNarrationPictures
{
    /// <summary>The name of the first card's picture.</summary>
    public const string FirstCard = "first-card";

    /// <summary>The name of the final line's picture.</summary>
    public const string FinalLine = "final-line";

    /// <summary>The row, counted in glyphs from the narration's top, the final line's picture starts at.</summary>
    internal const int FinalLineRow = IntroNarrationText.FirstTextRow + IntroNarrationText.TextRows;

    /// <summary>The name of <paramref name="letter"/>'s picture, which shows each colour variant as a shade (#1512).</summary>
    internal static string Letter(char letter) => $"letter-{letter}";
}
