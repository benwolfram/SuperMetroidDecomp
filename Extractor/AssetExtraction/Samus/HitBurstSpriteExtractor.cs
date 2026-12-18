using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>
/// Extracts the compositions of the burst Samus's hit shows at an enemy it hurts (#1713), one of her weapon effects, whose
/// pictures her projectile sheets hold.
/// </summary>
public static partial class HitBurstSpriteExtractor
{
    /// <summary>Extracts the burst's four spritemaps' parts.</summary>
    /// <param name="bus">Supported-cartridge address space containing the burst's spritemaps.</param>
    /// <returns>UTF-8 JSON bytes containing the burst's sprite parts only.</returns>
    internal static ProjectileSprites Decode(ISnesAddressSpace bus) =>
        ProjectileSpriteExtractor.Frames(bus, HitBurstSpriteDefinitions.All, ProjectileSpriteLocations.HitBursts());
}
