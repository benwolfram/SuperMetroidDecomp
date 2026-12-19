namespace Rebirth.Scripting;

/// <summary>What kind of value crosses between the game and a mod's code. There are no others, whatever the language.</summary>
public enum ModValueKind
{
    /// <summary>No value.</summary>
    Nil,

    /// <summary>True or false.</summary>
    Boolean,

    /// <summary>A number.</summary>
    Number,

    /// <summary>Text.</summary>
    Text,

    /// <summary>One of the game's things, by its handle.</summary>
    Thing,

    /// <summary>A table of values, each by a key that is text or a number (#5242): how the game's typed values cross, field by field.</summary>
    Table,

    /// <summary>A function of the code, by the file it is in and its name there (#5242): what a job runs. Only code gives one.</summary>
    Function,
}

/// <summary>A value given to a mod's code, or taken from it.</summary>
public readonly record struct ModValue
{
    private readonly double _number;
    private readonly string? _text;
    private readonly IReadOnlyList<KeyValuePair<ModValue, ModValue>>? _entries;

    private ModValue(ModValueKind kind, double number, string? text, IReadOnlyList<KeyValuePair<ModValue, ModValue>>? entries = null) =>
        (Kind, _number, _text, _entries) = (kind, number, text, entries);

    /// <summary>What kind of value it is.</summary>
    public ModValueKind Kind { get; }

    /// <summary>No value.</summary>
    public static ModValue Nil => default;

    /// <summary>A number.</summary>
    public static ModValue Of(double number) => new(ModValueKind.Number, number, null);

    /// <summary>True or false.</summary>
    public static ModValue Of(bool value) => new(ModValueKind.Boolean, value ? 1 : 0, null);

    /// <summary>Text.</summary>
    public static ModValue Of(string text) => new(ModValueKind.Text, 0, text);

    /// <summary>The thing a handle names.</summary>
    public static ModValue Of(ModHandle thing) => new(ModValueKind.Thing, thing.Number, null);

    /// <summary>A table of <paramref name="entries"/>, each a key, text or a number, and a value.</summary>
    public static ModValue Of(IReadOnlyList<KeyValuePair<ModValue, ModValue>> entries)
    {
        ArgumentNullException.ThrowIfNull(entries);
        return new(ModValueKind.Table, 0, null, entries);
    }

    /// <summary>The number it is.</summary>
    public double Number => Expect(ModValueKind.Number)._number;

    /// <summary>The true or false it is.</summary>
    public bool Boolean => Expect(ModValueKind.Boolean)._number != 0;

    /// <summary>The text it is.</summary>
    public string Text => Expect(ModValueKind.Text)._text!;

    /// <summary>The handle of the thing it is.</summary>
    public ModHandle Thing => new((int)Expect(ModValueKind.Thing)._number);

    /// <summary>The function of the code it is: the file it is in, and its name there.</summary>
    public (string File, string Name) Function
    {
        get
        {
            string named = Expect(ModValueKind.Function)._text!;
            int line = named.LastIndexOf('\n');
            return (named[..line], named[(line + 1)..]);
        }
    }

    /// <summary>A function of the code, as the code gives it: its file and its name, a line between them.</summary>
    internal static ModValue OfFunction(string named) => new(ModValueKind.Function, 0, named);

    /// <summary>The entries of the table it is.</summary>
    public IReadOnlyList<KeyValuePair<ModValue, ModValue>> Entries => Expect(ModValueKind.Table)._entries!;

    /// <summary>Its number as it crosses, whatever its kind.</summary>
    internal double Crossing => _number;

    private ModValue Expect(ModValueKind kind) =>
        Kind == kind ? this : throw new ArgumentException($"A {kind} is wanted, and a {Kind} was given.");
}

/// <summary>The number a mod's code knows one of the game's things by.</summary>
public readonly record struct ModHandle(int Number);

/// <summary>One of the game's functions, as a mod's code calls it: the thing it is called on is the first argument. Gives how many results it wrote.</summary>
public delegate int ModFunction(ReadOnlySpan<ModValue> arguments, Span<ModValue> results);

/// <summary>An error in a mod's code, or one of the game's that the code brought about: its message names the file and line.</summary>
public sealed class ModCodeException(string mod, string message, Exception? inner = null) : Exception($"{mod}: {message}", inner)
{
    /// <summary>The mod whose code it is, as its code was opened.</summary>
    public string Mod { get; } = mod;

    /// <summary>What went wrong, without the mod's name: the file and line first, where the code has one.</summary>
    public string Problem { get; } = message;
}
