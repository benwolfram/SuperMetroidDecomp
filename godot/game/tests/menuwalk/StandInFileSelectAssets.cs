using Engine.Tests.Content;
using Rebirth.Values;

namespace Game.Tests.MenuWalk;

/// <summary>
/// The assets the choice of saved game reads, laid over those of <see cref="StandInMenuAssets"/>, which the pages of
/// difficulties and of the randomizer read, written by the check itself in place of those extracted from the cartridge.
/// Each of its pages says in words which it is, as the cartridge's say in theirs, and the words of each row, saved game
/// or answer stand on the line the cursor stands beside it on, so that the row the cursor is on is read from what is
/// drawn. Its words are its own, in place of the cartridge's: the cartridge's are read from the ROM.
/// </summary>
public static class StandInFileSelectAssets
{
    /// <summary>The words of the stand-in pages, by name, in English.</summary>
    public static readonly IReadOnlyDictionary<string, string> Words = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["stand_in_samus_data"] = "SAMUS DATA",
        ["stand_in_samus_a"] = "SAMUS A",
        ["stand_in_samus_b"] = "SAMUS B",
        ["stand_in_samus_c"] = "SAMUS C",
        ["stand_in_letter_a"] = "A",
        ["stand_in_letter_b"] = "B",
        ["stand_in_letter_c"] = "C",
        ["stand_in_data_copy"] = "DATA COPY",
        ["stand_in_data_clear"] = "DATA CLEAR",
        ["stand_in_copy_which"] = "COPY WHICH DATA",
        ["stand_in_copy_to_where"] = "COPY {source} TO WHERE",
        ["stand_in_copy_whether"] = "COPY {source} TO {destination}",
        ["stand_in_copied"] = "COPIED {source} TO {destination}",
        ["stand_in_clear_which"] = "CLEAR WHICH DATA",
        ["stand_in_clear_whether"] = "CLEAR {source}",
        ["stand_in_cleared"] = "CLEARED {source}",
        ["stand_in_yes"] = "YES",
        ["stand_in_no"] = "NO",
        ["stand_in_energy"] = "ENERGY",
        ["stand_in_no_data"] = "NO DATA",
        ["stand_in_hard"] = "HARD",
        ["stand_in_option_mode"] = "OPTION MODE",
        ["stand_in_start_game"] = "START GAME",
        ["stand_in_english_text"] = "ENGLISH TEXT",
        ["stand_in_japanese_text"] = "JAPANESE TEXT",
        ["stand_in_controller_settings"] = "CONTROLLER SETTING MODE",
        ["stand_in_special_settings"] = "SPECIAL SETTING MODE",
        ["stand_in_icon_cancel"] = "ICON CANCEL",
        ["stand_in_moonwalk"] = "MOONWALK",
        ["stand_in_end"] = "END",
        ["stand_in_reset"] = "RESET TO DEFAULT",
    }.Concat(Game.Data.Actions.Play.Select(action => KeyValuePair.Create("stand_in_action_" + action.Name, action.Name.ToUpperInvariant().Replace('_', ' '))))
        .ToDictionary(StringComparer.Ordinal);

    /// <summary>The lines down the screen the rows stand on: the heading's, each saved game's, then copying's, clearing's and leaving's, and yes and no.</summary>
    public const int HeadingY = 16, CopyY = 120, ClearY = 136, ExitY = 152, YesY = 120, NoY = 136;

    /// <summary>The line each saved game's row stands on.</summary>
    public static readonly int[] SlotY = [40, 56, 72];

    /// <summary>Where across the rows' words stand, and where a saved game's fields do.</summary>
    private const int WordsX = 32, FieldX = 112, HealthX = 176, TimeX = 200;

    /// <summary>The lettering of the stand-in pages: capitals, figures and the stops a time and the words need.</summary>
    private const string Lettering = "menus/file_select/lettering.json", Characters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-.:";

    /// <summary>The rows of the cartridge's options: of its first page, of its page of special settings, and of its page of buttons, below its actions'.</summary>
    public static readonly string[] PrimaryRows = ["start_game", "english_text", "japanese_text", "controller_settings", "special_settings"],
        SpecialRows = ["icon_cancel", "moonwalk"], ButtonsLastRows = ["stand_in_end", "stand_in_reset"];

    /// <summary>
    /// Writes the assets into <paramref name="assets"/>; with <paramref name="randomizer"/>, the settings a mod that gives
    /// the randomizer gives too. The options' data has what the cartridge's options read besides (<see cref="CartridgeOptions"/>).
    /// </summary>
    public static TempAssets Write(TempAssets assets, bool randomizer)
    {
        StandInMenuAssets.Write(assets);
        var options = new OptionsMenuData();
        options.Deserialize(System.IO.File.ReadAllText(System.IO.Path.Combine(assets.Folder, Game.Menus.OptionsMenuLook.DataFile)));
        assets.With(Game.Menus.OptionsMenuLook.DataFile, CartridgeOptions(options).Serialize());
        var english = new Dictionary<string, string>(Rebirth.Shared.OwnWords.English, StringComparer.Ordinal);
        foreach ((string name, string words) in Words)
            english[name] = words;
        assets.With("languages/english.json", System.Text.Json.JsonSerializer.Serialize(english));
        assets.WithBytes("menus/file_select/lettering.png", Picture(8 * Characters.Length, 8));
        string lettering = new PixelFontData { Cell = new CellSizeData { Width = 8, Height = 8 }, Characters = Characters, Picture = "menus/file_select/lettering.png" }.Serialize();
        assets.With(Lettering, lettering);
        // The game's own font, which the cartridge's options name a bound button in.
        assets.With("text/font.json", lettering);
        assets.With("menus/file_select.json", Data().Serialize());
        if (randomizer)
            assets.With(Game.Randomizer.RandomizerSettings.File, new Game.Randomizer.RandomizerSettings { Seconds = 1, EscapeTimerMultiplier = 1 }.Serialize());
        return assets;
    }

    /// <summary>
    /// <paramref name="options"/>, with what the cartridge's options read besides: each page a picture with the words of
    /// its heading and its rows, ON or OFF laid on a special setting's row, and the cursor's place beside each row.
    /// </summary>
    private static OptionsMenuData CartridgeOptions(OptionsMenuData options)
    {
        PlacedWordsData Placed(string words, int x, int y) => new() { Words = words, Lettering = Lettering, X = x, Y = y };
        PlaceData At(int x, int y) => new() { X = x, Y = y };
        WordedPictureData Page(string heading, IEnumerable<string> rows) =>
            new() { Picture = StandInMenuAssets.Blank, Words = [Placed(heading, WordsX, HeadingY), .. rows.Select((row, at) => Placed(row, WordsX, RowY(at)))] };
        string[] actions = [.. Game.Data.Actions.Play.Select(action => "stand_in_action_" + action.Name)];
        PlacedPictureData heading = new() { Picture = StandInMenuAssets.Blank };
        options.Headings = new() { ["primary"] = heading, ["controller"] = heading, ["special"] = heading };
        options.Primary = Page("stand_in_option_mode", PrimaryRows.Select(row => "stand_in_" + row));
        options.Languages = new() { ["english"] = [] };
        options.Special = new() { ["english"] = Page("stand_in_special_settings", [.. SpecialRows.Select(row => "stand_in_" + row), "menu_exit"]) };
        options.Toggles = new()
        {
            ["english"] = SpecialRows.Select((row, at) => (row, at)).ToDictionary(
                laid => laid.row, laid => new OptionToggleData { On = [Placed("menu_on", ToggleX, RowY(laid.at))], Off = [Placed("menu_off", ToggleX, RowY(laid.at))] }),
        };
        options.SpecialRows = [.. SpecialRows];
        options.Controller = new() { ["english"] = Page("stand_in_controller_settings", [.. actions, .. ButtonsLastRows]) };
        options.ButtonRows = [.. Enumerable.Range(0, actions.Length + ButtonsLastRows.Length).Select(at => At(8, RowY(at)))];
        options.ButtonNames = [.. Enumerable.Range(0, actions.Length).Select(at => At(ToggleX, RowY(at)))];
        options.Places = new Dictionary<string, PlaceData>(PrimaryRows.Select((row, at) => KeyValuePair.Create("cursor_" + row, At(8, RowY(at)))))
        {
            ["cursor_special_exit"] = At(8, RowY(SpecialRows.Length)),
        };
        foreach ((string row, int at) in SpecialRows.Select((row, at) => (row, at)))
            options.Places["cursor_special_" + row] = At(8, RowY(at));
        options.EntryBlackUpdates = 2;
        return options;
    }

    /// <summary>The line the row <paramref name="at"/> of a page of the cartridge's options stands on.</summary>
    private static int RowY(int at) => SlotY[0] + at * (SlotY[1] - SlotY[0]);

    /// <summary>Where across what a row of the cartridge's options is set to is laid.</summary>
    private const int ToggleX = 160;

    /// <summary>The data of the choice of saved game.</summary>
    private static FileSelectData Data()
    {
        string blank = StandInMenuAssets.Blank;
        TimelineData Still(int? loopsTo) => new() { Steps = [new TimelineStepData { Picture = blank, Updates = 1 }], LoopsTo = loopsTo };
        PlacedWordsData Placed(string words, int x, int y) => new() { Words = words, Lettering = Lettering, X = x, Y = y };
        PlaceData At(int x, int y) => new() { X = x, Y = y };
        FileSlotData Slot(int game, bool main) => new()
        {
            Energy = At(FieldX, SlotY[game]), NoData = At(FieldX, SlotY[game]), Health = At(HealthX, SlotY[game]), Time = At(TimeX, SlotY[game]),
            Cursor = At(8, SlotY[game]), Helmet = main ? At(0, SlotY[game]) : null,
        };

        PlacedWordsData[] slots = [Placed("stand_in_samus_a", WordsX, SlotY[0]), Placed("stand_in_samus_b", WordsX, SlotY[1]), Placed("stand_in_samus_c", WordsX, SlotY[2])];
        PlacedWordsData exit = Placed("menu_exit", WordsX, ExitY);
        PlacedWordsData[] answers = [Placed("stand_in_yes", WordsX, YesY), Placed("stand_in_no", WordsX, NoY)];
        WordedPictureData Page(params PlacedWordsData[] words) => new() { Picture = blank, Words = [.. words] };
        string[] routes = ["1_2", "1_3", "2_1", "2_3", "3_1", "3_2"];
        return new FileSelectData
        {
            Backdrop = "#000000",
            Background = blank,
            Pages = new()
            {
                ["main_with_data"] = Page([Placed("stand_in_samus_data", WordsX, HeadingY), .. slots, Placed("stand_in_data_copy", WordsX, CopyY), Placed("stand_in_data_clear", WordsX, ClearY), exit]),
                ["main_empty"] = Page([Placed("stand_in_samus_data", WordsX, HeadingY), .. slots, exit]),
                ["copy_source"] = Page([Placed("stand_in_copy_which", WordsX, HeadingY), .. slots, exit]),
                ["copy_destination"] = Page([Placed("stand_in_copy_to_where", WordsX, HeadingY), .. slots, exit]),
                ["copy_confirm"] = Page([Placed("stand_in_copy_whether", WordsX, HeadingY), .. answers]),
                ["copy_completed"] = Page(Placed("stand_in_copied", WordsX, HeadingY)),
                ["clear_selection"] = Page([Placed("stand_in_clear_which", WordsX, HeadingY), .. slots, exit]),
                ["clear_confirm"] = Page([Placed("stand_in_clear_whether", WordsX, HeadingY), .. answers]),
                ["clear_completed"] = Page(Placed("stand_in_cleared", WordsX, HeadingY)),
            },
            Borders = new()
            {
                ["main"] = new PlacedPictureData { Picture = blank },
                ["copy"] = new PlacedPictureData { Picture = blank },
                ["clear"] = new PlacedPictureData { Picture = blank },
            },
            Lettering = Lettering,
            FieldWords = new()
            {
                ["energy"] = Placed("stand_in_energy", 0, 0),
                ["no_data"] = Placed("stand_in_no_data", 0, 0),
                ["hard"] = Placed("stand_in_hard", 0, 0),
            },
            SlotNames = ["stand_in_letter_a", "stand_in_letter_b", "stand_in_letter_c"],
            TankFilled = StandInMenuAssets.Solid,
            TankEmpty = blank,
            MainSlots = [Slot(0, main: true), Slot(1, main: true), Slot(2, main: true)],
            DataSlots = [Slot(0, main: false), Slot(1, main: false), Slot(2, main: false)],
            Places = new Dictionary<string, PlaceData>
            {
                ["cursor_copy"] = At(8, CopyY),
                ["cursor_clear"] = At(8, ClearY),
                ["cursor_exit"] = At(8, ExitY),
                ["cursor_data_exit"] = At(8, ExitY),
                ["cursor_yes"] = At(8, YesY),
                ["cursor_no"] = At(8, NoY),
            }.Concat(routes.Select(route => KeyValuePair.Create("arrow_" + route, At(0, 0)))).ToDictionary(),
            Arrows = routes.ToDictionary(route => route, _ => "arrow"),
            GlyphWidth = 8,
            ColonColumn = 2,
            LargestTimePart = 99,
            EnergyPerTank = 100,
            TankSize = 8,
            TankColumn = 0,
            TankRow = -1,
            TanksPerRow = 7,
            EntryBlackUpdates = 4,
            FadeLevels = 4,
            FadeUpdatesPerLevel = 1,
            MoveSound = "samus_menu_move",
            SelectSound = "samus_menu_select",
            ConfirmSound = "samus_menu_select",
            Timelines = new()
            {
                ["cursor"] = Still(0),
                ["helmet_away"] = Still(0),
                ["helmet_turn"] = Still(0),
                ["arrow"] = Still(0),
            },
        };
    }

    private static byte[] Picture(int width, int height)
    {
        Godot.Image image = Godot.Image.CreateEmpty(width, height, false, Godot.Image.Format.Rgba8);
        image.Fill(Godot.Colors.White);
        return image.SavePngToBuffer();
    }
}
