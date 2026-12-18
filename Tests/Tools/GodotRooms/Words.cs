using System.Text.RegularExpressions;

namespace GodotRooms;

/// <summary>
/// Checks that every word and message the Godot project asks for by name is one the asset extractor writes.
/// </summary>
/// <remarks>
/// The game's words are asked for from GameText by name, in code (<c>Text.Get("name")</c>, and any name of the Godot game's
/// own words written as a string in its code, which its screens hand to helpers that ask for them) and by the scenes of
/// things that type a warning (<c>Message = "name"</c>). The extractor's writers give words with <c>Words("name", ...)</c>,
/// and the Godot game's own in a table of them (<c>["name"] = "..."</c>). A message shown in a box is a picture named for
/// one of the old game's messages. This reads the sources as text and lists every name asked for that nothing writes.
/// </remarks>
internal static class Words
{
    /// <summary>The text of every string constant a Godot class of names declares.</summary>
    private static List<string> Constants(string path) =>
        [.. Regex.Matches(Project.Read(path), @"(?:const string \w+|GameAction \w+ \{ get; \}) = (?:new\()?""([a-z0-9_]+)""").Select(match => match.Groups[1].Value)];

    /// <summary>The text of a call's arguments, from just after its opening bracket to its matching closing one.</summary>
    private static string CallArgument(string text, int start)
    {
        int depth = 1, at = start;
        while (depth > 0)
        {
            if (text[at] == '(')
                depth++;
            else if (text[at] == ')')
                depth--;
            at++;
        }
        return text[start..(at - 1)];
    }

    /// <summary>
    /// The screens of the Godot game's own that name their words as strings, and what those names begin with
    /// (EngineAssetWriter.OwnWords.cs); a name built from a list is not seen.
    /// </summary>
    private static readonly Dictionary<string, string> OwnWords = new(StringComparer.Ordinal)
    {
        ["game/menus/OptionsMenuMode.cs"] = "menu_",
        ["game/menus/ButtonMapping.cs"] = "mapping_",
        ["game/menus/ControllerSetup.cs"] = "setup_",
        ["game/menus/DifficultyMode.cs"] = "difficulty_",
        ["game/menus/TitleRestLook.cs"] = "title_menu_",
        ["game/schemes/PlayInputs.cs"] = "mapping_",
        ["game/schemes/ClassicScheme.cs"] = "mapping_item_",
        ["game/schemes/InstalledSchemes.cs"] = "menu_",
        ["game/schemes/TouchScheme.cs"] = "touch_",
        ["game/assists/GlitchBeams.cs"] = "glitch_",
    };

    private static string OldGameFile(string name)
    {
        string[] found = Directory.GetFiles(Project.OldGame, name, SearchOption.AllDirectories);
        if (found.Length != 1)
            throw new InvalidDataException($"The old game has {found.Length} files named {name}.");
        return found[0];
    }

    public static int Run()
    {
        // What a name built in code from a list of the game's own names stands for, by what it begins with.
        var built = new Dictionary<string, List<string>>(StringComparer.Ordinal)
        {
            ["equipment_"] = [.. Constants(Path.Combine(Project.Game, "game", "data", "Equipment.cs")).Where(name => name != "hyper_beam")],
            ["word_"] = ["up", "down", "left", "right"],
            ["options_action_"] = [.. Constants(Path.Combine(Project.Engine, "input", "GameAction.cs")), .. Constants(Path.Combine(Project.Game, "game", "data", "Actions.cs"))],
        };

        var problems = new List<string>();
        var askedWords = new Dictionary<string, string>(StringComparer.Ordinal);
        var askedMessages = new Dictionary<string, string>(StringComparer.Ordinal);

        foreach (string path in Audio.CodeFiles())
        {
            string text = Project.Read(path);
            string where = Project.FromRepository(path);
            foreach (Match found in Regex.Matches(text, @"\bText\.Get\("))
            {
                // What is named inside a call within the arguments is that call's business: a name read from a data file.
                string argument = CallArgument(text, found.Index + found.Length);
                while (Regex.IsMatch(argument, @"\w\([^()]*\)"))
                    argument = Regex.Replace(argument, @"\w\([^()]*\)", "");
                foreach (Match from in Regex.Matches(argument, @"\$""([a-z0-9_]+)\{"))
                {
                    string prefix = from.Groups[1].Value;
                    if (!built.TryGetValue(prefix, out List<string>? names))
                    {
                        problems.Add($"{where} builds the name of words from \"{prefix}\", which this check does not know how to list");
                        continue;
                    }
                    foreach (string name in names)
                        askedWords[prefix + name] = where;
                }
                // Only the first argument names the words; the others fill their placeholders.
                int depth = 0;
                for (int at = 0; at < argument.Length; at++)
                {
                    char character = argument[at];
                    depth += character is '(' or '[' or '{' ? 1 : 0;
                    depth -= character is ')' or ']' or '}' ? 1 : 0;
                    if (character == ',' && depth == 0)
                    {
                        argument = argument[..at];
                        break;
                    }
                }
                foreach (Match name in Regex.Matches(argument, @"(?<![$\w])""([a-z][a-z0-9_]*)"""))
                    askedWords[name.Groups[1].Value] = where;
            }
            string inProject = Path.GetRelativePath(Project.Game, path).Replace('\\', '/');
            if (OwnWords.TryGetValue(inProject, out string? own))
            {
                foreach (Match name in Regex.Matches(text, @"(?<![$\w])""(" + own + @"[a-z0-9_]+)"""))
                    askedWords[name.Groups[1].Value] = where;
            }
        }

        foreach (string path in Directory.EnumerateFiles(Path.Combine(Project.Game, "game"), "*.tscn", SearchOption.AllDirectories))
        {
            string where = Project.FromRepository(path);
            string text = Project.Read(path);
            foreach (Match name in Regex.Matches(text, @"^Message = ""([a-z0-9_]+)""", RegexOptions.Multiline))
                askedWords[name.Groups[1].Value] = where;
            foreach (Match name in Regex.Matches(text, @"^(?:DoneMessage|AsksFirst|SaveQuestion|SavedMessage) = ""([a-z0-9_]+)""", RegexOptions.Multiline))
                askedMessages[name.Groups[1].Value] = where;
        }
        string rooms = Path.Combine(Project.Game, "game", "world", "rooms");
        foreach (string path in Directory.EnumerateDirectories(rooms).SelectMany(folder => Directory.EnumerateFiles(folder, "*.room")))
        {
            string where = Project.FromRepository(path);
            string text = Project.Read(path);
            foreach (Match name in Regex.Matches(text, @"""message"": ""([a-z0-9_]+)"""))
                askedWords[name.Groups[1].Value] = where;
            foreach (Match name in Regex.Matches(text, @"""(?:done_message|asks_first|save_question|saved_message)"": ""([a-z0-9_]+)"""))
                askedMessages[name.Groups[1].Value] = where;
        }

        var writtenWords = new HashSet<string>(StringComparer.Ordinal);
        foreach (string path in Project.WriterFiles())
        {
            string text = Project.Read(path);
            writtenWords.UnionWith(Regex.Matches(text, @"\bWords\(""([a-z0-9_{}]+)""").Select(match => match.Groups[1].Value));
            writtenWords.UnionWith(Regex.Matches(text, @"^\s*\[""([a-z0-9_]+)""\] = """, RegexOptions.Multiline).Select(match => match.Groups[1].Value));
            // Names the writers build from the old game's own lists.
            foreach (Match named in Regex.Matches(text, @"Words\(""([a-z0-9_]+)"" \+ Named\((\w+)(?:\.\w+)?\)"))
            {
                string prefix = named.Groups[1].Value, kind = named.Groups[2].Value;
                string? enumName = kind switch { "id" => "IntroNarrationPageId", "text" => "EndingTypedText", _ => null };
                if (enumName is null)
                {
                    problems.Add($"{Project.FromRepository(path)} names words \"{prefix}\" + Named({kind}), which this check does not know how to list");
                    continue;
                }
                writtenWords.UnionWith(Project.Members(OldGameFile(enumName + ".cs"), enumName).Select(member => prefix + Project.Snake(member)));
            }
            foreach (Match listedFrom in Regex.Matches(text, @"Words\(""([a-z0-9_]+)"" \+ (\w+)"))
            {
                string prefix = listedFrom.Groups[1].Value, listed = listedFrom.Groups[2].Value;
                if (listed == "Named")
                    continue;
                // The names come from a list of pairs written just above, each a name and what it shows.
                string block = text[..text.IndexOf($"Words(\"{prefix}\" + {listed}", StringComparison.Ordinal)];
                block = block[(block.LastIndexOf('[') + 1)..];
                writtenWords.UnionWith(Regex.Matches(block, @"\(""([a-z0-9_]+)"", """).Select(match => prefix + match.Groups[1].Value));
            }
            writtenWords.UnionWith(Regex.Matches(text, @"\(EscapeTypewriterMessageId\.\w+, ""([a-z0-9_]+)""\)").Select(match => match.Groups[1].Value));
            writtenWords.UnionWith(Regex.Matches(text, @"\(EndingTextSequence\.\w+, ""([a-z0-9_]+)""\)").Select(match => match.Groups[1].Value));
        }

        HashSet<string> writtenMessages = [.. Project.Members(OldGameFile("GameplayMessageId.cs"), "GameplayMessageId").Select(Project.Snake)];

        foreach ((string name, string where) in askedWords.OrderBy(pair => pair.Key, StringComparer.Ordinal))
        {
            if (!writtenWords.Contains(name))
                problems.Add($"{where} asks for the words \"{name}\", which no writer gives");
        }
        foreach ((string name, string where) in askedMessages.OrderBy(pair => pair.Key, StringComparer.Ordinal))
        {
            if (!writtenMessages.Contains(name))
                problems.Add($"{where} asks for the message \"{name}\", which is none of the old game's messages");
        }

        foreach (string problem in problems)
            Console.WriteLine(problem);
        Console.WriteLine($"{problems.Count} problems; {askedWords.Count} names of words and {askedMessages.Count} messages asked for, {writtenWords.Count} names of words written");
        return problems.Count > 0 ? 1 : 0;
    }
}
