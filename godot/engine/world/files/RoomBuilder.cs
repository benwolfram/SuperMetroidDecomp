using Engine.Content;
using Godot;
using Rebirth.Json;

namespace Engine.World;

/// <summary>
/// Builds a room from its file, for the game and for Godot's editor alike. A room's file is JSON, in the assets tree's
/// <c>rooms</c> folder and ending <c>.room</c>: the room's own settings, and <c>things</c>, everything that stands in it
/// by name, in the order it joins the room:
/// <code>
/// { "area": "crateria", "map_cell": [23, 1],
///   "versions": { "awake": { "when": { "fact_recorded": "zebes_awake" }, "music": "storm" }, "otherwise": { } },
///   "things": {
///     "Terrain": { "kind": "terrain", "layout_file": "rooms/crateria/landing_site_in_upper_crateria.json" },
///     "Waver": { "definition": "enemies/waver.json", "at": [120, 64], "starts_facing": "right" } } }
/// </code>
/// A thing is of a kind the room is made of (<see cref="PlacedKind"/>), or made from a definition, a data file that
/// names the scene it is made from (<see cref="ContentLibrary.SceneOf"/>); <c>at</c> is its place, <c>parts</c> the
/// things that stand on it, in the same form, and whatever else is named is a setting of its class
/// (<see cref="PlacedSettings"/>). Mods are laid over a room's file key by key as over any data: one adds a thing,
/// changes a setting of it, or takes it away by giving it as null.
/// </summary>
/// <param name="content">What gives the files, the mods laid over them.</param>
/// <param name="kinds">The kinds of thing a room is made of, the engine's and the game's.</param>
/// <param name="forEditing">
/// Whether the room is to be edited: what is made from a scene then keeps being that scene's, so that only what is set on
/// it is the room's own.
/// </param>
public sealed class RoomBuilder(ContentLibrary content, IReadOnlyList<PlacedKind> kinds, bool forEditing = false)
{
    /// <summary>The folder of the assets tree the rooms' files are in.</summary>
    public const string Folder = "rooms";

    /// <summary>The ending of a room's file.</summary>
    public const string Ending = ".room";

    /// <summary>What a room's file calls what a thing is, what defines it, where it stands, what stands on it, and all the room's things.</summary>
    internal const string Kind = "kind", Definition = "definition", At = "at", Parts = "parts", Things = "things";

    /// <summary>
    /// The settings a definition's path is given to, the first of them the thing made from it has: the type it is of, as an
    /// item's, or the file its values are read from. A thing with neither has no values but its scene's.
    /// </summary>
    internal static readonly string[] DefinedBy = ["type_file", "data_file"];

    private readonly Dictionary<string, PlacedKind> _kinds = kinds.ToDictionary(kind => kind.Name, StringComparer.Ordinal);

    /// <summary>The room whose file is <paramref name="path"/> of the assets tree, named for its file.</summary>
    /// <exception cref="ContentException">There is no such file, or what it says cannot be built.</exception>
    public Room Build(string path)
    {
        Room? root = null;
        content.ReadData(path, text =>
        {
            JsonValue document = JsonValue.Parse(text);
            JsonObject room = document as JsonObject ?? throw Wrong("", document, "is not an object");
            root = new Room { Name = PlacedKind.PascalCase(Path.GetFileNameWithoutExtension(path)), SceneFilePath = path };
            foreach ((string name, JsonValue value) in room.Members)
            {
                if (name != Things)
                    PlacedSettings.Give(root, name, value, name);
            }

            Place(root, room[Things], Things);
        });
        return root!;
    }

    /// <summary>Stands every thing of <paramref name="things"/> on <paramref name="parent"/>, in order.</summary>
    private void Place(Node parent, JsonValue? things, string at)
    {
        if (things is null)
            return;
        foreach ((string name, JsonValue thing) in (things as JsonObject ?? throw Wrong(at, things, "is not an object")).Members)
        {
            // A thing a mod gives as null is taken away.
            if (thing is JsonNull)
                continue;
            string here = $"{at}.{name}";
            Node made = Make(thing as JsonObject ?? throw Wrong(here, thing, "is not an object"), here);
            made.Name = name;
            parent.AddChild(made);
        }
    }

    private Node Make(JsonObject thing, string at)
    {
        Node made;
        if (thing[Definition] is { } definition)
        {
            string file = TextOf(definition, $"{at}.{Definition}");
            if (thing[Kind] is { } also)
                throw Wrong($"{at}.{Kind}", also, "is given beside a definition, which says what the thing is");
            made = content.MakeFrom(file, forEditing);
            foreach (string setting in DefinedBy)
            {
                if (!PlacedSettings.Has(made, setting))
                    continue;
                PlacedSettings.Give(made, setting, definition, $"{at}.{Definition}");
                break;
            }
        }
        else
        {
            JsonValue kind = thing[Kind] ?? throw Wrong(at, thing, $"names neither a {Kind} nor a {Definition}");
            made = KindOf(TextOf(kind, $"{at}.{Kind}"), kind, $"{at}.{Kind}").Make();
        }

        foreach ((string name, JsonValue value) in thing.Members)
        {
            switch (name)
            {
                case Kind or Definition:
                    break;
                case At:
                    double[] place = PlacedSettings.Numbers(value, 2, $"{at}.{At}");
                    ((made as Node2D) ?? throw Wrong($"{at}.{At}", value, "is the place of a thing that has none")).Position = new Vector2((float)place[0], (float)place[1]);
                    break;
                case Parts:
                    Place(made, value, $"{at}.{Parts}");
                    break;
                default:
                    PlacedSettings.Give(made, name, value, $"{at}.{name}");
                    break;
            }
        }

        return made;
    }

    private PlacedKind KindOf(string name, JsonValue value, string at) =>
        _kinds.TryGetValue(name, out PlacedKind? kind) ? kind : throw Wrong(at, value, $"is \"{name}\", which is no kind of thing a room is made of");

    private static string TextOf(JsonValue value, string at) => ((value as JsonText) ?? throw Wrong(at, value, "is not text")).Value;

    private static JsonReadException Wrong(string at, JsonValue value, string what) => new(at, value.Line, what);
}
