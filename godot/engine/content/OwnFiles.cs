using Godot;

namespace Engine.Content;

/// <summary>
/// The project's own data files, laid out as the assets tree is and lying beneath it: the rooms, and what says which
/// scene each thing the assets give values of is made from. They are the game's and not the cartridge's, so they are
/// committed with the project and shipped in the game, and Godot reads them, wherever it keeps them.
/// </summary>
public static class OwnFiles
{
    /// <summary>The folder they are in, a path of the project's; the project's setting "engine/own_files" names it.</summary>
    public static string Folder => ProjectSettings.GetSetting("engine/own_files").AsString();

    private static readonly Lazy<IReadOnlyDictionary<string, string>> Shipped = new(Read);

    /// <summary>Each file's text by its path, read once: they do not change while the game runs.</summary>
    public static IReadOnlyDictionary<string, string> All => Shipped.Value;

    /// <summary>Each file's text by its path, as it is now: for the editor, where they change.</summary>
    /// <exception cref="InvalidOperationException">A file or a folder cannot be read.</exception>
    public static IReadOnlyDictionary<string, string> Read()
    {
        var files = new Dictionary<string, string>(StringComparer.Ordinal);
        ReadFolder("", files);
        return files;
    }

    private static void ReadFolder(string within, Dictionary<string, string> files)
    {
        using DirAccess folder = DirAccess.Open(Folder + "/" + within)
            ?? throw new InvalidOperationException($"The project's own files cannot be read at {Folder}/{within}: {DirAccess.GetOpenError()}.");
        foreach (string name in folder.GetFiles())
        {
            string path = within + name;
            if (!AssetTree.IsData(path))
                throw new InvalidOperationException($"{Folder}/{path} is no data file.");
            using Godot.FileAccess file = Godot.FileAccess.Open(Folder + "/" + path, Godot.FileAccess.ModeFlags.Read)
                ?? throw new InvalidOperationException($"{Folder}/{path} cannot be read: {Godot.FileAccess.GetOpenError()}.");
            files[path] = file.GetAsText();
        }

        foreach (string name in folder.GetDirectories())
            ReadFolder(within + name + "/", files);
    }
}
