using System.Text.RegularExpressions;

namespace GodotRooms;

/// <summary>
/// Checks the Godot project's scenes and resources as text, for what a build does not catch.
/// </summary>
/// <remarks>
/// A scene that names a script or a scene that is not there, sets a property its script does not have, names two children
/// of one parent alike, or gives a property of a node the value of a resource it never declares, loads wrongly or not at
/// all, and nothing but opening it says so. This reads every .tscn and .tres of the project and reports:
/// <list type="bullet">
/// <item>a <c>res://</c> path that names no file;</item>
/// <item>two nodes of one scene with the same name under the same parent;</item>
/// <item>an <c>ExtResource("id")</c> or <c>SubResource("id")</c> the file does not declare;</item>
/// <item>a property set on a node whose script (a C# class of the project) has no exported property of that name, nor has
/// any class it builds on, nor the Godot node it is.</item>
/// </list>
/// </remarks>
internal static class Scenes
{
    /// <summary>Properties every node of these Godot kinds has, which a scene may set without the script declaring them.</summary>
    private static readonly HashSet<string> NodeProperties =
    [
        "position", "rotation", "scale", "visible", "z_index", "z_as_relative", "modulate", "self_modulate", "script",
        "texture", "centered", "offset", "flip_h", "flip_v", "region_enabled", "region_rect", "texture_filter",
        "layer", "follow_viewport_enabled", "color", "polygon", "anchors_preset", "anchor_right", "anchor_bottom",
        "offset_left", "offset_top", "offset_right", "offset_bottom", "size", "mouse_filter", "grow_horizontal",
        "grow_vertical", "layout_mode", "text", "horizontal_alignment", "vertical_alignment", "process_mode",
        "show_behind_parent", "top_level", "y_sort_enabled", "clip_contents", "custom_minimum_size", "metadata/_edit_group_",
        "unique_name_in_owner", "editor_description", "light_mask", "visibility_layer", "material", "use_parent_material",
        "anchor_left", "anchor_top", "pivot_offset", "theme", "stretch", "stretch_mode", "expand_mode", "zoom", "limit_left",
        "limit_top", "limit_right", "limit_bottom", "anchor_mode", "enabled", "skew", "transform",
    ];

    private static readonly Regex ExtResources = new(@"\[ext_resource [^\]]*path=""([^""]+)""[^\]]*id=""([^""]+)""");

    private static List<ProjectFile> Files(params string[] extensions) =>
        Project.Files(extensions, folder => Project.HasPart(folder, ".godot", "assets", "bin", "obj"));

    private static Dictionary<string, string> Resources(string text) =>
        ExtResources.Matches(text).GroupBy(match => match.Groups[2].Value).ToDictionary(group => group.Key, group => group.Last().Groups[1].Value);

    public static int Run()
    {
        // Every class of the project: the properties it exports, and the class it builds on.
        var exports = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
        var bases = new Dictionary<string, string>(StringComparer.Ordinal);
        var byScript = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (ProjectFile file in Files(".cs"))
        {
            string text = Project.WithoutDocumentation(Project.Read(file.FullPath));
            foreach (Match declared in Regex.Matches(text, @"\bpartial class (\w+)(?:\s*:\s*([\w.]+))?"))
            {
                string name = declared.Groups[1].Value;
                // A class written across several files names what it builds on in one of them, and interfaces in others.
                if (declared.Groups[2].Success && !Regex.IsMatch(declared.Groups[2].Value.Split('.')[^1], @"\AI[A-Z]"))
                    bases.TryAdd(name, declared.Groups[2].Value.Split('.')[^1]);
                exports.TryAdd(name, new HashSet<string>(StringComparer.Ordinal));
            }
            Match owner = Regex.Match(text, @"\bpartial class (\w+)");
            if (owner.Success)
            {
                byScript["res://" + file.Path] = owner.Groups[1].Value;
                foreach (Match property in Regex.Matches(text, @"\[Export[^\]]*\][^;{=]*?\b(\w+)\s*\{"))
                    exports[owner.Groups[1].Value].Add(property.Groups[1].Value);
            }
        }

        bool Has(string kind, string property)
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            while (kind.Length > 0 && seen.Add(kind))
            {
                if (exports.TryGetValue(kind, out HashSet<string>? own) && own.Contains(property))
                    return true;
                kind = bases.GetValueOrDefault(kind) ?? "";
            }
            return false;
        }

        int problems = 0, checkedProperties = 0;
        var sceneScript = new Dictionary<string, string>(StringComparer.Ordinal);
        List<ProjectFile> sceneFiles = Files(".tscn", ".tres");
        Dictionary<string, string> texts = sceneFiles.ToDictionary(file => file.FullPath, file => Project.Read(file.FullPath));
        // The script of each scene's root node, for a scene placed in another.
        foreach (ProjectFile file in sceneFiles)
        {
            string text = texts[file.FullPath];
            Dictionary<string, string> resources = Resources(text);
            Match root = Regex.Match(text, @"\[node name=""[^""]+""(?: type=""[^""]+"")?(?: instance=ExtResource\(""([^""]+)""\))?\]\n((?:[^\[\n][^\n]*\n)*)");
            if (!root.Success)
                continue;
            Match script = Regex.Match(root.Groups[2].Value, @"^script = ExtResource\(""([^""]+)""\)", RegexOptions.Multiline);
            string key = "res://" + file.Path;
            if (script.Success && resources.TryGetValue(script.Groups[1].Value, out string? scriptPath) && byScript.TryGetValue(scriptPath, out string? kind))
                sceneScript[key] = kind;
            else if (root.Groups[1].Success && resources.TryGetValue(root.Groups[1].Value, out string? placed))
                sceneScript[key] = ">" + placed;
        }
        foreach (string key in sceneScript.Keys.ToList())
        {
            for (int hops = 0; sceneScript[key].StartsWith('>') && hops < 8; hops++)
                sceneScript[key] = sceneScript.GetValueOrDefault(sceneScript[key][1..]) ?? "";
        }

        foreach (ProjectFile file in sceneFiles)
        {
            string text = texts[file.FullPath];
            string where = Project.FromRepository(file.FullPath).Replace('\\', '/');
            Dictionary<string, string> resources = Resources(text);
            foreach (string target in resources.Values.Distinct())
            {
                if (target.StartsWith("res://", StringComparison.Ordinal) && !Path.Exists(Project.Resolve(target)))
                {
                    Console.WriteLine($"{where}: names {target}, which is not there");
                    problems++;
                }
            }
            HashSet<string> subs = [.. Regex.Matches(text, @"\[sub_resource [^\]]*id=""([^""]+)""").Select(match => match.Groups[1].Value)];
            foreach (string id in Regex.Matches(text, @"ExtResource\(""([^""]+)""\)").Select(match => match.Groups[1].Value).Distinct().Where(id => !resources.ContainsKey(id)))
            {
                Console.WriteLine($"{where}: uses ExtResource(\"{id}\"), which it does not declare");
                problems++;
            }
            foreach (string id in Regex.Matches(text, @"SubResource\(""([^""]+)""\)").Select(match => match.Groups[1].Value).Distinct().Where(id => !subs.Contains(id)))
            {
                Console.WriteLine($"{where}: uses SubResource(\"{id}\"), which it does not declare");
                problems++;
            }

            var names = new Dictionary<(string Parent, string Name), int>();
            foreach (Match node in Regex.Matches(text, @"\[node name=""([^""]+)""(?: type=""([^""]+)"")?(?: parent=""([^""]*)"")?(?: instance=ExtResource\(""([^""]+)""\))?[^\]]*\]\n((?:[^\[\n][^\n]*\n)*)"))
            {
                string name = node.Groups[1].Value;
                string parent = node.Groups[3].Value;
                string body = node.Groups[5].Value;
                names[(parent, name)] = names.GetValueOrDefault((parent, name)) + 1;
                Match script = Regex.Match(body, @"^script = ExtResource\(""([^""]+)""\)", RegexOptions.Multiline);
                string owner = "";
                if (script.Success && resources.TryGetValue(script.Groups[1].Value, out string? scriptPath) && byScript.TryGetValue(scriptPath, out string? kind))
                    owner = kind;
                else if (node.Groups[4].Success && resources.TryGetValue(node.Groups[4].Value, out string? placed))
                    owner = sceneScript.GetValueOrDefault(placed) ?? "";
                if (owner.Length == 0)
                    continue;
                foreach (Match set in Regex.Matches(body, @"^([A-Za-z_][\w/]*) = ", RegexOptions.Multiline))
                {
                    string property = set.Groups[1].Value;
                    if (NodeProperties.Contains(property) || !char.IsUpper(property[0]))
                        continue;
                    checkedProperties++;
                    if (!Has(owner, property))
                    {
                        Console.WriteLine($"{where}: the node \"{name}\" sets {property}, which {owner} does not export");
                        problems++;
                    }
                }
            }
            foreach (((string parent, string name), int count) in names)
            {
                if (count > 1)
                {
                    Console.WriteLine($"{where}: {count} nodes named \"{name}\" under \"{(parent.Length > 0 ? parent : "the root")}\"");
                    problems++;
                }
            }
        }
        Console.WriteLine($"{problems} problems in {sceneFiles.Count} scenes and resources; {checkedProperties} properties set on nodes were checked");
        return problems > 0 ? 1 : 0;
    }
}
