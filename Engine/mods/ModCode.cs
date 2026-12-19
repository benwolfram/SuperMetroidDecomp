using Engine.Content;
using Rebirth.Scripting;

namespace Engine.Mods;

/// <summary>
/// The code of the mods laid over the assets (#4979): each folder laid has its own, apart from the others', opened when a
/// file of it is first asked for. What is laid changing begins another, and what was made from this one keeps it.
/// </summary>
public sealed class ModCode
{
#if TOOLS
    // The editor loads the game's assembly from memory, so .NET knows no folder to find Luau's library in beside it. An
    // exported game has it linked in, and asks for none.
    static ModCode()
    {
        // Found once, as code is let go of after Godot has closed.
        string folder = Godot.ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Debug/");
        nint library = System.Runtime.InteropServices.NativeLibrary.Load(folder + (OperatingSystem.IsWindows() ? "rebirth_luau.dll" : "librebirth_luau.so"));
        System.Runtime.InteropServices.NativeLibrary.SetDllImportResolver(typeof(LuauMod).Assembly, (_, _, _) => library);
    }
#endif

    private readonly Dictionary<string, ModThings> _byFolder = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, (ModThings Things, int Module)> _files = new(StringComparer.Ordinal);

    /// <summary>
    /// The functions of the file of code at <paramref name="path"/>, held by the folder at <paramref name="folder"/> as
    /// <paramref name="file"/>, run as <c>require</c> runs it, so that a file one file requires and another loads is one;
    /// <paramref name="source"/> gives the text of each file of the folder's code by its path (#5242).
    /// </summary>
    /// <exception cref="ModCodeException">The code cannot be run.</exception>
    internal (ModThings Things, int Module) Load(string path, string folder, string file, Func<string, string> source)
    {
        if (_files.TryGetValue(file, out (ModThings Things, int Module) loaded))
            return loaded;
        if (!_byFolder.TryGetValue(folder, out ModThings? things))
            _byFolder[folder] = things = new ModThings(folder, source);
        loaded = (things, things.Code.Require(path));
        _files[file] = loaded;
        return loaded;
    }

    /// <summary>Lets go of what code was given of things that are gone, as a room and what stood in it go.</summary>
    internal void LetGoOfGone()
    {
        foreach (ModThings things in _byFolder.Values)
            things.LetGoOfGone();
    }
}

/// <summary>One of the game's functions, as a mod's code calls it: what it was given, the thing it is called on first, and where its results go; how many there are.</summary>
internal delegate int OfferedToMods(ModThings mod, ReadOnlySpan<ModValue> given, Span<ModValue> results);

/// <summary>One mod's code, and the game's things it knows, each by its handle.</summary>
public sealed class ModThings
{
    /// <summary>
    /// The version of what the game offers mods' code, which a mod's manifest says its code is written for: one more with
    /// every change that code written for the one before would not bear.
    /// </summary>
    public const int Api = 1;

    private readonly Dictionary<int, object> _things = [];
    private readonly Dictionary<object, ModHandle> _handles = new(ReferenceEqualityComparer.Instance);

    /// <summary>
    /// Opens the code of the mod laid from the folder at <paramref name="folder"/>, offering it what each kind of thing does
    /// for code (<see cref="ModApi"/>); <paramref name="source"/> gives the text of each of its files of code by its path, as
    /// <c>require</c> asks for one (#5242).
    /// </summary>
    public ModThings(string folder, Func<string, string> source)
        : this(folder, source, HungScript.Watch)
    {
    }

    /// <summary>Opens it with <paramref name="goesOn"/> told how long a call of it goes on (<see cref="LuauMod"/>): for code run off the game's own thread (#5242).</summary>
    public ModThings(string folder, Func<string, string> source, Action<LuauMod, long?> goesOn)
    {
        Source = source;
        Code = new LuauMod(folder, goesOn, source);
        ModApi.OfferTo(this);
    }

    /// <summary>The text of each of the mod's files of code, by its path.</summary>
    public Func<string, string> Source { get; }

    /// <summary>The code.</summary>
    public LuauMod Code { get; }

    /// <summary>The code's side of <paramref name="thing"/>, whose functions are those of the file of code numbered <paramref name="module"/>, laid over those offered things of <paramref name="kind"/>.</summary>
    public ModHandle Add(int module, string kind, object thing)
    {
        ModHandle handle = Code.Make(module, kind);
        _things.Add(handle.Number, thing);
        _handles[thing] = handle;
        return handle;
    }

    /// <summary>The value code is given for <paramref name="thing"/>, the same for as long as the thing is there; none for what code knows nothing of.</summary>
    public ModValue HandleOf(object? thing) =>
        thing is null || ModApi.KindOf(thing) is not { } kind ? ModValue.Nil
            : ModValue.Of(_handles.TryGetValue(thing, out ModHandle known) ? known : Add(module: 0, kind, thing));

    /// <summary>Forgets a thing that is gone.</summary>
    public void Remove(ModHandle handle)
    {
        if (_things.Remove(handle.Number, out object? thing))
            _handles.Remove(thing);
        Code.Forget(handle);
    }

    /// <summary>Forgets every thing Godot has let go of.</summary>
    internal void LetGoOfGone()
    {
        foreach ((int number, object thing) in _things.ToArray())
        {
            if (IsGone(thing))
                Remove(new ModHandle(number));
        }
    }

    private static bool IsGone(object thing) => thing is Godot.GodotObject made && !Godot.GodotObject.IsInstanceValid(made);

    /// <summary>The thing a value the code gave is.</summary>
    /// <exception cref="ArgumentException">It is a thing of another kind, or one that is gone.</exception>
    public T The<T>(ModValue value)
        where T : class
    {
        object thing = _things[value.Thing.Number];
        if (IsGone(thing))
            throw new ArgumentException($"The {ModApi.KindOf(thing)} is gone.");
        return thing as T ?? throw new ArgumentException($"Another kind of thing than a {ModApi.KindOf(thing)} is wanted here.");
    }

    /// <summary>The thing the value at <paramref name="at"/> of those the code gave is.</summary>
    /// <exception cref="ArgumentException">Fewer were given, or it is no such thing: as where a method is called with "." for ":".</exception>
    internal T The<T>(ReadOnlySpan<ModValue> given, int at)
        where T : class => The<T>(ModValues.At(given, at));

    /// <summary>Offers the code a function of things of <paramref name="kind"/>.</summary>
    internal void Offer(string kind, string name, OfferedToMods function) =>
        Code.Offer(kind, name, (given, results) => function(this, given, results));

    /// <summary>Has the code know of things of <paramref name="kind"/>, which have no function of the game's.</summary>
    internal void Know(string kind) => Code.Know(kind);
}

/// <summary>What generated code does with the values that cross (<see cref="ModApi"/>).</summary>
internal static class ModValues
{
    /// <summary>The value at <paramref name="at"/>.</summary>
    /// <exception cref="ArgumentException">Fewer were given.</exception>
    public static ModValue At(ReadOnlySpan<ModValue> values, int at) =>
        at < values.Length ? values[at] : throw new ArgumentException($"{at + 1} values are wanted, and {values.Length} were given.");

    /// <summary>Whether no value was given at <paramref name="at"/>, or nil was.</summary>
    public static bool IsAbsent(ReadOnlySpan<ModValue> values, int at) => at >= values.Length || values[at].Kind == ModValueKind.Nil;

    /// <summary>The whole number a value is.</summary>
    /// <exception cref="ArgumentException">It is not whole.</exception>
    public static int WholeNumber(ModValue value) => checked((int)LongNumber(value));

    /// <inheritdoc cref="WholeNumber"/>
    public static long LongNumber(ModValue value) =>
        value.Number == Math.Floor(value.Number) ? checked((long)value.Number) : throw new ArgumentException($"A whole number is wanted, and {value.Number} was given.");

    /// <summary>Every value given from <paramref name="first"/> on, as a last parameter takes them (<c>params ModValue[]</c>).</summary>
    public static ModValue[] Rest(ReadOnlySpan<ModValue> given, int first) => first < given.Length ? given[first..].ToArray() : [];

    /// <summary>A table of the values of <paramref name="items"/>, by 1 to their count: a list as code holds one.</summary>
    public static ModValue Listed<T>(IEnumerable<T> items, Func<T, ModValue> crossed) =>
        ModValue.Of([.. items.Select((item, at) => new KeyValuePair<ModValue, ModValue>(ModValue.Of((double)(at + 1)), crossed(item)))]);

    /// <summary>A table of the values of <paramref name="items"/>, by their keys: text keyed as code keys it.</summary>
    public static ModValue Keyed<T>(IEnumerable<KeyValuePair<string, T>> items, Func<T, ModValue> crossed) =>
        ModValue.Of([.. items.Select(item => new KeyValuePair<ModValue, ModValue>(ModValue.Of(item.Key), crossed(item.Value)))]);

    /// <summary>The list a table code gave holds: its values by 1 to their count, and nothing else.</summary>
    /// <exception cref="ArgumentException">It is no table, or not a list.</exception>
    public static List<T> ListOf<T>(ModValue value, Func<ModValue, T> read)
    {
        if (value.Kind != ModValueKind.Table)
            throw new ArgumentException($"A list is wanted, and a {value.Kind} was given.");
        var items = new T[value.Entries.Count];
        foreach ((ModValue key, ModValue item) in value.Entries)
        {
            if (key.Kind != ModValueKind.Number || key.Number != Math.Floor(key.Number) || key.Number < 1 || key.Number > items.Length)
                throw new ArgumentException($"A list is wanted, its values by 1 to their count, and a table with the key {Said(key)} was given.");
            items[(int)key.Number - 1] = read(item);
        }

        return [.. items];
    }

    /// <summary>The values a table code gave holds by text, each by its key.</summary>
    /// <exception cref="ArgumentException">It is no table, or has a key that is not text.</exception>
    public static Dictionary<string, T> KeyedOf<T>(ModValue value, Func<ModValue, T> read)
    {
        if (value.Kind != ModValueKind.Table)
            throw new ArgumentException($"A table keyed by text is wanted, and a {value.Kind} was given.");
        var items = new Dictionary<string, T>(StringComparer.Ordinal);
        foreach ((ModValue key, ModValue item) in value.Entries)
        {
            if (key.Kind != ModValueKind.Text)
                throw new ArgumentException($"A table keyed by text is wanted, and one with the key {Said(key)} was given.");
            items[key.Text] = read(item);
        }

        return items;
    }

    /// <summary>The fields of a table code gave for a record of <paramref name="record"/>, each by its name.</summary>
    /// <exception cref="ArgumentException">It is no table, or has a key that is not text.</exception>
    public static Dictionary<string, ModValue> FieldsOf(ModValue value, string record)
    {
        if (value.Kind != ModValueKind.Table)
            throw new ArgumentException($"A {record} is wanted, and a {value.Kind} was given.");
        var fields = new Dictionary<string, ModValue>(StringComparer.Ordinal);
        foreach ((ModValue key, ModValue field) in value.Entries)
            fields[key.Kind == ModValueKind.Text ? key.Text : throw new ArgumentException($"A {record} has fields named by text, and one was given the key {Said(key)}.")] = field;
        return fields;
    }

    /// <summary>The field <paramref name="name"/> of a record of <paramref name="record"/>, which it must have.</summary>
    /// <exception cref="ArgumentException">It has none.</exception>
    public static ModValue Field(Dictionary<string, ModValue> fields, string name, string record) =>
        fields.TryGetValue(name, out ModValue field) && field.Kind != ModValueKind.Nil ? field : throw new ArgumentException($"A {record} has a field \"{name}\", and this one has none.");

    /// <summary>Whether a record has no field <paramref name="name"/>, or nil there.</summary>
    public static bool Lacks(Dictionary<string, ModValue> fields, string name) => !fields.TryGetValue(name, out ModValue field) || field.Kind == ModValueKind.Nil;

    private static string Said(ModValue key) => key.Kind switch
    {
        ModValueKind.Text => $"\"{key.Text}\"",
        ModValueKind.Number => key.Number.ToString(System.Globalization.CultureInfo.InvariantCulture),
        _ => key.Kind.ToString(),
    };

    /// <summary>The word a choice is to code: its name in lower-case words joined by underscores, as files write it.</summary>
    public static ModValue Word<T>(T choice)
        where T : struct, Enum => ModValue.Of(World.PlacedKind.SnakeCase(choice.ToString()));

    /// <summary>The choice a word is.</summary>
    /// <exception cref="ArgumentException">It is none of them.</exception>
    public static T Choice<T>(ModValue value)
        where T : struct, Enum
    {
        foreach (T choice in Enum.GetValues<T>())
        {
            if (World.PlacedKind.SnakeCase(choice.ToString()) == value.Text)
                return choice;
        }

        throw new ArgumentException($"\"{value.Text}\" is none of {string.Join(", ", Enum.GetValues<T>().Select(choice => World.PlacedKind.SnakeCase(choice.ToString())))}.");
    }
}

/// <summary>
/// The code of one thing that stands in for a mod's (<see cref="ModStandInAttribute"/>): the functions of the file of code
/// its data names, each looked for once, and the thing's own side in it.
/// </summary>
public sealed class ModPart
{
    private readonly Dictionary<string, int?> _functions = new(StringComparer.Ordinal);
    private readonly int _module;
    private readonly string _file;
    private readonly ModValue _self;

    /// <summary>The code in <paramref name="content"/>'s file <paramref name="file"/> for <paramref name="thing"/>, a control scheme where <paramref name="forControls"/>.</summary>
    /// <exception cref="ContentException">No mod laid over the assets holds the file.</exception>
    /// <exception cref="ModCodeException">The code cannot be run.</exception>
    public ModPart(ContentLibrary content, string file, object thing, bool forControls = false)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentException.ThrowIfNullOrEmpty(file);
        _file = file;
        (Things, _module) = content.LoadCode(file, forControls);
        _self = ModValue.Of(Things.Add(_module, ModApi.KindOf(thing) ?? throw new ArgumentException($"A {thing.GetType().Name} is of no kind mods' code knows.", nameof(thing)), thing));
    }

    /// <summary>The things the code knows.</summary>
    public ModThings Things { get; }

    /// <summary>The thing as code is given it.</summary>
    internal ModValue Self => _self;

    /// <summary>The code's function named <paramref name="name"/>; null where it has none.</summary>
    public int? Find(string name)
    {
        if (!_functions.TryGetValue(name, out int? function))
            _functions[name] = function = Things.Code.Find(_module, name);
        return function;
    }

    /// <summary>Calls the code's function <paramref name="function"/> with the thing and then <paramref name="arguments"/>.</summary>
    public void Call(int function, ReadOnlySpan<ModValue> arguments) => Call(function, arguments, []);

    /// <summary>Calls the code's function <paramref name="function"/> with the thing and then <paramref name="arguments"/>, and gives how many results it wrote.</summary>
    /// <exception cref="ModCodeException">The code failed.</exception>
    public int Call(int function, ReadOnlySpan<ModValue> arguments, Span<ModValue> results)
    {
        Span<ModValue> given = new ModValue[arguments.Length + 1];
        given[0] = _self;
        arguments.CopyTo(given[1..]);
        return Things.Code.Call(function, given, results);
    }

    /// <summary>The failure of code that gives no function <paramref name="name"/>, without which it can do nothing.</summary>
    public ModCodeException Lacks(string name) => new(Things.Code.Mod, $"{_file}:1: gives no function \"{name}\"");

    /// <summary>The thing is gone, and its side with it.</summary>
    public void LetGo() => Things.Remove(_self.Thing);
}
