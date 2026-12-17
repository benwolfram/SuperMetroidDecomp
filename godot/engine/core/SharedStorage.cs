using Godot;

namespace Engine.Core;

/// <summary>
/// An Android device's storage outside the game's own folder (#5091): whether the game has access to it, and the path of a
/// folder the system's chooser names. The game reads and writes its files by their paths, which needs access to all files
/// on Android 11 and later, switched on by the player on a page of the system's settings, and the older storage permission
/// before that, asked for in a dialog over the game.
/// </summary>
public static class SharedStorage
{
    private const string AllFiles = "android.permission.MANAGE_EXTERNAL_STORAGE", Write = "android.permission.WRITE_EXTERNAL_STORAGE";

    /// <summary>What an address of a folder begins with where the system's own provider of the device's storage gives it.</summary>
    private const string Tree = "content://com.android.externalstorage.documents/tree/";

    /// <summary>The device's own storage, as the system's addresses name it; a card is named by its own name.</summary>
    private const string Primary = "primary";

    /// <summary>Whether the player has given the game access to the device's storage.</summary>
    public static bool IsAllowed => OS.GetGrantedPermissions() is { } granted && (granted.Contains(AllFiles) || granted.Contains(Write));

    /// <summary>
    /// Asks the player for access to the device's storage. The system shows its own page or dialog, and then comes back to
    /// the game (<see cref="IsAllowed"/>).
    /// </summary>
    public static void Ask()
    {
        // Godot answers true where there is nothing to ask: before Android 11, which has no such permission.
        if (OS.RequestPermission(AllFiles))
            OS.RequestPermission(Write);
    }

    /// <summary>The path of the folder the chooser named by <paramref name="address"/>; null where it is none of the device's storage or a card's.</summary>
    public static string? PathOf(string address) =>
        PathOf(address, Path.GetDirectoryName(OS.GetSystemDir(OS.SystemDir.Documents, sharedStorage: true)) ?? throw new InvalidOperationException("The device names no shared storage."));

    /// <summary>The path <paramref name="address"/> names where the device's own storage is at <paramref name="primary"/>.</summary>
    internal static string? PathOf(string address, string primary)
    {
        ArgumentNullException.ThrowIfNull(address);
        if (!address.StartsWith(Tree, StringComparison.Ordinal))
            return null;

        // The rest names the storage and the folder in it, "primary:Documents/Rebirth", as one escaped step.
        string[] named = Uri.UnescapeDataString(address[Tree.Length..].Split('/')[0]).Split(':', 2);
        if (named.Length != 2 || named[0].Length == 0)
            return null;
        return $"{(named[0] == Primary ? primary : $"/storage/{named[0]}")}/{named[1]}".TrimEnd('/');
    }

    /// <summary>The folder at <paramref name="path"/> as the player knows it: by its place in the storage it is in.</summary>
    public static string NameOf(string path)
    {
        ArgumentNullException.ThrowIfNull(path);
        string primary = (Path.GetDirectoryName(OS.GetSystemDir(OS.SystemDir.Documents, sharedStorage: true)) ?? "") + "/";
        return path.StartsWith(primary, StringComparison.Ordinal) ? path[primary.Length..] : path;
    }

    /// <summary>Whether the game can keep files in <paramref name="folder"/>: it has access, and can write a file there and delete it. Why not is written to the log.</summary>
    public static bool CanKeepIn(string folder)
    {
        if (!IsAllowed)
            return false;
        string tried = Path.Combine(folder, ".rebirth");
        try
        {
            File.WriteAllText(tried, "");
            File.Delete(tried);
            return true;
        }
        catch (Exception refused) when (refused is IOException or UnauthorizedAccessException)
        {
            GD.PrintErr($"Nothing can be kept in {folder}: {refused}");
            return false;
        }
    }
}
