using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Fonts;

namespace GodotRooms;

/// <summary>
/// Checks every language the made assets offer against the English (#4834): the same names, the same placeholders, and
/// words every lettering that draws them can draw.
/// </summary>
/// <remarks>
/// A language is a file of the assets' languages folder. Each must have exactly the names the English file has, and under
/// each name the same placeholders in braces, which the game fills. Every character of every language's words must be one
/// the lettering that draws them has (a space always is): the lettering a data file places them in ("words" beside
/// "lettering"), or, for words the game's code draws, the lettering their kind is drawn in (<see cref="Kinds"/>), or the
/// font of the Godot game's own menus. It prints each problem, naming the language, the words and the character, and how
/// much wider than the English a language's words laid at the cartridge's places from their left are, for their layouts
/// to be looked at (words the cartridge laid in the middle of something keep their middle).
/// </remarks>
internal static class Languages
{
    private static readonly string[] MenuFonts =
    [
        "Game/game/fonts/super-metroid-snes/super-metroid-snes.ttf",
        "Game/game/fonts/super-metroid-large-snes/super-metroid-large-snes.ttf",
    ];

    /// <summary>The font both menu fonts fall back on: the flags beside the languages' names (#4870).</summary>
    private static readonly string[] MenuFallbacks = ["Game/game/fonts/noto-color-emoji-flags/noto-color-emoji-flags.ttf"];

    /// <summary>The letterings the words the game's code draws are drawn in, by what their names begin or end with.</summary>
    private static readonly (Regex Pattern, string[] Files)[] Kinds =
    [
        (new(@"^station_"), ["lettering/cut_4.json", "lettering/cut_7.json"]),
        (new(@"^word_"), ["messages/lettering/text_font.json"]),
        (new(@"_title$"), ["messages/lettering/title_font.json"]),
        (new(@"_(description|controls.*|cartridge)$|_completed$|_confirmation$|^message_"), ["messages/lettering/text_font.json"]),
        (new(@"^intro_(?!first_card|space_colony)"), ["cinematics/intro/narration_font.json"]),
        (new(@"^intro_space_colony$"), ["cinematics/intro/caption_font.json"]),
        (new(@"^ceres_self_destruct_warning$"), ["text/typed/ceres_self_destruct_warning_font.json"]),
        (new(@"^zebes_time_bomb_warning$"), ["text/typed/zebes_time_bomb_warning_font.json"]),
        (new(@"^ending_clear_time$"), ["cinematics/ending/clear_time_font.json"]),
        (new(@"^ending_time_to_the_(minute|second)$"), ["cinematics/ending/clear_time_figures.json"]),
        (new(@"^ending_(completed_successfully|operation_was)$"), ["cinematics/ending/completion_font.json"]),
        (new(@"^ending_final_message$"), ["cinematics/ending/final_large_font.json"]),
        (new(@"^ending_item_percentage$"), ["cinematics/ending/percentage_small_font.json"]),
        (new(@"^file_select_[abc]$"), ["menus/lettering/small_0.json"]),
    ];

    /// <summary>The words of the Godot game's own screens, drawn in its menus' fonts.</summary>
    private static readonly Regex MenuWords = new(@"^(menu|mapping|setup|difficulty|randomizer|import|title_menu|touch|glitch|mods?|modes|objectives?)_|^language(_flag)?$|^(pause_objectives|gba_moved)$");

    /// <summary>Words no lettering draws: what a language says of itself, and the pause screen's CONFIG and OBJ, in a font of the game's own.</summary>
    private static readonly HashSet<string> Undrawn = ["cartridge_language", "locale", "pause_config", "pause_objectives_button"];

    /// <summary>
    /// The words of the setup that has the assets made, drawn in Godot's own font before there are any assets (#4834), and
    /// those of a diagnostic run (#4907), of the shaders drawn before play (#4951, #4970) and of the folder Android's game
    /// asks for (#5091), drawn in it too.
    /// </summary>
    private static readonly Regex SetupWords = new(@"^(assets|diagnostic|shaders?|folder)_");

    private static readonly Regex Placeholder = new(@"\{[a-z_]+\}");

    private static List<string> Placeholders(string words) => [.. Placeholder.Matches(words).Select(match => match.Value).Order(StringComparer.Ordinal)];

    /// <summary>The characters of words that a lettering draws: not their placeholders or line breaks, each a whole code point.</summary>
    private static HashSet<string> Drawn(string words) =>
        [.. Placeholder.Replace(words, "").EnumerateRunes().Select(rune => rune.ToString()).Where(character => character is not ("\n" or " "))];

    /// <summary>Names as a list in brackets, each in quotes.</summary>
    private static string Listed(IEnumerable<string> names) => "[" + string.Join(", ", names.Select(name => $"'{name}'")) + "]";

    /// <summary>Names as a list in brackets, or "nothing" for none.</summary>
    private static string Show(IEnumerable<string> names) => names.Any() ? Listed(names) : "nothing";

    public static int Run(string[] args)
    {
        string assets = args.Length > 0 ? args[0] : Path.Combine(Project.Game, "assets");
        var languages = new SortedDictionary<string, Dictionary<string, string>>(StringComparer.Ordinal);
        foreach (string path in Directory.EnumerateFiles(Path.Combine(assets, "languages"), "*.json"))
            languages[Path.GetFileNameWithoutExtension(path)] = JsonNode.Parse(File.ReadAllText(path))!.AsObject().ToDictionary(pair => pair.Key, pair => pair.Value!.ToString());
        Dictionary<string, string> english = languages["english"];
        var problems = new List<string>();

        var letterings = new Dictionary<string, Dictionary<string, int>>(StringComparer.Ordinal);
        Dictionary<string, int> Lettering(string file)
        {
            if (!letterings.TryGetValue(file, out Dictionary<string, int>? widths))
            {
                JsonNode data = JsonNode.Parse(File.ReadAllText(Path.Combine(assets, file)))!;
                List<string> characters = [.. data["characters"]!.AsArray().Select(character => character!.ToString())];
                List<int> each = data["widths"] is JsonArray { Count: > 0 } given
                    ? [.. given.Select(width => width!.GetValue<int>())]
                    : [.. Enumerable.Repeat(data["cell"]!["width"]!.GetValue<int>(), characters.Count)];
                widths = new Dictionary<string, int>(StringComparer.Ordinal);
                foreach ((string character, int width) in characters.Zip(each))
                    widths[character] = width;
                letterings[file] = widths;
            }
            return widths;
        }

        // Where the data places each name's words, in which lettering: under a key named for one of the cartridge's
        // languages, only for the languages laid out as it (their "cartridge_language").
        var placed = new Dictionary<string, HashSet<(string File, string? Layout)>>(StringComparer.Ordinal);
        var leftAligned = new HashSet<string>(StringComparer.Ordinal);
        void Walk(JsonNode? value, string? layout)
        {
            if (value is JsonObject members)
            {
                if (members["words"] is JsonValue words && words.TryGetValue(out string? name) && members["lettering"] is JsonValue lettering && lettering.TryGetValue(out string? file))
                {
                    if (!placed.TryGetValue(name, out HashSet<(string, string?)>? places))
                        placed[name] = places = [];
                    places.Add((file, layout));
                    if (!Truthy(members["centred"]))
                        leftAligned.Add(name);
                }
                foreach ((string key, JsonNode? inner) in members)
                    Walk(inner, key is "english" or "japanese" ? key : layout);
            }
            else if (value is JsonArray items)
            {
                foreach (JsonNode? inner in items)
                    Walk(inner, layout);
            }
        }
        foreach (string path in Directory.EnumerateFiles(assets, "*.json", SearchOption.AllDirectories))
        {
            string relative = Path.GetRelativePath(assets, path).Replace('\\', '/');
            if (relative.StartsWith("languages/", StringComparison.Ordinal) || relative == "pictures.json")
                continue;
            JsonNode? parsed;
            try
            {
                parsed = JsonNode.Parse(File.ReadAllBytes(path));
            }
            catch (Exception unread) when (unread is System.Text.Json.JsonException or System.Text.DecoderFallbackException)
            {
                // A file of the assets that is not JSON text, as a picture's data named so, holds no words.
                continue;
            }
            Walk(parsed, null);
        }

        HashSet<string> Characters(string font) => [.. TrueTypeFont.Read(Path.Combine(Project.Repository, font)).Characters.Keys.Select(char.ConvertFromUtf32)];
        HashSet<string> menuCharacters = MenuFonts.Select(Characters).Aggregate((all, each) => [.. all.Intersect(each)]);
        foreach (string font in MenuFallbacks)
            menuCharacters.UnionWith(Characters(font));

        var growth = new List<string>();
        foreach ((string language, Dictionary<string, string> words) in languages)
        {
            if (!words.Keys.ToHashSet().SetEquals(english.Keys))
            {
                List<string> missing = [.. english.Keys.Except(words.Keys).Order(StringComparer.Ordinal)];
                List<string> extra = [.. words.Keys.Except(english.Keys).Order(StringComparer.Ordinal)];
                problems.Add($"{language} lacks {Show(missing)} and has {Show(extra)} the English has not");
            }
            foreach ((string name, string text) in words.OrderBy(pair => pair.Key, StringComparer.Ordinal))
            {
                if (!english.TryGetValue(name, out string? inEnglish))
                    continue;
                if (!Placeholders(text).SequenceEqual(Placeholders(inEnglish)))
                    problems.Add($"{language}: {name} has the placeholders {Listed(Placeholders(text))}, the English {Listed(Placeholders(inEnglish))}");
                if (Undrawn.Contains(name) || SetupWords.IsMatch(name))
                    continue;
                // Words placed only in the other cartridge layout are not drawn in this language.
                List<string> files = [.. (placed.GetValueOrDefault(name) ?? []).Where(place => place.Layout is null || place.Layout == words["cartridge_language"])
                    .Select(place => place.File).Order(StringComparer.Ordinal)];
                if (files.Count == 0 && placed.ContainsKey(name))
                    continue;
                if (files.Count == 0)
                    files = [.. Kinds.FirstOrDefault(kind => kind.Pattern.IsMatch(name)).Files ?? []];
                if (files.Count == 0 && MenuWords.IsMatch(name))
                {
                    List<string> unmade = [.. Drawn(text).Except(menuCharacters).Order(StringComparer.Ordinal)];
                    if (unmade.Count > 0)
                        problems.Add($"{language}: {name} has {string.Concat(unmade)}, which the menus' fonts do not draw");
                    continue;
                }
                if (files.Count == 0)
                {
                    problems.Add($"{language}: nothing says which lettering draws {name}");
                    continue;
                }
                foreach (string file in files)
                {
                    Dictionary<string, int> characters = Lettering(file);
                    List<string> unmade = [.. Drawn(text).Except(characters.Keys).Order(StringComparer.Ordinal)];
                    if (unmade.Count > 0)
                        problems.Add($"{language}: {name} has {string.Concat(unmade)}, which {file} does not draw");
                    else if (leftAligned.Contains(name) && language != "english" && !text.Contains('\n'))
                    {
                        int Width(string laid) => Placeholder.Replace(laid, "A").EnumerateRunes()
                            .Sum(rune => characters.TryGetValue(rune.ToString(), out int width) ? width : characters.GetValueOrDefault(" "));
                        int width = Width(text), was = Width(inEnglish);
                        if (width > was)
                            growth.Add($"{language}: {name} is {width - was} pixels wider than the English ({width} against {was}) in {file}");
                    }
                }
            }
        }

        foreach (string line in growth)
            Console.WriteLine(line);
        foreach (string problem in problems)
            Console.WriteLine(problem);
        Console.WriteLine($"{problems.Count} problems; {languages.Count} languages of {english.Count} names");
        return problems.Count > 0 ? 1 : 0;
    }

    private static bool Truthy(JsonNode? node) => node switch
    {
        null => false,
        JsonValue value when value.TryGetValue(out bool flag) => flag,
        JsonValue value when value.TryGetValue(out string? text) => text.Length > 0,
        JsonValue value when value.TryGetValue(out double number) => number != 0,
        JsonArray array => array.Count > 0,
        JsonObject obj => obj.Count > 0,
        _ => true,
    };
}
