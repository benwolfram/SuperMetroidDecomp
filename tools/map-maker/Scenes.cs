using System.Text.Json;
using Game.Randomizer;

namespace MapMaker;

/// <summary>A door of a room, as its room's file writes it: where it is, how large, where it leads and the way it is passed.</summary>
internal sealed class Exit
{
    /// <summary>The ways a door is passed, in the order of their numbers.</summary>
    private static readonly string[] Ways = ["right", "left", "down", "up"];

    public Exit(int id, string room, string name, JsonElement door)
    {
        Id = id;
        Room = room;
        Name = name;
        (int x, int y) = Scenes.Pair(door, "at", (0, 0));
        (int w, int h) = Scenes.Pair(door, "size", (16, 64));
        To = door.TryGetProperty("leads_to_room", out JsonElement to) ? new ExitRef(to.GetString()!, door.GetProperty("leads_to_exit").GetString()!) : null;
        string way = door.TryGetProperty("travel", out JsonElement travel) ? travel.GetString()! : "right";
        Travel = Array.IndexOf(Ways, way) is >= 0 and int number ? number : throw new InvalidDataException($"The door {name} of {room} is passed \"{way}\", which is no way.");
        Step = door.TryGetProperty("samus_step", out JsonElement step) ? step.GetDouble() : 0;
        WayIn = w == 0 && h == 0;
        // The cell of the room it is left from, whose side of the doorway the room is on: a doorway may stand in the last
        // column of the cell beside it, as Mt. Everest's lower left one does.
        Cell = (Scenes.FloorDiv(Travel == 1 ? x + w : x - (Travel == 0 ? 1 : 0), Scenes.Cell), Scenes.FloorDiv(Travel == 3 ? y + h : y - (Travel == 2 ? 1 : 0), Scenes.Cell));
    }

    /// <summary>The exit's number among every exit of the world.</summary>
    public int Id { get; }

    public string Room { get; }

    public string Name { get; }

    public ExitRef? To { get; }

    /// <summary>The way it is passed (the door's Way): right, left, down, up.</summary>
    public int Travel { get; }

    public double Step { get; }

    /// <summary>Whether it is a way in that a fall through sand comes to, with no doorway of its own.</summary>
    public bool WayIn { get; }

    /// <summary>The cell of its room's map it is in.</summary>
    public (int X, int Y) Cell { get; }

    public ExitRef Ref => new(Room, Name);

    public string Written => $"{Room}|{Name}";
}

/// <summary>A room, as its file writes it: its area, its cell on its area's map, its own cells, its size in screens and its doors.</summary>
internal sealed class Room(string scene, string name, string area, (int X, int Y) cell, List<(int X, int Y)> shape, (int X, int Y) screens)
{
    public string Scene { get; } = scene;

    public string Name { get; } = name;

    public string Area { get; } = area;

    public (int X, int Y) Cell { get; } = cell;

    public List<(int X, int Y)> Shape { get; } = shape;

    public (int X, int Y) Screens { get; } = screens;

    /// <summary>Its doors, in the order its file writes them.</summary>
    public List<Exit> Exits { get; } = [];
}

/// <summary>The world as its rooms' files write it (<c>godot/game/world/rooms</c>).</summary>
internal sealed class Scenes
{
    /// <summary>A room's pixels to a map cell.</summary>
    public const int Cell = 256;

    /// <summary>The ending of a room's file.</summary>
    private const string Ending = ".room";

    /// <summary>The files may hold comments, as the game reads them.</summary>
    private static readonly JsonDocumentOptions Commented = new() { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true };

    private Scenes(Dictionary<string, Room> rooms, List<Exit> exits)
    {
        (Rooms, Exits) = (rooms, exits);
    }

    /// <summary>Every room, by its file's path in the world, in order of their paths.</summary>
    public Dictionary<string, Room> Rooms { get; }

    /// <summary>Every door of every room, by its number.</summary>
    public List<Exit> Exits { get; }

    /// <summary>The two whole numbers <paramref name="of"/> gives as <paramref name="name"/>, or <paramref name="otherwise"/> where it leaves them as they are.</summary>
    public static (int X, int Y) Pair(JsonElement of, string name, (int X, int Y) otherwise) =>
        of.TryGetProperty(name, out JsonElement pair) ? (pair[0].GetInt32(), pair[1].GetInt32()) : otherwise;

    public static int FloorDiv(int value, int by) => (int)Math.Floor(value / (double)by);

    /// <summary>The rooms of the world at <paramref name="world"/>, their sizes in screens from <paramref name="legacy"/>.</summary>
    public static Scenes Read(string world, string legacy)
    {
        using JsonDocument legacyRooms = JsonDocument.Parse(File.ReadAllText(legacy));
        JsonElement screensOf = legacyRooms.RootElement.GetProperty("rooms");
        var rooms = new Dictionary<string, Room>(StringComparer.Ordinal);
        var exits = new List<Exit>();
        string[] files = [.. Directory.EnumerateFiles(Path.Combine(world, "rooms"), "*" + Ending, SearchOption.AllDirectories)
            .Select(file => Path.GetRelativePath(world, file).Replace('\\', '/')).Order(StringComparer.Ordinal)];
        foreach (string scene in files)
        {
            using JsonDocument file = JsonDocument.Parse(File.ReadAllText(Path.Combine(world, scene)), Commented);
            JsonElement given = file.RootElement;
            string name = string.Concat(Path.GetFileNameWithoutExtension(scene).Split('_').Select(word => char.ToUpperInvariant(word[0]) + word[1..]));
            JsonElement screens = screensOf.GetProperty(name).GetProperty("screens").GetProperty("$tuple");
            List<(int, int)> shape = given.TryGetProperty("map_cells", out JsonElement cells) ? [.. cells.EnumerateArray().Select(cell => (cell[0].GetInt32(), cell[1].GetInt32()))] : [];
            var room = new Room(scene, name, given.GetProperty("area").GetString()!, Pair(given, "map_cell", (0, 0)), [.. RoomShapes.Of(scene, shape)], (screens[0].GetInt32(), screens[1].GetInt32()));
            foreach (JsonProperty thing in given.GetProperty("things").EnumerateObject())
            {
                if (!thing.Value.TryGetProperty("kind", out JsonElement kind) || kind.GetString() != "door")
                    continue;
                var exit = new Exit(exits.Count, scene, thing.Name, thing.Value);
                exits.Add(exit);
                room.Exits.Add(exit);
            }

            rooms[scene] = room;
        }

        return new Scenes(rooms, exits);
    }
}
