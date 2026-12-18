using SuperMetroid.Core.Assets;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core.Bosses.Botwoon;

namespace SuperMetroid.AssetExtraction.Bosses.Botwoon.Artwork;

/// <summary>Botwoon's extracted health-band colours for its sprite palette, every band kept as extracted.</summary>
public sealed partial class BotwoonColorCatalog
{
    /// <summary>The extracted health-band colours selected by Botwoon's health.</summary>
    private readonly KeyedColourRows<BotwoonHealthBand> health;

    /// <summary>Keeps the complete extracted health bands.</summary>
    /// <param name="health">Every health band's colours, as extracted.</param>
    /// <exception cref="InvalidDataException">A band has no colours or another number of them.</exception>
    internal BotwoonColorCatalog(IReadOnlyDictionary<BotwoonHealthBand, RgbColor[]> health) =>
        this.health = new(health, BotwoonHealthBandDefinitions.InOrderShown, BotwoonColorFormat.ColorsPerPalette, "Botwoon health band");

    /// <summary>Gets one extracted colour of a health-band palette.</summary>
    /// <param name="band">The health band.</param>
    /// <param name="color">Color index from zero through fifteen within the complete palette.</param>
    /// <returns>The extracted colour.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The band is not one he shows, or the colour is outside its authored range.</exception>
    public RgbColor HealthColor(BotwoonHealthBand band, int color) => health.Colour(band, color);
}
