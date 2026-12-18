
namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// The game's words. Whatever writes something that shows words gives them here under the name the Godot game asks
/// for them by, and they are written together as the file of each language in the languages folder: the cartridge's two,
/// and every translation the extractor carries (#4834), which the game offers as it offers any file there.
/// </summary>
public sealed partial class EngineAssetWriter
{
    /// <summary>
    /// The cartridge's own languages, English and Japanese. Each language's file says which of them it is built on, as
    /// <c>cartridge_language</c>: what the cartridge shows in Japanese alone shows in a language built on its Japanese.
    /// </summary>
    private static readonly string[] CartridgeLanguages = ["english", "japanese"];

    /// <summary>The folder of the languages in the assets, each a file named for it and nothing else.</summary>
    private const string LanguagesFolder = "languages";

    /// <summary>The names the translations the extractor carries in itself are known by, before each one's file name.</summary>
    private const string TranslationResource = "Languages.";

    /// <summary>The words given so far, by name: in English, and in Japanese where no other Japanese is given.</summary>
    private readonly SortedDictionary<string, string> _words = new(StringComparer.Ordinal);

    /// <summary>
    /// The words given in Japanese where the cartridge's Japanese differs from its English, by name (#4829): the options
    /// pages the cartridge spells in each language. The cartridge's other words are English in both.
    /// </summary>
    private readonly SortedDictionary<string, string> _japaneseWords = new(StringComparer.Ordinal);

    /// <summary>Taken around each change of <see cref="_words"/>, which parts written at once give.</summary>
    private readonly Lock _wordsGate = new();

    /// <summary>Gives the words the Godot game asks for by <paramref name="name"/>, and gives the name back.</summary>
    /// <exception cref="InvalidOperationException">Other words were already given under the name.</exception>
    private string Words(string name, string words)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(words);
        lock (_wordsGate)
        {
            if (_words.TryGetValue(name, out string? given) && given != words)
                throw new InvalidOperationException($"The words named {name} are given twice, as \"{given}\" and as \"{words}\".");
            _words[name] = words;
        }

        return name;
    }

    /// <summary>Gives the Japanese words the Godot game asks for by <paramref name="name"/> in Japanese, and gives the name back.</summary>
    /// <exception cref="InvalidOperationException">Other Japanese words were already given under the name.</exception>
    private string JapaneseWords(string name, string words)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(words);
        lock (_wordsGate)
        {
            if (_japaneseWords.TryGetValue(name, out string? given) && given != words)
                throw new InvalidOperationException($"The Japanese words named {name} are given twice, as \"{given}\" and as \"{words}\".");
            _japaneseWords[name] = words;
        }

        return name;
    }

    /// <summary>
    /// Writes the words given, once for each of the cartridge's languages, and each translation the extractor carries,
    /// each with exactly the names of the English.
    /// </summary>
    /// <exception cref="InvalidDataException">A translation lacks a name the English has, has one it has not, or is built on none of the cartridge's languages.</exception>
    private void WriteWords()
    {
        GiveSetupWords();
        var english = new SortedDictionary<string, string>(_words, StringComparer.Ordinal);
        WriteLanguage("english", english);
        var japanese = new SortedDictionary<string, string>(_words, StringComparer.Ordinal);
        foreach ((string name, string words) in _japaneseWords)
            japanese[name] = words;
        WriteLanguage("japanese", japanese);

        foreach ((string resource, string language, SortedDictionary<string, string> translated) in CarriedTranslations())
        {
            string[] missing = [.. english.Keys.Where(name => !translated.ContainsKey(name))];
            string[] extra = [.. translated.Keys.Where(name => !english.ContainsKey(name))];
            if (missing.Length > 0 || extra.Length > 0)
            {
                throw new InvalidDataException(
                    $"The translation {resource} does not have the English's names: it lacks {(missing.Length == 0 ? "none" : string.Join(", ", missing))}, " +
                    $"and has {(extra.Length == 0 ? "none" : string.Join(", ", extra))} that the English has not.");
            }

            if (!CartridgeLanguages.Contains(translated["cartridge_language"]))
                throw new InvalidDataException($"The translation {resource} is built on \"{translated["cartridge_language"]}\", none of the cartridge's languages ({string.Join(", ", CartridgeLanguages)}).");
            WriteLanguage(language, translated);
        }
    }

    /// <summary>Each translation the extractor carries in itself: its resource's name, its language and its words by name.</summary>
    /// <exception cref="InvalidDataException">A translation is named for one of the cartridge's own languages, or is not one object of words by name.</exception>
    private static IEnumerable<(string Resource, string Language, SortedDictionary<string, string> Words)> CarriedTranslations()
    {
        System.Reflection.Assembly carrier = typeof(EngineAssetWriter).Assembly;
        foreach (string resource in carrier.GetManifestResourceNames().Where(name => name.StartsWith(TranslationResource, StringComparison.Ordinal)).Order(StringComparer.Ordinal))
        {
            string language = Path.GetFileNameWithoutExtension(resource[TranslationResource.Length..]);
            if (CartridgeLanguages.Contains(language))
                throw new InvalidDataException($"The translation {resource} is named for one of the cartridge's own languages.");
            using Stream stream = carrier.GetManifestResourceStream(resource) ?? throw new InvalidOperationException($"The extractor's resource {resource} could not be opened.");
            using var reader = new StreamReader(stream, System.Text.Encoding.UTF8);
            yield return (resource, language, ReadTranslation(resource, reader.ReadToEnd()));
        }
    }

    /// <summary>Reads a translation's file: one object of words by name.</summary>
    /// <exception cref="InvalidDataException">It is not one object of words by name, or gives a name twice.</exception>
    private static SortedDictionary<string, string> ReadTranslation(string resource, string json)
    {
        var words = new SortedDictionary<string, string>(StringComparer.Ordinal);
        try
        {
            var reader = new Rebirth.Json.JsonReader(json);
            reader.BeginObject();
            while (reader.NextProperty(out string name))
            {
                if (!words.TryAdd(name, reader.ReadString()))
                    throw reader.Twice();
            }

            reader.End();
        }
        catch (Rebirth.Json.JsonReadException problem)
        {
            throw new InvalidDataException($"The translation {resource} {problem.Message}", problem);
        }

        return words;
    }

    /// <summary>Writes a language's file: one object of its words by name, which the game reads as it is.</summary>
    private void WriteLanguage(string language, SortedDictionary<string, string> words)
    {
        var data = new Rebirth.Json.JsonWriter();
        data.BeginObject();
        foreach ((string name, string text) in words)
        {
            data.Name(name);
            data.String(text);
        }

        data.EndObject();
        _tree.WriteData($"{LanguagesFolder}/{language}.json", data.ToString());
    }
}
