using SuperMetroid.AssetExtraction.Enemies;

namespace SuperMetroid.AssetExtraction.Artwork;

/// <summary>The extracted gameplay artwork that domain sprite character sources name.</summary>
internal interface ISpriteCharacterArtwork
{
    /// <summary>The extracted enemy and boss tile artwork.</summary>
    /// <exception cref="InvalidOperationException">No enemy artwork is extracted.</exception>
    EnemyTileSourceArtwork EnemyTiles { get; }
}
