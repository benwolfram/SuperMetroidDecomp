using SuperMetroid.Core.Frontend.Artwork;
using SuperMetroid.AssetExtraction.Areas.Escape;
using SuperMetroid.AssetExtraction.Frontend.Ending;
using SuperMetroid.AssetExtraction.Frontend.Intro;
using SuperMetroid.AssetExtraction.Frontend.Map.Artwork;
using SuperMetroid.AssetExtraction.Frontend.FileSelect.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Pause.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Title;
using SuperMetroid.AssetExtraction.Fx;
using SuperMetroid.AssetExtraction.Hud;
using SuperMetroid.AssetExtraction.Fx.Artwork;
using SuperMetroid.AssetExtraction.Samus.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Title.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Ridley.Artwork;
using SuperMetroid.AssetExtraction.Bosses.MotherBrain.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Map.Artwork;
using SuperMetroid.AssetExtraction.Frontend.GameOver.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Options.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Ending.Artwork;

namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>
/// The map presentation as the extractor reads it (#1544, #1636, #1638, #1693): the game's presentation with the characters,
/// the documents whose entries are the original's packed tile placements and the staff credits, from the component's import
/// data, and the colours only the extractor pre-colours sheets and pictures from.
/// </summary>
public sealed partial class DecodedAreaMapPresentation
{
    /// <summary>Takes the catalog the game binds and the characters, colours and documents only the extractor reads.</summary>
    internal DecodedAreaMapPresentation(ScreenContent game, DecodedPresentationCharacters characters,
        DecodedPresentationColours colours, DecodedPresentations documents)
    {
        Game = Ensure.NotNull(game);
        Ensure.NotNull(documents);
        StaffCredits = Ensure.NotNull(documents.StaffCredits);
        FileSelect = Ensure.NotNull(documents.FileSelect);
        Pause = Ensure.NotNull(documents.Pause);
        RoomFxPages = Ensure.NotNull(documents.RoomFxPages);
        Messages = Ensure.NotNull(documents.Messages);
        GameplayHud = Ensure.NotNull(documents.GameplayHud);
        Screens = Ensure.NotNull(documents.Screens);
        Ensure.NotNull(documents.Menus);
        PauseSelectors = Ensure.NotNull(documents.Menus.PauseSelectors);
        PauseReserveTanks = Ensure.NotNull(documents.Menus.PauseReserveTanks);
        GameOverSource = Ensure.NotNull(documents.Menus.GameOver);
        GameOptions = Ensure.NotNull(documents.Menus.GameOptions);
        EndingTextPresentation = Ensure.NotNull(documents.Menus.EndingText);
        Ensure.NotNull(characters);
        Characters = Ensure.NotNull(characters.Characters);
        Sprites = Ensure.NotNull(characters.Sprites);
        EscapeTimerTiles = Ensure.NotNull(characters.EscapeTimerTiles);
        BlockAnimationAtlas = Ensure.NotNull(characters.BlockAnimationAtlas);
        WorldCharacters = Ensure.NotNull(characters.WorldCharacters);
        IntroFont = Ensure.NotNull(characters.IntroFont);
        EndingFont = Ensure.NotNull(characters.EndingFont);
        TitleGraphics = Ensure.NotNull(characters.TitleGraphics);
        Ensure.NotNull(colours);
        SamusColours = Ensure.NotNull(colours.SamusColours);
        TitlePalette = Ensure.NotNull(colours.TitlePalette);
        Palettes = Ensure.NotNull(colours.Palettes);
        CeresRidleyColors = Ensure.NotNull(colours.CeresRidleyColors);
        CeresRidleyFloorColors = Ensure.NotNull(colours.CeresRidleyFloorColors);
        MotherBrainHealthPalette = Ensure.NotNull(colours.MotherBrainHealthPalette);
        MotherBrainRoomColors = Ensure.NotNull(colours.MotherBrainRoomColors);
        RoomFxPaletteBlends = Ensure.NotNull(colours.RoomFxPaletteBlends);
        RoomPaletteFx = Ensure.NotNull(colours.RoomPaletteFx);
        MotherBrainRainbowColours = Ensure.NotNull(colours.MotherBrainRainbow);
        HighlightColours = Ensure.NotNull(colours.HighlightColours);
    }

    /// <summary>The staff credits, cartridge data (#1693), which the extractor pictures into the ending's credits rows (#1467).</summary>
    /// <summary>The screens' content the game reads, which the sheets are named and placed by.</summary>
    public ScreenContent Game { get; }

    /// <summary>The staff credits.</summary>
    public CreditsPresentation StaffCredits { get; }

    /// <summary>
    /// The map highlight cycle's colours, cartridge data (#1693), which the map sprite sheet's highlight shades are pre-coloured
    /// from (#1512); the game takes each frame's hold from the extracted cycle (<see cref="AreaMapPresentation.HighlightCycle"/>).
    /// </summary>
    public MapPaletteCycle HighlightColours { get; }

    /// <summary>
    /// The file-select screen's pages, fields and compositions, cartridge data (#1638), which the extractor composes the file-select
    /// and menu sheets from, with the extracted layout the game binds (<see cref="ScreenContent.FileSelect"/>).
    /// </summary>
    public FileSelectSourcePresentation FileSelect { get; }

    /// <summary>
    /// The pause screen's backdrops, wireframes and equipment-page artwork, cartridge data (#1638), which the extractor pictures into
    /// the pause sheet (#1467).
    /// </summary>
    public PauseScreenArtwork Pause { get; }

    /// <summary>The room effects' BG3 pages, cartridge data (#1638), which the extractor pictures into each tileset's BG3 sheet (#1466, #1467).</summary>
    public RoomFxLayer3Pages RoomFxPages { get; }

    /// <summary>The gameplay messages, cartridge data (#1638), whose words the extractor composes each message box picture from (#1466).</summary>
    public GameplayMessageArtwork Messages { get; }

    /// <summary>
    /// The gameplay HUD's tiles, cartridge data (#1638), which the extractor pictures every HUD image from, with the extracted layout
    /// the game binds (<see cref="ScreenContent.GameplayHud"/>).
    /// </summary>
    public GameplayHudArtwork GameplayHud { get; }

    /// <summary>The map screens' pages, cartridge data (#1638), which the extractor pictures for the world map and the room maps (#1467).</summary>
    public MapScreenPresentation Screens { get; }

    /// <summary>
    /// The equipment selectors' frame compositions, cartridge data (#1638), which the extractor composes the pause sheet from, with
    /// the anchors and timing the extracted layout holds for the game (<see cref="ScreenContent.PauseSelectors"/>).
    /// </summary>
    public PauseSelectorSourcePresentation PauseSelectors { get; }

    /// <summary>
    /// The reserve strip's frame compositions, cartridge data (#1638), which the extractor composes the pause sheet from, with the
    /// anchors the extracted layout holds for the game (<see cref="ScreenContent.PauseReserveTanks"/>).
    /// </summary>
    public PauseReserveTankSourcePresentation PauseReserveTanks { get; }

    /// <summary>The game-over page's tiles, compositions and palette selectors, cartridge data (#1616, #1638).</summary>
    public GameOverSourcePresentation GameOverSource { get; }

    /// <summary>
    /// The options screen's pages, labels and compositions, cartridge data (#1638), which the extractor composes the options and
    /// menu sheets from, with the anchors the extracted layout holds for the game (<see cref="ScreenContent.GameOptions"/>).
    /// </summary>
    public GameOptionsSourcePresentation GameOptions { get; }

    /// <summary>The ending text's panels and subtitle, cartridge data (#1638), which the extractor pictures (#1467).</summary>
    public EndingTextPresentation EndingTextPresentation { get; }

    /// <summary>The characters the map screens, the pause interface and the HUD are pictured from.</summary>
    public MapCharacterArtwork Characters { get; }

    /// <summary>The map and menu sprites; the game draws them from the map sprite sheet, which the extractor composes from these (#1463).</summary>
    public MapSpriteArtwork Sprites { get; }

    /// <summary>The escape timer's characters, which the extractor composes the escape encounters' sheets from (#1513).</summary>
    public EscapeTimerCharacters EscapeTimerTiles { get; }

    /// <summary>
    /// The animated tiles' characters, which the extractor composes room sheets and the Tourian statues' pictures from (#1527).
    /// </summary>
    public RoomFxBlockAnimationAtlas BlockAnimationAtlas { get; }

    /// <summary>The world map's characters, which the extractor composes the world-map and menu picture sheets from (#1583).</summary>
    public WorldMapCharacters WorldCharacters { get; }

    /// <summary>The opening narration's font, which the extractor composes the narration pictures from (#1583).</summary>
    public IntroFontCharacters IntroFont { get; }

    /// <summary>The ending's font, which the extractor composes the ending's text and explosion pictures from (#1583).</summary>
    public EndingFontCharacters EndingFont { get; }

    /// <summary>The title's characters and compositions, which the extractor composes the title sheets from (#1583).</summary>
    public TitleGraphicsCharacters TitleGraphics { get; }

    /// <summary>
    /// Mother Brain's rainbow, drain, revival, fake-death and restoration colours, which the extractor pre-colours her sheets
    /// and body layer from (#1512). The game works with her beam backdrop's colours alone, extracted by purpose
    /// (<see cref="ScreenContent.MotherBrainRainbowBeamColours"/>, #1637).
    /// </summary>
    public MotherBrainRainbowPalette MotherBrainRainbowColours { get; }

    /// <summary>
    /// The palette-effect colours, which the extractor pre-colours the sheets each palette-effect record shows from (#1512,
    /// #1583). The game shows only the backdrops of the space behind the exploding planet, extracted with the ending's
    /// backdrops (#1637).
    /// </summary>
    public RoomPaletteFxPresentation RoomPaletteFx { get; }

    /// <summary>Mother Brain's health-band colours, which the extractor pre-colours her sheets and body layer from (#1527).</summary>
    public MotherBrainHealthPalettePresentation MotherBrainHealthPalette { get; }

    /// <summary>Mother Brain's room colours, which the extractor pre-colours her room's pictures and sheets from (#1527).</summary>
    public MotherBrainRoomColorPresentation MotherBrainRoomColors { get; }

    /// <summary>The room-FX blends, which the extractor pre-colours the effect overlay pictures with (#1527).</summary>
    public RoomFxBlendInks RoomFxPaletteBlends { get; }

    /// <summary>
    /// Ceres Ridley's colours, the shared Norfair Ridley health colours and the Ceres Baby's colours, which the extractor
    /// pre-colours their sheets and Ceres Ridley's room from (#1512).
    /// </summary>
    public CeresRidleyColorCatalog CeresRidleyColors { get; }

    /// <summary>Ceres Ridley's Mode 7 floor colours for each getaway zoom step, which the extractor pre-colours the floor's shades from (#1512).</summary>
    public CeresRidleyFloorColorCatalog CeresRidleyFloorColors { get; }

    /// <summary>The colours each map and menu screen loads, which the extractor pre-colours the screens' sheets from (#1512).</summary>
    public MapStaticPalettes Palettes { get; }

    /// <summary>The title's selected colours, which the extractor pre-colours the title's sheets from (#1512).</summary>
    public TitlePalettePresentation TitlePalette { get; }

    /// <summary>Samus's selected colour tables, which the extractor pre-colours her sheets from (#1512).</summary>
    public SamusMapColourTables SamusColours { get; }
}
