using SuperMetroid.Core;
using SuperMetroid.Core.Bosses.Botwoon;

namespace SuperMetroid.AssetExtraction.CartridgeTables;

/// <summary>
/// Where the cartridge keeps the Botwoon data extraction reads (#1413): the extractor's private knowledge of the
/// cartridge, decoded once into the extracted colour document.
/// </summary>
internal static partial class BotwoonSourceDefinitions
{
    /// <summary>$B3:971B-$981A, BotwoonHealthBasedPalettes: the eight sixteen-colour health images.</summary>
    internal const int HealthColors = 0xb3971b;

    /// <summary>The health bands in the order <see cref="HealthColors"/> holds their images: the order he shows them.</summary>
    internal static IReadOnlyList<BotwoonHealthBand> HealthTableOrder => BotwoonHealthBandDefinitions.InOrderShown;
}
