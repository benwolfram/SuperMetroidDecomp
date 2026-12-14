using Engine.Tests.Content;
using Engine.World;
using Game.Data;
using Godot;
using Rebirth.Values;

namespace Game.Tests.MenuWalk;

/// <summary>
/// The assets the pause screen reads, written by the check itself in place of those extracted from the cartridge, over
/// those the options menu reads (<see cref="StandInMenuAssets"/>): a room of one screen on the map of Crateria, the map
/// of one cell, blank and solid pictures, and the pause screen's data with every line of the equipment page and every
/// button of the bar written in words, so that a check reads them as the player does.
/// </summary>
public static class StandInPauseAssets
{
    /// <summary>Where play is begun: the stand-in room, built by the game (<see cref="PauseGame"/>) rather than loaded.</summary>
    public const string RoomScene = "pause_walk:room";

    /// <summary>The place in the room Samus arrives at.</summary>
    public const string Start = "Start";

    /// <summary>The area the room is in, whose map the map page shows.</summary>
    public const string Area = "crateria";

    private const string Layout = "pause_walk/room.json", AreaFolder = "pause_walk/maps";

    /// <summary>The lettering every word of the screen is written in: capitals, figures, the hyphen and the full stop.</summary>
    private const string Letters = "pause_walk/letters.json";

    private const string Characters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-.";

    private const string Bar = "pause_walk/bar.png", ButtonPicture = "pause_walk/button.png";

    /// <summary>What the words of a line of the equipment page are named by: this, then the line's name and how it is set.</summary>
    public const string LinePrefix = "walk_line_";

    /// <summary>The words of the buttons of the bar, by the page each turns to.</summary>
    public const string MapButton = "walk_bar_map", EquipmentButton = "walk_bar_samus", ExitButton = "walk_bar_exit";

    /// <summary>The words of the lines of her reserves: the one that says how they refill, and the pouring line.</summary>
    public const string ReserveAuto = "reserve_auto", ReserveManual = "reserve_manual", ReserveTransfer = "reserve_transfer";

    /// <summary>The equipment page's columns, each its equipment from top to bottom, as the cartridge's page lays them.</summary>
    public static readonly (string Group, string Side, int X, string[] Equipment)[] Columns =
    [
        ("beams", "left", 16, [Equipment.ChargeBeam, Equipment.IceBeam, Equipment.WaveBeam, Equipment.Spazer, Equipment.PlasmaBeam]),
        ("suits", "right", 160, [Equipment.VariaSuit, Equipment.GravitySuit]),
        ("boots", "right", 160,
            [Equipment.MorphBall, Equipment.Bombs, Equipment.SpringBall, Equipment.ScrewAttack, Equipment.HiJumpBoots, Equipment.SpaceJump, Equipment.SpeedBooster]),
    ];

    /// <summary>The words a line of the equipment page shows for <paramref name="line"/> set as <paramref name="set"/> ("on", "off").</summary>
    public static string Words(string line, string set) => $"{line} {set}".Replace('_', ' ').ToUpperInvariant();

    /// <summary>The words the line of how her reserves refill shows: <see cref="ReserveAuto"/> or <see cref="ReserveManual"/>.</summary>
    public static string Words(string reserve) => reserve.Replace('_', ' ').ToUpperInvariant();

    /// <summary>Writes the assets into <paramref name="assets"/>, over those of the options menu.</summary>
    public static TempAssets Write(TempAssets assets)
    {
        ArgumentNullException.ThrowIfNull(assets);
        StandInMenuAssets.Write(assets);
        var words = new Dictionary<string, string>(Rebirth.Shared.OwnWords.English, StringComparer.Ordinal)
        {
            [MapButton] = "MAP", [EquipmentButton] = "SAMUS", [ExitButton] = "EXIT", ["walk_equipment"] = "EQUIPMENT",
        };
        foreach (string reserve in new[] { ReserveAuto, ReserveManual })
            words[LinePrefix + reserve] = Words(reserve);
        words[LinePrefix + ReserveTransfer] = "POUR RESERVES";
        foreach (string equipment in Columns.SelectMany(column => column.Equipment))
        {
            words[$"{LinePrefix}{equipment}_on"] = Words(equipment, "on");
            words[$"{LinePrefix}{equipment}_off"] = Words(equipment, "off");
        }

        words.TryAdd("pause_config", "CONFIG");
        assets.With("languages/english.json", System.Text.Json.JsonSerializer.Serialize(words));
        assets.WithBytes("pause_walk/letters.png", Picture(8 * Characters.Length, 8, Colors.White));
        assets.With(Letters, new PixelFontData { Cell = new CellSizeData { Width = 8, Height = 8 }, Characters = Characters, Picture = "pause_walk/letters.png" }.Serialize());
        assets.WithBytes(Bar, Picture(256, 32, Colors.DimGray));
        assets.WithBytes(ButtonPicture, Picture(48, 16, Colors.Gray));
        assets.With(Layout, RoomLayout());
        assets.With("rooms/scroll_layouts.json", new ScrollLayoutsData().Serialize());
        assets.With($"{AreaFolder}/{Area}.json", new AreaData
        {
            Name = Area, Sheet = StandInMenuAssets.Solid, FillSheet = StandInMenuAssets.Solid, TileSize = 8,
            Tiles = new() { ["room"] = new TilePlaceData { Column = 0, Row = 0 } },
            Cells = [new AreaCellData { Column = 0, Row = 0, Shows = "room" }],
        }.Serialize());
        assets.With("pause/pause.json", Pause().Serialize());
        return assets;
    }

    /// <summary>The room play is begun in: one screen, open, with a floor, on the map of <see cref="Area"/>.</summary>
    public static Room Room()
    {
        var room = new Room
        {
            Name = "PauseWalkRoom", SceneFilePath = RoomScene, Area = Area, MapCell = Vector2I.Zero,
            Versions = [new RoomVersion { LayoutFile = Layout, KeepsMusic = true }],
        };
        room.AddChild(new Terrain { Name = "Terrain", LayoutFile = Layout });
        room.AddChild(new Marker2D { Name = Start, Position = new Vector2(64, 192) });
        return room;
    }

    private static string RoomLayout()
    {
        IEnumerable<string> rows = Enumerable.Range(0, 16).Select(row => new string(row >= 12 ? '#' : '.', 16));
        return $$"""
            {
              "tile_size": 16,
              "tiles": { ".": { "kind": "empty" }, "#": { "kind": "solid" } },
              "rows": [{{string.Join(", ", rows.Select(row => $"\"{row}\""))}}],
              "backdrop": "000000"
            }
            """;
    }

    private static PlacedWordsData Written(string words, int x = 0, int y = 0) => new() { Words = words, Lettering = Letters, X = x, Y = y };

    private static PlacedPictureData Blank(int x = 0, int y = 0) => new() { Picture = StandInMenuAssets.Blank, X = x, Y = y };

    /// <summary>
    /// The pause screen's data: the bar along the bottom with its three buttons, each named in words; the map's opening
    /// over the whole page above the bar; and the equipment page, every line of it written in words where the selector
    /// stands beside it, her reserves above the beams.
    /// </summary>
    private static PauseData Pause()
    {
        string blank = StandInMenuAssets.Blank, solid = StandInMenuAssets.Solid;
        const string sound = "samus_menu_move";
        PauseButtonData Button(int x, string words) => new() { X = x, Y = 200, Lit = ButtonPicture, Dim = ButtonPicture, LitWords = [Written(words)] };
        var controls = new List<EquipmentControlData>();
        foreach ((string group, string side, int x, string[] equipment) in Columns)
        {
            int top = group == "boots" ? 96 : group == "suits" ? 48 : 96;
            for (int at = 0; at < equipment.Length; at++)
            {
                string name = equipment[at];
                controls.Add(new EquipmentControlData
                {
                    Equipment = name, Side = side, Beam = group == "beams", Group = group, X = x, Y = top + 12 * at,
                    On = solid, Off = blank,
                    OnWords = [Written($"{LinePrefix}{name}_on")], OffWords = [Written($"{LinePrefix}{name}_off")],
                    Selector = new PlaceData { X = x, Y = top + 12 * at },
                });
            }
        }

        List<PlacedPictureData> look = [new PlacedPictureData { Picture = solid, X = -8, Y = 0 }, new PlacedPictureData { Picture = solid, X = -8, Y = 0 }];
        return new PauseData
        {
            Backdrop = "#000000",
            Backdrops = new() { [Area] = Blank() },
            Frame = [new PlacedPictureData { Picture = Bar, X = 0, Y = 192 }],
            Buttons = new()
            {
                ["map"] = Button(16, MapButton), ["exit"] = Button(104, ExitButton), ["samus"] = Button(192, EquipmentButton),
            },
            OptionsPage = StandInMenuAssets.PausePage,
            Fade = new PauseFadeData { Levels = 15, Wait = 1, PageOutWait = 1 },
            HeldRepeatDelay = 2,
            Map = new PauseMapData
            {
                Cell = 8, ScreenWidth = 256, ScreenHeight = 224,
                Opening = new OpeningData { X = 0, Y = 16, Width = 256, Height = 176 },
                CentreLine = 96, LeftEdge = 0, RightEdge = 256, TopEdge = 16, BottomEdge = 192,
                CentreColumn = 128, RowMiddleAboveCentre = 4, HereLeftmost = 16, HereRightmost = 240, HereTop = 24, LowestMapTop = 16,
                ScrollTopSpeed = 4, ScrollSpeedEvery = 4,
                Highlight = new MapHighlightData { FirstUpdates = 8, Updates = [8, 8] },
                Arrows = new()
                {
                    ["left"] = Arrow(0, 96), ["right"] = Arrow(248, 96), ["up"] = Arrow(124, 16), ["down"] = Arrow(124, 184),
                },
                Indicator = new TimelineData { Steps = [new TimelineStepData { Picture = solid, Updates = 1 }], LoopsTo = 0 },
            },
            AreaFolder = AreaFolder,
            SwitchedAreas = [Area],
            Sounds = new PauseSoundsData
            {
                Move = sound, Scroll = sound, Switch = sound, Mode = sound, Page = sound, Leave = sound, Highlight = sound, Pour = sound, PourEvery = 8,
            },
            Equipment = new PauseEquipmentData
            {
                Base = new PlacedPictureData { Picture = blank, Words = [Written("walk_equipment", 96, 24)] },
                Hyper = Blank(),
                HyperSide = "left",
                BeamsRightEnters = Equipment.VariaSuit,
                Controls = controls,
                Selector = new EquipmentSelectorData
                {
                    FirstUpdates = 4, Updates = [4, 4],
                    Looks = new() { ["reserves"] = look, ["beams"] = look, ["suits"] = look, ["boots"] = look },
                },
                Wireframes = new() { ["plain"] = Blank(), ["hi_jump"] = Blank(), ["varia"] = Blank(), ["varia_hi_jump"] = Blank() },
                Reserve = new ReserveData
                {
                    Absent = Blank(16, 48), ArrowNone = Blank(), Arrow = Blank(), ArrowLit = Blank(),
                    Tank = new PlacedPictureData { Picture = blank, X = 16, Y = 72, Words = [Written(LinePrefix + ReserveTransfer)] },
                    ArrowPulse = new ReserveArrowPulseData { Pictures = [blank], UpdatesEach = 4 },
                    PourPerUpdate = 1,
                    Bar = new ReserveBarData
                    {
                        Full = solid, EndCap = solid, Fills = [blank, solid, solid, solid, solid, solid, solid, solid],
                        Places = [.. Enumerable.Range(0, 8).Select(at => new PlaceData { X = 96 + 8 * at, Y = 48 })],
                        EnergyPerTank = 100, EnergyPerStep = 14, FlickerBelowSteps = 2, FlickerUpdates = 4,
                    },
                    Auto = new PlacedPictureData { Picture = blank, X = 16, Y = 48, Words = [Written(LinePrefix + ReserveAuto)] },
                    Manual = new PlacedPictureData { Picture = blank, X = 16, Y = 48, Words = [Written(LinePrefix + ReserveManual)] },
                    Figures = Letters,
                    FigurePlaces = [new PlaceData { X = 96, Y = 60 }, new PlaceData { X = 104, Y = 60 }, new PlaceData { X = 112, Y = 60 }],
                    ModeSelector = new PlaceData { X = 16, Y = 48 },
                    TransferSelector = new PlaceData { X = 16, Y = 72 },
                },
            },
        };
    }

    private static PlacedPicturesData Arrow(int x, int y) => new() { X = x, Y = y, Pictures = [StandInMenuAssets.Blank, StandInMenuAssets.Blank] };

    private static byte[] Picture(int width, int height, Color colour)
    {
        Image image = Image.CreateEmpty(width, height, false, Image.Format.Rgba8);
        image.Fill(colour);
        return image.SavePngToBuffer();
    }
}
