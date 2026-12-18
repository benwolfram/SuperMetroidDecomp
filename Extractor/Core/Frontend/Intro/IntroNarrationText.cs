using SuperMetroid.Core.Frontend.Intro.Artwork;

namespace SuperMetroid.Core.Frontend.Intro;

/// <summary>
/// The opening's narration text as a typed text scene (#1467, #1555): the letter typed at each place of the narration's
/// fixed-width text rows, each in the colours of the glow step it last showed. The narration types letters into it and its
/// glows recolour them; the cinematic shows it as it is, each letter at its screen pixel over the extracted final line.
/// </summary>
/// <remarks>
/// Letters only ever lie in the text rows between the top border and the final line. The
/// narration's typing and glows run before the frame is shown in every update that changes them, so what the text holds
/// is what the frame shows.
/// </remarks>
internal sealed partial class IntroNarrationText
{
    /// <summary>The first text row, counted in glyphs from the narration's top.</summary>
    internal const int FirstTextRow = IntroNarrationDefinitions.FirstTextRow;

    /// <summary>The text rows, from <see cref="FirstTextRow"/> down to the final line.</summary>
    internal const int TextRows = 20;
}
