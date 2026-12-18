using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.AssetExtraction.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>
/// The projectile presentation decoded from the cartridge (#1636): with the beam,
/// trail and grapple characters, the beam colours (#1637), the Hyper Beam's colour cycle (#1693) and the compositions
/// (#1638), which the projectile, grapple and Samus sheets are composed and pre-coloured from and the Rebirth assets read.
/// </summary>
/// <param name="FlarePlacement">Charge-flare placement.</param>
/// <param name="Grapple">The grapple's flare placement and swing frames.</param>
/// <param name="FrameBindings">Timed projectile frame sprite choices.</param>
/// <param name="BeamTiles">Beam characters by combination.</param>
/// <param name="BeamPalettes">The beam and grapple colours the projectile and frozen-enemy sheets are pre-coloured in.</param>
/// <param name="HyperBeamFxColors">The Hyper Beam effect's colour cycle, which Samus's sheets are pre-coloured in (#1693).</param>
/// <param name="TrailTiles">The ice/wave and missile trail characters the trail appearances name.</param>
/// <param name="GrappleTiles">Grapple characters.</param>
/// <param name="Compositions">The projectile, flare, trail and grapple compositions the sheets' pictures are composed from.</param>
public sealed partial record DecodedProjectileArtwork(BeamFlarePlacements FlarePlacement, GrapplePresentation Grapple,
    ProjectileFrameBindings FrameBindings, BeamTileCatalog BeamTiles, BeamPaletteSet BeamPalettes,
    HyperBeamFxColours HyperBeamFxColors, ProjectileTrailAtlas TrailTiles,
    GrappleTileAtlas GrappleTiles, ProjectileCompositions Compositions);
