using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Frontend.Intro.Artwork;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Frontend.CeresCinematics.Artwork;

namespace SuperMetroid.AssetExtraction.Areas.Ceres;

/// <summary>
/// The approach to Ceres as the extractor reads it (#1409, #1636): its Mode 7 floor characters as chunky 8-bit pixels
/// and its OBJ characters as SNES 4-bpp planar bytes, its Mode 7 floor maps (#1693) and its compositions, whose parts are
/// the original's packed sprite placements (#1638), from the opening's cartridge data, which the flight sheets compose from,
/// beside the extracted documents. Its colours are a palette document only the extractor reads
/// (<see cref="DecodedIntroCinematicArtwork.FlightPalette"/>); the game keeps their backdrop, which the opening's backdrop
/// document names (#1544).
/// </summary>
public sealed partial class CeresFlightCharacters : CeresFlightSourceArtwork
{
    /// <summary>Retains compiled characters and maps with the extracted documents they are drawn by.</summary>
    /// <param name="floorCharacters">The chunky Mode 7 floor characters.</param>
    /// <param name="objectCharacters">The planar 4-bpp OBJ characters.</param>
    /// <param name="floorMaps">Front 768 map bytes followed by rear 768 map bytes.</param>
    /// <param name="sprites">The approach's compositions.</param>
    /// <param name="documents">The extracted backdrop and actor placements.</param>
    private CeresFlightCharacters(byte[] floorCharacters, byte[] objectCharacters, byte[] floorMaps,
        CinematicSpriteFamilyFrames sprites, CeresFlightSourceArtwork documents)
        : base(documents.Flight.Backdrop, documents.Flight.Actors)
    {
        FloorCharacters = floorCharacters;
        ObjectCharacters = objectCharacters;
        FloorMaps = floorMaps;
        Sprites = sprites;
    }

    /// <summary>Selected six-frame compositions for stars, station, asteroids, and vortex, shared with the Ceres destruction scene's sheets.</summary>
    public CinematicSpriteFamilyFrames Sprites { get; }

    /// <summary>Front 768 map bytes followed by rear 768 map bytes, which the extractor pictures into the flight's floors (#1467).</summary>
    public ReadOnlyMemory<byte> FloorMaps { get; }

    /// <summary>The approach's Mode-7 floor characters, its OBJ characters, its front and rear views and its sprites.</summary>
    internal static CeresFlightCharacters Of(byte[] floorCharacters, byte[] objectCharacters, byte[] floorMaps,
        CinematicSpriteFamilyFrames sprites, CeresFlightSourceArtwork documents)
    {
        if (Ensure.NotNull(floorCharacters).Length != CeresFlightArtworkFileFormat.FloorByteCount ||
            Ensure.NotNull(objectCharacters).Length != CeresFlightArtworkFileFormat.ObjectByteCount ||
            Ensure.NotNull(floorMaps).Length != CeresFlightArtworkFileFormat.MapCellCount)
            throw new InvalidDataException("Ceres flight requires its native character and map transfers.");
        return new CeresFlightCharacters(floorCharacters, objectCharacters, floorMaps, Ensure.NotNull(sprites), Ensure.NotNull(documents));
    }

    /// <summary>Owned $4000-byte stream of 256 chunky 8-bpp Mode-7 characters, extracted from <c>Tiles_Gunship_Ceres_Mode7</c> at <c>$95:A82F</c>; also reused by the ending flyaway.</summary>
    public ReadOnlyMemory<byte> FloorCharacters { get; }

    /// <summary>Owned $4000-byte stream of 512 planar 4-bpp characters, extracted from <c>Tiles_Space_Ceres</c> at <c>$96:D10A</c> and uploaded to VRAM bytes $C000-$FFFF.</summary>
    public ReadOnlyMemory<byte> ObjectCharacters { get; }

    /// <summary>The flight OBJ page the space, gunship and station compositions draw from: the OBJ sheet as $BCCD uploads it (#1358).</summary>
    public SpriteArtwork ObjectPage => field ??= new SpriteArtwork(new SpriteArtworkId(SpriteArtworkKind.CeresFlightObjects),
        ObjectCharacters.Span[..CeresFlightArtworkFileFormat.ObjectByteCount]);

}
