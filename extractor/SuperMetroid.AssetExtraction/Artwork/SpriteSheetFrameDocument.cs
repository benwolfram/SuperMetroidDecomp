using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>One frame of a sprite sheet as the extractor composes it; the converted sheet keeps it as a <see cref="ConvertedSheetFrameDocument"/> (#1544).</summary>
internal sealed partial record SpriteSheetFrameDocument
{
    /// <summary>The frame's picture, which the frames that show the same picture share.</summary>
    public required InkedPicture Picture { get; init; }

    /// <summary>The picture's width and height.</summary>
    public Extent16<ImagePixels> Size => Picture.Size;

    /// <summary>The frame's origin, from the picture's top-left pixel.</summary>
    public required Offset16<ImagePixels> Origin { get; init; }

    /// <summary>The colour groups a sprite's frame was composed from; none for a frame of a background sheet.</summary>
    public ImageColourGroups ColourGroups { get; init; }

    /// <summary>
    /// Where a gameplay draw of an actor's frame sits among the room's layers (#1514), by name, as the extractor decides it from
    /// the game's own drawing of the frame; absent for a frame that is not an actor's, and for an empty frame.
    /// </summary>
    public ActorDepth? Depth { get; init; }
}
