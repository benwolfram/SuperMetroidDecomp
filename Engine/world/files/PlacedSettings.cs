using System.Globalization;
using Godot;
using Rebirth.Json;

namespace Engine.World;

/// <summary>
/// The settings a room's file gives the things it places: each is a property the thing's class shows in Godot's editor
/// (<c>[Export]</c>), by its name in lower-case words joined by underscores, its value written as JSON and turned into
/// the property's own type here, and back as a room is saved from the editor. A choice is written as its word, a thing
/// beside it in the room by its name, a place, a size or a rectangle as the array of its numbers, and a condition as
/// the question it asks (<see cref="Condition"/>).
/// </summary>
public static class PlacedSettings
{
    /// <summary>One setting of a class: the property it is, and what its values are.</summary>
    private sealed record Setting(StringName Property, Variant.Type Type, PropertyHint Hint, string HintText, string Class)
    {
        /// <summary>The words of a choice, each with its value; none for a setting that is no choice.</summary>
        public IReadOnlyList<(string Word, long Value)> Choices { get; } = Type == Variant.Type.Int && Hint == PropertyHint.Enum ? ChoicesIn(HintText) : [];

        private static List<(string, long)> ChoicesIn(string text)
        {
            var choices = new List<(string, long)>();
            long next = 0;
            foreach (string choice in text.Split(','))
            {
                int colon = choice.LastIndexOf(':');
                string name = colon < 0 ? choice : choice[..colon];
                long value = colon < 0 ? next : long.Parse(choice[(colon + 1)..], CultureInfo.InvariantCulture);
                choices.Add((PlacedKind.SnakeCase(name.Replace(" ", "", StringComparison.Ordinal)), value));
                next = value + 1;
            }

            return choices;
        }
    }

    /// <summary>The settings of each class asked about so far, by its name, or the path of its script in the editor (<see cref="ClassOf"/>). A class's settings are the program's and never change.</summary>
    private static readonly Dictionary<string, IReadOnlyDictionary<string, Setting>> Known = new(StringComparer.Ordinal);

    /// <summary>The one setting every placed thing has that is Godot's own and no class's: whether it is shown.</summary>
    private static readonly Setting Visible = new("visible", Variant.Type.Bool, PropertyHint.None, "", "");

    private static IReadOnlyDictionary<string, Setting> SettingsOf(GodotObject thing)
    {
        string of = ClassOf(thing);
        lock (Known)
        {
            if (Known.TryGetValue(of, out IReadOnlyDictionary<string, Setting>? known))
                return known;
            var settings = new Dictionary<string, Setting>(StringComparer.Ordinal);
            foreach (Godot.Collections.Dictionary property in thing.GetPropertyList())
            {
                const PropertyUsageFlags exported = PropertyUsageFlags.ScriptVariable | PropertyUsageFlags.Storage;
                if (((PropertyUsageFlags)property["usage"].AsInt64() & exported) != exported)
                    continue;
                string name = property["name"].AsString();
                settings.Add(PlacedKind.SnakeCase(name), new Setting(name, (Variant.Type)property["type"].AsInt64(),
                    (PropertyHint)property["hint"].AsInt64(), property["hint_string"].AsString(), property["class_name"].AsString()));
            }

            if (thing is CanvasItem)
                settings.Add("visible", Visible);
            return Known[of] = settings;
        }
    }

    /// <summary>
    /// What tells the class of <paramref name="thing"/>. The editor makes no object of a class that does not run in it, and
    /// stands Godot's own in its place, which holds the class's settings: that one is told by its script.
    /// </summary>
    private static string ClassOf(GodotObject thing)
    {
        Type type = thing.GetType();
        return type.Assembly != typeof(GodotObject).Assembly ? type.FullName! : ScriptOf(thing.GetScript());
    }

    /// <summary>
    /// The scripts asked about, kept: Godot still finds a script the collector has taken the managed half of, and the next
    /// object made of its class then fails to find it.
    /// </summary>
    private static readonly Dictionary<string, Script> Scripts = new(StringComparer.Ordinal);

    /// <summary>The path of the script <paramref name="script"/> is; empty for none.</summary>
    internal static string ScriptOf(Variant script)
    {
        if (script.As<Script>() is not { } found)
            return "";
        lock (Scripts)
            Scripts[found.ResourcePath] = found;
        return found.ResourcePath;
    }

    /// <summary>Whether <paramref name="thing"/> has a setting named <paramref name="name"/>.</summary>
    public static bool Has(GodotObject thing, string name)
    {
        ArgumentNullException.ThrowIfNull(thing);
        return SettingsOf(thing).ContainsKey(name);
    }

    /// <summary>Gives the setting <paramref name="name"/> of <paramref name="thing"/> the value <paramref name="value"/>, the setting being written at <paramref name="at"/> in its file.</summary>
    /// <exception cref="JsonReadException">The thing has no such setting, or it cannot have the value.</exception>
    private static void Give(GodotObject thing, string name, JsonValue value, string at)
    {
        (StringName property, Variant read) = Read(thing, name, value, at);
        thing.Set(property, read);
    }

    /// <summary>
    /// The property the setting <paramref name="name"/> of a thing of <paramref name="thing"/>'s class is, and
    /// <paramref name="value"/> as that property takes it, the setting being written at <paramref name="at"/> in its file:
    /// what <see cref="Give"/> gives, read once for every room built of a file (<see cref="RoomBuilder"/>).
    /// </summary>
    /// <exception cref="JsonReadException">The thing has no such setting, or it cannot have the value.</exception>
    public static (StringName Property, Variant Value) Read(GodotObject thing, string name, JsonValue value, string at)
    {
        ArgumentNullException.ThrowIfNull(thing);
        ArgumentNullException.ThrowIfNull(value);
        if (!SettingsOf(thing).TryGetValue(name, out Setting? setting))
            throw Wrong(at, value, $"is no setting of a {PlacedKind.SnakeCase(thing.GetType().Name)}");
        return (setting.Property, Read(setting, value, at));
    }

    /// <summary>The setting the property <paramref name="property"/> of <paramref name="thing"/> is, and <paramref name="value"/> as a room's file writes it there.</summary>
    /// <exception cref="InvalidDataException">The property is no setting, or a room's file cannot hold the value.</exception>
    public static (string Name, JsonValue Value) Written(GodotObject thing, StringName property, Variant value)
    {
        ArgumentNullException.ThrowIfNull(thing);
        foreach ((string name, Setting setting) in SettingsOf(thing))
        {
            if (setting.Property == property)
                return (name, Write(setting, value));
        }

        throw new InvalidDataException($"sets \"{property}\", which a room's file cannot hold");
    }

    private static JsonReadException Wrong(string at, JsonValue value, string what) => new(at, value.Line, what);

    private static Variant Read(Setting setting, JsonValue value, string at)
    {
        // Null is the setting left as having nothing: a condition none, as a mod takes one away.
        if (value is JsonNull)
            return setting.Type is Variant.Type.Object ? default : throw Wrong(at, value, "is null, which it cannot be");
        switch (setting.Type)
        {
            case Variant.Type.Bool:
                return Flag(value, at);
            case Variant.Type.Int when setting.Choices.Count > 0:
                string word = Text(value, at);
                foreach ((string choice, long number) in setting.Choices)
                {
                    if (choice == word)
                        return number;
                }

                throw Wrong(at, value, $"is \"{word}\", which is none of {string.Join(", ", setting.Choices.Select(choice => $"\"{choice.Word}\""))}");
            case Variant.Type.Int:
                return Whole(value, at);
            case Variant.Type.Float:
                return Number(value, at);
            case Variant.Type.String:
                return Text(value, at);
            case Variant.Type.StringName:
                return new StringName(Text(value, at));
            case Variant.Type.NodePath:
                return BesideIt(Text(value, at));
            case Variant.Type.Vector2:
                double[] place = Numbers(value, 2, at);
                return new Vector2((float)place[0], (float)place[1]);
            case Variant.Type.Vector2I:
                return Cell(value, at);
            case Variant.Type.Rect2I:
                return Rectangle(value, at);
            case Variant.Type.PackedInt32Array:
                return Items(value, at).Select((item, index) => Whole(item, $"{at}[{index}]")).ToArray();
            case Variant.Type.PackedStringArray:
                return Items(value, at).Select((item, index) => Text(item, $"{at}[{index}]")).ToArray();
            case Variant.Type.Dictionary:
                var counts = new Godot.Collections.Dictionary<string, int>();
                foreach ((string key, JsonValue count) in Members(value, at))
                    counts[key] = Whole(count, $"{at}.{key}");
                return counts;
            case Variant.Type.Array:
                return List(setting, value, at);
            case Variant.Type.Object:
                return ResourceOf(setting.Class.Length > 0 ? setting.Class : setting.HintText, value, at);
            default:
                throw Wrong(at, value, $"is a {setting.Type}, which a room's file cannot hold");
        }
    }

    /// <summary>An array of the type its setting's property holds, without which the property takes nothing.</summary>
    private static Variant List(Setting setting, JsonValue value, string at)
    {
        (Variant.Type type, string of) = ItemsOf(setting);
        if (type == Variant.Type.Object && of == nameof(RoomVersion))
        {
            // In order, those with a condition before those with none, which would be chosen before any after it.
            return new Godot.Collections.Array<RoomVersion>(Named<RoomVersion>(value, at).OrderBy(version => version.When is null));
        }

        if (type == Variant.Type.Object && of == nameof(MomentRule))
            return new Godot.Collections.Array<MomentRule>(Named<MomentRule>(value, at));
        IReadOnlyList<JsonValue> items = Items(value, at);
        string At(int index) => $"{at}[{index}]";
        return type switch
        {
            Variant.Type.String => new Godot.Collections.Array<string>(items.Select((item, index) => Text(item, At(index)))),
            Variant.Type.NodePath => new Godot.Collections.Array<NodePath>(items.Select((item, index) => BesideIt(Text(item, At(index))))),
            Variant.Type.Vector2I => new Godot.Collections.Array<Vector2I>(items.Select((item, index) => Cell(item, At(index)))),
            Variant.Type.Rect2I => new Godot.Collections.Array<Rect2I>(items.Select((item, index) => Rectangle(item, At(index)))),
            Variant.Type.Object when of == nameof(Condition) => new Godot.Collections.Array<Condition>(items.Select((item, index) => ConditionOf(item, At(index)))),
            Variant.Type.Object when of == nameof(RelayRule) => new Godot.Collections.Array<RelayRule>(items.Select((item, index) => Filled(new RelayRule(), item, At(index)))),
            _ => throw Wrong(at, value, $"is a list of {type}, which a room's file cannot hold"),
        };
    }

    /// <summary>What the items of a setting's array are: Godot writes it in the property's hint, as "type/hint:class".</summary>
    private static (Variant.Type Type, string Class) ItemsOf(Setting setting)
    {
        string[] parts = setting.HintText.Split(':', 2);
        return ((Variant.Type)int.Parse(parts[0].Split('/')[0], CultureInfo.InvariantCulture), parts.Length > 1 ? parts[1] : "");
    }

    /// <summary>Things each by a name, as a room's versions and its rules are, for a mod to change one, add another or take one away (null) by it.</summary>
    internal static List<T> Named<T>(JsonValue value, string at)
        where T : Resource, new()
    {
        var named = new List<T>();
        foreach ((string name, JsonValue each) in Members(value, at))
        {
            if (each is not JsonNull)
                named.Add(Filled(new T { ResourceName = name }, each, at.Length == 0 ? name : $"{at}.{name}"));
        }

        return named;
    }

    private static Variant ResourceOf(string of, JsonValue value, string at) => of switch
    {
        nameof(Condition) => ConditionOf(value, at),
        _ => throw Wrong(at, value, $"is a {of}, which a room's file cannot hold"),
    };

    private static T Filled<T>(T resource, JsonValue value, string at)
        where T : Resource
    {
        foreach ((string name, JsonValue given) in Members(value, at))
            Give(resource, name, given, $"{at}.{name}");
        return resource;
    }

    /// <summary>
    /// A condition: an object whose one member is the question, by the name of its kind (<see cref="ConditionKind"/>),
    /// and what it is about: a name or a number, the conditions it joins, or true for a question about nothing.
    /// </summary>
    internal static Condition ConditionOf(JsonValue value, string at)
    {
        IReadOnlyList<KeyValuePair<string, JsonValue>> members = Members(value, at);
        if (members.Count != 1)
            throw Wrong(at, value, "is not one question");
        (string word, JsonValue about) = members[0];
        ConditionKind kind = default;
        bool known = false;
        foreach (ConditionKind each in Enum.GetValues<ConditionKind>())
        {
            if (PlacedKind.SnakeCase(each.ToString()) == word)
                (kind, known) = (each, true);
        }

        at = $"{at}.{word}";
        if (!known)
            throw Wrong(at, about, "is no question");
        return about switch
        {
            JsonText text => new Condition { Kind = kind, About = text.Value },
            JsonArray parts => new Condition { Kind = kind, Parts = [.. parts.Items.Select((part, index) => ConditionOf(part, $"{at}[{index}]"))] },
            JsonBoolean { Value: true } => new Condition { Kind = kind },
            _ => throw Wrong(at, about, "is not what a question is about"),
        };
    }

    private static JsonObject Written(Condition condition)
    {
        JsonValue about = condition.Kind is ConditionKind.All or ConditionKind.Any or ConditionKind.None
            ? new JsonArray([.. condition.Parts.Select(Written)])
            : condition.About.Length > 0 ? new JsonText(condition.About) : new JsonBoolean(true);
        return new JsonObject().Add(PlacedKind.SnakeCase(condition.Kind.ToString()), about);
    }

    private static JsonObject Written(Resource resource)
    {
        var written = new JsonObject();
        using Resource plain = resource switch
        {
            RoomVersion => new RoomVersion(),
            RelayRule => new RelayRule(),
            MomentRule => new MomentRule(),
            _ => throw new InvalidDataException($"holds a {resource.GetType().Name}, which a room's file cannot hold"),
        };
        foreach ((string name, Setting setting) in SettingsOf(resource))
        {
            Variant value = resource.Get(setting.Property);
            if (GD.VarToStr(value) != GD.VarToStr(plain.Get(setting.Property)))
                written.Add(name, Write(setting, value));
        }

        return written;
    }

    private static JsonValue Write(Setting setting, Variant value)
    {
        switch (setting.Type)
        {
            case Variant.Type.Bool:
                return new JsonBoolean(value.AsBool());
            case Variant.Type.Int when setting.Choices.Count > 0:
                return new JsonText(setting.Choices.First(choice => choice.Value == value.AsInt64()).Word);
            case Variant.Type.Int:
                return new JsonNumber(value.AsInt64());
            case Variant.Type.Float:
                return new JsonNumber(value.AsDouble());
            case Variant.Type.String or Variant.Type.StringName:
                return new JsonText(value.AsString());
            case Variant.Type.NodePath:
                return new JsonText(NameOf(value.AsNodePath()));
            case Variant.Type.Vector2:
                Vector2 vector = value.AsVector2();
                return Array(vector.X, vector.Y);
            case Variant.Type.Vector2I:
                Vector2I cell = value.AsVector2I();
                return Array(cell.X, cell.Y);
            case Variant.Type.Rect2I:
                Rect2I area = value.AsRect2I();
                return Array(area.Position.X, area.Position.Y, area.Size.X, area.Size.Y);
            case Variant.Type.PackedInt32Array:
                return new JsonArray([.. value.AsInt32Array().Select(item => new JsonNumber(item))]);
            case Variant.Type.PackedStringArray:
                return new JsonArray([.. value.AsStringArray().Select(item => new JsonText(item))]);
            case Variant.Type.Dictionary:
                var counts = new JsonObject();
                foreach ((Variant key, Variant count) in value.AsGodotDictionary())
                    counts.Add(key.AsString(), new JsonNumber(count.AsInt64()));
                return counts;
            case Variant.Type.Object when value.AsGodotObject() is null:
                return new JsonNull();
            case Variant.Type.Object when value.AsGodotObject() is Condition condition:
                return Written(condition);
            case Variant.Type.Array when ItemsOf(setting).Class is nameof(RoomVersion) or nameof(MomentRule):
                var named = new JsonObject();
                foreach (Variant each in value.AsGodotArray())
                {
                    var resource = (Resource)each.AsGodotObject();
                    string name = resource.ResourceName.Length > 0 ? resource.ResourceName : throw new InvalidDataException($"has one of its {setting.Property} with no name (its resource's name)");
                    named.Add(name, Written(resource));
                }

                return named;
            case Variant.Type.Array:
                Variant.Type type = ItemsOf(setting).Type;
                return new JsonArray([.. value.AsGodotArray().Select(item => item.Obj is Condition part ? Written(part)
                    : item.Obj is Resource resource ? Written(resource) : Write(setting with { Type = type }, item))]);
            default:
                throw new InvalidDataException($"gives \"{setting.Property}\" a {setting.Type}, which a room's file cannot hold");
        }

        static JsonArray Array(params double[] numbers) => new([.. numbers.Select(number => new JsonNumber(number))]);
    }

    /// <summary>The path a thing finds another by that stands beside it: every thing of a room stands beside the others.</summary>
    private static NodePath BesideIt(string name) => new(name.Length == 0 ? "" : "../" + name);

    private static string NameOf(NodePath path)
    {
        string text = path.ToString();
        if (text.Length == 0)
            return "";
        return text.StartsWith("../", StringComparison.Ordinal) && !text[3..].StartsWith("..", StringComparison.Ordinal)
            ? text[3..]
            : throw new InvalidDataException($"names \"{text}\", which does not stand beside it");
    }

    internal static string Text(JsonValue value, string at) => ((value as JsonText) ?? throw Wrong(at, value, "is not text")).Value;

    internal static bool Flag(JsonValue value, string at) => ((value as JsonBoolean) ?? throw Wrong(at, value, "is not true or false")).Value;

    internal static double Number(JsonValue value, string at) => ((value as JsonNumber) ?? throw Wrong(at, value, "is not a number")).Value;

    private static int Whole(JsonValue value, string at)
    {
        double number = Number(value, at);
        return number == Math.Floor(number) && number is >= int.MinValue and <= int.MaxValue ? (int)number : throw Wrong(at, value, "is not a whole number");
    }

    internal static IReadOnlyList<JsonValue> Items(JsonValue value, string at) => ((value as JsonArray) ?? throw Wrong(at, value, "is not a list")).Items;

    private static IReadOnlyList<KeyValuePair<string, JsonValue>> Members(JsonValue value, string at) =>
        ((value as JsonObject) ?? throw Wrong(at, value, "is not an object")).Members;

    internal static double[] Numbers(JsonValue value, int count, string at)
    {
        IReadOnlyList<JsonValue> items = Items(value, at);
        return items.Count == count ? [.. items.Select((item, index) => Number(item, $"{at}[{index}]"))] : throw Wrong(at, value, $"is not {count} numbers");
    }

    internal static Vector2I Cell(JsonValue value, string at)
    {
        int[] numbers = [.. Items(value, at).Select((item, index) => Whole(item, $"{at}[{index}]"))];
        return numbers.Length == 2 ? new Vector2I(numbers[0], numbers[1]) : throw Wrong(at, value, "is not 2 numbers");
    }

    private static Rect2I Rectangle(JsonValue value, string at)
    {
        int[] numbers = [.. Items(value, at).Select((item, index) => Whole(item, $"{at}[{index}]"))];
        return numbers.Length == 4 ? new Rect2I(numbers[0], numbers[1], numbers[2], numbers[3]) : throw Wrong(at, value, "is not 4 numbers");
    }
}
