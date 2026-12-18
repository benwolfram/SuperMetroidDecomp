using System.Text.RegularExpressions;

namespace GodotRooms;

/// <summary>
/// Checks that every sound and piece of music the Godot project asks for by name is one the asset extractor writes.
/// </summary>
/// <remarks>
/// The audio writer writes one sound file for each of the old game's sounds, named for the library it is in and its name
/// there ("samus_", "enemy_" or "room_" and the old name in lower case with underscores), one file of nothing for each of
/// its requests that only stop sounds ("stop" after the library), and one music file for each of the old game's tracks,
/// named likewise. A sound's name may say the request's priority after a colon ("enemy_cry:low"), which must be one the
/// game knows. A set of music a room's version or the game's code names must be one of the old game's sets, named
/// likewise. This reads the sources as text: the Godot game's code, scenes and rooms and the extractor's writers, and
/// lists every name asked for that is none of those.
/// </remarks>
internal static class Audio
{
    /// <summary>A sound's name, which may say its priority after a colon.</summary>
    private const string Name = @"""([a-z0-9_]*(?::[a-z_]*)?)""";
    private static readonly HashSet<string> Priorities = ["when_idle", "low", "normal", "high", "essential"];

    public static int Run()
    {
        string audio = Path.Combine(Project.OldGame, "Audio");
        List<string> Members(string enumName) => Project.Members(Path.Combine(audio, enumName + ".cs"), enumName);

        var sounds = new HashSet<string>(StringComparer.Ordinal);
        foreach ((string library, string prefix) in new[] { ("SamusSound", "samus_"), ("EnemySound", "enemy_"), ("RoomSound", "room_") })
        {
            sounds.UnionWith(Members(library).Select(member => prefix + Project.Snake(member)));
            // A request that only stops sounds: "stop" after its library, and what it stops unless it stops everything.
            sounds.UnionWith(Members(library + "Stop").Select(member => prefix + (member == "Any" ? "stop" : "stop_" + Project.Snake(member))));
        }
        HashSet<string> music = [.. Members("MusicTrack").Select(Project.Snake)];
        HashSet<string> sets = [.. Members("MusicDataSet").Select(Project.Snake)];

        var askedSounds = new Dictionary<string, string>(StringComparer.Ordinal);
        var askedMusic = new Dictionary<string, string>(StringComparer.Ordinal);
        var askedSets = new Dictionary<string, string>(StringComparer.Ordinal);

        static void Ask(Dictionary<string, string> asked, string text, string pattern, string where, RegexOptions options = RegexOptions.None)
        {
            foreach (Match found in Regex.Matches(text, pattern, options))
                asked[found.Groups[1].Value] = where;
        }

        // The Godot game's code: the names its constants hold, the names it asks for outright, and the names its
        // properties of sounds and music start with.
        foreach (string path in CodeFiles())
        {
            string text = Project.Read(path);
            string where = Project.FromRepository(path);
            string file = Path.GetFileName(path);
            if (file == "Sounds.cs")
                Ask(askedSounds, text, @"const string \w+ = " + Name, where);
            if (file == "Music.cs")
                Ask(askedMusic, text, @"const string \w+ = " + Name, where);
            Ask(askedSounds, text, @"\bSounds\.Request\(\s*" + Name, where);
            Ask(askedMusic, text, @"\bRequestMusic\(\s*" + Name, where);
            Ask(askedSets, text, @"\bAskMusicSet\(\s*" + Name, where);
            Ask(askedSounds, text, @"public string \w*Sound(?!Folder)\w* \{ get; (?:set|init); \} = " + Name, where);
            Ask(askedMusic, text, @"public string (?!MusicSet\b)\w*(?:Music(?!Folder)|Fanfare)\w* \{ get; (?:set|init); \} = " + Name, where);
        }

        // Scenes, and the rooms' files: any property of a sound or of music.
        foreach (string path in Directory.EnumerateFiles(Path.Combine(Project.Game, "game"), "*.tscn", SearchOption.AllDirectories))
        {
            string where = Project.FromRepository(path);
            string text = Project.Read(path);
            Ask(askedSounds, text, @"^\w*Sound\w* = " + Name, where, RegexOptions.Multiline);
            Ask(askedMusic, text, @"^(?!MusicSet\b)\w*(?:Music|Fanfare)\w* = " + Name, where, RegexOptions.Multiline);
            Ask(askedSets, text, @"^MusicSet = " + Name, where, RegexOptions.Multiline);
            foreach (Match listed in Regex.Matches(text, @"^\w*Sounds\w* = \w*\((.*)\)\s*$", RegexOptions.Multiline))
                Ask(askedSounds, listed.Groups[1].Value, Name, where);
        }
        string rooms = Path.Combine(Project.Game, "game", "world", "rooms");
        foreach (string path in Directory.EnumerateDirectories(rooms).SelectMany(folder => Directory.EnumerateFiles(folder, "*.room")))
        {
            string where = Project.FromRepository(path);
            string text = Project.Read(path);
            Ask(askedSounds, text, @"""\w*sound"": " + Name, where);
            Ask(askedMusic, text, @"""(?!music_set"")\w*(?:music|fanfare)"": " + Name, where);
            Ask(askedSets, text, @"""music_set"": " + Name, where);
            foreach (Match listed in Regex.Matches(text, @"""\w*sounds\w*"": \[([^\]]*)\]"))
                Ask(askedSounds, listed.Groups[1].Value, Name, where);
        }

        // The extractor's writers name sounds through EngineNames.Sound, which names them rightly by its making; a name
        // written out by hand is checked.
        foreach (string path in Project.WriterFiles())
        {
            string where = Project.FromRepository(path);
            string text = Project.Read(path);
            Ask(askedSounds, text, @"""sound:([a-z0-9_]+(?::[a-z_]*)?)""", where);
            Ask(askedSounds, text, @"\[""\w*sound\w*""\] = " + Name, where);
            Ask(askedMusic, text, @"\[""\w*(?:music|fanfare)\w*""\] = " + Name, where);
        }

        var problems = new List<string>();
        foreach ((string asked, string where) in askedSounds.OrderBy(pair => pair.Key, StringComparer.Ordinal))
        {
            int colon = asked.IndexOf(':');
            string name = colon < 0 ? asked : asked[..colon];
            if (name.Length > 0 && !sounds.Contains(name))
                problems.Add($"{where} asks for the sound \"{name}\", which is none of the old game's sounds");
            if (colon >= 0 && !Priorities.Contains(asked[(colon + 1)..]))
                problems.Add($"{where} asks for the sound \"{asked}\", whose priority is none of {string.Join(", ", Priorities.Order(StringComparer.Ordinal))}");
        }
        foreach ((string name, string where) in askedMusic.OrderBy(pair => pair.Key, StringComparer.Ordinal))
        {
            if (name.Length > 0 && !music.Contains(name))
                problems.Add($"{where} asks for the music \"{name}\", which is none of the old game's tracks");
        }
        foreach ((string name, string where) in askedSets.OrderBy(pair => pair.Key, StringComparer.Ordinal))
        {
            if (name.Length > 0 && !sets.Contains(name))
                problems.Add($"{where} names the set of music \"{name}\", which is none of the old game's sets");
        }

        foreach (string problem in problems)
            Console.WriteLine(problem);
        Console.WriteLine($"{problems.Count} problems; {askedSounds.Count} sounds and {askedMusic.Count} pieces of music asked for, of {sounds.Count} sounds and {music.Count} pieces written");
        return problems.Count > 0 ? 1 : 0;
    }

    /// <summary>The Godot game's code and the shared engine's, none of their checks and nothing in a hidden folder.</summary>
    internal static IEnumerable<string> CodeFiles() =>
        new[] { Project.Game, Project.Engine }.SelectMany(root => Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories)
            .Where(path => !Path.GetRelativePath(root, path).Split(Path.DirectorySeparatorChar).Any(part => part.StartsWith('.'))))
            .Where(path => !path.Contains($"{Path.DirectorySeparatorChar}tests{Path.DirectorySeparatorChar}", StringComparison.Ordinal));
}
