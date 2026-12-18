using SuperMetroid.Core;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>
/// The key of each <see cref="UnplacedEnemyArtwork"/> (#2548) in the enemy-tile cartridge data: the name its manifest entry
/// and its character page and colour document are filed under, written out so renaming a member never changes it.
/// </summary>
internal static partial class UnplacedEnemyArtworkKeys
{
    /// <summary>Each UnplacedEnemyArtwork member's key.</summary>
    internal static WrittenKeys<UnplacedEnemyArtwork> Written { get; } = new(new Dictionary<UnplacedEnemyArtwork, string>
    {
        [UnplacedEnemyArtwork.Stoke] = "Stoke",
        [UnplacedEnemyArtwork.DeadSidehopperLivingTiles] = "DeadSidehopperLivingTiles",
        [UnplacedEnemyArtwork.TourianStatueGhosts] = "TourianStatueGhosts",
        [UnplacedEnemyArtwork.CeresDoors] = "CeresDoors",
    });

    /// <summary>The UnplacedEnemyArtwork members in the order the assets list them (#2567), written out beside the keys so reordering the members never reorders an extracted sheet or document.</summary>
    internal static IReadOnlyList<UnplacedEnemyArtwork> ListedOrder { get; } =
    [
        UnplacedEnemyArtwork.Stoke,
        UnplacedEnemyArtwork.DeadSidehopperLivingTiles,
        UnplacedEnemyArtwork.TourianStatueGhosts,
        UnplacedEnemyArtwork.CeresDoors,
    ];
}
