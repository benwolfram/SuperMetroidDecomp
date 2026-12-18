using Godot;

namespace Engine.Core;

/// <summary>
/// Where the player's own files are kept. What a player would take with the game, their saves, mods and options, is kept
/// with it (<see cref="PathOfPlay"/>): in the game's own folder, so that each copy of the game has its own and takes them
/// along where it is moved or copied (#4791). What is this device's alone, its recordings and the like, is kept on the
/// device (<see cref="PathOf"/>): in Godot's user folder. Started by RecompLauncher, which names a folder of the game's own
/// in <c>RECOMPLAUNCHER_DATA</c> and moves, backs up and uninstalls the game with what is in it (#4669), the game keeps
/// everything of the player's in that one folder (#4971). On Android, which deletes the game's own folder with the game,
/// the player may choose another for all of it (<see cref="Choice"/>, #5091).
/// </summary>
public static class PlayerFiles
{
    /// <summary>The variable RecompLauncher names the game's data folder in.</summary>
    private const string LauncherFolder = "RECOMPLAUNCHER_DATA";

    /// <summary>The folder of the player's folder the saves are kept in.</summary>
    public const string SavesFolder = "saves";

    /// <summary>The file the player's options are kept in, with the saves and the mods.</summary>
    public const string OptionsFile = "options.json";

    /// <summary>The folder RecompLauncher named as it started the game; null when it was started any other way.</summary>
    private static readonly string? Launchers = System.Environment.GetEnvironmentVariable(LauncherFolder) is { Length: > 0 } named ? named : null;

    /// <summary>
    /// The device's folder, as an absolute path: the player's own, or, while a recording is played (<see cref="PlayFrom"/>),
    /// the folder its files were put in.
    /// </summary>
    public static string Folder { get; private set; } = Launchers ?? ProjectSettings.GlobalizePath("user://");

    /// <summary>The folder of what is kept with the game: the device's folder itself where that is a launcher's or a recording's.</summary>
    private static string WithGame { get; set; } = Launchers ?? Content.ContentLibrary.GameFolder;

    /// <summary>
    /// The player's choice of a folder for the saves, the mods and the options; null where there is none to make, anywhere but on Android
    /// and while a recording is played.
    /// </summary>
    public static ChosenFolder? Choice { get; private set; } =
        Launchers is null && OS.HasFeature("android") ? new ChosenFolder(Content.ContentLibrary.GameFolder) : null;

    /// <summary>
    /// Has the game keep its files in <paramref name="folder"/> from now on: a recording's own, as the recording is played
    /// (<see cref="Input.InputPlayback"/>), so that it starts from the files the recorded session started from and writes
    /// nothing of the player's.
    /// </summary>
    public static void PlayFrom(string folder)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(folder);
        Folder = WithGame = Path.GetFullPath(folder);
        Choice = null;
    }

    /// <summary>
    /// Takes in, from the device's folder, what earlier versions kept there and is now kept with the game: the saves and
    /// the mods in place of any the game has (#4860), and the options where it has none (#4791). Nothing is done where the
    /// two folders are one.
    /// </summary>
    public static void TakeIntoGame()
    {
        if (WithGame == Folder)
            return;
        Move(PathOf(SavesFolder), PathWithGame(SavesFolder));
        Move(PathOf(Content.InstalledMods.Folder), PathWithGame(Content.InstalledMods.Folder));
        MoveFile(PathOf(OptionsFile), PathWithGame(OptionsFile));
    }

    /// <summary>Moves the file <paramref name="from"/> to <paramref name="to"/>, unless there is one there already or none to move.</summary>
    public static void MoveFile(string from, string to)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(from);
        ArgumentException.ThrowIfNullOrWhiteSpace(to);
        if (!File.Exists(from) || File.Exists(to))
            return;
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(to))!);
        File.Move(from, to);
    }

    /// <summary>
    /// Moves the folder <paramref name="from"/>, where earlier versions kept it among the player's files, to
    /// <paramref name="to"/> in the game's own folder, in place of anything there: the saves and the mods, which each copy
    /// of the game keeps in its own folder. Nothing is done when <paramref name="from"/> is not there. The old one is
    /// removed once it is copied (<see cref="Copy"/>), so a move cut short leaves it where it was.
    /// </summary>
    public static void Move(string from, string to)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(from);
        ArgumentException.ThrowIfNullOrWhiteSpace(to);
        if (!Directory.Exists(from))
            return;
        Copy(from, to);
        Directory.Delete(from, recursive: true);
    }

    /// <summary>
    /// Copies the file or folder <paramref name="from"/> to <paramref name="to"/>, in place of anything there: whole beside
    /// it before it takes its place.
    /// </summary>
    public static void Copy(string from, string to)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(from);
        ArgumentException.ThrowIfNullOrWhiteSpace(to);
        string moving = Path.TrimEndingDirectorySeparator(Path.GetFullPath(to)) + ".moving";
        Delete(moving);
        Directory.CreateDirectory(Path.GetDirectoryName(moving)!);
        if (File.Exists(from))
        {
            File.Copy(from, moving);
        }
        else
        {
            Directory.CreateDirectory(moving);
            foreach (string file in Directory.EnumerateFiles(from, "*", SearchOption.AllDirectories))
            {
                string target = Path.Combine(moving, Path.GetRelativePath(from, file));
                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                File.Copy(file, target);
            }
        }

        Delete(to);
        Directory.Move(moving, to);
    }

    /// <summary>Deletes the file or the folder at <paramref name="place"/>, with all in it, where there is one.</summary>
    internal static void Delete(string place)
    {
        if (Directory.Exists(place))
            Directory.Delete(place, recursive: true);
        else
            File.Delete(place);
    }

    /// <summary>The path of <paramref name="name"/> in the game's own folder, whatever folder the player chose.</summary>
    private static string PathWithGame(string name) => Path.Combine(WithGame, name);

    /// <summary>
    /// The path of <paramref name="name"/>, a file or folder of what a player would take with the game, the saves, the mods
    /// or the options: in the folder the player chose for them, or in the game's own.
    /// </summary>
    public static string PathOfPlay(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return Path.Combine(Choice?.Folder ?? WithGame, name);
    }

    /// <summary>The path of <paramref name="name"/>, a file or folder kept on the device.</summary>
    public static string PathOf(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return Path.Combine(Folder, name);
    }
}
