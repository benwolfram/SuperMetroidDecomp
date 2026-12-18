using SuperMetroid.Core.Enemies.Corpses;
namespace SuperMetroid.AssetExtraction.Enemies.Corpses;

/// <summary>
/// The cartridge's dead Tourian corpse variants (#1810): a placement names its corpse by a variant number of its species,
/// and each variant has its own configuration and row upload list. The variant numbers are the extractor's knowledge; the
/// game knows each corpse by how it lies, and variants that show the same picture are one corpse.
/// </summary>
internal static partial class DeadTourianCorpses
{
    /// <summary>The corpse each of a species' variants lies as, by variant number.</summary>
    private static readonly Dictionary<DeadTourianCorpseSpecies, DeadTourianCorpseDefinition[]> CorpseByVariant = new()
    {
        [DeadTourianCorpseSpecies.Zoomer] =
            [DeadTourianCorpseDefinitions.ZoomerOnItsBack, DeadTourianCorpseDefinitions.ZoomerUpright, DeadTourianCorpseDefinitions.ZoomerOnItsBack],
        [DeadTourianCorpseSpecies.Ripper] = [DeadTourianCorpseDefinitions.RipperLevel, DeadTourianCorpseDefinitions.RipperTilted],
        [DeadTourianCorpseSpecies.Skree] = [DeadTourianCorpseDefinitions.Skree, DeadTourianCorpseDefinitions.Skree, DeadTourianCorpseDefinitions.Skree],
    };

    /// <summary>How many corpse variants <paramref name="species"/> has.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The species is not a dead Tourian corpse.</exception>
    internal static int VariantCount(DeadTourianCorpseSpecies species) => Variants(species).Length;

    /// <summary>Requires <paramref name="variantIndex"/> to be one of <paramref name="species"/>'s corpse variants.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The species or its variant is not a dead Tourian corpse.</exception>
    private static void RequireVariant(DeadTourianCorpseSpecies species, int variantIndex)
    {
        if ((uint)variantIndex >= Variants(species).Length)
            throw new ArgumentOutOfRangeException(nameof(variantIndex), variantIndex, null);
    }

    /// <summary>The row upload list each of a species' variants names, by variant number.</summary>
    private static readonly Dictionary<DeadTourianCorpseSpecies, CorpseRowUploadList[]> ListByVariant = new()
    {
        [DeadTourianCorpseSpecies.Zoomer] = [CorpseRowUploadList.ZoomerOnItsBack, CorpseRowUploadList.ZoomerUpright, CorpseRowUploadList.SecondZoomerOnItsBack],
        [DeadTourianCorpseSpecies.Ripper] = [CorpseRowUploadList.RipperLevel, CorpseRowUploadList.RipperTilted],
        [DeadTourianCorpseSpecies.Skree] = [CorpseRowUploadList.Skree, CorpseRowUploadList.SecondSkree, CorpseRowUploadList.ThirdSkree],
    };

    /// <summary>The cartridge row upload list corpse <paramref name="variantIndex"/> of <paramref name="species"/> names.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The species or its variant is not a dead Tourian corpse.</exception>
    internal static CorpseRowUploadList RowUploadList(DeadTourianCorpseSpecies species, int variantIndex)
    {
        RequireVariant(species, variantIndex);
        return ListByVariant.TryGetValue(species, out CorpseRowUploadList[]? lists)
            ? lists[variantIndex]
            : throw new ArgumentOutOfRangeException(nameof(species), species, null);
    }

    /// <summary>The variants of <paramref name="species"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The species is not a dead Tourian corpse.</exception>
    internal static DeadTourianCorpseDefinition[] Variants(DeadTourianCorpseSpecies species) =>
        CorpseByVariant.TryGetValue(species, out DeadTourianCorpseDefinition[]? variants)
            ? variants
            : throw new ArgumentOutOfRangeException(nameof(species), species, null);
}
