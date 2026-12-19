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
        RoomPlan plan = content.Read(path, Plan);
        var root = new Room { Name = PlacedKind.PascalCase(Path.GetFileNameWithoutExtension(path)), SceneFilePath = path };
        Lay(root, plan.Steps);
        return root;
    }

    /// <summary>
    /// What a room's file says, read once (#5242): each thing, what it is made from, and its steps, each setting as the
    /// value its class takes, in the file's order; every room built of the file is made by it, as Godot makes a scene of a
    /// packed one, and the file's JSON is not read again.
    /// </summary>
    private sealed record RoomPlan(IReadOnlyList<Step> Steps);

    /// <summary>One thing of a room: what it is made from (a definition's file, or a kind) and its steps.</summary>
    private sealed record Thing(string Name, string? Definition, PlacedKind? Kind, IReadOnlyList<Step> Steps);

    /// <summary>What is done to a thing as it is made, in the order its file says it.</summary>
    private abstract record Step;

    /// <summary>A setting given its value: a value its class's property takes, a Godot array or dictionary copied as it is given.</summary>
    private sealed record Setting(StringName Property, Variant Value) : Step;

    /// <summary>Its place.</summary>
    private sealed record Place(Vector2 At) : Step;

    /// <summary>The things that stand on it, in order.</summary>
    private sealed record StandingOn(IReadOnlyList<Thing> Things) : Step;

    /// <summary>Reads the room's file <paramref name="text"/> into its plan: each thing made once, to know what its settings take, and let go.</summary>
    private RoomPlan Plan(string text)
    {
        JsonValue document = JsonValue.Parse(text);
        JsonObject room = document as JsonObject ?? throw Wrong("", document, "is not an object");
        var steps = new List<Step>();
        var root = new Room();
        try
        {
            foreach ((string name, JsonValue value) in room.Members)
            {
                if (name != Things)
                    steps.Add(SettingOf(root, name, value, name));
            }
        }
        finally
        {
            root.Free();
        }

        if (room[Things] is { } things)
            steps.Add(new StandingOn(ThingsOf(things, Things)));
        return new RoomPlan(steps);
    }

    /// <summary>Every thing of <paramref name="things"/>, in order: one a mod gives as null is taken away.</summary>
    private List<Thing> ThingsOf(JsonValue things, string at)
    {
        var planned = new List<Thing>();
        foreach ((string name, JsonValue thing) in (things as JsonObject ?? throw Wrong(at, things, "is not an object")).Members)
        {
            if (thing is JsonNull)
                continue;
            string here = $"{at}.{name}";
            planned.Add(ThingOf(name, thing as JsonObject ?? throw Wrong(here, thing, "is not an object"), here));
        }

        return planned;
    }

    private Thing ThingOf(string name, JsonObject thing, string at)
    {
        string? file = null;
        PlacedKind? kind = null;
        Node made;
        var steps = new List<Step>();
        if (thing[Definition] is { } definition)
        {
            file = TextOf(definition, $"{at}.{Definition}");
            if (thing[Kind] is { } also)
                throw Wrong($"{at}.{Kind}", also, "is given beside a definition, which says what the thing is");
            made = content.MakeFrom(file);
            foreach (string setting in DefinedBy)
            {
                if (!PlacedSettings.Has(made, setting))
                    continue;
                steps.Add(SettingOf(made, setting, definition, $"{at}.{Definition}"));
                break;
            }
        }
        else
        {
            JsonValue named = thing[Kind] ?? throw Wrong(at, thing, $"names neither a {Kind} nor a {Definition}");
            kind = KindOf(TextOf(named, $"{at}.{Kind}"), named, $"{at}.{Kind}");
            made = kind.Make();
        }

        try
        {
            foreach ((string setting, JsonValue value) in thing.Members)
            {
                switch (setting)
                {
                    case Kind or Definition:
                        break;
                    case At:
                        double[] place = PlacedSettings.Numbers(value, 2, $"{at}.{At}");
                        if (made is not Node2D)
                            throw Wrong($"{at}.{At}", value, "is the place of a thing that has none");
                        steps.Add(new Place(new Vector2((float)place[0], (float)place[1])));
                        break;
                    case Parts:
                        steps.Add(new StandingOn(ThingsOf(value, $"{at}.{Parts}")));
                        break;
                    default:
                        steps.Add(SettingOf(made, setting, value, $"{at}.{setting}"));
                        break;
                }
            }
        }
        finally
        {
            made.Free();
        }

        return new Thing(name, file, kind, steps);
    }

    private static Setting SettingOf(GodotObject thing, string name, JsonValue value, string at)
    {
        (StringName property, Variant read) = PlacedSettings.Read(thing, name, value, at);
        return new Setting(property, read);
    }

    /// <summary>Makes <paramref name="parent"/> as <paramref name="steps"/> say, in order.</summary>
    private void Lay(Node parent, IReadOnlyList<Step> steps)
    {
        foreach (Step step in steps)
        {
            switch (step)
            {
                case Setting setting:
                    parent.Set(setting.Property, Given(setting.Value));
                    break;
                case Place place:
                    ((Node2D)parent).Position = place.At;
                    break;
                case StandingOn parts:
                    foreach (Thing thing in parts.Things)
                    {
                        Node made = thing.Definition is { } file ? content.MakeFrom(file, forEditing) : thing.Kind!.Make();
                        Lay(made, thing.Steps);
                        made.Name = thing.Name;
                        parent.AddChild(made);
                    }

                    break;
            }
        }
    }

    /// <summary>A setting's value as a thing is given it: a Godot array or dictionary its own copy, as each room built of a file had before, any other the plan's.</summary>
    private static Variant Given(Variant value) => value.VariantType switch
    {
        Variant.Type.Array => value.AsGodotArray().Duplicate(),
        Variant.Type.Dictionary => value.AsGodotDictionary().Duplicate(),
        _ => value,
    };

    private PlacedKind KindOf(string name, JsonValue value, string at) =>
        _kinds.TryGetValue(name, out PlacedKind? kind) ? kind : throw Wrong(at, value, $"is \"{name}\", which is no kind of thing a room is made of");

    private static string TextOf(JsonValue value, string at) => ((value as JsonText) ?? throw Wrong(at, value, "is not text")).Value;

    private static JsonReadException Wrong(string at, JsonValue value, string what) => new(at, value.Line, what);
}
