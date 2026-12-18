using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Extracts only charge-flare sprite parts, not animation or gameplay data.</summary>
public static partial class ChargeFlareSpriteExtractor
{
    /// <summary>The charge-flare compositions, decoded from the cartridge's spritemaps.</summary>
    /// <param name="bus">Supported-cartridge address space containing the charge-flare spritemaps.</param>
    internal static ChargeFlareSprites Decode(ISnesAddressSpace bus) =>
        new(ProjectileSpriteExtractor.Frames(bus, ChargeFlareSpriteDefinitions.All, ProjectileSpriteLocations.Flares()));

}
