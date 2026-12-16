namespace Rebirth.Shared;

/// <summary>
/// No mod reaches this: a class of data that is written to files none of which a mod gives, or a list of names none of a
/// mod's data or code uses. It is left out of the reference of what mods reach (docs/mod-api), where the build would
/// otherwise fail on finding nothing that leads to it (#5074).
/// </summary>
/// <param name="because">Why no mod reaches it.</param>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class NotForModsAttribute(string because) : Attribute
{
    /// <summary>Why no mod reaches it.</summary>
    public string Because { get; } = because;
}
