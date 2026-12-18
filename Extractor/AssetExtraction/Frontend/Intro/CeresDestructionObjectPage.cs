using SuperMetroid.AssetExtraction.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Intro.Artwork;
using SuperMetroid.AssetExtraction.Frontend.CeresCinematics.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Intro;

/// <summary>
/// The OBJ characters the Ceres destruction loads (#1404, #1467): the Ceres flight's object characters with the shared
/// cinematic sheet over their start, then, once the Zebes reveal loads, the reveal's characters over them. The scene's
/// sprite sheets are composed over this page.
/// </summary>
internal static partial class CeresDestructionObjectPage
{
    /// <summary>The page's characters, with the Zebes reveal's loaded when <paramref name="zebesRevealed"/>.</summary>
    internal static byte[] Characters(DecodedIntroCinematicArtwork artwork, bool zebesRevealed)
    {
        var page = new byte[CeresFlightArtworkFileFormat.ObjectByteCount];
        artwork.FlightCharacters.ObjectCharacters.Span[..CeresFlightArtworkFileFormat.ObjectByteCount].CopyTo(page);
        // The station's setup loads the standard cinematic sheet over the start of the flight's object characters.
        artwork.IntroObjectCharacters.Characters.Span[..CeresFlightArtworkFileFormat.SharedObjectCharacterBytes].CopyTo(page);
        if (zebesRevealed)
            artwork.ZebesReveal.Characters.Characters.Span[..ZebesRevealArtworkFormat.CharacterByteCount].CopyTo(page);
        return page;
    }

    /// <summary>The page of <paramref name="characters"/> as the scene's sprite artwork.</summary>
    internal static SpriteArtwork Of(byte[] characters) =>
        new(new SpriteArtworkId(SpriteArtworkKind.CeresDestructionObjects), characters);
}
