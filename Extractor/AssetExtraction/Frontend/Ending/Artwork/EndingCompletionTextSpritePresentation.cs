using SuperMetroid.Core.Frontend.Ending;
using SuperMetroid.Core.Frontend.Intro;
using SuperMetroid.Core.Frontend.Intro.Artwork;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Frontend.Intro;
using SuperMetroid.AssetExtraction.Frontend.Intro.Artwork;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.AssetExtraction.Frontend.Cinematics;
using SuperMetroid.AssetExtraction.Frontend.Ending.Artwork;
using SuperMetroid.AssetExtraction.Rooms;
using SuperMetroid.AssetExtraction.Rooms.Artwork;
using SuperMetroid.Core.Frontend.Ending.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Ending.Artwork;

/// <summary>The completion message's 56 glyph compositions: its digits and colon, and its typed steps.</summary>
public sealed partial class EndingCompletionTextSpritePresentation : ICinematicSpriteFrames
{
    /// <summary>The digits and colon keyed by the poses that show them.</summary>
    internal readonly Dictionary<CinematicSpritePose, SpriteComposition> frames;

    /// <summary>The typed-text steps keyed by the text and the letters each shows typed (#2195).</summary>
    private readonly Dictionary<EndingTextTyping, SpriteComposition> typings;

    /// <summary>Keeps the compositions.</summary>
    private EndingCompletionTextSpritePresentation(Dictionary<CinematicSpritePose, SpriteComposition> frames,
        Dictionary<EndingTextTyping, SpriteComposition> typings)
    {
        this.frames = frames;
        this.typings = typings;
    }

    /// <summary>Each typed text's steps, each the whole of the text typed as far as one more letter (#2195).</summary>
    internal IReadOnlyDictionary<EndingTextTyping, SpriteComposition> Typings => typings;

    /// <inheritdoc/>
    CinematicSpriteFamily ICinematicSpriteFrames.Family => CinematicSpriteFamily.EndingCompletionText;

    /// <inheritdoc/>
    IReadOnlyDictionary<CinematicSpritePose, SpriteComposition> ICinematicSpriteFrames.Frames => frames;

    /// <summary>The completion message's compositions, each from the spritemap its pose or typed step names.</summary>
    /// <exception cref="InvalidDataException">A spritemap does not hold the parts its definition names.</exception>
    internal static EndingCompletionTextSpritePresentation Read(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        return new(EndingCompletionTextSpriteDefinitions.Frames.ToDictionary(definition => definition.Pose,
                definition => CinematicSpriteFamilyFrames.Frame(bus, CinematicSpritemapSources.Of(definition.Pose), definition.StockPartCount, definition.Name)),
            EndingCompletionTextSpriteDefinitions.Typings.ToDictionary(step => step.Typed,
                step => CinematicSpriteFamilyFrames.Frame(bus, CinematicSpritemapSources.Of(step.Typed), step.StockPartCount, step.Name)));
    }
}
