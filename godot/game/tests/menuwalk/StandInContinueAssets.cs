using Engine.Tests.Content;
using Rebirth.Values;

namespace Game.Tests.MenuWalk;

/// <summary>
/// The assets the screens a game is continued from read, the game over screen and the map of where a game was saved,
/// written by the check itself in place of those extracted from the cartridge, over those of
/// <see cref="StandInMenuAssets"/>: their words, blank and solid pictures, and data with what each screen needs to be
/// shown and nothing of the cartridge's. With these the real screens run with no ROM.
/// </summary>
public static class StandInContinueAssets
{
    /// <summary>The cartridge's words these screens show, which a ROM would give.</summary>
    public static readonly IReadOnlyDictionary<string, string> Words = new Dictionary<string, string>
    {
        ["game_over_yes"] = "YES", ["game_over_n_o"] = "NO",
        ["save_map_crateria"] = "CRATERIA", ["save_map_brinstar"] = "BRINSTAR",
        ["file_select_energy"] = "ENERGY", ["file_select_no_data"] = "EMPTY",
    };

    /// <summary>The place the game over screen's cursor stands beside yes, and beside no.</summary>
    public static readonly (int X, int Y) CursorYes = (80, 120), CursorNo = (80, 144);

    /// <summary>The save station the map marks, by the entry point a game saved there resumes at, and its room.</summary>
    public const string Station = "AtCrateriaSave", StationRoom = "res://game/rooms/crateria/crateria_save.tscn";

    /// <summary>The area the station lies in, as its room's scene gives it.</summary>
    public const string StationArea = "crateria";

    /// <summary>The cells of its area's map a game saved at <see cref="Station"/> has explored: more than the map's frame shows, so it can be moved every way.</summary>
    public static IReadOnlyList<(string Area, int Column, int Row)> Explored =>
        [.. from column in Enumerable.Range(0, 64) from row in Enumerable.Range(0, 32) select (StationArea, column, row)];

    /// <summary>The size of a cell of the maps, in pixels.</summary>
    private const int Cell = 8;

    private const string Sound = "samus_menu_move";

    /// <summary>A lettering of the figures and the colon, which a saved game's energy and time are written in.</summary>
    private const string FiguresLettering = "menus/figures.json", Figures = "0123456789:";

    /// <summary>Writes the assets into <paramref name="assets"/>.</summary>
    public static TempAssets Write(TempAssets assets)
    {
        StandInMenuAssets.Write(assets);
        var words = new Dictionary<string, string>(Rebirth.Shared.OwnWords.English);
        foreach ((string name, string written) in Words)
            words[name] = written;
        assets.With("languages/english.json", System.Text.Json.JsonSerializer.Serialize(words));
        // The game over screen loads the title's set of music, whose theme the sets name.
        assets.With("audio/music_sets.json", new MusicSetsData { Themes = new() { ["title_sequence"] = "" } }.Serialize());
        assets.With("menus/game_over.json", GameOver().Serialize());
        assets.With(Game.Menus.SaveMapMode.DataFile, SaveMap().Serialize());
        assets.With("menus/file_select.json", FileSelect().Serialize());
        assets.WithBytes("menus/figures.png", Picture(8 * Figures.Length, 8));
        assets.With(FiguresLettering, new PixelFontData { Cell = new CellSizeData { Width = 8, Height = 8 }, Characters = Figures, Picture = "menus/figures.png" }.Serialize());
        assets.With("menus/haze.json", new OverlayLookData().Serialize());
        // The title, which no leaves for: shown, and nothing more.
        assets.With("menus/title.json", new TitleData
        {
            Backdrop = "#000000",
            Floor = StandInMenuAssets.Blank,
            Baby = new TitleBabyData { Timeline = Still() },
            Haze = new TitleHazeData { Look = "menus/haze.json", Floors = [new HazeFloorData { Right = 64, Y = 128 }] },
            Opening = new TitleOpeningData
            {
                Logo = new TitleFadingData { Picture = StandInMenuAssets.Blank, Fade = new ColourStepsData { Steps = [new ColourStepData { Updates = 1 }] } },
                Copyright = new TitleFadingData { Picture = StandInMenuAssets.Blank, Fade = new ColourStepsData { Steps = [new ColourStepData { Updates = 1 }] } },
            },
        }.Serialize());
        foreach (string area in Areas)
            assets.With($"{AreaFolder}/{area}.json", new AreaData { Name = area, Sheet = StandInMenuAssets.Blank, FillSheet = StandInMenuAssets.Blank, TileSize = Cell }.Serialize());
        return assets;
    }

    private const string AreaFolder = "menus/save_map/areas";

    private static readonly string[] Areas = [StationArea, "brinstar"];

    private static GameOverData GameOver() => new()
    {
        Music = "",
        Backdrop = "#000000",
        Page = new WordedPictureData
        {
            Picture = StandInMenuAssets.Blank,
            Words =
            [
                new PlacedWordsData { Words = "game_over_yes", Lettering = StandInMenuAssets.Lettering, X = CursorYes.X + 16, Y = CursorYes.Y },
                new PlacedWordsData { Words = "game_over_n_o", Lettering = StandInMenuAssets.Lettering, X = CursorNo.X + 16, Y = CursorNo.Y },
            ],
        },
        MoveSound = Sound,
        EntryBlackUpdates = 2,
        FadeLevels = 15,
        AnswerHoldUpdates = 4,
        Places = new()
        {
            ["baby"] = new PlaceData { X = 128, Y = 64 },
            ["cursor_yes"] = new PlaceData { X = CursorYes.X, Y = CursorYes.Y },
            ["cursor_no"] = new PlaceData { X = CursorNo.X, Y = CursorNo.Y },
        },
        Timelines = new() { ["baby"] = Still(), ["egg"] = Still(), ["cursor"] = Still() },
    };

    private static SaveMapData SaveMap() => new()
    {
        FadeLevels = 15,
        Entry = new SaveMapEntryData { BlackUpdates = 4, Left = 120, Right = 136, Top = 96, Speed = 8 },
        World = new SaveMapWorldData
        {
            Title = new PlacedPictureData { Picture = StandInMenuAssets.Blank },
            Order = [.. Areas],
            Areas = Areas.ToDictionary(area => area, area => new SaveMapAreaData
            {
                Backdrop = "#000000",
                Foreground = StandInMenuAssets.Blank,
                Glow = StandInMenuAssets.Blank,
                Label = new SaveMapLabelData
                {
                    X = 64, Y = 64, Lit = StandInMenuAssets.Blank, Dim = StandInMenuAssets.Blank,
                    LitWords = [new PlacedWordsData { Words = $"save_map_{area}", Lettering = StandInMenuAssets.Lettering }],
                    DimWords = [new PlacedWordsData { Words = $"save_map_{area}", Lettering = StandInMenuAssets.Lettering }],
                },
                LabelAt = new PlaceData { X = 96, Y = 64 },
                // The window opens 8 pixels an update each way, in 65536ths of a pixel.
                Reveal = new SaveMapRevealData { Updates = 16, Left = -8 << 16, Right = 8 << 16, Top = -8 << 16, Bottom = 8 << 16 },
            }),
        },
        Room = new SaveMapRoomData
        {
            Backdrop = "#000000",
            Frames = Areas.ToDictionary(area => area, _ => new PlacedPictureData { Picture = StandInMenuAssets.Blank }),
            Map = new ScrollingMapData
            {
                Cell = Cell, ScreenWidth = 256, ScreenHeight = 224,
                Opening = new OpeningData { X = 8, Y = 16, Width = 240, Height = 176 },
                CentreLine = 112, LeftEdge = 16, RightEdge = 240, TopEdge = 24, BottomEdge = 184,
                CentreColumn = 128, HereLeftmost = 32, HereRightmost = 224, HereTop = 32,
                Unrevealed = new EdgesData { Right = 31, Bottom = 27 },
                ScrollTopSpeed = 4, ScrollSpeedEvery = 2,
            },
            AreaFolder = AreaFolder,
            Highlight = new MapHighlightData { FirstUpdates = 4, Updates = [4, 4] },
            Arrows = Game.ScrollingMap.Ways.ToDictionary(way => way.Name, _ => new PlacedPicturesData { Pictures = [StandInMenuAssets.Solid, StandInMenuAssets.Blank] }),
            Marker = new SaveMapMarkerData
            {
                Backing = new PlacedPictureData { Picture = StandInMenuAssets.Solid, X = -4, Y = -4 },
                Pulse = new TimelineData
                {
                    Steps =
                    [
                        new TimelineStepData { Picture = StandInMenuAssets.Solid, Updates = 8 },
                        new TimelineStepData { Picture = StandInMenuAssets.Blank, Updates = 8, Cues = ["completed"] },
                    ],
                    LoopsTo = 0,
                },
            },
        },
        Return = new SaveMapReturnData { SetupUpdates = 2, Inset = 8, FewerUpdates = 2 },
        Load = new SaveMapLoadData { PreludeUpdates = 2, BlackUpdates = 2 },
        Stations = new() { [Station] = new SaveStationData { X = 160, Y = 96, Anchor = new PlaceData { X = 160, Y = 96 } } },
        Sounds = new SaveMapSoundsData { Confirm = Sound, Expand = Sound, Return = Sound, Scroll = Sound, Highlight = Sound },
    };

    /// <summary>The choice of saved game, which back on the map leaves for: shown, and nothing more.</summary>
    private static FileSelectData FileSelect()
    {
        WordedPictureData page = new() { Picture = StandInMenuAssets.Blank };
        FileSlotData Slot(int row) => new()
        {
            Energy = new PlaceData { X = 64, Y = row }, Health = new PlaceData { X = 128, Y = row }, NoData = new PlaceData { X = 64, Y = row },
            Time = new PlaceData { X = 160, Y = row }, Cursor = new PlaceData { X = 16, Y = row }, Helmet = new PlaceData { X = 32, Y = row },
        };
        PlacedWordsData Field(string words) => new() { Words = words, Lettering = StandInMenuAssets.Lettering };
        return new FileSelectData
        {
            Backdrop = "#000000",
            Background = StandInMenuAssets.Blank,
            BackgroundStarsWidth = 8,
            Pages = new() { ["main_with_data"] = page, ["main_empty"] = page },
            Borders = new() { ["main"] = new PlacedPictureData { Picture = StandInMenuAssets.Blank } },
            Lettering = FiguresLettering,
            FieldWords = new() { ["energy"] = Field("file_select_energy"), ["no_data"] = Field("file_select_no_data"), ["hard"] = Field("file_select_energy") },
            SlotNames = ["file_select_energy", "file_select_energy", "file_select_energy"],
            TankFilled = StandInMenuAssets.Solid,
            TankEmpty = StandInMenuAssets.Blank,
            MainSlots = [Slot(32), Slot(64), Slot(96)],
            DataSlots = [Slot(32), Slot(64), Slot(96)],
            GlyphWidth = 8, ColonColumn = 2, LargestTimePart = 99, EnergyPerTank = 100, TankSize = 8, TanksPerRow = 7,
            EntryBlackUpdates = 2, FadeLevels = 15, FadeUpdatesPerLevel = 1,
            MoveSound = Sound, SelectSound = Sound, ConfirmSound = Sound,
            Timelines = new() { ["helmet_away"] = Still(), ["cursor"] = Still() },
        };
    }

    private static byte[] Picture(int width, int height)
    {
        Godot.Image image = Godot.Image.CreateEmpty(width, height, false, Godot.Image.Format.Rgba8);
        image.Fill(Godot.Colors.White);
        return image.SavePngToBuffer();
    }

    /// <summary>A timeline of one blank picture, shown for good.</summary>
    private static TimelineData Still() => new() { Steps = [new TimelineStepData { Picture = StandInMenuAssets.Blank, Updates = 1 }], LoopsTo = 0 };
}
