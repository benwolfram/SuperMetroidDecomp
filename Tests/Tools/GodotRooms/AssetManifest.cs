using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace GodotRooms;

/// <summary>
/// Lists every asset file the Godot project names, and what reads each.
/// </summary>
/// <remarks>
/// <para>The Godot project commits no assets: the asset extractor writes them. This writes down what it must write, as
/// Engine/content/asset-manifest.md, by reading the project's scenes, its own files (game/world) and its scripts:</para>
/// <list type="bullet">
/// <item>each data file a scene, a room's file or a definition gives a thing, with the type that reads it and the values
/// that type takes from it by name: the names its values class (Shared/Core/Values, named by the type's NewValues or
/// by the field it keeps its values in, _values or _data) reads, as the generated JSON reader names them;</item>
/// <item>each room layout, with the terrain patches the project asks it for by name;</item>
/// <item>every other file a scene or a script names: pictures, timelines, shots, effects.</item>
/// </list>
/// <para>What lies inside each kind of file is described beside it, in asset-formats.md, and exactly in the remarks of the
/// type that reads it.</para>
/// </remarks>
internal static class AssetManifest
{
    private static readonly Regex Asset = new(@"""([a-z0-9_]+(?:/[a-z0-9_{}]+)+\.(?:json|png|ogg|wav))""");

    private static List<ProjectFile> Files(string extension) =>
        Project.Files([extension], folder => folder.Contains(".godot", StringComparison.Ordinal) || folder.Contains("/tests", StringComparison.Ordinal)
                                             || folder.Contains("/assets", StringComparison.Ordinal));

    /// <summary>A property's name in snake case, as the generated JSON reader writes it (Rebirth.Json.Generator's Snake).</summary>
    private static string Snake(string name)
    {
        var output = new StringBuilder();
        for (int index = 0; index < name.Length; index++)
        {
            char letter = name[index];
            if (char.IsUpper(letter))
            {
                bool afterWord = index > 0 && (char.IsLower(name[index - 1]) || char.IsDigit(name[index - 1]));
                bool endsCapitals = index > 0 && char.IsUpper(name[index - 1]) && index + 1 < name.Length && char.IsLower(name[index + 1]);
                if ((afterWord || endsCapitals) && output.Length > 0 && output[^1] != '_')
                    output.Append('_');
                output.Append(char.ToLowerInvariant(letter));
            }
            else
                output.Append(letter);
        }
        return output.ToString();
    }

    /// <summary>The values classes of Shared/Core/Values: each one's base, and the names its JSON reader reads.</summary>
    private sealed class ValueClasses
    {
        private static readonly Regex Property = new(@"\b(\w+)\s*\{\s*get;\s*(?:\w+\s+)?set;");

        public Dictionary<string, string> Base { get; } = new(StringComparer.Ordinal);

        public Dictionary<string, List<string>> Names { get; } = new(StringComparer.Ordinal);

        public ValueClasses()
        {
            foreach (string folder in Folders(Project.Values))
            {
                foreach (string file in Directory.EnumerateFiles(folder, "*.cs").Order(StringComparer.Ordinal))
                    Read(Project.Read(file));
            }
        }

        private static IEnumerable<string> Folders(string root)
        {
            yield return root;
            foreach (string folder in Directory.EnumerateDirectories(root).Order(StringComparer.Ordinal))
            {
                foreach (string below in Folders(folder))
                    yield return below;
            }
        }

        private void Read(string text)
        {
            Match declared = Regex.Match(text, @"\bclass (\w+)\s*(?::\s*(\w+))?");
            if (!declared.Success)
                return;
            string name = declared.Groups[1].Value;
            bool pascal = text[..declared.Index].Contains("JsonCase.Pascal", StringComparison.Ordinal);
            Base[name] = declared.Groups[2].Success ? declared.Groups[2].Value : "";
            if (!Names.TryGetValue(name, out List<string>? found))
                Names[name] = found = [];
            string attributes = "";
            foreach (string line in text[(declared.Index + declared.Length)..].Split('\n'))
            {
                string stripped = line.Trim();
                if (stripped.StartsWith('['))
                {
                    attributes += stripped;
                    continue;
                }
                Match matched = Property.Match(stripped);
                if (matched.Success && !$" {stripped} ".Contains(" static ", StringComparison.Ordinal) && !attributes.Contains("JsonIgnore", StringComparison.Ordinal))
                {
                    Match named = Regex.Match(attributes, @"JsonName\(""([^""]+)""\)");
                    found.Add(named.Success ? named.Groups[1].Value : pascal ? matched.Groups[1].Value : Snake(matched.Groups[1].Value));
                }
                if (stripped.Length > 0 && !stripped.StartsWith("///", StringComparison.Ordinal))
                    attributes = "";
            }
        }

        public List<string> AllNames(string name)
        {
            var names = new List<string>();
            while (name.Length > 0)
            {
                names.AddRange(Names.GetValueOrDefault(name) ?? []);
                name = Base.GetValueOrDefault(name) ?? "";
            }
            return names;
        }
    }

    /// <summary>The project's types that take values from data files: each one's base, and the values class it reads them into.</summary>
    private sealed class Types
    {
        public Dictionary<string, string> Base { get; } = new(StringComparer.Ordinal);

        public Dictionary<string, string> Reads { get; } = new(StringComparer.Ordinal);

        public Dictionary<string, string> OfScript { get; } = new(StringComparer.Ordinal);

        private readonly ValueClasses _classes = new();

        public Types()
        {
            foreach (ProjectFile file in Files(".cs"))
            {
                string text = Project.Read(file.FullPath);
                Match declared = Regex.Match(text, @"\bclass (\w+)(?:<[^>]*>)?\s*(?:\([^)]*\))?\s*:\s*(\w+)");
                if (!declared.Success)
                    declared = Regex.Match(text, @"\bclass (\w+)");
                if (!declared.Success)
                    continue;
                string name = declared.Groups[1].Value;
                Base[name] = declared.Groups.Count > 2 && declared.Groups[2].Success ? declared.Groups[2].Value : "";
                Match values = Regex.Match(text, @"\b(?:override|virtual) (\w+) NewValues\(\)");
                Match kept = Regex.Match(text, @"\bprivate (\w+)\?? _(?:values|data)\b");
                if (values.Success)
                    Reads[name] = values.Groups[1].Value;
                else if (kept.Success && _classes.Names.ContainsKey(kept.Groups[1].Value))
                    Reads[name] = kept.Groups[1].Value;
                OfScript["res://" + file.Path] = name;
            }
        }

        public List<string> AllValues(string name)
        {
            while (name.Length > 0 && !Reads.ContainsKey(name))
                name = Base.GetValueOrDefault(name) ?? "";
            return name.Length > 0 ? [.. _classes.AllNames(Reads[name]).Distinct().Order(StringComparer.Ordinal)] : [];
        }
    }

    /// <summary>Each node of a scene that has a script or is an instance: its type's name, its properties, and the scene it places.</summary>
    private static IEnumerable<(string Kind, Dictionary<string, string> Properties, string? Instanced)> SceneNodes(string path, Types types)
    {
        string text = Project.Read(path);
        Dictionary<string, string> scripts = Regex.Matches(text, @"\[ext_resource type=""Script""(?: uid=""[^""]+"")? path=""([^""]+)"" id=""([^""]+)""\]")
            .GroupBy(match => match.Groups[2].Value).ToDictionary(group => group.Key, group => group.Last().Groups[1].Value);
        Dictionary<string, string> scenes = Regex.Matches(text, @"\[ext_resource type=""PackedScene""(?: uid=""[^""]+"")? path=""([^""]+)"" id=""([^""]+)""\]")
            .GroupBy(match => match.Groups[2].Value).ToDictionary(group => group.Key, group => group.Last().Groups[1].Value);
        foreach (string block in text.Split("\n\n"))
        {
            Match head = Regex.Match(block, @"\A\[node name=""[^""]+""(.*?)\]");
            if (!head.Success)
                continue;
            var properties = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (Match property in Regex.Matches(block, @"^(\w+) = (.*)$", RegexOptions.Multiline))
                properties[property.Groups[1].Value] = property.Groups[2].Value;
            Match script = Regex.Match(properties.GetValueOrDefault("script") ?? "", @"ExtResource\(""([^""]+)""\)");
            Match instance = Regex.Match(head.Groups[1].Value, @"instance=ExtResource\(""([^""]+)""\)");
            if (script.Success)
                yield return (types.OfScript.GetValueOrDefault(scripts[script.Groups[1].Value]) ?? "", properties, null);
            else if (instance.Success)
                yield return ("", properties, scenes[instance.Groups[1].Value]);
        }
    }

    /// <summary>Every text in a data file's values, with the name it is given by: that of the list, for one in a list.</summary>
    private static IEnumerable<(string Key, string Text)> Strings(JsonNode? value, string key = "")
    {
        switch (value)
        {
            case JsonObject members:
                foreach ((string name, JsonNode? member) in members)
                {
                    foreach ((string, string) found in Strings(member, name))
                        yield return found;
                }
                break;
            case JsonArray items:
                foreach (JsonNode? item in items)
                {
                    foreach ((string, string) found in Strings(item, key))
                        yield return found;
                }
                break;
            case JsonValue text when text.TryGetValue(out string? words):
                yield return (key, words);
                break;
        }
    }

    private static void Add(Dictionary<string, HashSet<string>> into, string key, string? value = null)
    {
        if (!into.TryGetValue(key, out HashSet<string>? set))
            into[key] = set = new HashSet<string>(StringComparer.Ordinal);
        if (value is not null)
            set.Add(value);
    }

    public static int Run()
    {
        var types = new Types();
        List<ProjectFile> scenePaths = Files(".tscn");
        // Each scene's root: its type, and the data file it names.
        var roots = new Dictionary<string, (string Kind, string File)>(StringComparer.Ordinal);
        foreach (ProjectFile path in scenePaths)
        {
            foreach ((string kind, Dictionary<string, string> properties, _) in SceneNodes(path.FullPath, types))
            {
                roots["res://" + path.Path] = (kind, (properties.GetValueOrDefault("DataFile") ?? "").Trim('"'));
                break;
            }
        }

        var data = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
        var layouts = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
        var others = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
        foreach (ProjectFile path in scenePaths)
        {
            string text = Project.Read(path.FullPath);
            foreach ((string found, Dictionary<string, string> properties, string? instanced) in SceneNodes(path.FullPath, types))
            {
                string kind = found;
                string file;
                if (instanced is not null)
                {
                    (string rootKind, string rootFile) = roots.GetValueOrDefault(instanced, ("", ""));
                    kind = rootKind;
                    file = (properties.GetValueOrDefault("DataFile") ?? "\"" + rootFile + "\"").Trim('"');
                }
                else
                    file = (properties.GetValueOrDefault("DataFile") ?? "").Trim('"');
                if (file.Length > 0)
                    Add(data, file, kind);
            }
            foreach (Match layout in Regex.Matches(text, @"LayoutFile = ""([^""]+)"""))
                Add(layouts, layout.Groups[1].Value);
            foreach (Match file in Asset.Matches(text))
            {
                if (!data.ContainsKey(file.Groups[1].Value) && !layouts.ContainsKey(file.Groups[1].Value))
                    Add(others, file.Groups[1].Value, path.Path);
            }
        }
        // The project's own files: a definition is given to the thing its scene is, and a room's file names its things'.
        foreach (ProjectFile path in Files(".json").Concat(Files(".room")))
        {
            if (!path.Path.StartsWith("game/world/", StringComparison.Ordinal))
                continue;
            JsonNode? own = JsonNode.Parse(Project.Read(path.FullPath));
            if (path.Path.EndsWith(".json", StringComparison.Ordinal) && own is JsonObject definition
                && definition["scene"] is JsonValue scene && scene.TryGetValue(out string? sceneName) && roots.TryGetValue(sceneName, out (string Kind, string File) root))
                Add(data, path.Path["game/world/".Length..], root.Kind);
            var patches = new HashSet<string>(StringComparer.Ordinal);
            var named = new HashSet<string>(StringComparer.Ordinal);
            var roomLayouts = new HashSet<string>(StringComparer.Ordinal);
            foreach ((string key, string text) in Strings(own))
            {
                if (key == "layout_file")
                    roomLayouts.Add(text);
                else if (key == "patches" || key.EndsWith("_patch", StringComparison.Ordinal) || key.EndsWith("_patches", StringComparison.Ordinal))
                    patches.Add(text);
                else if (Regex.IsMatch($"\"{text}\"", $"^(?:{Asset})\\z"))
                    named.Add(text);
            }
            foreach (string layout in roomLayouts)
            {
                Add(layouts, layout);
                layouts[layout].UnionWith(patches);
            }
            foreach (string file in named.Where(file => !data.ContainsKey(file) && !layouts.ContainsKey(file)))
                Add(others, file, path.Path);
        }
        foreach (ProjectFile path in Files(".cs"))
        {
            string code = Project.WithoutDocumentation(Project.Read(path.FullPath));
            foreach (Match file in Asset.Matches(code))
            {
                if (!data.ContainsKey(file.Groups[1].Value) && !layouts.ContainsKey(file.Groups[1].Value))
                    Add(others, file.Groups[1].Value, path.Path);
            }
        }

        var lines = new List<string>
        {
            "# What the project asks of the assets", "",
            "Written by `dotnet run --project Tests/Tools/GodotRooms -- asset-manifest`; do not edit it by hand. It lists every asset file the",
            "project's scenes, rooms, definitions and scripts name. What lies inside each kind of file is in",
            "[asset-formats.md](asset-formats.md).", "",
            "## Data files given to things", "",
            "Each is read by the type shown, which takes the listed values from it by name: every value its values",
            "class in Shared/Core/Values reads, as its JSON reader names them.", "",
            "| File | Read by | Values by name |", "| --- | --- | --- |",
        };
        foreach (string file in data.Keys.Order(StringComparer.Ordinal))
        {
            List<string> kinds = [.. data[file].Where(kind => kind.Length > 0).Order(StringComparer.Ordinal)];
            List<string> values = [.. kinds.SelectMany(types.AllValues).Distinct().Order(StringComparer.Ordinal)];
            lines.Add($"| `{file}` | {string.Join(", ", kinds.Select(kind => $"`{kind}`"))} | {string.Join(", ", values)} |");
        }
        lines.AddRange(["", "## Room layouts", "",
            "Each is a terrain layout. Those with patches listed must hold patches of those names.", "",
            "| File | Patches |", "| --- | --- |"]);
        foreach (string file in layouts.Keys.Order(StringComparer.Ordinal))
            lines.Add($"| `{file}` | {string.Join(", ", layouts[file].Order(StringComparer.Ordinal))} |");
        lines.AddRange(["", "## Other files named", "", "| File | Named in |", "| --- | --- |"]);
        foreach (string file in others.Keys.Order(StringComparer.Ordinal))
        {
            List<string> named = [.. others[file].Order(StringComparer.Ordinal)];
            string shown = string.Join(", ", named.Take(3).Select(where => $"`{where}`")) + (named.Count > 3 ? $" and {named.Count - 3} more" : "");
            lines.Add($"| `{file}` | {shown} |");
        }
        File.WriteAllText(Project.Manifest, string.Join("\n", lines) + "\n", new UTF8Encoding(false));
        Console.WriteLine($"{data.Count} data files, {layouts.Count} layouts and {others.Count} other files named");
        return 0;
    }
}
