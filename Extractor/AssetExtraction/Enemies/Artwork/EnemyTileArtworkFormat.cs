
namespace SuperMetroid.AssetExtraction.Enemies.Artwork;

/// <summary>Host-file geometry for four-bit enemy tile sheets.</summary>
public static partial class EnemyTileArtworkFormat
{
    /// <summary>All distinct ordinary graphics-set definitions in the pinned retail room states.</summary>
    public const int RetailDefinitionCount = 117;
    /// <summary>All distinct artworks the pinned retail graphics sets load for no enemy (#1686).</summary>
    public const int RetailUnplacedArtworkCount = 4;
    /// <summary>The extractor-data manifest's entries: one per enemy and per unplaced artwork, each keyed by its key.</summary>
    public const int RetailEntryCount = RetailDefinitionCount + RetailUnplacedArtworkCount;
}
