namespace Engine.Content;

/// <summary>An asset or a value in it is missing, misspelt or of the wrong kind. The message names the file and what is wrong.</summary>
public sealed class ContentException(string file, string problem, Exception? cause = null) : Exception($"{file}: {problem}", cause)
{
    /// <summary>The file, by its path in the assets.</summary>
    public string File { get; } = file;

    /// <summary>What is wrong, without the file's name.</summary>
    public string Problem { get; } = problem;

    /// <summary>Where the mod laid over the assets gives what is wrong; null where that is not known, or the game's own files give it.</summary>
    public ModPlace? InMod { get; init; }
}

/// <summary>A place in a mod's files.</summary>
/// <param name="Folder">The folder laid over the assets that holds the file, as an absolute path: the mod's, or one of its options'.</param>
/// <param name="File">The file, by its path in that folder.</param>
/// <param name="Line">The line, counting from 1; 0 for the file as a whole.</param>
public sealed record ModPlace(string Folder, string File, int Line);
