using Engine.Core;
using Engine.Tests.Content;
using Game.Data;
using Godot;
using Rebirth.Values;

namespace Game.Tests.MenuWalk;

/// <summary>
/// What the pause screen reads besides <see cref="StandInPauseAssets"/> for a check to walk its map of every area and her
/// reserves: written over those, by the check itself, with no ROM. Every area the map page switches between has a map,
/// drawn from a picture of its own colour, and a backdrop whose words name it; the tanks of her reserves' bar are drawn
/// in a colour for full, part full and empty; and the hyper beam's picture is written in words.
/// </summary>
public static class StandInPauseMaps
{
    /// <summary>The areas the map page switches between, in order, as the game's own data has them: Zebes's, not Ceres.</summary>
    public static readonly string[] Switched = [Areas.Crateria, Areas.Brinstar, Areas.Norfair, Areas.WreckedShip, Areas.Maridia, Areas.Tourian];

    /// <summary>
    /// The cells of each area's map, by its name. Brinstar's are its four corners and its middle, a map wider and taller than the page's
    /// opening, which the directions move each way; Tourian's map has none.
    /// </summary>
    public static readonly Dictionary<string, Vector2I[]> Cells = new(StringComparer.Ordinal)
    {
        [Areas.Crateria] = [new Vector2I(0, 0)],
        [Areas.Brinstar] = [new Vector2I(0, 0), new Vector2I(40, 0), new Vector2I(20, 15), new Vector2I(0, 30), new Vector2I(40, 30)],
        [Areas.Norfair] = [new Vector2I(1, 1)],
        [Areas.WreckedShip] = [new Vector2I(2, 2)],
        [Areas.Maridia] = [new Vector2I(3, 3)],
        [Areas.Tourian] = [],
    };

    /// <summary>What the words of each area's backdrop are named by: this, then the area's name.</summary>
    public const string NamePrefix = "walk_area_";

    /// <summary>The words of the hyper beam's picture, which stands in the place of the beams.</summary>
    public const string HyperWords = "walk_hyper";

    /// <summary>The colours a tank of her reserves' bar is drawn in: full, part full, empty, and the cap after the last.</summary>
    public static readonly Color Full = Colors.Green, Part = Colors.Yellow, Empty = Colors.Red, Cap = Colors.Blue;

    /// <summary>The words that name <paramref name="area"/> on its backdrop.</summary>
    public static string NameOf(string area) => area.Replace('_', ' ').ToUpperInvariant();

    /// <summary>The picture each area's map is drawn from, by its name.</summary>
    public static string SheetOf(string area) => $"pause_walk/maps/{area}_sheet.png";

    /// <summary>The colour of the picture <paramref name="area"/>'s map is drawn from: one of its own.</summary>
    public static Color ColourOf(string area) => Color.Color8(10, (byte)(10 + 40 * Array.IndexOf(Switched, area)), 200);

    /// <summary>Writes these assets over <see cref="StandInPauseAssets"/>' in <paramref name="assets"/>.</summary>
    public static void Write(TempAssets assets)
    {
        ArgumentNullException.ThrowIfNull(assets);
        var data = new PauseData();
        data.Deserialize(File.ReadAllText(Path.Combine(assets.Folder, "pause/pause.json")));
        string lettering = data.Equipment.Base.Words[0].Lettering;
        var words = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(Path.Combine(assets.Folder, "languages/english.json")))
            ?? throw new InvalidOperationException("The stand-in words are none.");

        foreach (string area in Switched)
        {
            assets.WithBytes(SheetOf(area), Picture(8, 8, ColourOf(area)));
            assets.With($"{data.AreaFolder}/{area}.json", new AreaData
            {
                Name = area, Sheet = SheetOf(area), FillSheet = StandInMenuAssets.Solid, TileSize = 8,
                Tiles = new() { ["room"] = new TilePlaceData { Column = 0, Row = 0 } },
                Cells = [.. Cells[area].Select(cell => new AreaCellData { Column = cell.X, Row = cell.Y, Shows = "room" })],
            }.Serialize());
            words[NamePrefix + area] = NameOf(area);
            data.Backdrops[area] = new PlacedPictureData
            {
                Picture = StandInMenuAssets.Blank, Words = [new PlacedWordsData { Words = NamePrefix + area, Lettering = lettering, X = 96, Y = 4 }],
            };
        }

        data.SwitchedAreas = [.. Switched];

        words[HyperWords] = "HYPER BEAM";
        data.Equipment.Hyper = new PlacedPictureData
        {
            Picture = StandInMenuAssets.Blank, Words = [new PlacedWordsData { Words = HyperWords, Lettering = lettering, X = 16, Y = 96 }],
        };

        const string full = "pause_walk/tank_full.png", part = "pause_walk/tank_part.png", empty = "pause_walk/tank_empty.png", cap = "pause_walk/tank_cap.png";
        assets.WithBytes(full, Picture(8, 8, Full));
        assets.WithBytes(part, Picture(8, 8, Part));
        assets.WithBytes(empty, Picture(8, 8, Empty));
        assets.WithBytes(cap, Picture(8, 8, Cap));
        ReserveBarData bar = data.Equipment.Reserve.Bar;
        (bar.Full, bar.EndCap, bar.Fills) = (full, cap, [empty, .. Enumerable.Repeat(part, bar.Fills.Count - 1)]);

        assets.With("languages/english.json", System.Text.Json.JsonSerializer.Serialize(words));
        assets.With("pause/pause.json", data.Serialize());
    }

    /// <summary>Has Samus explored a place of Brinstar's map at each of its cells, of Wrecked Ship's, and of Tourian's, whose map has no cells; nothing of Norfair's or Maridia's.</summary>
    public static void Explores(Progress progress)
    {
        ArgumentNullException.ThrowIfNull(progress);
        foreach (string area in new[] { Areas.Brinstar, Areas.WreckedShip })
        {
            foreach (Vector2I cell in Cells[area])
                progress.MarkExplored(area, cell.X, cell.Y);
        }

        progress.MarkExplored(Areas.Tourian, 0, 0);
    }

    /// <summary>The areas Samus has explored and whose maps have cells, in the order the map page switches between them.</summary>
    public static readonly string[] Explored = [Areas.Crateria, Areas.Brinstar, Areas.WreckedShip];

    private static byte[] Picture(int width, int height, Color colour)
    {
        Image image = Image.CreateEmpty(width, height, false, Image.Format.Rgba8);
        image.Fill(colour);
        return image.SavePngToBuffer();
    }
}
