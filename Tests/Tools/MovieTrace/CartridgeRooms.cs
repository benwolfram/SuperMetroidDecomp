using System.Text;
using System.Text.Json.Nodes;

namespace MovieTrace;

/// <summary>
/// Writes Tests/Game/movies/CartridgeRooms.Generated.cs: each room's address on the cartridge, with the scene the Godot game
/// plays it from.
/// </summary>
/// <remarks>
/// The addresses are the old table's, kept in Tests/Tools/MovieTrace/cartridge-tables.json ("rooms"); the rooms are named as
/// <see cref="Names.RoomFile"/> names them. With them go the parts of a room the game plays as rooms of their own
/// (<see cref="Names.LayoutParts"/>): the cartridge's level holds both sides of such a room, the game only the one it was
/// entered into, and a door between them loads the room again on both, so the check compares the cartridge's enemies of the
/// side the game plays. The table is the movie tests' alone: the oracle's side of a comparison, which the game never reads.
/// </remarks>
internal static class CartridgeRooms
{
    public static int Run()
    {
        Dictionary<string, Room> rooms = Legacy.Rooms();
        List<(string Address, string Name)> listed = [.. JsonNode.Parse(File.ReadAllText(Paths.Tables))!["rooms"]!.AsObject()
            .Select(room => (room.Key, room.Value!.ToString()))];
        if (listed.Count == 0)
            throw new InvalidDataException("the old table of room addresses lists nothing this can read");
        var lines = new List<string>
        {
            "// Written by dotnet run --project Tests/Tools/MovieTrace -- cartridge-rooms from the old table of room addresses. Do not edit: run the tool again.",
            "#nullable enable",
            "namespace Game.Tests.Movies;",
            "",
            "/// <summary>Each room's address on the cartridge, with the scene the game plays it from: the oracle's side of a movie's check.</summary>",
            "public static class CartridgeRooms",
            "{",
            "    /// <summary>The scene of the room the cartridge keeps at <paramref name=\"address\"/>.</summary>",
            "    /// <exception cref=\"System.Collections.Generic.KeyNotFoundException\">The cartridge keeps no room there.</exception>",
            "    public static string SceneOf(int address) => Scenes.TryGetValue(address, out string? scene)",
            "        ? scene",
            "        : throw new System.Collections.Generic.KeyNotFoundException($\"The cartridge keeps no room at ${address:X4}.\");",
            "",
            "    private static readonly System.Collections.Generic.Dictionary<int, string> Scenes = new()",
            "    {",
        };
        foreach ((string address, string name) in listed.OrderBy(room => room.Address, StringComparer.Ordinal).ThenBy(room => room.Name, StringComparer.Ordinal))
        {
            if (!rooms.TryGetValue(name, out Room? room))
                throw new InvalidDataException($"the room {name} at ${address} is not among the old room definitions");
            string scene = Names.RoomFile(room);
            if (!File.Exists(Path.Combine(Paths.Game, "world", scene)))
                throw new InvalidDataException($"the room {name} at ${address} has no file at {scene}");
            lines.Add($"        [0x{address.ToUpperInvariant()}] = \"{scene}\",");
        }
        lines.AddRange([
            "    };",
            "",
            "    /// <summary>",
            "    /// Whether a place of the cartridge's level lies on the side of <paramref name=\"scene\"/> that the game plays in",
            "    /// <paramref name=\"layoutFile\"/>: a room with a part played as a room of its own is played either in the part's",
            "    /// layout, whose file ends with the part's name, or in the rest. A room with no such part is played whole.",
            "    /// </summary>",
            "    public static bool OnSidePlayed(string scene, string layoutFile, int x, int y)",
            "    {",
            "        if (!Parts.TryGetValue(scene, out (string Name, int X, int Y, int Width, int Height) part))",
            "            return true;",
            "        bool inPart = x >= part.X && x < part.X + part.Width && y >= part.Y && y < part.Y + part.Height;",
            "        return inPart == layoutFile.EndsWith($\"_{part.Name}.json\", System.StringComparison.Ordinal);",
            "    }",
            "",
            "    private static readonly System.Collections.Generic.Dictionary<string, (string Name, int X, int Y, int Width, int Height)> Parts = new()",
            "    {",
        ]);
        Dictionary<string, Room> byName = listed.Select(room => rooms[room.Name]).GroupBy(room => room.Name).ToDictionary(group => group.Key, group => group.Last());
        foreach ((string name, (string part, _, (int x, int y, int width, int height))) in Names.LayoutParts.OrderBy(part => part.Key, StringComparer.Ordinal))
        {
            if (!byName.TryGetValue(name, out Room? room))
                throw new InvalidDataException($"the room {name}, played in parts, is not among the rooms the cartridge keeps");
            lines.Add($"        [\"{Names.RoomFile(room)}\"] = (\"{part}\", {x}, {y}, {width}, {height}),");
        }
        lines.AddRange(["    };", "}"]);
        File.WriteAllText(Path.Combine(Paths.Tests, "Game", "movies", "CartridgeRooms.Generated.cs"), string.Join("\n", lines) + "\n", new UTF8Encoding(false));
        Console.WriteLine($"{listed.Count} rooms written");
        return 0;
    }
}
