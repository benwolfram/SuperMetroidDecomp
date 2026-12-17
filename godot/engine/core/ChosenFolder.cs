namespace Engine.Core;

/// <summary>What a folder the player picks holds already, of the saves and the mods (<see cref="ChosenFolder.Holds"/>).</summary>
public enum FolderHolds
{
    /// <summary>No saves and no mods.</summary>
    Nothing,

    /// <summary>The game's own saves or mods, kept there before.</summary>
    Ours,

    /// <summary>A folder of the saves' or the mods' name with other files in it, or it is such a folder itself: it is not to be touched.</summary>
    Others,
}

/// <summary>
/// The folder of the player's own that the saves and the mods are kept in, where the player chooses one (#5091): on
/// Android, which deletes the game's own folder as the game is uninstalled. What was chosen, or that the player went on
/// without, is recorded in the game's own folder, and goes with it: a game installed again asks again, and goes on with
/// what it finds in the folder chosen.
/// </summary>
public sealed class ChosenFolder
{
    /// <summary>The record of the folder chosen, empty where the player went on without one, and the mark that the player asked to choose again.</summary>
    private const string RecordFile = "saves_folder.txt", AskFile = "saves_folder.ask";

    /// <summary>The ending of the name of saves or mods set aside for others.</summary>
    private const string SetAside = ".replaced";

    /// <summary>What is kept in the folder: the saves and the mods, each a folder in it.</summary>
    private static readonly string[] Kept = [Input.InputRecording.SavesFolder, Content.InstalledMods.Folder];

    private readonly string _record, _ask;

    /// <summary>The choice recorded in <paramref name="game"/>, the game's own folder.</summary>
    public ChosenFolder(string game)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(game);
        Game = Path.GetFullPath(game);
        _record = Path.Combine(Game, RecordFile);
        _ask = Path.Combine(Game, AskFile);
    }

    /// <summary>The game's own folder, where the saves and the mods are while no other is chosen.</summary>
    public string Game { get; }

    /// <summary>The folder chosen; null while there is none.</summary>
    public string? Folder => File.Exists(_record) && File.ReadAllText(_record) is { Length: > 0 } folder ? folder : null;

    /// <summary>Whether the player has answered: chosen a folder, or gone on without one.</summary>
    public bool IsAnswered => File.Exists(_record);

    /// <summary>Whether the player asked, from the options, to choose as the game next starts.</summary>
    public bool IsAskedAgain => File.Exists(_ask);

    /// <summary>Has the game ask as it next starts.</summary>
    public void AskAgain() => File.WriteAllText(_ask, "");

    /// <summary>Goes on with what was chosen before.</summary>
    public void KeepAsItIs() => File.Delete(_ask);

    /// <summary>Goes on with the game's own folder. What is in a folder chosen before stays there.</summary>
    public void GoWithout() => Record("");

    /// <summary>What <paramref name="folder"/> holds, for the saves and the mods now in <paramref name="from"/> to be moved into it.</summary>
    public static FolderHolds Holds(string folder, string from)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(folder);
        ArgumentException.ThrowIfNullOrWhiteSpace(from);
        string picked = Path.GetFullPath(folder) + Path.DirectorySeparatorChar;
        if (IsOurs(folder) || Kept.Any(name => picked.StartsWith(Path.GetFullPath(Path.Combine(from, name)) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)))
            return FolderHolds.Others;
        string[] held = [.. Kept.Select(name => Path.Combine(folder, name)).Where(HasFiles)];
        return held.Length == 0 ? FolderHolds.Nothing : held.All(IsOurs) ? FolderHolds.Ours : FolderHolds.Others;
    }

    /// <summary>Whether <paramref name="from"/> holds saves or mods.</summary>
    public static bool HoldsAny(string from) => Kept.Any(name => HasFiles(Path.Combine(from, name)));

    /// <summary>
    /// Keeps the saves and the mods in <paramref name="folder"/> from now on: those now in <paramref name="from"/> are moved
    /// into it. Where it holds some of the game's already, the game goes on with those (<paramref name="withTheirs"/>) or
    /// with its own, and the others are kept in the folder under another name. All of it is copied before the choice is
    /// recorded, and taken away from <paramref name="from"/> only after, so that a move cut short loses nothing.
    /// </summary>
    /// <exception cref="IOException">A file could not be read, written or removed.</exception>
    /// <exception cref="UnauthorizedAccessException">The game has no access to the folder.</exception>
    public void MoveInto(string folder, string from, bool withTheirs)
    {
        if (Holds(folder, from) == FolderHolds.Others)
            throw new InvalidOperationException($"{folder} holds another program's files, or is in what is to be moved.");
        string[] moved = [.. Kept.Where(name => HasFiles(Path.Combine(from, name)))];
        if (!withTheirs && moved.Length > 0)
        {
            // Saves and mods go together: none of the folder's are left to be played with the game's.
            foreach (string there in Kept.Select(name => Path.Combine(folder, name)).Where(HasFiles))
                Directory.Move(there, Aside(there));
        }

        foreach (string name in moved)
        {
            string there = Path.Combine(folder, name);
            PlayerFiles.Copy(Path.Combine(from, name), withTheirs ? Aside(there) : there);
        }

        Record(Path.GetFullPath(folder));
        foreach (string name in moved)
            Directory.Delete(Path.Combine(from, name), recursive: true);
    }

    private void Record(string folder)
    {
        File.WriteAllText(_record, folder);
        File.Delete(_ask);
    }

    /// <summary>The first name free for what is at <paramref name="place"/> to be set aside under.</summary>
    private static string Aside(string place)
    {
        string aside = place + SetAside;
        for (int number = 2; Path.Exists(aside); number++)
            aside = $"{place}{SetAside}-{number}";
        return aside;
    }

    private static bool HasFiles(string folder) => Directory.Exists(folder) && Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories).Any();

    /// <summary>Whether the folder at <paramref name="folder"/> is the game's saves or its mods, by the files it holds.</summary>
    private static bool IsOurs(string folder) => SaveFile.IsSaves(folder) || Content.InstalledMods.IsMods(folder);
}
