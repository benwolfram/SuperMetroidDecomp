using SuperMetroid.AssetExtraction.Samus.Artwork;

namespace SuperMetroid.AssetExtraction.Samus;

/// <summary>
/// Samus's body decoded from the cartridge with everything linked to it (#1636, #1638, #2556): what her sheets are composed
/// and pre-coloured from, and what the game binds of her body.
/// </summary>
/// <param name="Characters">The half pictures' characters, bound to the decoded body.</param>
/// <param name="Extracted">What the game binds of the body: each pose's art origin, the frames the body sheet pictures, the frames each pose shows, her death steps and the arm cannon's layout.</param>
/// <param name="DeathPalettes">Her suited and suitless death colours, which pre-colour her death shades.</param>
/// <param name="DeathTiles">The characters of her suit explosion.</param>
/// <param name="ArmCannonCover">The arm cannon's cover characters, bound to its decoded tables.</param>
public sealed partial record SamusBodyDecode(SamusBodyCharacterArtwork Characters, SamusBodyBinding Binding,
    SamusDeathPalettes DeathPalettes, SamusDeathTileAtlas DeathTiles, SamusArmCannonCoverCharacters ArmCannonCover);
