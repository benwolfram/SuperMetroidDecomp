namespace Engine.Mods;

/// <summary>
/// Things of this class are known to mods' code (#4979), as things of the kind <paramref name="name"/>: whatever of the
/// class and its bases is marked <see cref="ForModsAttribute"/> is theirs. What joins the two is written from the marks by
/// <c>core/Rebirth.Mods.Generator</c>, and the types and the reference of it with them.
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class ModKindAttribute(string name) : Attribute
{
    /// <summary>What code and its reference call the kind.</summary>
    public string Name { get; } = name;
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
