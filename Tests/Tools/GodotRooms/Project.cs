using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;

namespace GodotRooms;

/// <summary>A file of the Godot project: where it is, and its path within the project, as res:// names it without the prefix.</summary>
internal sealed record ProjectFile(string FullPath, string Path);

/// <summary>
/// Where the checks read from: the repository, the Godot project (Game, at res://) with the shared engine laid in it
/// (Engine, at res://engine), and the extractor.
/// </summary>
internal static class Project
{
    public static readonly string Repository = System.IO.Path.GetFullPath(System.IO.Path.Combine(Here(), "..", "..", ".."));
    public static readonly string Game = System.IO.Path.Combine(Repository, "Game");
    public static readonly string Engine = System.IO.Path.Combine(Repository, "Engine");
    public static readonly string Extractor = System.IO.Path.Combine(Repository, "Extractor");
    public static readonly string Writers = System.IO.Path.Combine(Extractor, "Engine", "AssetExtraction");
    public static readonly string OldGame = System.IO.Path.Combine(Extractor, "Core");
    public static readonly string Values = System.IO.Path.Combine(Repository, "Shared", "Core", "Values");
    public static readonly string Manifest = System.IO.Path.Combine(Engine, "content", "asset-manifest.md");

    private static readonly UTF8Encoding Utf8 = new(false);

    private static string Here([CallerFilePath] string file = "") =>
        System.IO.Path.GetDirectoryName(file) ?? throw new InvalidOperationException("The checks' own folder is unknown.");

    /// <summary>A file's text, without the mark of UTF-8 it may begin with, every end of line "\n".</summary>
    public static string Read(string path) =>
        File.ReadAllText(path, Utf8).TrimStart('\uFEFF').Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n');

    /// <summary>A path below the repository, as the checks name it in what they print.</summary>
    public static string FromRepository(string path) => System.IO.Path.GetRelativePath(Repository, path);

    /// <summary>
    /// Every file of the Godot project with one of <paramref name="extensions"/>, by its path in the project, but those in
    /// a folder <paramref name="skipped"/> says to leave out, given the folder's path in the project with "/" before it.
    /// </summary>
    public static List<ProjectFile> Files(string[] extensions, Func<string, bool> skipped)
    {
        var found = new List<ProjectFile>();
        foreach ((string root, string prefix) in new[] { (Game, ""), (Engine, "engine/") })
        {
            foreach (string path in Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories))
            {
                string relative = prefix + System.IO.Path.GetRelativePath(root, path).Replace('\\', '/');
                string folder = "/" + (relative.Contains('/') ? relative[..relative.LastIndexOf('/')] : "");
                if (skipped(folder) || !extensions.Any(extension => path.EndsWith(extension, StringComparison.Ordinal)))
                    continue;
                found.Add(new ProjectFile(path, relative));
            }
        }
        return [.. found.OrderBy(file => file.Path, StringComparer.Ordinal)];
    }

    /// <summary>Whether a folder's path in the project has a part of one of <paramref name="names"/>.</summary>
    public static bool HasPart(string folder, params string[] names) => folder.Split('/').Any(names.Contains);

    /// <summary>The file a res:// path names.</summary>
    public static string Resolve(string resource)
    {
        string relative = resource["res://".Length..];
        return relative.StartsWith("engine/", StringComparison.Ordinal)
            ? System.IO.Path.Combine(Engine, relative["engine/".Length..])
            : System.IO.Path.Combine(Game, relative);
    }

    /// <summary>The C# files of a folder of the extractor, at its top alone.</summary>
    public static IEnumerable<string> WriterFiles() => Directory.EnumerateFiles(Writers, "*.cs").Order(StringComparer.Ordinal);

    /// <summary>A name in snake case, as the old game's enum members are named in the assets.</summary>
    public static string Snake(string name) => Regex.Replace(name, "(?<=[a-z0-9])(?=[A-Z])|(?<=[A-Z])(?=[A-Z][a-z])", "_").ToLowerInvariant();

    /// <summary>The members of an enum of the old game, in order.</summary>
    public static List<string> Members(string path, string enumName)
    {
        Match body = Regex.Match(Read(path), "enum " + enumName + @"\s*\{(.*?)\}", RegexOptions.Singleline);
        if (!body.Success)
            throw new InvalidDataException($"{path} has no enum {enumName}.");
        string code = string.Join("\n", body.Groups[1].Value.Split('\n').Where(line => !line.Trim().StartsWith("///", StringComparison.Ordinal)));
        return [.. Regex.Matches(code, @"^\s*(\w+)\s*(?:=[^,]*)?,?\s*$", RegexOptions.Multiline).Select(match => match.Groups[1].Value)];
    }

    /// <summary>Code without its documentation comments: each line of one emptied.</summary>
    public static string WithoutDocumentation(string text) => Regex.Replace(text, @"^\s*///.*$", "", RegexOptions.Multiline);
}
