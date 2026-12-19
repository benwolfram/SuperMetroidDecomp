namespace Engine.Mods;

/// <summary>
/// Things of this class are known to mods' code (#4979), as things of the kind <paramref name="name"/>: whatever of the
/// class and its bases is marked <see cref="ForModsAttribute"/> is theirs. What joins the two is written from the marks by
/// <c>Shared/Generators/Mods</c>, and the types and the reference of it with them.
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class ModKindAttribute(string name) : Attribute
{
    /// <summary>What code and its reference call the kind.</summary>
    public string Name { get; } = name;
}

/// <summary>
/// Values of this record or class cross to mods' code as tables, field by field (#5242): each of its public properties
/// that crosses is a field, by its name in lower-case words joined by underscores, and its type is written out for code
/// as <paramref name="name"/>. A value code gives back is read field by field, and one lacking a field, or giving one
/// of another type, is refused, naming it.
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class ModRecordAttribute(string name) : Attribute
{
    /// <summary>What code and its reference call the record.</summary>
    public string Name { get; } = name;
}

/// <summary>
/// What code gives for things of this kind, written out as Luau's own types, for a kind whose code is given and gives tables,
/// which do not cross by themselves (<see cref="ModValues"/>): the class calls it through code of its own.
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class ModCodeTypesAttribute(string luau) : Attribute
{
    /// <summary>The types, with their comments.</summary>
    public string Luau { get; } = luau;
}

/// <summary>
/// Mods' code may ask for this member, or call it, by <paramref name="name"/>, or by its own name in lower-case words
/// joined by underscores. Its summary is what the makers of mods read.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Method)]
public sealed class ForModsAttribute(string? name = null) : Attribute
{
    /// <summary>What code calls it.</summary>
    public string? Name { get; } = name;

    /// <summary>Whether code may set the property too, by its name after <c>set_</c>.</summary>
    public bool Settable { get; init; }
}

/// <summary>
/// The code of a thing that stands in for a mod's (<see cref="ModStandInAttribute"/>) is asked this, by
/// <paramref name="name"/>, or by its own name in lower-case words joined by underscores: code without a function of the
/// name does as the base does. Its summary is what the makers of mods read.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Method)]
public sealed class AsksModsAttribute(string? name = null) : Attribute
{
    /// <summary>What code calls it.</summary>
    public string? Name { get; } = name;
}

/// <summary>
/// This class stands in for what a mod's code is: each member of its bases marked <see cref="AsksModsAttribute"/> is asked
/// of the code, through the class's own <see cref="ModPart"/>, which it names <c>Code</c>; and so is each partial method of
/// its own so marked.
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class ModStandInAttribute : Attribute;

/// <summary>
/// What data and code call things by: a class of named constants, or a choice, told of in the reference under
/// <paramref name="title"/> (#5074), with whatever else has the same one.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum, Inherited = false)]
public sealed class ModNamesAttribute(string title) : Attribute
{
    /// <summary>What the list is headed.</summary>
    public string Title { get; } = title;
}

/// <summary>
/// This names a data file, or with <paramref name="within"/> a folder of them, that mods give (#5074): its summary is what the
/// reference says of it, and <paramref name="written"/> the class it is written as; null where the summary says that.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public sealed class ModFileAttribute(Type? written, string within = "") : Attribute
{
    /// <summary>The class it is written as.</summary>
    public Type? Written { get; } = written;

    /// <summary>For a folder, what of it the files are, after its name.</summary>
    public string Within { get; } = within;
}
