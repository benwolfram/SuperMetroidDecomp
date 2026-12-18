namespace MovieTrace;

/// <summary>Where the movie-trace tools read and write: the repository's Tests folder and the Godot game.</summary>
internal static class Paths
{
    public static readonly string Repository = Path.GetFullPath(Path.Combine(Legacy.Folder(), "..", "..", ".."));
    public static readonly string Tests = Path.Combine(Repository, "Tests");
    public static readonly string Game = Path.Combine(Repository, "Game", "game");
    public static readonly string Tables = Path.Combine(Legacy.Folder(), "cartridge-tables.json");
}
