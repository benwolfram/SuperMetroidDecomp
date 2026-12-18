using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>One fixed takeoff page; only its character pixels are editable.</summary>
/// <param name="Asset">The extracted page.</param>
internal readonly partial record struct GunshipLiftoffTransferDefinition(ArtworkId Asset);
