using Engine.Content;
using Engine.Core;
using Engine.Shared;
using Godot;
using Rebirth.Json;

namespace Engine.World;

/// <summary>
/// What the world's index takes of a room (<see cref="WorldIndex"/>): its place and shape on the maps, its exits, its
/// items and its entry points. It is read from the room's file (<see cref="Read"/>) with nothing of the room made, whose
/// every enemy, picture and effect would be made only to be let go of.
/// </summary>
/// <param name="Scene">The name the world knows the room by, its file's path (<see cref="Room.Scene"/>).</param>
/// <param name="Place">Where it lies on the maps as authored.</param>
/// <param name="MapCells">The cells of its map that are its own, from its top-left cell (<see cref="Room.MapCells"/>).</param>
/// <param name="MapCellSize">The width and height of one of those cells, in the room's pixels.</param>
/// <param name="Exits">Its exits.</param>
/// <param name="Items">Its items.</param>
/// <param name="EntryPoints">The names of its entry points.</param>
public sealed record RoomOutline(
    string Scene, RoomPlace Place, IReadOnlyList<Vector2I> MapCells, Vector2I MapCellSize, IReadOnlyList<AuthoredExit> Exits,
    IReadOnlyList<RoomOutline.OutlinedItem> Items, IReadOnlyList<string> EntryPoints)
{
    /// <summary>An item in the room.</summary>
    /// <param name="Name">Its name in the room.</param>
    /// <param name="RememberedAs">The name the place it lies is remembered by.</param>
    /// <param name="TypeFile">The item type file authored there.</param>
    /// <param name="At">Where it is written in the room's file.</param>
    public sealed record OutlinedItem(string Name, string RememberedAs, string TypeFile, string At);

    private static readonly string EntryPointKind = PlacedKind.SnakeCase(nameof(EntryPoint));

    /// <summary>
    /// The outline of the room of <paramref name="definition"/>'s game whose file is <paramref name="path"/>, as
    /// <paramref name="content"/> gives it, the mods laid over it. A thing's kind says whether it is an exit
    /// (<see cref="PlacedKind.Exit"/>) or an entry point, and the scene its definition is made from whether it is an item
    /// or a barrier (<see cref="GameDefinition.ItemScenes"/>, <see cref="GameDefinition.BarrierScenes"/>).
    /// </summary>
    /// <exception cref="ContentException">There is no such file, or what it says of them cannot be read.</exception>
    public static RoomOutline Read(string path, ContentLibrary content, GameDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentNullException.ThrowIfNull(definition);
        IReadOnlyList<PlacedKind> kinds = definition.AllPlacedKinds;
        RoomOutline? read = null;
        content.ReadData(path, text =>
        {
            JsonObject file = Members(JsonValue.Parse(text), "");
            var room = new PlacedValues(file, "");
            var exits = new List<(ExitRef Exit, PlacedKind Kind, PlacedValues Values)>();
            var barriers = new List<PlacedBarrier>();
            var items = new List<OutlinedItem>();
            var entryPoints = new List<string>();
            foreach ((string name, JsonObject thing, string at) in Things(file[RoomBuilder.Things], RoomBuilder.Things))
            {
                var values = new PlacedValues(thing, at);
                string kind = values.Text(RoomBuilder.Kind), defined = DefinitionOf(values);
                if (kind == EntryPointKind)
                    entryPoints.Add(name);
                else if (kind.Length > 0 && kinds.FirstOrDefault(each => each.Name == kind) is { Exit: not null } exit)
                    exits.Add((new ExitRef(path, name), exit, values));
                else if (defined.Length > 0 && definition.BarrierScenes.Contains(content.SceneOf(defined)))
                    barriers.Add(new PlacedBarrier(defined, values.Place, values.Text("closes_behind_entry")));
                AddItems(name, thing, at);
            }

            read = new RoomOutline(
                path, new RoomPlace(room.Text("area"), room.Cell("map_cell", Vector2I.Zero)), room.Cells("map_cells"),
                room.Cell("map_cell_size", Room.StandardMapCell), [.. exits.Select(exit => exit.Kind.Exit!(exit.Exit, exit.Values, barriers))], items, entryPoints);

            // An item may stand on another thing of the room, as a part of it.
            void AddItems(string name, JsonObject thing, string at)
            {
                var values = new PlacedValues(thing, at);
                string defined = DefinitionOf(values);
                if (defined.Length > 0 && definition.ItemScenes.Contains(content.SceneOf(defined)))
                    items.Add(new OutlinedItem(name, values.Text("remembered_as"), defined, at));
                foreach ((string part, JsonObject of, string place) in Things(thing[RoomBuilder.Parts], $"{at}.{RoomBuilder.Parts}"))
                    AddItems(part, of, place);
            }

            // A definition there is no file of is the room's mistake, which names it.
            string DefinitionOf(PlacedValues values)
            {
                string defined = values.Text(RoomBuilder.Definition);
                return defined.Length == 0 || content.Has(defined) ? defined : throw values.Wrong($"is defined by \"{defined}\", a file that does not exist");
            }
        });
        return read!;
    }

    /// <summary>The things of <paramref name="things"/>, in order, but for those a mod takes away by giving them as null.</summary>
    private static IEnumerable<(string Name, JsonObject Thing, string At)> Things(JsonValue? things, string at)
    {
        if (things is null)
            yield break;
        foreach ((string name, JsonValue thing) in Members(things, at).Members)
        {
            if (thing is not JsonNull)
                yield return (name, Members(thing, $"{at}.{name}"), $"{at}.{name}");
        }
    }

    private static JsonObject Members(JsonValue value, string at) => value as JsonObject ?? throw new JsonReadException(at, value.Line, "is not an object");
}
