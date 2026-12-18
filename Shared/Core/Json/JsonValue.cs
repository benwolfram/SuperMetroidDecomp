using System.Globalization;
using System.Text;

namespace Rebirth.Json;

/// <summary>
/// A JSON value held whole, for what is free in form: the settings of a thing placed in a room, whose names are its
/// kind's, and the values a mod's code gives itself. Whatever has one form is a class the generated code reads instead.
/// </summary>
public abstract class JsonValue
{
    /// <summary>The line of its document it begins on; 0 for one made by the program.</summary>
    public int Line { get; init; }

    /// <summary>The document <paramref name="text"/>, whole.</summary>
    /// <exception cref="JsonReadException">It is not JSON, or an object of it gives a key twice.</exception>
    public static JsonValue Parse(string text)
    {
        var reader = new JsonReader(text);
        JsonValue value = reader.ReadValue();
        reader.End();
        return value;
    }

    /// <summary>The same value whatever it was written as: the same text, number, truth or null, or the same of each member in order.</summary>
    public abstract bool Same(JsonValue other);

    /// <summary>
    /// The value as JSON laid out to be read and edited by hand: each member of an object on a line of its own, indented
    /// by a space a level, and an array on one line unless it holds objects. The same text for the same value, always.
    /// </summary>
    public override string ToString()
    {
        var text = new StringBuilder();
        Write(text, 0);
        return text.ToString();
    }

    internal abstract void Write(StringBuilder text, int level);

    internal static void WriteLine(StringBuilder text, int level) => text.Append('\n').Append(' ', level);

    internal static void WriteText(StringBuilder text, string value)
    {
        var writer = new JsonWriter(indented: false);
        writer.String(value);
        text.Append(writer);
    }
}

/// <summary>An object: its members by name, in the order they were given.</summary>
public sealed class JsonObject : JsonValue
{
    private readonly List<KeyValuePair<string, JsonValue>> _members = [];

    /// <summary>The members, in order.</summary>
    public IReadOnlyList<KeyValuePair<string, JsonValue>> Members => _members;

    /// <summary>The member named <paramref name="name"/>; null where there is none.</summary>
    public JsonValue? this[string name]
    {
        get
        {
            foreach ((string key, JsonValue value) in _members)
            {
                if (key == name)
                    return value;
            }

            return null;
        }
    }

    /// <summary>Adds a member, last.</summary>
    /// <exception cref="ArgumentException">There is one of its name.</exception>
    public JsonObject Add(string name, JsonValue value)
    {
        if (this[name] is not null)
            throw new ArgumentException($"The object has a member \"{name}\" already.", nameof(name));
        _members.Add(new(name, value));
        return this;
    }

    /// <inheritdoc/>
    public override bool Same(JsonValue other) =>
        other is JsonObject same && same._members.Count == _members.Count
        && _members.Zip(same._members).All(pair => pair.First.Key == pair.Second.Key && pair.First.Value.Same(pair.Second.Value));

    internal override void Write(StringBuilder text, int level)
    {
        if (_members.Count == 0)
        {
            text.Append("{}");
            return;
        }

        text.Append('{');
        for (int at = 0; at < _members.Count; at++)
        {
            if (at > 0)
                text.Append(',');
            WriteLine(text, level + 1);
            WriteText(text, _members[at].Key);
            text.Append(": ");
            _members[at].Value.Write(text, level + 1);
        }

        WriteLine(text, level);
        text.Append('}');
    }
}

/// <summary>An array.</summary>
public sealed class JsonArray(IReadOnlyList<JsonValue> items) : JsonValue
{
    /// <summary>Its items, in order.</summary>
    public IReadOnlyList<JsonValue> Items { get; } = items ?? throw new ArgumentNullException(nameof(items));

    /// <inheritdoc/>
    public override bool Same(JsonValue other) =>
        other is JsonArray same && same.Items.Count == Items.Count && Items.Zip(same.Items).All(pair => pair.First.Same(pair.Second));

    internal override void Write(StringBuilder text, int level)
    {
        bool lines = Items.Any(static item => item is JsonObject);
        text.Append('[');
        for (int at = 0; at < Items.Count; at++)
        {
            if (at > 0)
                text.Append(lines ? "," : ", ");
            if (lines)
                WriteLine(text, level + 1);
            Items[at].Write(text, level + 1);
        }

        if (lines)
            WriteLine(text, level);
        text.Append(']');
    }
}

/// <summary>Text.</summary>
public sealed class JsonText(string value) : JsonValue
{
    /// <summary>The text.</summary>
    public string Value { get; } = value ?? throw new ArgumentNullException(nameof(value));

    /// <inheritdoc/>
    public override bool Same(JsonValue other) => other is JsonText same && same.Value == Value;

    internal override void Write(StringBuilder text, int level) => WriteText(text, Value);
}

/// <summary>A number, every digit of it as it was written.</summary>
public sealed class JsonNumber : JsonValue
{
    private readonly string _written;

    internal JsonNumber(string written) => _written = written;

    /// <summary>The number <paramref name="value"/>, written in as few digits as give it back exactly.</summary>
    public JsonNumber(double value) => _written = value.ToString("R", CultureInfo.InvariantCulture);

    /// <summary>The number.</summary>
    public double Value => double.Parse(_written, NumberStyles.Float, CultureInfo.InvariantCulture);

    /// <inheritdoc/>
    public override bool Same(JsonValue other) => other is JsonNumber same && same.Value.Equals(Value);

    internal override void Write(StringBuilder text, int level) => text.Append(_written);
}

/// <summary>True or false.</summary>
public sealed class JsonBoolean(bool value) : JsonValue
{
    /// <summary>Which it is.</summary>
    public bool Value { get; } = value;

    /// <inheritdoc/>
    public override bool Same(JsonValue other) => other is JsonBoolean same && same.Value == Value;

    internal override void Write(StringBuilder text, int level) => text.Append(Value ? "true" : "false");
}

/// <summary>Null.</summary>
public sealed class JsonNull : JsonValue
{
    /// <inheritdoc/>
    public override bool Same(JsonValue other) => other is JsonNull;

    internal override void Write(StringBuilder text, int level) => text.Append("null");
}
