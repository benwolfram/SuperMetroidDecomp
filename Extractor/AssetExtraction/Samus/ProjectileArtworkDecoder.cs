using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>
/// Decodes the projectile presentation from the cartridge: the flare placements, the Grapple's, the timed projectile frames'
/// compositions, the beam, trail and grapple characters (#1636), the beam colours the projectile and frozen-enemy sheets
/// are pre-coloured in (#1637), the Hyper Beam's colour cycle Samus's sheets are pre-coloured in (#1693), and the
/// projectile, flare, trail and grapple compositions (#1638).
/// </summary>
internal static partial class ProjectileArtworkDecoder
{
    /// <summary>The projectile presentation the sheets are composed from.</summary>
    internal static DecodedProjectileArtwork Decode(ISnesAddressSpace bus)
    {
        BeamPaletteSet beamPalettes = BeamPaletteExtractor.Decode(bus);
        HyperBeamFxColours hyperBeamFxColors = HyperBeamFxColorExtractor.Decode(bus).ToColours();
        return new DecodedProjectileArtwork(
            ChargeFlarePlacementExtractor.Decode(bus),
            new GrapplePresentation(GrappleFlarePlacementExtractor.Decode(bus), GrappleSwingFrameExtractor.Decode(bus)),
            ProjectileFrameBindingExtractor.Decode(bus),
            BeamTileCatalog.FromAtlases(BeamTileExtractor.Decode(bus), beamPalettes, hyperBeamFxColors),
            beamPalettes,
            hyperBeamFxColors,
            ProjectileTrailAtlasExtractor.Decode(bus),
            GrappleTileExtractor.Decode(bus),
            new ProjectileCompositions(ProjectileSpriteExtractor.Decode(bus),
                ChargeFlareSpriteExtractor.Decode(bus),
                ProjectileTrailExtractor.Decode(bus),
                GrappleSpriteExtractor.Decode(bus),
                HitBurstSpriteExtractor.Decode(bus)));
    }
}
