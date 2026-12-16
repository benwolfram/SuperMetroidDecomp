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
