using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace GodotRooms;

/// <summary>
/// Checks the translations the asset extractor carries against each other and against the game's own words, from the
/// sources alone (#4922): no assets need be made.
/// </summary>
/// <remarks>
/// <para>The translations are the files of Extractor/Engine/AssetExtraction/Languages, each one object of
/// words by name. Making the assets refuses a translation without exactly the English's names, but the English is only
/// known once the cartridge has been read, and the refusal came on the player's device. This check finds what it can
/// before then:</para>
/// <list type="bullet">
/// <item>every translation has exactly the names every other has, and under each name the same placeholders in braces;</item>
/// <item>every one of the Godot game's own words (EngineAssetWriter.OwnWords.cs), which the cartridge has none of and where
/// new words are added, is in every translation, with the English's placeholders.</item>
/// </list>
/// </remarks>
internal static class Translations
{
    private static List<string> Placeholders(string words) => [.. Regex.Matches(words, @"\{[^{}]*\}").Select(match => match.Value).Order(StringComparer.Ordinal)];

    private static string Listed(IEnumerable<string> names) => "[" + string.Join(", ", names.Select(name => $"'{name}'")) + "]";

    /// <summary>A C# string literal's text, as far as the table of words uses escapes: \n, \", \\, \t, \uXXXX and \UXXXXXXXX.</summary>
    private static string Unescape(string literal)
    {
        var text = new StringBuilder();
        string inner = literal[1..^1];
        for (int at = 0; at < inner.Length; at++)
        {
            if (inner[at] != '\\')
            {
                text.Append(inner[at]);
                continue;
            }
            char escape = inner[++at];
            switch (escape)
            {
                case 'n': text.Append('\n'); break;
                case 't': text.Append('\t'); break;
                case 'r': text.Append('\r'); break;
                case '"': text.Append('"'); break;
                case '\\': text.Append('\\'); break;
                case 'u':
                    text.Append((char)int.Parse(inner.AsSpan(at + 1, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture));
                    at += 4;
                    break;
                case 'U':
                    text.Append(char.ConvertFromUtf32(int.Parse(inner.AsSpan(at + 1, 8), NumberStyles.HexNumber, CultureInfo.InvariantCulture)));
                    at += 8;
                    break;
                default:
                    throw new InvalidDataException($"The table of the game's own words uses the escape \\{escape}, which this check does not read.");
            }
        }
        return text.ToString();
    }

    /// <summary>The Godot game's own English words, by name, as the extractor's table of them gives them.</summary>
    private static Dictionary<string, string> OwnWords()
    {
        string path = Path.Combine(Project.Writers, "EngineAssetWriter.OwnWords.cs");
        Match table = Regex.Match(Project.Read(path), @"OwnWords = new Dictionary<string, string>\s*\{(.*?)\n    \};", RegexOptions.Singleline);
        if (!table.Success)
            throw new InvalidDataException($"{path} has no table OwnWords.");
        var words = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (Match entry in Regex.Matches(table.Groups[1].Value, @"^\s*\[""([a-z0-9_]+)""\] = (""(?:[^""\\]|\\.)*"")", RegexOptions.Multiline))
            words[entry.Groups[1].Value] = Unescape(entry.Groups[2].Value);
        if (words.Count == 0)
            throw new InvalidDataException($"{path}'s table OwnWords gives no words this check can read.");
        return words;
    }

    /// <summary>The names an object gives more than once, at any depth.</summary>
    private static List<string> Twice(JsonElement element)
    {
        var twice = new SortedSet<string>(StringComparer.Ordinal);
        void Look(JsonElement value)
        {
            if (value.ValueKind == JsonValueKind.Object)
            {
                var names = new HashSet<string>(StringComparer.Ordinal);
                foreach (JsonProperty property in value.EnumerateObject())
                {
                    if (!names.Add(property.Name))
                        twice.Add(property.Name);
                    Look(property.Value);
                }
            }
            else if (value.ValueKind == JsonValueKind.Array)
            {
                foreach (JsonElement item in value.EnumerateArray())
                    Look(item);
            }
        }
        Look(element);
        return [.. twice];
    }

    public static int Run()
    {
        var problems = new List<string>();
        var translations = new SortedDictionary<string, Dictionary<string, string>>(StringComparer.Ordinal);
        string folder = Path.Combine(Project.Writers, "Languages");
        foreach (string path in Directory.EnumerateFiles(folder, "*.json").Order(StringComparer.Ordinal))
        {
            string name = Path.GetFileName(path);
            JsonDocument document;
            try
            {
                document = JsonDocument.Parse(Project.Read(path));
            }
            catch (JsonException wrong)
            {
                problems.Add($"{name} cannot be read: {wrong.Message}");
                continue;
            }
            using (document)
            {
                if (Twice(document.RootElement) is { Count: > 0 } twice)
                {
                    problems.Add($"{name} cannot be read: gives {string.Join(", ", twice)} twice");
                    continue;
                }
                if (document.RootElement.ValueKind != JsonValueKind.Object || document.RootElement.EnumerateObject().Any(property => property.Value.ValueKind != JsonValueKind.String))
                {
                    problems.Add($"{name} is not one object of words by name");
                    continue;
                }
                translations[name] = document.RootElement.EnumerateObject().ToDictionary(property => property.Name, property => property.Value.GetString()!, StringComparer.Ordinal);
            }
        }
        if (translations.Count == 0)
            throw new InvalidDataException($"{folder} holds no translations.");

        Dictionary<string, string> english = OwnWords();
        foreach ((string name, Dictionary<string, string> words) in translations)
        {
            foreach (string missing in english.Keys.Except(words.Keys).Order(StringComparer.Ordinal))
                problems.Add($"{name} lacks the game's own words \"{missing}\" (\"{english[missing]}\")");
            foreach (string shared in english.Keys.Intersect(words.Keys).Order(StringComparer.Ordinal))
            {
                if (!Placeholders(words[shared]).SequenceEqual(Placeholders(english[shared])))
                    problems.Add($"{name} gives \"{shared}\" the placeholders {Listed(Placeholders(words[shared]))}, the English {Listed(Placeholders(english[shared]))}");
            }
        }

        List<string> every = [.. translations.Values.SelectMany(words => words.Keys).Distinct().Order(StringComparer.Ordinal)];
        foreach ((string name, Dictionary<string, string> words) in translations)
        {
            foreach (string missing in every.Where(missing => !words.ContainsKey(missing)))
            {
                List<string> others = [.. translations.Where(other => other.Value.ContainsKey(missing)).Select(other => other.Key)];
                problems.Add($"{name} lacks \"{missing}\", which {string.Join(", ", others)} has");
            }
        }
        foreach (string shared in every)
        {
            Dictionary<string, List<string>> given = translations.Where(each => each.Value.ContainsKey(shared))
                .ToDictionary(each => each.Key, each => Placeholders(each.Value[shared]));
            if (given.Values.Select(Listed).Distinct().Count() > 1)
                problems.Add($"the translations give \"{shared}\" different placeholders: {{{string.Join(", ", given.Select(each => $"'{each.Key}': {Listed(each.Value)}"))}}}");
        }

        foreach (string problem in problems)
            Console.WriteLine(problem);
        Console.WriteLine($"{problems.Count} problems; {translations.Count} translations of {every.Count} names, {english.Count} of the game's own words");
        return problems.Count > 0 ? 1 : 0;
    }
}
