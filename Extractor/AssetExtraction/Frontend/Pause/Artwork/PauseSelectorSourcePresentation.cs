using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Menus;
using SuperMetroid.Core.Frontend.Pause.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Pause.Artwork;

/// <summary>
/// The equipment selectors as the extractor reads them (#1463, #1638): the anchors, frame sequences and timing
/// (<see cref="Presentation"/>), which the game is given, and each named frame's composition the pause sheet is composed
/// from, which the game never receives (#1616).
/// </summary>
public sealed partial class PauseSelectorSourcePresentation
{
    /// <summary>Each named frame's composition.</summary>
    private readonly Dictionary<string, SpriteComposition> visuals;

    /// <summary>Retains the selector presentation, its frames' compositions and the sprite set they are composed in.</summary>
    internal PauseSelectorSourcePresentation(PauseSelectorPresentation presentation, Dictionary<string, SpriteComposition> visuals,
        int spriteSet)
    {
        Presentation = presentation;
        this.visuals = visuals;
        SpriteSet = spriteSet;
    }

    /// <summary>The anchors, frame sequences and timing the game binds.</summary>
    internal PauseSelectorPresentation Presentation { get; }

    /// <summary>The sprite set the pause sheet composes every selector frame in.</summary>
    internal int SpriteSet { get; }

    /// <summary>
    /// The name of every distinct frame the animation shows, in the order the animation first shows it: the reserve
    /// category's phases, then the beam category's, then the equipment category's.
    /// </summary>
    internal IEnumerable<string> FrameNames => FrameNamesOf(Presentation);

    /// <summary>
    /// The name of every distinct frame <paramref name="presentation"/>'s animation shows, in the order it first shows it: the
    /// reserve category's steps, then the beam category's, then the equipment category's.
    /// </summary>
    internal static IEnumerable<string> FrameNamesOf(PauseSelectorPresentation presentation) =>
        presentation.Looks.Select(look => look.Reserve).Concat(presentation.Looks.Select(look => look.Beam))
            .Concat(presentation.Looks.Select(look => look.Equipment)).Distinct(StringComparer.Ordinal);

    /// <summary>The composition of the frame named <paramref name="name"/> as a whole frame of the pause sheet (#1392).</summary>
    /// <param name="name">The frame's name in the animation.</param>
    /// <param name="frameName">The pause sheet's name for the frame.</param>
    internal SpriteFrame Frame(string name, string frameName) => visuals[name].ToFrame(frameName, 0);

}
