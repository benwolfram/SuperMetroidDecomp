using System.Text.RegularExpressions;

namespace GodotRooms;

/// <summary>
/// Checks, as text, that each data file's writers name what the file's Godot type plays and asks for.
/// </summary>
/// <remarks>
/// <para>For every data file the manifest gives to a type, this reads the type's source (and that of the types it builds
/// on, within the game) for:</para>
/// <list type="bullet">
/// <item>the timelines it plays by a name written out (<c>Play("idle")</c>, <c>Timelines.Get("open")</c>), unless it first
/// asks whether it has one of that name;</item>
/// <item>the lists and groups it asks its data for outright in <c>ReadValues</c> (<c>data.List("emitters")</c>), unless it
/// first asks whether the data has one;</item>
/// <item>the shots it fires by name.</item>
/// </list>
/// <para>Each must be named somewhere in a writer that names the file: as a string, or as a string with parts filled in
/// that the name fits. A name built in code on both sides is not seen, and a writer shared by many files is not held to
/// which of them it gives what: this lists what no writer of the file names at all. Nothing here runs the extractor.</para>
/// </remarks>
internal static class TypesFed
{
    public static int Run()
    {
        var sources = new Dictionary<string, string>(StringComparer.Ordinal);
        var bases = new Dictionary<string, string>(StringComparer.Ordinal);
        string gameCode = Path.Combine(Project.Game, "game");
        foreach (string path in Directory.EnumerateFiles(gameCode, "*.cs", SearchOption.AllDirectories))
        {
            if (Path.GetRelativePath(Project.Game, Path.GetDirectoryName(path)!).Split(Path.DirectorySeparatorChar).Contains("tests"))
                continue;
            string code = Project.WithoutDocumentation(Project.Read(path));
            foreach (Match declared in Regex.Matches(code, @"\bpartial class (\w+)(?:\s*:\s*([\w.]+))?"))
            {
                string kind = declared.Groups[1].Value;
                if (declared.Groups[2].Success && !Regex.IsMatch(declared.Groups[2].Value.Split('.')[^1], @"\AI[A-Z]"))
                    bases.TryAdd(kind, declared.Groups[2].Value.Split('.')[^1]);
            }
            Match owner = Regex.Match(code, @"\bpartial class (\w+)");
            if (owner.Success)
                sources[owner.Groups[1].Value] = (sources.GetValueOrDefault(owner.Groups[1].Value) ?? "") + code;
        }

        string SourceOf(string kind)
        {
            string text = "";
            var seen = new HashSet<string>(StringComparer.Ordinal);
            while (sources.ContainsKey(kind) && seen.Add(kind))
            {
                text += sources[kind];
                kind = bases.GetValueOrDefault(kind) ?? "";
            }
            return text;
        }

        var strings = new Dictionary<string, (HashSet<string> Plain, List<Regex> Patterns)>(StringComparer.Ordinal);
        foreach (string path in Project.WriterFiles())
        {
            var plain = new HashSet<string>(StringComparer.Ordinal);
            var patterns = new List<Regex>();
            foreach (Match found in Regex.Matches(Project.Read(path), @"(\$?)""((?:[^""\\\n]|\\.)*)"""))
            {
                string literal = found.Groups[2].Value;
                if (found.Groups[1].Value.Length > 0 && literal.Contains('{'))
                    patterns.Add(new Regex("^" + Regex.Replace(Patterns.Escape(literal), @"\\\{[^}]*\\\}", ".+") + "$"));
                else
                    plain.Add(literal);
            }
            strings[path] = (plain, patterns);
        }

        string manifest = Project.Read(Project.Manifest);
        int from = manifest.IndexOf("## Data files given to things", StringComparison.Ordinal);
        string given = manifest[from..manifest.IndexOf("## Room layouts", StringComparison.Ordinal)];
        int problems = 0, checkedNames = 0;
        string[] ownLists = ["colliders", "timelines", "shots", "reactions", "drops", "death"];
        foreach (Match row in Regex.Matches(given, @"^\| `([^`]+\.json)` \| `(\w+)` \|", RegexOptions.Multiline))
        {
            string file = row.Groups[1].Value, kind = row.Groups[2].Value;
            string code = SourceOf(kind);
            if (code.Length == 0)
                continue;
            // The writers that name the file, outright or with parts filled in.
            List<string> mine = [.. strings.Where(writer => writer.Value.Plain.Contains(file) || writer.Value.Patterns.Any(pattern => pattern.IsMatch(file))).Select(writer => writer.Key)];
            if (mine.Count == 0)
                continue;
            HashSet<string> plain = [.. mine.SelectMany(path => strings[path].Plain)];
            List<Regex> patterns = [.. mine.SelectMany(path => strings[path].Patterns)];
            bool Named(string name) => plain.Contains(name) || patterns.Any(pattern => pattern.IsMatch(name));

            static HashSet<string> All(string code, string pattern) => [.. Regex.Matches(code, pattern).Select(match => match.Groups[1].Value)];
            HashSet<string> guarded = [.. All(code, @"Timelines\.Has\(""(\w+)""\)"), .. All(code, @"data\.Has\(""(\w+)""\)")];
            HashSet<string> played = [.. All(code, @"\bPlay(?:Part|Facing|Timeline|Look)?\(\s*""(\w+)"""), .. All(code, @"Timelines\.Get\(""(\w+)""\)")];
            HashSet<string> asked = [.. All(code, @"(?<![\w.])data\.(?:List|Get)\(""(\w+)""\)").Except(ownLists)];
            HashSet<string> fired = All(code, @"\b(?:Fire|FireAtPlayer|Shot)\(""(\w+)""");
            foreach ((string what, IEnumerable<string> names) in new[] { ("plays the timeline", played.Except(guarded)), ("asks its data for", asked.Except(guarded)), ("fires the shot", (IEnumerable<string>)fired) })
            {
                foreach (string name in names.Order(StringComparer.Ordinal))
                {
                    checkedNames++;
                    if (!Named(name))
                    {
                        Console.WriteLine($"{file} ({kind}) {what} \"{name}\", which no writer of the file names");
                        problems++;
                    }
                }
            }
        }
        Console.WriteLine($"{problems} problems; {checkedNames} names checked");
        return problems > 0 ? 1 : 0;
    }
}
