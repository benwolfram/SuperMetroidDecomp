using System.Text.RegularExpressions;

namespace Game.Menus;

/// <summary>
/// What a release's signed update manifest must say before the game installs a file of the release itself. The release
/// carries <see cref="ManifestName"/>, signed by the project's release key as <see cref="SignatureName"/>; the game
/// checks the signature (<see cref="ReleaseCheck"/>), then these rules: the manifest names the very release it came
/// with, so an older release's signed manifest cannot be passed off as a newer one's, and it lists the SHA-256 of each
/// file, which the downloaded file must have.
/// </summary>
public static partial class UpdateRules
{
    /// <summary>The release's manifest: its first line names the release, each line after it a file's SHA-256 and name.</summary>
    public const string ManifestName = "update-manifest.txt";

    /// <summary>The release key's signature of <see cref="ManifestName"/>: RSA, PKCS#1 v1.5, over its SHA-256.</summary>
    public const string SignatureName = ManifestName + ".sig";

    /// <summary>The game for Android, as a release carries it.</summary>
    public const string AndroidGame = "SuperMetroid-Rebirth-android-arm64.apk";

    /// <summary>The first line of the manifest of the release tagged <paramref name="tag"/>.</summary>
    public static string Heading(string tag) => $"SuperMetroid Rebirth update {tag}";

    /// <summary>
    /// The SHA-256, lowercase hex, that <paramref name="manifest"/>, the signed manifest of the release tagged
    /// <paramref name="tag"/>, lists for <paramref name="file"/>.
    /// </summary>
    /// <exception cref="InvalidDataException">The manifest names another release, is not as written, or lists the file never or more than once.</exception>
    public static string ExpectedHash(string manifest, string tag, string file)
    {
        ArgumentNullException.ThrowIfNull(manifest);
        string[] lines = manifest.TrimStart('\uFEFF').ReplaceLineEndings("\n").TrimEnd('\n').Split('\n');
        if (lines[0] != Heading(tag))
            throw new InvalidDataException($"The update manifest is not {tag}'s: it begins \"{lines[0]}\".");
        string? found = null;
        foreach (string line in lines.Skip(1))
        {
            Match entry = Entry().Match(line);
            if (!entry.Success)
                throw new InvalidDataException($"The update manifest's line \"{line}\" is not a SHA-256 and a file name.");
            if (entry.Groups[2].Value != file)
                continue;
            if (found is not null)
                throw new InvalidDataException($"The update manifest lists {file} more than once.");
            found = entry.Groups[1].Value;
        }

        return found ?? throw new InvalidDataException($"The update manifest does not list {file}.");
    }

    /// <summary>Whether <paramref name="actual"/>, a file's SHA-256, is the <paramref name="expected"/> one, each lowercase hex.</summary>
    public static bool HashMatches(string expected, string actual) => string.Equals(expected, actual, StringComparison.Ordinal);

    /// <summary>A release's game for Windows: a zip of its folder.</summary>
    public const string WindowsGame = "SuperMetroid-Rebirth-windows-x64.zip";

    /// <summary>A release's game for Linux: a tar.gz of its folder, which keeps each program's leave to run.</summary>
    public const string LinuxGame = "SuperMetroid-Rebirth-linux-x86_64.tar.gz";

    /// <summary>
    /// The file of a release that is the game on the system Godot names <paramref name="system"/>; null where the game
    /// installs none of its own, and UPDATE opens the release's page.
    /// </summary>
    public static string? GameFile(string system) => system switch
    {
        "Android" => AndroidGame,
        "Windows" => WindowsGame,
        "Linux" => LinuxGame,
        _ => null,
    };

    /// <summary>
    /// <paramref name="name"/>, an archive's name of a file in it, as a path within the folder it is unpacked into, in
    /// the system's own separators: never rooted, never a drive, never reaching above that folder.
    /// </summary>
    /// <exception cref="InvalidDataException">The name is empty, rooted, names a drive, or has a part that is empty, <c>.</c> or <c>..</c>.</exception>
    public static string EntryPath(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        string[] parts = name.TrimEnd('/', '\\').Split('/', '\\');
        if (name.Length == 0 || name[0] is '/' or '\\' || name.Contains(':')
            || parts.Any(part => part.Length == 0 || part is "." or ".."))
            throw new InvalidDataException($"The update's archive names \"{name}\", which is not a path within its folder.");
        return Path.Join(parts);
    }

    /// <summary>
    /// A release's notes, as GitHub's page writes them in Markdown, as plain lines for the game's lettering: headings,
    /// list marks, links, emphasis and code marks made plain; the pull request's author and address GitHub adds to each
    /// change, the full changelog's address, the downloads the release workflow describes, and comments, left out; and
    /// no more than one empty line between paragraphs. Empty where there are none.
    /// </summary>
    public static IReadOnlyList<string> PlainNotes(string? body)
    {
        if (string.IsNullOrWhiteSpace(body))
            return [];
        string text = Comment().Replace(body.ReplaceLineEndings("\n"), "");
        var lines = new List<string>();
        foreach (string raw in text.Split('\n'))
        {
            string line = raw.Trim();
            if (line.StartsWith("**Full Changelog**", StringComparison.Ordinal) || line.StartsWith("Downloads:", StringComparison.Ordinal))
                continue;
            line = Heading().Replace(line, "");
            line = Bullet().Replace(line, "- ");
            line = PullRequest().Replace(line, "");
            line = Link().Replace(line, "$1");
            line = line.Replace("**", "").Replace("__", "").Replace("`", "");
            line = Lettered(line);
            if (line.Length == 0 && (lines.Count == 0 || lines[^1].Length == 0))
                continue;
            lines.Add(line);
        }

        while (lines.Count > 0 && lines[^1].Length == 0)
            lines.RemoveAt(lines.Count - 1);
        return lines;
    }

    /// <summary>
    /// <paramref name="line"/> in what the game's lettering draws: typographic quotes and dashes as their plain forms, and
    /// anything past Latin-1 (an emoji, say) left out, as is any control character.
    /// </summary>
    private static string Lettered(string line)
    {
        var plain = new System.Text.StringBuilder(line.Length);
        foreach (char letter in line.Replace("\u2026", "...", StringComparison.Ordinal))
        {
            char shown = letter switch
            {
                '\u2018' or '\u2019' => '\'',
                '\u201C' or '\u201D' => '"',
                '\u2013' or '\u2014' => '-',
                _ => letter,
            };
            if (shown <= '\u00FF' && !char.IsControl(shown))
                plain.Append(shown);
        }

        return plain.ToString().Trim();
    }

    [GeneratedRegex(@"<!--.*?-->", RegexOptions.Singleline)]
    private static partial Regex Comment();

    [GeneratedRegex(@"^#+\s*")]
    private static partial Regex Heading();

    [GeneratedRegex(@"^[*+-]\s+")]
    private static partial Regex Bullet();

    [GeneratedRegex(@"\s+by @\S+ in https?://\S+$")]
    private static partial Regex PullRequest();

    [GeneratedRegex(@"\[([^\]]*)\]\([^)]*\)")]
    private static partial Regex Link();

    /// <summary>
    /// The words of the update page's first row: on a system the game installs nothing of its own on, OPEN RELEASE PAGE;
    /// while the download comes, CANCEL; once it is done, INSTALL on Android or RESTART TO UPDATE on Windows and Linux;
    /// before, DOWNLOAD.
    /// </summary>
    public static string UpdateRow(ReleaseCheck.UpdateKind kind, bool downloading, bool ready) => kind switch
    {
        ReleaseCheck.UpdateKind.Page => "update_open_page",
        _ when downloading => "update_cancel",
        ReleaseCheck.UpdateKind.Install when ready => "update_install",
        ReleaseCheck.UpdateKind.Restart when ready => "update_restart",
        _ => "update_download",
    };

    /// <summary>
    /// The words of the line above the update page's buttons: INSTALLING while RESTART TO UPDATE puts the game in
    /// place; CHECKING while the download, all come, is checked; none while it comes, which a bar shows
    /// (<see cref="Percent"/>); COULD NOT INSTALL THE UPDATE once RESTART TO UPDATE last could not put it in
    /// place; THE DOWNLOAD FAILED once the last download failed; otherwise none.
    /// </summary>
    public static string? UpdateStatus(double? progress, bool installing, bool failed, bool installFailed = false) =>
        installing ? "update_installing"
        : progress >= 1 ? "update_checking"
        : progress is not null ? null
        : installFailed ? "update_install_failed"
        : failed ? "update_failed"
        : null;

    /// <summary>How far a download has come, as a whole percent, 0 to 100.</summary>
    public static int Percent(double progress) => (int)Math.Clamp(progress * 100, 0, 100);

    /// <summary>
    /// What a game started again after its update is started with: the engine's arguments it was started with, then,
    /// after <c>--</c>, its own, which Godot gives apart from the engine's.
    /// </summary>
    public static string[] RestartArguments(IReadOnlyList<string> engine, IReadOnlyList<string> user) =>
        user.Count == 0 ? [.. engine] : [.. engine, "--", .. user];

    /// <summary>How many updates the update's page and the title take to fade into each other: quicker than the title's leaving for play.</summary>
    public const int QuickFadeUpdates = 8;

    /// <summary>
    /// A line of the release notes (<see cref="PlainNotes"/>) wrapped to <paramref name="most"/> characters: a point
    /// (<c>- </c>) goes on under its own words, not under its dash; a blank line stays one.
    /// </summary>
    public static IEnumerable<string> NoteLines(string line, int most)
    {
        ArgumentNullException.ThrowIfNull(line);
        if (line.Length == 0)
            return [""];
        if (!line.StartsWith("- ", StringComparison.Ordinal))
            return OptionsMenuLook.Wrapped(line, most);
        return OptionsMenuLook.Wrapped(line[2..], most - 2).Select((words, at) => (at == 0 ? "- " : "  ") + words);
    }

    /// <summary>What a file being downloaded is named, after the name it is kept under once checked.</summary>
    public const string PartSuffix = ".part";

    /// <summary>How long after the title last showed UPDATE it is taken to show it still, in milliseconds.</summary>
    public const ulong TitleShowsFor = 500;

    /// <summary>
    /// Whether the title still shows UPDATE at <paramref name="now"/>, having last shown it at <paramref name="seen"/>,
    /// each in milliseconds: only then does a finished download open the installer or the release's page, so that
    /// neither opens over play, nor over the game come back from the background.
    /// </summary>
    public static bool TitleShows(ulong seen, ulong now) => now >= seen && now - seen <= TitleShowsFor;

    /// <summary>A manifest line, as sha256sum writes it: 64 lowercase hex digits, two spaces, the file's name.</summary>
    [GeneratedRegex(@"^([0-9a-f]{64})  (\S+)$")]
    private static partial Regex Entry();
}
