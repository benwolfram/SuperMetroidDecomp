namespace Rebirth.Json;

/// <summary>
/// A class written to and read from JSON. The class is <c>partial</c>, and the generator adds to it
/// <c>Serialize()</c>, which writes it, and <c>Deserialize(string)</c>, which fills it from what was written.
/// </summary>
/// <remarks>
/// Every settable property the class declares is written and read, unless it is marked <see cref="JsonIgnoreAttribute"/>,
/// and with it those of the serializable classes it derives from. A property's type is a primitive, a string, an enum, a
/// collection of them (an array, a list or a dictionary), a class marked <see cref="JsonSerializableAttribute"/>, or a
/// type that names its own converter (<see cref="JsonConverterAttribute"/>). Each property is named in snake case
/// (<c>PadClosingSound</c> is <c>pad_closing_sound</c>) unless <see cref="JsonNameAttribute"/> names it otherwise.
/// A property whose type is nullable may be missing, and is not written while it is null; any other must be there.
/// A name the class does not have is an error, unless the class is marked <see cref="JsonTolerantAttribute"/>.
/// </remarks>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class JsonSerializableAttribute : Attribute;

/// <summary>
/// What a serializable class is (<see cref="JsonSerializableAttribute"/>): written as one JSON document and read from one.
/// The generator gives it every class marked so that derives from no other.
/// </summary>
public interface IJsonDocument
{
    /// <summary>This, written as JSON.</summary>
    string Serialize();

    /// <summary>Fills this from <paramref name="json"/>, as <see cref="Serialize"/> writes it.</summary>
    /// <exception cref="JsonReadException">The JSON is not what this is written as.</exception>
    void Deserialize(string json);
}

/// <summary>How a serializable class's property names and enum values are written.</summary>
public enum JsonCase
{
    /// <summary>In snake case: <c>PadClosingSound</c> is <c>pad_closing_sound</c>. What a class is written in unless it says otherwise.</summary>
    Snake,

    /// <summary>As the code declares them, <c>PadClosingSound</c>: for files players already hold that were written so.</summary>
    Pascal,
}

/// <summary>
/// The case a serializable class's property names and enum values are written in, where it is not snake case. A
/// dictionary's text keys are written as they are, whatever the case.
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class JsonNamingAttribute(JsonCase naming) : Attribute
{
    /// <summary>The case.</summary>
    public JsonCase Naming { get; } = naming;
}

/// <summary>A property of a serializable class that is neither written nor read.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class JsonIgnoreAttribute : Attribute;

/// <summary>The name a property is written under, where it is not its name in snake case.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class JsonNameAttribute(string name) : Attribute
{
    /// <summary>The name written.</summary>
    public string Name { get; } = name;
}

/// <summary>
/// A serializable class read from JSON it does not wholly describe, such as a web service's answer: a name it does not
/// have is passed over, not an error.
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class JsonTolerantAttribute : Attribute;

/// <summary>
/// A serializable class written on one line, not indented: one of the lines of a file or a stream that holds a value a
/// line, as an input recording and the extractor's reports of its progress do. The owner's decision, 2026-12-10 (#4793).
/// A class that derives another serializable class is written as that one is, and is not marked.
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class JsonLineAttribute : Attribute;

/// <summary>
/// A type that is written as JSON by a converter of its own: <paramref name="converter"/>, which implements
/// <see cref="IJsonConverter{T}"/> for it.
/// </summary>
[AttributeUsage(AttributeTargets.Struct | AttributeTargets.Class, Inherited = false)]
public sealed class JsonConverterAttribute(Type converter) : Attribute
{
    /// <summary>The converter.</summary>
    public Type Converter { get; } = converter;
}

/// <summary>How a type that names its own converter (<see cref="JsonConverterAttribute"/>) is written and read.</summary>
public interface IJsonConverter<T>
{
    /// <summary>Writes <paramref name="value"/>.</summary>
    static abstract void Write(JsonWriter writer, T value);

    /// <summary>Reads the value the reader is at.</summary>
    static abstract T Read(JsonReader reader);
}
