using SuperMetroid.AssetExtraction.CartridgeTables;
using SuperMetroid.Core.Escape.Artwork;
using SuperMetroid.Core.Frontend.Intro.Artwork;
using SuperMetroid.Core.Frontend.Title.Artwork;
using SuperMetroid.Core.Map.Artwork;
using SuperMetroid.AssetExtraction.Bosses.Ridley.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Pause;
using SuperMetroid.Core.Frontend.FileSelect.Artwork;
using SuperMetroid.Core.Hud.Artwork;
using SuperMetroid.Core.Bosses.MotherBrain.Artwork;
using SuperMetroid.Core.Bosses.Ridley.Artwork;
using SuperMetroid.Core.Samus.Artwork;
using SuperMetroid.Core.Frontend.Pause.Artwork;
using SuperMetroid.Core.Frontend.GameOver.Artwork;
using SuperMetroid.Core.Frontend.Options.Artwork;
using SuperMetroid.Core.Frontend.Ending.Artwork;
using SuperMetroid.AssetExtraction.Areas.Escape;
using SuperMetroid.AssetExtraction.Bosses.MotherBrain;
using SuperMetroid.AssetExtraction.Bosses.Ridley;
using SuperMetroid.AssetExtraction.Cartridge;
using SuperMetroid.AssetExtraction.Frontend.Ending;
using SuperMetroid.AssetExtraction.Frontend.Ending.Artwork;
using SuperMetroid.AssetExtraction.Frontend.FileSelect.Artwork;
using SuperMetroid.AssetExtraction.Frontend.GameOver.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Intro;
using SuperMetroid.AssetExtraction.Frontend.Map.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Options.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Pause.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Title;
using SuperMetroid.AssetExtraction.Fx;
using SuperMetroid.AssetExtraction.Hud;
using SuperMetroid.AssetExtraction.Samus;
using SuperMetroid.AssetExtraction.Samus.Artwork;
using SuperMetroid.Core;
using SuperMetroid.Core.Frontend.Artwork;
using SuperMetroid.Core.Frontend.Map.Artwork;
using SuperMetroid.Core.Map;
using SuperMetroid.Core.Progression;
using SuperMetroid.AssetExtraction.Bosses.MotherBrain.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Intro.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Title.Artwork;
using SuperMetroid.AssetExtraction.Fx.Artwork;
using SuperMetroid.AssetExtraction.Progression;
using SuperMetroid.Core.Spatial;

namespace SuperMetroid.AssetExtraction.Frontend.Map;

/// <summary>
/// Decodes the map and menu presentation the sheets and pictures are composed from, straight from the cartridge: the
/// screens' content the game is given, with the characters, the colours and the source pictures only the extractor reads.
/// </summary>
internal static partial class MapPresentationDecoder
{
    /// <summary>Decodes the map and menu presentation from <paramref name="bus"/>.</summary>
    /// <exception cref="InvalidDataException">The cartridge does not hold the presentation as expected.</exception>
    internal static DecodedAreaMapPresentation Decode(ISnesAddressSpace bus)
    {
        Ensure.NotNull(bus);
        MapPaletteCycle highlightColours = MapPaletteCycleExtractor.Decode(bus);
        MapStaticPalettes staticPalettes = MapStaticPalettesExtractor.Decode(bus);
        TitlePalettePresentation titlePalette = TitlePaletteExtractor.Decode(bus);
        SceneColours scene = SceneColourExtractor.Decode(titlePalette, staticPalettes);
        PauseSelectorSourcePresentation pauseSelectors = PauseSelectorExtractor.Decode(bus);
        PauseReserveTankSourcePresentation pauseReserveTanks = PauseReserveTankExtractor.Decode(bus);
        GameplayHudArtwork gameplayHud = GameplayHudPresentationExtractor.Decode(bus);
        GameOverSourcePresentation gameOver = GameOverPresentationExtractor.Decode(bus);
        GameOptionsSourcePresentation gameOptions = GameOptionsPresentationExtractor.Decode(bus);
        FileSelectSourcePresentation fileSelect = FileSelectPresentationExtractor.Decode(bus);
        EndingTextParts endingText = EndingTextExtractor.Decode(bus);
        var characters = new DecodedPresentationCharacters(
            new MapCharacterArtwork(
                new MapTileCharacters(RomDataReader.ReadFixedBank(bus, MapSourceDefinitions.Artwork.MapCharacters, MapTileAtlasFormat.ByteCount)),
                HudCharacters(bus),
                new MapTileCharacters(RomDataReader.ReadFixedBank(bus, MapSourceDefinitions.Artwork.PauseInterfaceCharacters, PauseTileAtlasFormat.ByteCount))),
            MapSpriteArtwork.Decode(bus),
            EscapeTimerTileAtlasExtractor.Characters(bus),
            RoomFxBlockAnimationAtlasExtractor.Atlas(bus),
            MapScreenExtractor.Characters(bus),
            IntroFontAtlasExtractor.Characters(bus),
            EndingFontAtlasExtractor.Characters(bus),
            TitleGraphicsExtractor.Characters(bus));
        var colours = new DecodedPresentationColours(
            new SamusMapColourTables(
                SamusVisorColorExtractor.Decode(bus),
                SamusHurtColorExtractor.Decode(bus),
                SamusSuitColorExtractor.Decode(bus),
                SamusFullBodyCycleColorExtractor.Decode(bus).ToColours(),
                SamusChargeColorExtractor.Decode(bus).ToColours(),
                SamusHyperBeamColorExtractor.Decode(bus).ToColours(),
                CrystalFlashColorExtractor.Decode(bus)),
            titlePalette,
            staticPalettes,
            CeresRidleyColorExtractor.Decode(bus),
            CeresRidleyMode7ColorExtractor.Decode(bus),
            MotherBrainHealthPaletteExtractor.Decode(bus),
            MotherBrainRoomColorExtractor.Decode(bus),
            RoomFxPaletteBlendExtractor.Decode(bus),
            RoomPaletteFxPresentationExtractor.Decode(bus),
            MotherBrainRainbowPaletteExtractor.Decode(bus),
            highlightColours);
        var imported = new DecodedPresentations(
            fileSelect,
            new PauseScreenArtwork(
                PauseBackdropExtractor.Decode(bus),
                PauseWireframeExtractor.Decode(bus),
                PauseEquipmentBaseExtractor.Decode(bus),
                PauseEquipmentLabelExtractor.Decode(bus),
                PauseReserveUiExtractor.Decode(bus)),
            RoomFxLayer3TilemapExtractor.Decode(bus),
            new GameplayMessageArtwork(
                GameplayMessageTitleExtractor.Decode(bus),
                GameplayMessagePanelExtractor.Decode(bus),
                GameplayMessageNoticeExtractor.Decode(bus)),
            gameplayHud,
            MapScreenExtractor.Decode(bus),
            new DecodedMenuPresentations(
                pauseSelectors,
                pauseReserveTanks,
                gameOver,
                gameOptions,
                endingText.Panels),
            CreditsPresentationExtractor.Decode(bus));
        var screens = new ScreenContent
        {
            Maps = new AreaMapPresentation(AreaIds.All.ToDictionary(area => area, area => (IAreaMapView)AreaMapExtractor.Decode(bus, area)),
                highlightColours.Timing,
                WorldMapLabelExtractor.Decode(bus), MapStationLayoutExtractor.Decode(bus),
                MapLandmarkExtractor.Decode(bus), MapSaveMarkerExtractor.Decode(bus),
                MapArrowExtractor.Decode(bus)),
            Backdrops = scene.Menus,
            PauseSelectors = pauseSelectors.Presentation,
            PauseReserveTanks = pauseReserveTanks.Presentation,
            EscapeTimer = EscapeTimerPresentationExtractor.Layout(),
            GameplayHud = gameplayHud.Presentation,
            GameOver = gameOver.Presentation,
            GameOptions = gameOptions.Presentation,
            FileSelect = fileSelect.Presentation,
            EscapeTypewriter = EscapeTypewriterExtractor.Decode(bus),
            IntroNarration = IntroNarrationExtractor.Decode(bus),
            EndingText = endingText.Typewriter,
            TitleBackdrop = scene.TitleBackdrop,
            TitleGradient = TitleGradientExtractor.Decode(bus),
            MotherBrainRainbowBeamColours = MotherBrainBeamColourExtractor.Colours(bus),
            CeresHaze = scene.CeresHaze,
            PowerBombGlowColors = PowerBombGlowColorExtractor.Decode(bus),
            CeresRidleyGetawayBoostDelays = CeresRidleyGetawayBoostDelayExtractor.Decode(bus),
        };
        return new DecodedAreaMapPresentation(screens, characters, colours, imported);
    }

    /// <summary>The HUD's 2-bpp characters, in a page the size of the 4-bpp atlases.</summary>
    private static HudTileAtlas HudCharacters(ISnesAddressSpace bus)
    {
        var bytes = new byte[HudTileAtlasFormat.ByteCount];
        RomDataReader.ReadFixedBank(bus, MapSourceDefinitions.Artwork.HudCharacters, HudTileAtlasFormat.CharacterByteCount).CopyTo(bytes, 0);
        return new HudTileAtlas(bytes);
    }
}
