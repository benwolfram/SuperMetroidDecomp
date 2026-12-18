using System.Collections.Immutable;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Frontend.Intro.Artwork;

namespace SuperMetroid.Core.Frontend.Intro;

/// <summary>
/// The opening's crossfade between the narration and a flashback scene (#1512, #1597): the scene it fades out, the scene
/// it fades in and the steps it has taken. The incoming scene shows at the level of the steps taken, the outgoing one at
/// the rest, and every other scene at full; before the first crossfade every scene shows at full. The pictures that show a
/// scene name the shade of its level, which the extractor pre-colours; the narration text shows its level as a colour effect.
/// </summary>
/// <remarks>
/// <see cref="Levels"/> steps separate black from a colour, and a colour at level <c>n</c> shows each channel scaled by
/// <c>n / Levels</c>, rounded down. That is the rounding the game's fade gives each channel, so
/// an early fade-in step can still show black.
/// </remarks>
public sealed partial class IntroCrossfade
{
    /// <summary>The steps between black and a colour, which a whole crossfade takes.</summary>
    internal const int Levels = 32;
}
