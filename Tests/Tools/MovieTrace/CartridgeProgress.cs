using System.Globalization;
using System.Text;
using System.Text.Json.Nodes;

namespace MovieTrace;

/// <summary>
/// Writes Game/game/saves/CartridgeProgress.Generated.cs: what each of the cartridge's bits of progress is in the Godot
/// game, and where each of its numbered places to begin play lies.
/// </summary>
/// <remarks>
/// The cartridge keeps progress as bits: an item collected and a door opened by the number room data gives it, a story
/// event by its number, a boss beaten by its area and kind; and it keeps where a game was saved as an area and a number.
/// The Godot game keeps progress as named facts and a saved game's place as a room and an entry point. The numbers are the
/// old tables', kept in Tests/Tools/MovieTrace/cartridge-tables.json; the names are made as <see cref="Names"/> makes them,
/// and each is checked to be a name the game's rooms or code use. The game reads it to take a cartridge's saved game up
/// (CartridgeSave): IMPORT on the save screen (#4944), and the movie tests' oracle.
/// </remarks>
internal static class CartridgeProgress
{
    /// <summary>The cartridge's areas in the order of their numbers (AreaNumberCodec.cs), as the old code names them.</summary>
    private static readonly string[] Areas = ["Crateria", "Brinstar", "Norfair", "WreckedShip", "Maridia", "Tourian", "Ceres"];

    /// <summary>The cartridge's bits for the bosses of an area (ProgressionTableCodec.cs, DefeatedBosses.cs).</summary>
    private static readonly Dictionary<int, string> BossBits = new() { [1] = "AreaBoss", [2] = "AreaMiniBoss", [4] = "AreaTorizo" };

    /// <summary>The story events the game records under a name the table of renames (<see cref="Names.EventNames"/>) does not give.</summary>
    private static readonly Dictionary<string, string> EventFacts = new(StringComparer.Ordinal)
    {
        ["LowerNorfairChozoLoweredAcid"] = Names.ChozoAcidLowered,
        ["OutranSpeedBoosterLavaquake"] = "outran_lava_quake",
    };

    /// <summary>Everything the game's scenes and code say, to check a made name against.</summary>
    private static string UsedNames()
    {
        string[] endings = [".tscn", ".cs", ".tres", ".room"];
        return string.Join("\n", Directory.EnumerateFiles(Paths.Game, "*", SearchOption.AllDirectories)
            .Where(path => !Path.GetDirectoryName(path)!.Contains($"{Path.DirectorySeparatorChar}tests", StringComparison.Ordinal))
            .Where(path => endings.Any(ending => path.EndsWith(ending, StringComparison.Ordinal)))
            .Select(path => File.ReadAllText(path, Encoding.UTF8).TrimStart('\uFEFF')));
    }

    public static int Run()
    {
        string used = UsedNames();
        var unused = new List<string>();
        string Fact(string name)
        {
            if (!used.Contains($"\"{name}\"", StringComparison.Ordinal))
                unused.Add(name);
            return name;
        }

        JsonNode tables = JsonNode.Parse(File.ReadAllText(Paths.Tables))!;
        SortedDictionary<int, string> doors = new(tables["doors"]!.AsObject().ToDictionary(door => int.Parse(door.Key, CultureInfo.InvariantCulture), door => Names.Snake(door.Value!.ToString())));
        // A door the game remembers opened has a barrier remembered by its name. One it does not (a grey door the game holds
        // shut by what is true in the room each time) has no fact: its bit cannot be carried into the game.
        List<int> notKept = [.. doors.Where(door => !used.Contains($"\"{door.Value}\"", StringComparison.Ordinal)).Select(door => door.Key)];
        SortedDictionary<int, string> items = new(tables["items"]!.AsObject().ToDictionary(item => int.Parse(item.Key, CultureInfo.InvariantCulture), item => Fact(Names.Snake(item.Value!.ToString()))));
        if (doors.Count == 0 || items.Count == 0)
            throw new InvalidDataException("the old table of numbered doors and items lists nothing this can read");

        var events = new SortedDictionary<int, string>();
        JsonArray eventNames = tables["events"]!.AsArray();
        for (int number = 0; number < eventNames.Count; number++)
        {
            if (eventNames[number]?.ToString() is { } name)
                events[number] = Fact(EventFacts.GetValueOrDefault(name) ?? Names.EventNames.GetValueOrDefault(name) ?? Names.Snake(name));
        }

        var bosses = new SortedDictionary<(int Area, int Bit), string>();
        foreach (((string area, string kind), string boss) in Names.AreaBosses)
        {
            int bit = BossBits.First(named => named.Value == kind).Key;
            bosses[(Array.IndexOf(Areas, area), bit)] = Fact(boss + "_defeated");
        }

        Dictionary<string, Room> rooms = Legacy.Rooms();
        Dictionary<string, Door> allDoors = Legacy.Doors();
        JsonObject stationNumbers = tables["stations"]!.AsObject();
        var stations = new SortedDictionary<(int Area, int Number), (string Scene, string Entry)>();
        foreach ((string station, (string door, _, _)) in Legacy.LoadStations())
        {
            Room room = rooms[allDoors[door].ToRoom];
            string scene = Names.RoomFile(room);
            string entry = "At" + station;
            JsonNode things = JsonNode.Parse(File.ReadAllText(Path.Combine(Paths.Game, "world", scene)))!["things"]!;
            bool has = things is JsonObject named ? named.ContainsKey(entry) : things.AsArray().Any(thing => thing?.ToString() == entry);
            if (!has)
                throw new InvalidDataException($"the room {scene} has no entry point {entry}");
            (int, int) key = (Array.IndexOf(Areas, room.Area), int.Parse(stationNumbers[station]!.ToString(), CultureInfo.InvariantCulture));
            if (!stations.TryAdd(key, (scene, entry)))
                throw new InvalidDataException($"two places to begin play share the area and number {key}");
        }

        List<string> lines =
        [
            "// Written by dotnet run --project Tests/Tools/MovieTrace -- cartridge-progress from the old tables of numbered progress. Do not edit: run the tool again.",
            "#nullable enable",
            "using System.Collections.Generic;",
            "",
            "namespace Game.Saves;",
            "",
            "/// <summary>",
            "/// What each of the cartridge's bits of progress is in the game, by the fact the game records for it, and where each",
            "/// of the cartridge's numbered places to begin play lies: what a cartridge's saved game is taken up by (CartridgeSave).",
            "/// </summary>",
            "public static class CartridgeProgress",
            "{",
            "    /// <summary>The fact of each door opened, by the number room data gives the door.</summary>",
            "    public static IReadOnlyDictionary<int, string> Doors { get; } = new Dictionary<int, string>",
            "    {",
            .. doors.Select(door => $"        [{door.Key}] = \"{door.Value}\","),
            "    };",
            "",
            "    /// <summary>",
            "    /// The doors the game keeps no fact for: grey doors it holds shut by what is true of the room each time it is",
            "    /// entered, where the cartridge also keeps a bit once one has opened. Such a bit cannot be carried into the game.",
            "    /// </summary>",
            "    public static IReadOnlySet<int> DoorsNotKept { get; } = new HashSet<int> { " + string.Join(", ", notKept) + " };",
            "",
            "    /// <summary>The fact of each item collected, by the number room data gives the place it lies.</summary>",
            "    public static IReadOnlyDictionary<int, string> Items { get; } = new Dictionary<int, string>",
            "    {",
            .. items.Select(item => $"        [{item.Key}] = \"{item.Value}\","),
            "    };",
            "",
            "    /// <summary>The fact of each story event, by the event's number.</summary>",
            "    public static IReadOnlyDictionary<int, string> Events { get; } = new Dictionary<int, string>",
            "    {",
            .. events.Select(storyEvent => $"        [{storyEvent.Key}] = \"{storyEvent.Value}\","),
            "    };",
            "",
            "    /// <summary>The fact of each boss beaten, by the number of its area and its bit of the area's byte.</summary>",
            "    public static IReadOnlyDictionary<(int Area, int Bit), string> Bosses { get; } = new Dictionary<(int Area, int Bit), string>",
            "    {",
            .. bosses.Select(boss => $"        [({boss.Key.Area}, {boss.Key.Bit})] = \"{boss.Value}\","),
            "    };",
            "",
            "    /// <summary>Where play begins from each of the cartridge's numbered places, by the number of its area and its own: the room's scene and the entry point in it.</summary>",
            "    public static IReadOnlyDictionary<(int Area, int Number), (string Room, string EntryPoint)> Stations { get; } =",
            "        new Dictionary<(int Area, int Number), (string Room, string EntryPoint)>",
            "    {",
            .. stations.Select(station => $"        [({station.Key.Area}, {station.Key.Number})] = (\"{station.Value.Scene}\", \"{station.Value.Entry}\"),"),
            "    };",
            "}",
        ];
        File.WriteAllText(Path.Combine(Paths.Game, "saves", "CartridgeProgress.Generated.cs"), string.Join("\n", lines) + "\n", new UTF8Encoding(false));
        Console.WriteLine($"{doors.Count} doors ({notKept.Count} the game keeps no fact for), {items.Count} items, {events.Count} events, {bosses.Count} bosses, {stations.Count} places to begin written");
        if (unused.Count > 0)
        {
            Console.WriteLine($"{unused.Count} names the game's scenes and code never say: " + string.Join(" ", unused));
            return 1;
        }
        return 0;
    }
}
