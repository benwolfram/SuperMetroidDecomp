using System.Text;
using System.Text.RegularExpressions;

namespace GodotRooms;

/// <summary>
/// Checks, as text, that the values the extractor's writers give are of the kind the Godot types read.
/// </summary>
/// <remarks>
/// <para>A Godot type reads each value marked DataValue from its data file by one rule for its kind: a whole number must be
/// written as a whole number, text as text, a flag as true or false, a list as a list. A value of another kind is refused
/// when the file is read. Nothing here runs the extractor: this reads the Godot source for each value's kind, and the
/// writers' source for what each <c>.Value("name", ...)</c> is given where that can be told from its text.</para>
/// <para>It also checks that every value a type reads by this rule is of a kind the rule knows.</para>
/// </remarks>
internal static class ValueKinds
{
    private static readonly Regex Value = new(@"\[[^\]\n]*DataValue\(""(\w+)""([^\]\n]*)\)[^\]\n]*\]\s*(?:///[^\n]*\n\s*)*public\s+([\w.<>\[\]?]+)\s+(\w+)\s*\{");

    /// <summary>The kinds DataValues.Convert reads, by the C# type of the property.</summary>
    private static readonly Dictionary<string, string> Simple = new(StringComparer.Ordinal)
    {
        ["int"] = "whole", ["bool"] = "flag", ["string"] = "text", ["double"] = "number", ["Pixels"] = "number",
        ["string[]"] = "list", ["int[]"] = "list",
    };

    /// <summary>The kind of each constant of the old game and of the writers, by its name, where every constant of that name is of one kind.</summary>
    private static readonly Dictionary<string, HashSet<string>> Constants = new(StringComparer.Ordinal);

    private static List<string> GodotSources() =>
        [.. Project.Files([".cs"], folder => folder.Contains(".godot", StringComparison.Ordinal) || folder.Contains("/tests", StringComparison.Ordinal)).Select(file => file.FullPath)];

    private static void ReadConstants()
    {
        var declared = new Regex(@"\b(?:const|static readonly)\s+(int|bool|string|double|decimal)\s+(\w+)\s*=");
        var kinds = new Dictionary<string, string> { ["int"] = "whole", ["bool"] = "flag", ["string"] = "text", ["double"] = "fraction", ["decimal"] = "fraction" };
        foreach (string project in new[] { "Core", "AssetExtraction", Path.Combine("Engine", "AssetExtraction") })
        {
            string root = Path.Combine(Project.Extractor, project);
            foreach (string path in Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories))
            {
                string folder = Path.GetDirectoryName(path)!;
                if (folder.Contains($"{Path.DirectorySeparatorChar}bin", StringComparison.Ordinal) || folder.Contains($"{Path.DirectorySeparatorChar}obj", StringComparison.Ordinal))
                    continue;
                foreach (Match constant in declared.Matches(Project.Read(path)))
                {
                    if (!Constants.TryGetValue(constant.Groups[2].Value, out HashSet<string>? found))
                        Constants[constant.Groups[2].Value] = found = [];
                    found.Add(kinds[constant.Groups[1].Value]);
                }
            }
        }
    }

    /// <summary>The kind of value a writer's expression is, where its text says so beyond doubt.</summary>
    private static string? KindGiven(string expression)
    {
        string text = expression.Trim();
        if (text.StartsWith("(int)", StringComparison.Ordinal))
            return "whole";
        if (Regex.IsMatch(text, @"\A[A-Z]\w*(\.[A-Z]\w*)+\z") || Regex.IsMatch(text, @"\A[A-Z]\w*\z"))
        {
            if (Constants.TryGetValue(text.Split('.')[^1], out HashSet<string>? found) && found.Count == 1)
                return found.First();
        }
        if (Regex.IsMatch(text, @"\A-?\d+\z"))
            return "whole";
        if (Regex.IsMatch(text, @"\A-?\d+\.\d+m?\z"))
            return "fraction";
        if (text is "true" or "false")
            return "flag";
        if (Regex.IsMatch(text, @"\A\$?@?""") && !Regex.IsMatch(text, @"""\s*\)?\s*[?:]"))
            return "text";
        if (Regex.IsMatch(text, @"\AEngineNames\.(Sound|SoundOrStop|SoundCue|Side)\(") || Regex.IsMatch(text, @"\A(MusicName|MessageName|EffectFile|DustFile|DeathFile|PickupFile)\("))
            return "text";
        if (Regex.IsMatch(text, @"\AEngineNames\.Number\(") || Regex.IsMatch(text, @"\.Pixels\)*$"))
            return "fraction";
        if (Regex.IsMatch(text, @"\Anew JsonArray\b") || text.StartsWith('['))
            return "list";
        return null;
    }

    /// <summary>The arguments of a call whose opening bracket is at <paramref name="start"/>, and where the call ends.</summary>
    private static (List<string> Parts, int End) SplitArguments(string text, int start)
    {
        int depth = 0;
        var parts = new List<string>();
        var piece = new StringBuilder();
        char quote = '\0';
        for (int at = start; at < text.Length; at++)
        {
            char letter = text[at];
            if (quote != '\0')
            {
                piece.Append(letter);
                if (letter == '\\')
                    piece.Append(text[++at]);
                else if (letter == quote)
                    quote = '\0';
            }
            else if (letter is '"' or '\'')
            {
                quote = letter;
                piece.Append(letter);
            }
            else if (letter is '(' or '[' or '{')
            {
                depth++;
                if (depth > 1)
                    piece.Append(letter);
            }
            else if (letter is ')' or ']' or '}')
            {
                depth--;
                if (depth == 0)
                {
                    parts.Add(piece.ToString());
                    return (parts, at);
                }
                piece.Append(letter);
            }
            else if (letter == ',' && depth == 1)
            {
                parts.Add(piece.ToString());
                piece.Clear();
            }
            else
                piece.Append(letter);
        }
        throw new InvalidDataException("a call is never closed");
    }

    public static int Run()
    {
        ReadConstants();
        var enums = new HashSet<string>(StringComparer.Ordinal);
        var kinds = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
        int problems = 0;
        List<string> sources = GodotSources();
        foreach (string path in sources)
            enums.UnionWith(Regex.Matches(Project.Read(path), @"\benum (\w+)").Select(match => match.Groups[1].Value));
        foreach (string path in sources)
        {
            foreach (Match value in Value.Matches(Project.Read(path)))
            {
                string name = value.Groups[1].Value, options = value.Groups[2].Value, kind = value.Groups[3].Value, property = value.Groups[4].Value;
                if (options.Contains("ReadByOwner", StringComparison.Ordinal))
                    continue;
                string plain = kind.TrimEnd('?');
                if (!kinds.TryGetValue(name, out HashSet<string>? known))
                    known = null;
                if (Simple.TryGetValue(plain, out string? simple))
                    (kinds[name] = known ?? []).Add(simple);
                else if (enums.Contains(plain.Split('.')[^1]))
                    (kinds[name] = known ?? []).Add("text");
                else
                {
                    Console.WriteLine($"{Project.FromRepository(path)}: the value \"{name}\" ({property}) is a {kind}, which a data file cannot give as a simple value; its owner must read it");
                    problems++;
                }
            }
        }

        int checkedValues = 0;
        foreach (string path in Project.WriterFiles())
        {
            string text = Project.Read(path);
            foreach (Match call in Regex.Matches(text, @"\.Value\("))
            {
                (List<string> arguments, _) = SplitArguments(text, call.Index + call.Length - 1);
                if (arguments.Count != 2)
                    continue;
                Match named = Regex.Match(arguments[0], @"\A\s*""(\w+)""\s*\z");
                if (!named.Success)
                    continue;
                string name = named.Groups[1].Value;
                string? given = KindGiven(arguments[1]);
                if (given is null || !kinds.TryGetValue(name, out HashSet<string>? wanted) || wanted.Count != 1)
                    continue;
                checkedValues++;
                string kind = wanted.First();
                bool fine = kind switch
                {
                    "whole" => given == "whole",
                    "number" => given is "whole" or "fraction",
                    "text" => given == "text",
                    "flag" => given == "flag",
                    "list" => given == "list",
                    _ => throw new InvalidDataException($"The kind {kind} is none the rule knows."),
                };
                if (!fine)
                {
                    int line = text[..call.Index].Count(character => character == '\n') + 1;
                    string shown = arguments[1].Trim();
                    Console.WriteLine($"{Path.GetFileName(path)}:{line}: \"{name}\" is read as a {kind} and given {(shown.Length > 80 ? shown[..80] : shown)} ({given})");
                    problems++;
                }
            }
        }
        Console.WriteLine($"{problems} problems; {checkedValues} values whose kind could be told were checked, of {kinds.Count} names of values");
        return problems > 0 ? 1 : 0;
    }
}
