using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;

namespace MovieTrace;

/// <summary>A room of the old code's definitions: its name, its area, its cell on the map and its size in screens.</summary>
internal sealed record Room(string Name, string Area, (int X, int Y) MapCell, (int Across, int Down) Screens);

/// <summary>A door of the old code's definitions, as far as the tools read one: the room it leads into.</summary>
internal sealed record Door(string Name, string ToRoom);

/// <summary>
/// The old code's room definitions, as the room tools read them.
/// </summary>
/// <remarks>
/// The C# port held every room's structure in definition files: which rooms there are, the versions ("states") of each,
/// what enemies and room objects each version places and where, where each door leads, and the few numbers of the bosses'
/// rooms the rooms are built with. The tools read those files as text until they were cut back to what the asset extractor
/// reads (#4764). What the tools read of them is kept, as it was read, in legacy-definitions.json, as
/// Tests/Tools/MovieTrace/cartridge-tables.json keeps the cartridge's tables. A record of it is kept as an object with its
/// kind under "$type", and a pair as an object holding a list under "$tuple".
/// </remarks>
internal static class Legacy
{
    private static readonly Lazy<JsonObject> Definitions = new(() =>
        JsonNode.Parse(File.ReadAllText(Path.Combine(Folder(), "legacy-definitions.json")))!.AsObject());

    public static string Folder([CallerFilePath] string file = "") =>
        Path.GetDirectoryName(file) ?? throw new InvalidOperationException("The tools' own folder is unknown.");

    private static (int, int) Pair(JsonNode node)
    {
        JsonArray tuple = node["$tuple"]!.AsArray();
        return (tuple[0]!.GetValue<int>(), tuple[1]!.GetValue<int>());
    }

    public static Dictionary<string, Room> Rooms() =>
        Definitions.Value["rooms"]!.AsObject().ToDictionary(room => room.Key, room => new Room(
            room.Value!["name"]!.ToString(), room.Value["area"]!.ToString(), Pair(room.Value["map_cell"]!), Pair(room.Value["screens"]!)));

    public static Dictionary<string, Door> Doors() =>
        Definitions.Value["doors"]!.AsObject().ToDictionary(door => door.Key, door => new Door(door.Value!["name"]!.ToString(), door.Value["to_room"]!.ToString()));

    /// <summary>The places play can begin at: for each, the door that leads to its room, where Samus is put there, and where the view is.</summary>
    public static Dictionary<string, (string Door, (int X, int Y) Samus, (int X, int Y) View)> LoadStations() =>
        Definitions.Value["load_stations"]!.AsObject().ToDictionary(station => station.Key, station =>
        {
            JsonArray tuple = station.Value!["$tuple"]!.AsArray();
            return (tuple[0]!.ToString(), Pair(tuple[1]!), Pair(tuple[2]!));
        });
}
