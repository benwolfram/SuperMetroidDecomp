using System.Globalization;
using System.Text;

namespace Rebirth.Json;

/// <summary>
/// Writes JSON into a string builder, indented two spaces a level, with a line feed between lines: the same text from
/// the same values, on every machine.
/// </summary>
public sealed class JsonWriter
{
    private readonly StringBuilder _text = new();

    /// <summary>For each object or array open, whether it is an object and how many values it holds so far.</summary>
    private readonly Stack<(bool IsObject, int Count)> _open = new();

    /// <summary>Whether a property's name has been written and its value is next.</summary>
    private bool _afterName;

    /// <summary>Whether each name and value is written on a line of its own, indented, or all of it on one line.</summary>
    private readonly bool _indented;

    /// <summary>A writer that writes each name and value on a line of its own, indented by two spaces a level.</summary>
    public JsonWriter()
        : this(indented: true)
    {
    }

    /// <summary>
    /// A writer that writes each name and value on a line of its own, indented, when <paramref name="indented"/>
    /// holds, and otherwise all of it on one line with no spaces (<see cref="JsonLineAttribute"/>).
    /// </summary>
    public JsonWriter(bool indented) => _indented = indented;

    /// <summary>Opens an object.</summary>
    public void BeginObject()
    {
        BeforeValue();
        _text.Append('{');
        _open.Push((true, 0));
    }

    /// <summary>Closes the object open.</summary>
    public void EndObject() => End(isObject: true, '}');

    /// <summary>Opens an array.</summary>
    public void BeginArray()
    {
        BeforeValue();
        _text.Append('[');
        _open.Push((false, 0));
    }

    /// <summary>Closes the array open.</summary>
    public void EndArray() => End(isObject: false, ']');

    /// <summary>Writes the name of the object's next property; its value is written next.</summary>
    public void Name(string name)
    {
        if (_open.Count == 0 || !_open.Peek().IsObject || _afterName)
            throw new InvalidOperationException($"A name, \"{name}\", is written where none belongs.");
        NextLine();
        WriteString(name);
        _text.Append(_indented ? ": " : ":");
        _afterName = true;
    }

    /// <summary>Writes text.</summary>
    public void String(string value)
    {
        BeforeValue();
        WriteString(value);
    }

    /// <summary>Writes a whole number.</summary>
    public void Number(long value)
    {
        BeforeValue();
        _text.Append(value.ToString(CultureInfo.InvariantCulture));
    }

    /// <summary>Writes a whole number.</summary>
    public void Number(ulong value)
    {
        BeforeValue();
        _text.Append(value.ToString(CultureInfo.InvariantCulture));
    }

    /// <summary>Writes a number, as the shortest text that reads back as the same number.</summary>
    public void Number(double value)
    {
        if (!double.IsFinite(value))
            throw new InvalidOperationException($"{value} cannot be written as JSON.");
        BeforeValue();
        _text.Append(value.ToString("R", CultureInfo.InvariantCulture));
    }

    /// <summary>Writes a number, as the shortest text that reads back as the same number.</summary>
    public void Number(float value)
    {
        if (!float.IsFinite(value))
            throw new InvalidOperationException($"{value} cannot be written as JSON.");
        BeforeValue();
        _text.Append(value.ToString("R", CultureInfo.InvariantCulture));
    }

    /// <summary>Writes an exact number.</summary>
    public void Number(decimal value)
    {
        BeforeValue();
        _text.Append(value.ToString(CultureInfo.InvariantCulture));
    }

    /// <summary>Writes true or false.</summary>
    public void Boolean(bool value)
    {
        BeforeValue();
        _text.Append(value ? "true" : "false");
    }

    /// <summary>Writes null.</summary>
    public void Null()
    {
        BeforeValue();
        _text.Append("null");
    }

    /// <summary>The JSON written.</summary>
    /// <exception cref="InvalidOperationException">An object or array is still open.</exception>
    public override string ToString() =>
        _open.Count == 0 && !_afterName ? _text.ToString() : throw new InvalidOperationException("The JSON written is not finished.");

    /// <summary>Places a value: after its name in an object, on a line of its own in an array.</summary>
    private void BeforeValue()
    {
        if (_afterName)
        {
            _afterName = false;
            return;
        }

        if (_open.Count == 0)
        {
            if (_text.Length > 0)
                throw new InvalidOperationException("A second value is written after the first.");
            return;
        }

        if (_open.Peek().IsObject)
            throw new InvalidOperationException("A value is written in an object without its name.");
        NextLine();
    }

    /// <summary>Ends the line before the open object's or array's next value, and counts the value.</summary>
    private void NextLine()
    {
        (bool isObject, int count) = _open.Pop();
        if (count > 0)
            _text.Append(',');
        _open.Push((isObject, count + 1));
        if (_indented)
            _text.Append('\n').Append(' ', _open.Count * 2);
    }

    private void End(bool isObject, char close)
    {
        if (_open.Count == 0 || _open.Peek().IsObject != isObject || _afterName)
            throw new InvalidOperationException($"\"{close}\" is written where none belongs.");
        (_, int count) = _open.Pop();
        if (count > 0 && _indented)
            _text.Append('\n').Append(' ', _open.Count * 2);
        _text.Append(close);
    }

    private void WriteString(string value)
    {
        _text.Append('"');
        foreach (char letter in value)
        {
            switch (letter)
            {
                case '"': _text.Append("\\\""); break;
                case '\\': _text.Append("\\\\"); break;
                case '\n': _text.Append("\\n"); break;
                case '\r': _text.Append("\\r"); break;
                case '\t': _text.Append("\\t"); break;
                case '\b': _text.Append("\\b"); break;
                case '\f': _text.Append("\\f"); break;
                default:
                    if (letter < ' ')
                        _text.Append("\\u").Append(((int)letter).ToString("x4", CultureInfo.InvariantCulture));
                    else
                        _text.Append(letter);
                    break;
            }
        }

        _text.Append('"');
    }
}
