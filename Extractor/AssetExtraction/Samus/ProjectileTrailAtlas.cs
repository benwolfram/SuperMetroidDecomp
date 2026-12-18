using SuperMetroid.AssetExtraction.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>Twelve trail tiles in one indexed sheet, compiled into two noncontiguous VRAM transfers.</summary>
public sealed partial class ProjectileTrailAtlas : IArtworkContent
{
    /// <summary>Encoded four-bit planar characters in ice/wave order followed by missile trail art, with no native VRAM gap in the file.</summary>
    private readonly byte[] tiles;
    /// <summary>Retains the encoded twelve-character sheet for its two distinct upload ranges.</summary>
    private ProjectileTrailAtlas(byte[] tiles) => this.tiles = tiles;
    /// <summary>First eight 4-bpp characters, $0100 bytes corresponding to $9A:D900 and standard OBJ tiles $38..$3F, for ice/wave trail frames.</summary>
    public ReadOnlyMemory<byte> IceAndWave => tiles.AsMemory(0, ProjectileTrailAtlasDefinitions.IceWaveByteCount);
    /// <summary>Last four 4-bpp characters, $0080 bytes corresponding to $9A:DB00 and standard OBJ tiles $48..$4B, for Missile and Super Missile trails.</summary>
    public ReadOnlyMemory<byte> Missile => tiles.AsMemory(ProjectileTrailAtlasDefinitions.IceWaveByteCount);
    /// <summary>Resolves one of the two trail-owned VRAM assets without uploading it or changing projectile/trail timing.</summary>
    /// <param name="asset">Ice/wave or missile trail tile asset identity.</param>
    /// <returns>The selected native planar character bytes.</returns>
    /// <exception cref="InvalidDataException">The requested identity is not owned by this trail atlas.</exception>
    public ReadOnlyMemory<byte> Resolve(ArtworkId asset) => asset switch
    {
        ArtworkId.ProjectileIceWaveTrailTiles => IceAndWave,
        ArtworkId.ProjectileMissileTrailTiles => Missile,
        ArtworkId.StandardHudTiles or
            ArtworkId.EscapeTimerFirstTiles or
            ArtworkId.EscapeTimerSecondTiles or
            ArtworkId.BeamPowerTiles or
            ArtworkId.BeamWaveTiles or
            ArtworkId.BeamIceTiles or
            ArtworkId.BeamIceWaveTiles or
            ArtworkId.BeamSpazerTiles or
            ArtworkId.BeamSpazerWaveTiles or
            ArtworkId.BeamSpazerIceTiles or
            ArtworkId.BeamSpazerIceWaveTiles or
            ArtworkId.BeamPlasmaTiles or
            ArtworkId.BeamPlasmaWaveTiles or
            ArtworkId.BeamPlasmaIceTiles or
            ArtworkId.BeamPlasmaIceWaveTiles or
            ArtworkId.GrapplePointFirstTiles or
            ArtworkId.GrapplePointSecondTiles or
            ArtworkId.GrapplePointThirdTiles or
            ArtworkId.GrapplePointFourthTiles or
            ArtworkId.GrappleHorizontalSegmentTiles or
            ArtworkId.GrappleDiagonalSegmentTiles or
            ArtworkId.GrappleVerticalSegmentTiles or
            ArtworkId.GunshipLiftoffFirstTiles or
            ArtworkId.GunshipLiftoffSecondTiles or
            ArtworkId.GunshipLiftoffThirdTiles or
            ArtworkId.GunshipLiftoffFourthTiles or
            ArtworkId.GunshipLiftoffFifthTiles or
            ArtworkId.BeamChainsawTiles or
            ArtworkId.BeamSpacetimeTiles or
            ArtworkId.StandardObjectTiles or
            ArtworkId.HudTopRowTilemap => throw new InvalidDataException($"Trail atlas cannot resolve {asset}."),
        _ => throw new InvalidDataException($"Trail atlas cannot resolve {asset}."),
    };
    /// <summary>The atlas of <paramref name="tiles"/>: the eight ice/wave characters, then the four missile-trail characters, four-bit planar.</summary>
    /// <exception cref="InvalidDataException">The characters are not the atlas's twelve.</exception>
    internal static ProjectileTrailAtlas Of(byte[] tiles) =>
        tiles.Length == ProjectileTrailAtlasDefinitions.IceWaveByteCount + ProjectileTrailAtlasDefinitions.MissileByteCount
            ? new(tiles)
            : throw new InvalidDataException($"The trail atlas holds twelve characters, not {tiles.Length} bytes.");
}
