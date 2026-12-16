using SuperMetroid.Core.Spatial;
using SuperMetroid.AssetExtraction.Frontend.Options.Artwork;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Audio;
using SuperMetroid.Core.Frontend.Artwork;
using SuperMetroid.Core.Frontend.Menus;
using SuperMetroid.Core.Frontend.Options;
using SuperMetroid.Core.Frontend.Options.Artwork;
using SuperMetroid.Core.Input;
using SuperMetroid.Core.Progression;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The options, drawn with the old game's own pictures: its backdrop, the first page with the language chosen laid
/// over it, the page of special settings in each language with each setting's state laid over it, the heading of
/// each page and the missile that points at a row. The old page of buttons is pictures of the old controller's
/// buttons, which the Godot game's buttons are not; the Godot game lists its own under that page's heading.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>The name of the Godot game's setting for each of the old special settings, on as the old one is on.</summary>
    private static readonly IReadOnlyDictionary<GameOptionsToggle, string> SpecialSettingNames = new Dictionary<GameOptionsToggle, string>
    {
        [GameOptionsToggle.IconCancel] = "icon_cancel",
        [GameOptionsToggle.Moonwalk] = "moonwalk",
    };

    /// <summary>Writes the data file of the options and the pictures it names.</summary>
    private void WriteOptions()
    {
        GiveOwnWords();
        const string folder = "menus/options";
        ScreenContent screens = _cartridge.Maps.Game;
        GameOptionsPresentation placed = screens.GameOptions;

        var headings = new Dictionary<string, PlacedPictureData>(StringComparer.Ordinal);
        foreach (GameOptionsPage page in Enum.GetValues<GameOptionsPage>())
        {
            string frame = GameOptionsNames.HeadingSpriteName(page);
            Offset16<ScreenPixels> anchor = placed.HeadingPosition(page);
            (int _, int _, int originX, int originY) = _sheets.SpriteSize(SpriteSheetId.GameOptions, frame);
            headings[Named(page)] = new PlacedPictureData
            {
                Picture = _sheets.WriteSprite(_tree, SpriteSheetId.GameOptions, frame, $"{folder}/heading_{Named(page)}.png"),
                X = anchor.X - originX,
                Y = anchor.Y - originY,
            };
        }

        // A page the cartridge spells in each language has its words numbered in order down it: each language's words
        // file holds that language's page's words under the numbers (#4829).
        List<PlacedWordsData> LanguageWords(string frame, string prefix, TextLanguage language)
        {
            int index = 0;
            return MenuWords(frame, words => language == TextLanguage.English
                ? Words($"{prefix}_{index++}", words.Text)
                : JapaneseWords($"{prefix}_{index++}", words.Text));
        }

        WordedPictureData LanguagePage(GameOptionsPage page, TextLanguage language, string name)
        {
            return MenuPage(GameOptionsNames.PageFrame(GameOptionsScreen.Shown(page, language)), $"{folder}/{name}.png",
                frame => LanguageWords(frame, "options_" + Named(page), language));
        }

        var special = new Dictionary<string, WordedPictureData>(StringComparer.Ordinal);
        var languages = new Dictionary<string, List<PlacedWordsData>>(StringComparer.Ordinal);
        var toggles = new Dictionary<string, Dictionary<string, OptionToggleData>>(StringComparer.Ordinal);
        foreach (TextLanguage language in Enum.GetValues<TextLanguage>())
        {
            string name = Named(language);
            GameOptionsScreen screen = GameOptionsScreen.Shown(GameOptionsPage.Special, language);
            special[name] = LanguagePage(GameOptionsPage.Special, language, "special_" + name);
            languages[name] = MenuWords(GameOptionsNames.LanguageFrame(language), "options");
            var states = new Dictionary<string, OptionToggleData>(StringComparer.Ordinal);
            foreach ((GameOptionsToggle toggle, string setting) in SpecialSettingNames)
            {
                states[setting] = new OptionToggleData
                {
                    On = MenuWords(GameOptionsNames.ToggleFrame(screen, toggle, true), "options"),
                    Off = MenuWords(GameOptionsNames.ToggleFrame(screen, toggle, false), "options"),
                };
            }

            toggles[name] = states;
        }

        PlaceData Cursor(GameOptionsRow row)
        {
            var at = placed.CursorPosition(row);
            return Place(at.X, at.Y);
        }

        var places = new Dictionary<string, PlaceData>(StringComparer.Ordinal)
        {
            ["cursor_start_game"] = Cursor(new GameOptionsRow.OnPrimaryPage(GameOptionsPrimaryRow.StartGame)),
            ["cursor_english_text"] = Cursor(new GameOptionsRow.OnPrimaryPage(GameOptionsPrimaryRow.EnglishText)),
            ["cursor_japanese_text"] = Cursor(new GameOptionsRow.OnPrimaryPage(GameOptionsPrimaryRow.JapaneseText)),
            ["cursor_controller_settings"] = Cursor(new GameOptionsRow.OnPrimaryPage(GameOptionsPrimaryRow.ControllerSettings)),
            ["cursor_special_settings"] = Cursor(new GameOptionsRow.OnPrimaryPage(GameOptionsPrimaryRow.SpecialSettings)),
            ["cursor_special_exit"] = Cursor(new GameOptionsRow.OnSpecialPage(GameOptionsSpecialRow.Exit)),
        };

        // The page of buttons: its picture in each language, which has its heading's words and its rows' words; the
        // cursor's place beside each of its rows, from the top; and where, on each action's row, the cartridge names
        // the button bound to it, which is where the Godot page writes the name of whatever button is.
        var controller = new Dictionary<string, WordedPictureData>(StringComparer.Ordinal);
        foreach (TextLanguage language in Enum.GetValues<TextLanguage>())
            controller[Named(language)] = LanguagePage(GameOptionsPage.Controller, language, "controller_" + Named(language));

        var buttonRows = new List<PlaceData>();
        foreach (GameOptionsControllerRow row in GameOptionsPageRows.Controller)
            buttonRows.Add(Cursor(new GameOptionsRow.OnControllerPage(row)));
        var buttonNames = new List<PlaceData>();
        foreach (ControllerAction action in GameOptionsPageRows.ControllerActions)
        {
            (int _, int _, int originX, int originY) = _sheets.SpriteSize(SpriteSheetId.MenuPictures, GameOptionsNames.ControllerLabelFrame(action, ControllerButton.A));
            buttonNames.Add(Place(-originX, -originY));
        }

        // The settings of the special page, in the order of its rows.
        var specialRows = new List<string>();
        foreach (GameOptionsSpecialRow row in GameOptionsPageRows.Special)
        {
            if (row == GameOptionsSpecialRow.Exit)
                continue;
            string setting = SpecialSettingNames[row switch
            {
                GameOptionsSpecialRow.IconCancel => GameOptionsToggle.IconCancel,
                GameOptionsSpecialRow.Moonwalk => GameOptionsToggle.Moonwalk,
                _ => throw new InvalidDataException($"The options' special page has a row {row}, which this does not know."),
            }];
            specialRows.Add(setting);
            places["cursor_special_" + setting] = Cursor(new GameOptionsRow.OnSpecialPage(row));
        }

        EngineSheetPictures cursorPictures = _sheets.CutSprites(_tree, SpriteSheetId.GameOptions, folder + "/cursor", MenuMissileFrames.Names);
        var cursorSteps = new List<TimelineStepData>();
        foreach (string frame in MenuMissileFrames.Names)
            cursorSteps.Add(new TimelineStepData { Picture = cursorPictures.Of(frame), Updates = placed.CursorFrameDuration });

        string background = _sheets.WriteSprite(_tree, SpriteSheetId.MenuPictures, GameOptionsNames.BackgroundFrame, folder + "/background.png");

        _tree.WriteData("menus/options.json", new OptionsMenuData
        {
            Backdrop = Colour(screens.Backdrops.Menus),
            Background = background,
            BackgroundStarsWidth = StarsBesidePlanet(background),
            Headings = headings,

            // The frame the special settings' heading is wrapped in, which the Godot game's own pages wrap theirs in at
            // any width: its edges are even between its corners.
            HeadingFrame = headings[Named(GameOptionsPage.Special)].Picture,
            Primary = MenuPage(
                GameOptionsNames.PageFrame(GameOptionsScreen.Shown(GameOptionsPage.Primary, TextLanguage.English)), folder + "/primary.png", frame => MenuWords(frame, "options")),
            Special = special,
            Controller = controller,
            ButtonRows = buttonRows,
            ButtonNames = buttonNames,
            ButtonsScroll = GameOptionsDefinitions.ControllerScrollLimit,
            ButtonsScrollStep = GameOptionsDefinitions.ControllerScrollPixelsPerFrame,
            Languages = languages,
            Toggles = toggles,
            SpecialRows = specialRows,
            Places = places,
            MoveSound = EngineNames.Sound(SamusSound.MenuCursor),
            SelectSound = EngineNames.Sound(SamusSound.MenuConfirm),
            EntryBlackUpdates = GameOptionsDefinitions.BlackHoldUpdates,
            // It fades a level of brightness an update.
            FadeLevels = SuperMetroid.Core.Rendering.DisplayBrightness.StepsFromBlackToFull,
            Timelines = new(StringComparer.Ordinal)
            {
                ["cursor"] = new TimelineData { Steps = cursorSteps, LoopsTo = 0, Offset = At(cursorPictures.OffsetX, cursorPictures.OffsetY) },
            },
        }.Serialize());
    }

    /// <summary>
    /// Writes where a new game begins: with the opening and Ceres, as the options' START GAME begins one on the
    /// cartridge (<c>$82:EEB4</c>, which sets the opening's game state when no game is saved).
    /// </summary>
    private void WriteNewGame() =>
        _tree.WriteData("menus/new_game.json", new NewGameData
        {
            Opening = true,
            Room = "rooms/ceres/ceres_elevator.room",
            EntryPoint = "AtCeresElevator",
            SavedFirst = false,
        }.Serialize());
}
