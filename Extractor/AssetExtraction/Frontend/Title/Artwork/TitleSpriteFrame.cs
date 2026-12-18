using SuperMetroid.Core.Frontend.Title;
using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Title.Artwork;

/// <summary>One title composition of the extractor's title artwork; all parts inherit the active title palette.</summary>
public sealed partial record TitleSpriteFrame
{
    /// <summary>Gets the title composition this frame draws, stored in the document by its name.</summary>
    public required TitleSprite Sprite { get; init; }
    /// <summary>Gets the ordered OBJ parts composing the frame.</summary>
    public required SpriteVisualPart[] Parts { get; init; }
}
