using Godot;

namespace Engine.Tests;

/// <summary>
/// The checkout the test project is in: the test project is a folder of <c>Tests</c>, so the repository's root is two
/// folders above it. The checks reach the recordings, fixtures, documents and mods the repository keeps through it.
/// </summary>
public static class RepositoryFolder
{
    /// <summary>The repository's root.</summary>
    public static string Root => Path.GetFullPath(Path.Combine(ProjectSettings.GlobalizePath("res://"), "..", ".."));

    /// <summary>The path of <paramref name="parts"/> from the repository's root.</summary>
    public static string Of(params string[] parts) => Path.GetFullPath(Path.Combine([Root, .. parts]));
}
