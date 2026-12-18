using SuperMetroid.AssetExtraction.Enemies;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>The extracted area artwork that area sprite character sources name.</summary>
internal interface IAreaSpriteCharacterArtwork
{
    /// <summary>The extracted area artwork.</summary>
    /// <exception cref="InvalidOperationException">No area artwork is extracted.</exception>
    AreaSourceArtwork AreaTiles { get; }
}
