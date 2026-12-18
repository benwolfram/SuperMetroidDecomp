using System.Text.RegularExpressions;

namespace GodotRooms;

/// <summary>
/// Lists the asset files the Godot project names that no writer of the extractor writes, as far as text can tell.
/// </summary>
/// <remarks>
/// The manifest (Engine/content/asset-manifest.md) lists every asset file the project's scenes and scripts name. A writer
/// names the files it writes in its source: outright, or with parts filled in. This matches each file of the manifest's
/// "Other files named" against every path the writers' source holds, a filled-in part matching anything, and lists the
/// files nothing matches. Nothing here runs the extractor, so a file may be matched by a path that is written only for
/// other fillings, and a file whose whole name is built in code is listed though it is written: it is a list to read, not
/// a verdict.
/// </remarks>
internal static class NamedFiles
{
    public static int Run()
    {
        string manifest = Project.Read(Project.Manifest);
        string other = manifest[manifest.IndexOf("## Other files named", StringComparison.Ordinal)..];
        List<string> wanted = [.. Regex.Matches(other, @"^\| `([^`]+)` \|", RegexOptions.Multiline).Select(match => match.Groups[1].Value)];

        var patterns = new List<Regex>();
        var folders = new HashSet<string>(StringComparer.Ordinal);
        foreach (string path in Project.WriterFiles())
        {
            string text = Project.Read(path);
            foreach (Match found in Regex.Matches(text, @"\$?""((?:[^""\\]|\\.)*)"""))
            {
                string literal = found.Groups[1].Value;
                // Only a path that names its own top folder says where its file goes: one built wholly from parts would
                // match every file there is.
                if (!Regex.IsMatch(literal, @"\A[a-z_]+/"))
                    continue;
                // A part filled in by code matches anything; so does the placeholder for a room's set of graphics.
                string escaped = Regex.Replace(Patterns.Escape(literal), @"\\\{[^}]*\\\}", "[^/]+");
                patterns.Add(new Regex("^" + escaped + "$"));
                // A writer that names a folder and builds the file's name in code: the folder is known to be written to.
                if (Regex.IsMatch(literal, @"\A[a-z_]+(/[a-z_{}]+)*\z"))
                    folders.Add(literal.Split('{')[0].TrimEnd('/'));
            }
        }

        var missing = new List<string>();
        var byFolderOnly = new List<string>();
        foreach (string file in wanted)
        {
            if (patterns.Any(pattern => pattern.IsMatch(file)))
                continue;
            if (folders.Any(folder => file.StartsWith(folder + "/", StringComparison.Ordinal)))
                byFolderOnly.Add(file);
            else
                missing.Add(file);
        }
        Console.WriteLine($"{wanted.Count} files named; {missing.Count} that no writer names a path or a folder for; "
                          + $"{byFolderOnly.Count} whose folder a writer names but whose own name none does");
        foreach (string file in missing)
            Console.WriteLine("  no writer: " + file);
        foreach (string file in byFolderOnly)
            Console.WriteLine("  folder only: " + file);
        return 0;
    }
}
