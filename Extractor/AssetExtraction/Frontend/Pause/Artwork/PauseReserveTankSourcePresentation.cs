using SuperMetroid.AssetExtraction.Frontend.Menus;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Pause;
using SuperMetroid.Core.Frontend.Pause.Artwork;
using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Pause.Artwork;

/// <summary>
/// The reserve strip as the extractor reads it (#1463, #1638): the anchors (<see cref="Presentation"/>), which the game is
/// given, and the reserve visuals' compositions the pause sheet is composed from, which the game never receives (#1616).
/// </summary>
public sealed partial class PauseReserveTankSourcePresentation
{
    /// <summary>The composition of each of the ten reserve visual roles.</summary>
    private readonly Dictionary<PauseReserveTankVisual, SpriteComposition> frames;

    /// <summary>Stores the anchors, frame art, and the sprite set the strip's frames are composed in.</summary>
    internal PauseReserveTankSourcePresentation(Offset16<ScreenPixels>[] anchors,
        Dictionary<PauseReserveTankVisual, SpriteComposition> frames, int spriteSet)
    {
        Presentation = new PauseReserveTankPresentation(anchors);
        this.frames = frames;
        SpriteSet = spriteSet;
    }

    /// <summary>The strip anchors the game binds.</summary>
    public PauseReserveTankPresentation Presentation { get; }

    /// <summary>The sprite set the pause sheet composes every reserve-strip frame in.</summary>
    internal int SpriteSet { get; }

    /// <summary>One reserve visual's composition as a whole frame (#1392).</summary>
    internal SpriteFrame ToFrame(PauseReserveTankVisual visual, string frameName) =>
        frames.TryGetValue(visual, out SpriteComposition? composition) ? composition.ToFrame(frameName, 0)
            : throw new InvalidOperationException($"Undefined PauseReserveTankVisual {visual}.");

}
