using SuperMetroid.AssetExtraction.Frontend.Ending.Artwork;
using SuperMetroid.AssetExtraction.Frontend.FileSelect.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Pause.Artwork;
using SuperMetroid.AssetExtraction.Fx;
using SuperMetroid.AssetExtraction.Hud;

namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>
/// The map presentation's documents only the extractor reads, from the cartridge (#1638): their entries are
/// the original's packed tile placements, which the extractor composes pictures from. The assets never holds them; it
/// holds the pictures, and the game reads none of them.
/// </summary>
/// <param name="FileSelect">
/// The file-select screen's pages, fields and compositions, with the extracted layout they are placed by, which the
/// file-select and menu sheets are composed from.
/// </param>
/// <param name="Pause">The pause screen's backdrops, wireframes and equipment-page artwork, pictured into the pause sheet.</param>
/// <param name="RoomFxPages">The room effects' BG3 pages, pictured into each tileset's BG3 sheet.</param>
/// <param name="Messages">The gameplay messages' titles, panels and notices, whose words compose each message box picture.</param>
/// <param name="GameplayHud">The gameplay HUD's tiles, which every HUD image is pictured from, with the layout they are cut by.</param>
/// <param name="Screens">The map screens' pages, pictured for the world map and the room maps.</param>
/// <param name="Menus">The pause selectors, the reserve strip, the game-over and options screens and the ending text, as extracted.</param>
/// <param name="StaffCredits">The staff credits, which the extractor pictures into the ending's credits rows (#1693).</param>
internal sealed partial record DecodedPresentations(FileSelectSourcePresentation FileSelect, PauseScreenArtwork Pause, RoomFxLayer3Pages RoomFxPages,
    GameplayMessageArtwork Messages, GameplayHudArtwork GameplayHud, MapScreenPresentation Screens, DecodedMenuPresentations Menus,
    CreditsPresentation StaffCredits);
