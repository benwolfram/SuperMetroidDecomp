using SuperMetroid.Core.Spatial;
using SuperMetroid.Core.Samus.Poses;
using SuperMetroid.AssetExtraction.Samus.Artwork;
using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.Core;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.Core.Samus.Drawing;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>
/// Decodes Samus's split body tables once into named half pictures and their compositions (#1636, #1638, #2556), with the
/// linked atmospheric, death and arm-cannon artwork, and what the game binds of the body: each pose's art origin and every
/// body frame the body sheet pictures, with where that frame places the body.
/// </summary>
/// <remarks>No game mechanics or animation delay bytes are represented here.</remarks>
internal static partial class SamusBodyArtworkDecoder
{
    /// <summary>
    /// Decodes Samus's body tables once (#2556), for the frames her animation shows as the game's layout of the programs
    /// reads them, with the linked atmospheric, death and arm-cannon artwork.
    /// </summary>
    /// <exception cref="InvalidDataException">Native DMA bounds, sizes, spritemaps, or linked cartridge sources are invalid.</exception>
    internal static SamusBodyDecode Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        SamusShownFrames shown = new SamusShownFrameAnalysis(SamusAnimationLayout.Read(bus)).ShownFrames();
        SamusBodyDecoded decoded = SamusBodyTableDecoding.Decode(bus, shown, out IReadOnlyDictionary<SamusBodyPicture, SamusBodyTileTransfer> transfers);
        SamusDeathPalettes deathPalettes = SamusDeathPaletteExtractor.Decode(bus);
        SamusArmCannonSourceArtwork armCannon = SamusArmCannonArtworkExtractor.Decode(bus);
        SamusBodyCharacterArtwork characters = SamusBodyCharacterArtwork.Create(
            decoded.Parts(SamusAtmosphericArtworkExtractor.Decode(bus), deathPalettes.Steps, armCannon), transfers);
        return new SamusBodyDecode(characters, characters.Body.BodyBinding(shown), deathPalettes, SamusDeathTileExtractor.Decode(bus),
            SamusArmCannonArtworkExtractor.DecodeCoverCharacters(armCannon, bus));
    }
}
