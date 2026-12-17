using System.Globalization;
using System.Text;

namespace Rebirth.Json;

/// <summary>
/// Reads JSON from a string, value by value. Comments (<c>//</c> to the end of the line, and <c>/* */</c>) are passed
/// over as space, and a comma may follow an object's or an array's last value. Every failure names where in the JSON it
/// is, as a path of names and indexes, and its line.
/// </summary>
public sealed class JsonReader(string text)
{
    private readonly string _text = text ?? throw new ArgumentNullException(nameof(text));
    private int _at;

    /// <summary>The line at <see cref="_counted"/>, the place in the text its lines have been counted up to.</summary>
    private int _line = 1;
    private int _counted;

    /// <summary>
    /// The line the reader is on, counting from 1. Only the text passed since it was last asked for is looked at, so that
    /// asking it of every value of a long text goes through the text once.
    /// </summary>
    private int Line
    {
        get
        {
            int at = Math.Min(_at, _text.Length);
            _line += _text.AsSpan(_counted, at - _counted).Count('\n');
            _counted = at;
            return _line;
        }
    }

    /// <summary>For each object or array open: in an object the name of the property being read, in an array its index.</summary>
    private readonly List<(bool IsObject, string Name, int Index, bool Started)> _open = [];

    /// <summary>Where the reader is, as a path of names and indexes such as <c>pictures.samus[2]</c>; empty at the top.</summary>
    public string Path
    {
        get
        {
            var path = new StringBuilder();
            foreach ((bool isObject, string name, int index, bool started) in _open)
            {
                if (!started)
                    break;
                if (isObject)
                    path.Append(path.Length == 0 ? "" : ".").Append(name);
                else
                    path.Append('[').Append(index.ToString(CultureInfo.InvariantCulture)).Append(']');
            }

            return path.ToString();
        }
    }

    /// <summary>Opens the object the reader is at.</summary>
    public void BeginObject()
    {
        Expect('{', "is not an object");
        _open.Add((true, "", 0, false));
    }

    /// <summary>
    /// Moves to the open object's next property and gives its name, or closes the object and returns false at its end.
    /// </summary>
    public bool NextProperty(out string name)
    {
        (bool isObject, _, _, bool started) = _open[^1];
        if (!isObject)
            throw new InvalidOperationException("No object is open.");
        if (!NextMember('}', started))
        {
            name = "";
            return false;
        }

        SkipSpace();
        if (Peek() != '"')
            throw Fail("is not followed by a name in quotes");
        name = ReadQuoted();
        SkipSpace();
        if (Peek() != ':')
            throw Fail($"has no \":\" after the name \"{name}\"");
        _at++;
        _open[^1] = (true, name, 0, true);
        return true;
    }

    /// <summary>Opens the array the reader is at.</summary>
    public void BeginArray()
    {
        Expect('[', "is not a list");
        _open.Add((false, "", -1, false));
    }

    /// <summary>Moves to the open array's next item, or closes the array and returns false at its end.</summary>
    public bool NextItem()
    {
        (bool isObject, _, int index, bool started) = _open[^1];
        if (isObject)
            throw new InvalidOperationException("No array is open.");
        if (!NextMember(']', started))
            return false;
        _open[^1] = (false, "", index + 1, true);
        return true;
    }

    /// <summary>Whether the value next is text: for a converter of a value written either as text or otherwise.</summary>
    public bool AtString()
    {
        SkipSpace();
        return Peek() == '"';
    }

    /// <summary>Reads text.</summary>
    public string ReadString()
    {
        SkipSpace();
        return Peek() == '"' ? ReadQuoted() : throw Fail("is not text");
    }

    /// <summary>Reads true or false.</summary>
    public bool ReadBoolean()
    {
        SkipSpace();
        if (Word("true"))
            return true;
        if (Word("false"))
            return false;
        throw Fail("is not true or false");
    }

    /// <summary>Reads null if the reader is at it, and says whether it was.</summary>
    public bool ReadNull()
    {
        SkipSpace();
        return Word("null");
    }

    /// <summary>Reads a whole number from <paramref name="least"/> to <paramref name="most"/>.</summary>
    public long ReadInteger(long least, long most)
    {
        string number = NumberText();
        if (!long.TryParse(number, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out long value))
            throw Fail($"is {number}, which is not a whole number");
        return value >= least && value <= most ? value : throw Fail($"is {number}, which is not from {least} to {most}");
    }

    /// <summary>Reads a whole number that is not negative, up to <paramref name="most"/>.</summary>
    public ulong ReadUnsigned(ulong most)
    {
        string number = NumberText();
        if (!ulong.TryParse(number, NumberStyles.None, CultureInfo.InvariantCulture, out ulong value))
            throw Fail($"is {number}, which is not a whole number of 0 or more");
        return value <= most ? value : throw Fail($"is {number}, which is more than {most}");
    }

    /// <summary>Reads a number.</summary>
    public double ReadDouble() =>
        double.TryParse(NumberText(), NumberStyles.Float, CultureInfo.InvariantCulture, out double value) && double.IsFinite(value)
            ? value : throw Fail("is not a number");

    /// <summary>Reads a number.</summary>
    public float ReadSingle() =>
        float.TryParse(NumberText(), NumberStyles.Float, CultureInfo.InvariantCulture, out float value) && float.IsFinite(value)
            ? value : throw Fail("is not a number");

    /// <summary>Reads a number exactly.</summary>
    public decimal ReadDecimal() =>
        decimal.TryParse(NumberText(), NumberStyles.Float, CultureInfo.InvariantCulture, out decimal value)
            ? value : throw Fail("is not a number");

    /// <summary>Reads the value the reader is at whole, whatever it is.</summary>
    public JsonValue ReadValue()
    {
        SkipSpace();
        int line = Line;
        switch (Peek())
        {
            case '{':
                var members = new JsonObject { Line = line };
                BeginObject();
                while (NextProperty(out string name))
                {
                    if (members[name] is not null)
                        throw Twice();
                    members.Add(name, ReadValue());
                }

                return members;
            case '[':
                var items = new List<JsonValue>();
                BeginArray();
                while (NextItem())
                    items.Add(ReadValue());
                return new JsonArray(items) { Line = line };
            case '"':
                return new JsonText(ReadQuoted()) { Line = line };
            default:
                return Word("true") ? new JsonBoolean(true) { Line = line }
                    : Word("false") ? new JsonBoolean(false) { Line = line }
                    : Word("null") ? new JsonNull { Line = line }
                    : new JsonNumber(NumberText()) { Line = line };
        }
    }

    /// <summary>Passes over the value the reader is at, whatever it is.</summary>
    public void SkipValue()
    {
        SkipSpace();
        switch (Peek())
        {
            case '{':
                BeginObject();
                while (NextProperty(out _))
                    SkipValue();
                break;
            case '[':
                BeginArray();
                while (NextItem())
                    SkipValue();
                break;
            case '"':
                ReadQuoted();
                break;
            default:
                if (!Word("true") && !Word("false") && !Word("null"))
                    NumberText();
                break;
        }
    }

    /// <summary>Checks that nothing but space follows the value read.</summary>
    public void End()
    {
        SkipSpace();
        if (_at < _text.Length)
            throw Fail("is followed by more than space");
    }

    /// <summary>A failure of the value the reader is at: <paramref name="what"/> says what is wrong with it.</summary>
    public JsonReadException Fail(string what) => new(Path, Line, what);

    /// <summary>The failure of a property its object does not have, which the reader is at.</summary>
    public JsonReadException Unknown() => Fail("is not a value that belongs here");

    /// <summary>The failure of the object just read, which lacks a property it must have.</summary>
    public JsonReadException Missing(string name) => Fail($"has no value named \"{name}\"");

    /// <summary>The failure of a property given a second time in its object, which the reader is at.</summary>
    public JsonReadException Twice() => Fail("is given twice");

    /// <summary>
    /// Moves past the comma before the open object's or array's next member, if there is one; at its end, closes it and
    /// returns false. A comma may follow the last member.
    /// </summary>
    private bool NextMember(char close, bool started)
    {
        SkipSpace();
        if (started)
        {
            if (Peek() == close)
                return Close();
            if (Peek() != ',')
                throw Fail($"is not followed by \",\" or \"{close}\"");
            _at++;
            SkipSpace();
        }

        return Peek() == close ? Close() : true;

        bool Close()
        {
            _at++;
            _open.RemoveAt(_open.Count - 1);
            return false;
        }
    }

    private void Expect(char letter, string otherwise)
    {
        SkipSpace();
        if (Peek() != letter)
            throw Fail(otherwise);
        _at++;
    }

    /// <summary>The letter the reader is at, or \0 at the end.</summary>
    private char Peek() => _at < _text.Length ? _text[_at] : '\0';

    private bool Word(string word)
    {
        if (string.CompareOrdinal(_text, _at, word, 0, word.Length) != 0)
            return false;
        int after = _at + word.Length;
        if (after < _text.Length && char.IsAsciiLetterOrDigit(_text[after]))
            return false;
        _at = after;
        return true;
    }

    /// <summary>The text of the number the reader is at, as JSON writes numbers.</summary>
    private string NumberText()
    {
        SkipSpace();
        int start = _at;
        if (Peek() == '-')
            _at++;
        int digits = _at;
        while (char.IsAsciiDigit(Peek()))
            _at++;
        if (_at == digits)
        {
            _at = start;
            throw Fail("is not a number");
        }

        if (Peek() == '.')
        {
            _at++;
            int fraction = _at;
            while (char.IsAsciiDigit(Peek()))
                _at++;
            if (_at == fraction)
                throw Fail("is not a number");
        }

        if (Peek() is 'e' or 'E')
        {
            _at++;
            if (Peek() is '+' or '-')
                _at++;
            int exponent = _at;
            while (char.IsAsciiDigit(Peek()))
                _at++;
            if (_at == exponent)
                throw Fail("is not a number");
        }

        return _text[start.._at];
    }

    /// <summary>Reads the text in quotes the reader is at, undoing its escapes.</summary>
    private string ReadQuoted()
    {
        _at++;
        var value = new StringBuilder();
        while (true)
        {
            if (_at >= _text.Length)
                throw Fail("has text with no closing quote");
            char letter = _text[_at++];
            if (letter == '"')
                return value.ToString();
            if (letter < ' ')
                throw Fail("has text with a control character in it");
            if (letter != '\\')
            {
                value.Append(letter);
                continue;
            }

            char escaped = _at < _text.Length ? _text[_at++] : '\0';
            switch (escaped)
            {
                case '"': value.Append('"'); break;
                case '\\': value.Append('\\'); break;
                case '/': value.Append('/'); break;
                case 'b': value.Append('\b'); break;
                case 'f': value.Append('\f'); break;
                case 'n': value.Append('\n'); break;
                case 'r': value.Append('\r'); break;
                case 't': value.Append('\t'); break;
                case 'u':
                    if (_at + 4 > _text.Length
                        || !ushort.TryParse(_text.AsSpan(_at, 4), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out ushort code))
                        throw Fail("has text with an escape \\u not followed by four hexadecimal digits");
                    value.Append((char)code);
                    _at += 4;
                    break;
                default:
                    throw Fail($"has text with an unknown escape \\{escaped}");
            }
        }
    }

    /// <summary>Passes over space and comments.</summary>
    private void SkipSpace()
    {
        while (_at < _text.Length)
        {
            char letter = _text[_at];
            if (letter is ' ' or '\t' or '\n' or '\r' or '﻿')
            {
                _at++;
            }
            else if (letter == '/' && _at + 1 < _text.Length && _text[_at + 1] == '/')
            {
                int end = _text.IndexOf('\n', _at);
                _at = end < 0 ? _text.Length : end + 1;
            }
            else if (letter == '/' && _at + 1 < _text.Length && _text[_at + 1] == '*')
            {
                int end = _text.IndexOf("*/", _at + 2, StringComparison.Ordinal);
                if (end < 0)
                    throw Fail("has a comment with no closing */");
                _at = end + 2;
            }
            else
            {
                return;
            }
        }
    }
}

/// <summary>JSON that could not be read as what it was read as.</summary>
/// <param name="path">Where in the JSON the failure is, as a path of names and indexes; empty at the top.</param>
/// <param name="line">The line the failure is on, counting from 1.</param>
/// <param name="what">What is wrong with the value there.</param>
public sealed class JsonReadException(string path, int line, string what)
    : Exception($"{(path.Length == 0 ? "The JSON" : $"\"{path}\"")} {what} (line {line}).")
{
    /// <summary>What is wrong with the value there.</summary>
    public string What { get; } = what;

    /// <summary>Which of several documents laid over one another it is (<see cref="JsonLayers"/>), the first being 0; null for a document read alone.</summary>
    public int? Layer { get; init; }

    /// <summary>Where in the JSON the failure is, as a path of names and indexes; empty at the top.</summary>
    public string Path { get; } = path;

    /// <summary>The line the failure is on, counting from 1.</summary>
    public int Line { get; } = line;
}
