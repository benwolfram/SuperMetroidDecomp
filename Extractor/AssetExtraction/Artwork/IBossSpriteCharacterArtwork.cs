using SuperMetroid.AssetExtraction.Enemies;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>The extracted boss artwork that boss sprite character sources name.</summary>
internal interface IBossSpriteCharacterArtwork
{
    /// <summary>The extracted boss artwork.</summary>
    /// <exception cref="InvalidOperationException">No boss artwork is extracted.</exception>
    BossSourceArtwork BossTiles { get; }
}
