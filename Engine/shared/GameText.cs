using Engine.Content;

namespace Engine.Shared;

/// <summary>
/// The game's words: every message, menu label, narration line and credit, each under a name, in one language.
/// Nothing in the game writes its own words; it asks for them by name.
/// </summary>
/// <remarks><code>{ "missile_tank": "MISSILE TANK", "save_prompt": "Would you like to save?" }</code></remarks>
public sealed class GameText
{
    private readonly string _file;
    private readonly Dictionary<string, string> _texts;

    private GameText(string file, Dictionary<string, string> texts, GameText? layout)
    {
        _file = file;
        _texts = texts;
        Layout = layout ?? this;
    }

    /// <summary>
    /// The words the places of these words on the game's screens were laid out for (#4834): these words themselves, or
    /// those of another language whose layouts this one uses. Words laid in the middle of something stay in its middle,
    /// moved by half the difference of their widths and these words' (<see cref="Ui.PlacedWords"/>).
    /// </summary>
    public GameText Layout { get; }

    /// <summary>The names of the words.</summary>
    public IReadOnlyCollection<string> Names => _texts.Keys;

    /// <summary>These words, laid out on the game's screens as <paramref name="layout"/>'s are.</summary>
    public GameText LaidOutAs(GameText layout)
    {
        ArgumentNullException.ThrowIfNull(layout);
        return new GameText(_file, _texts, layout);
    }

    /// <summary>The words in a language's data file, read once.</summary>
    public static GameText Read(ContentLibrary content, string path)
    {
        ArgumentNullException.ThrowIfNull(content);
        return content.Read(path, json =>
        {
            var reader = new Rebirth.Json.JsonReader(json);
            GameText words = Read(path, reader);
            reader.End();
            return words;
        });
    }

    /// <summary>
    /// The words <paramref name="words"/> gives by name: words from somewhere other than the assets, which
    /// <paramref name="source"/> names when a name is not there.
    /// </summary>
    public static GameText Of(string source, IReadOnlyDictionary<string, string> words)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(source);
        ArgumentNullException.ThrowIfNull(words);
        return new(source, new Dictionary<string, string>(words, StringComparer.Ordinal), null);
    }

    /// <summary>Reads the words of the object <paramref name="reader"/> is at, each under its name, from the file <paramref name="source"/>.</summary>
    /// <exception cref="Rebirth.Json.JsonReadException">The object is not one of words by name, or gives a name twice.</exception>
    private static GameText Read(string source, Rebirth.Json.JsonReader reader)
    {
        var texts = new Dictionary<string, string>(StringComparer.Ordinal);
        reader.BeginObject();
        while (reader.NextProperty(out string name))
        {
            if (!texts.TryAdd(name, reader.ReadString()))
                throw reader.Twice();
        }

        return new(source, texts, null);
    }

    /// <summary>Whether there are words under <paramref name="name"/>.</summary>
    public bool Has(string name) => _texts.ContainsKey(name);

    /// <summary>The words named <paramref name="name"/>; null where there are none.</summary>
    public string? Find(string name) => _texts.GetValueOrDefault(name);

    /// <summary>The words under <paramref name="name"/>.</summary>
    /// <exception cref="ContentException">The file has no words under that name.</exception>
    public string Get(string name) =>
        _texts.TryGetValue(name, out string? text) ? text : throw new ContentException(_file, $"has no words named \"{name}\".");

    /// <summary>
    /// The words under <paramref name="name"/> with each of <paramref name="fills"/> written in place of its placeholder, the
    /// placeholder's name in braces (<c>"PRESS L1 {seconds}"</c>): a language puts each where its words have it.
    /// </summary>
    /// <exception cref="ContentException">The file has no words under that name, or they have no place for one of the fills.</exception>
    public string Get(string name, params ReadOnlySpan<(string Placeholder, string Words)> fills)
    {
        string text = Get(name);
        foreach ((string placeholder, string words) in fills)
        {
            string mark = "{" + placeholder + "}";
            if (!text.Contains(mark, StringComparison.Ordinal))
                throw new ContentException(_file, $"has no {mark} in the words named \"{name}\".");
            text = text.Replace(mark, words, StringComparison.Ordinal);
        }

        return text;
    }

    /// <summary>
    /// The words under <paramref name="name"/> with every placeholder in them, a name in braces, written as
    /// <paramref name="fills"/> gives it: words laid on a screen that writes what it knows into whichever of its words have a
    /// place for it, as the choice of saved game writes the saved games' letters into its questions.
    /// </summary>
    /// <exception cref="ContentException">The file has no words under that name, or they have a placeholder the fills do not give.</exception>
    public string Fill(string name, IReadOnlyDictionary<string, string> fills)
    {
        ArgumentNullException.ThrowIfNull(fills);
        string text = Get(name);
        var filled = new System.Text.StringBuilder();
        int at = 0;
        while (text.IndexOf('{', at) is var open and >= 0)
        {
            int close = text.IndexOf('}', open);
            if (close < 0)
                throw new ContentException(_file, $"opens a brace it does not close in the words named \"{name}\".");
            string placeholder = text[(open + 1)..close];
            if (!fills.TryGetValue(placeholder, out string? words))
                throw new ContentException(_file, $"has {{{placeholder}}} in the words named \"{name}\", which nothing is written in there.");
            filled.Append(text, at, open - at).Append(words);
            at = close + 1;
        }

        return filled.Append(text, at, text.Length - at).ToString();
    }
}
