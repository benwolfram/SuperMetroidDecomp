using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Engine.Content;
using Engine.Core;
using Godot;
using Rebirth.Values;

namespace Game.Menus;

/// <summary>
/// Whether a full release newer than the running game is on GitHub, for the title's UPDATE (#4586): asked once, as
/// the game starts, of the project's releases. A full release is one whose version is <c>X.Y.Z</c> alone; test
/// versions (<c>X.Y.Z-anything</c>) are offered only to a player who has switched TEST UPDATES on. A game built with no release version, as every build but a
/// release's is, asks nothing; nor does one started by RecompLauncher (<c>RECOMPLAUNCHER=1</c>), which installs each
/// release itself and asks that its games never offer their own updates (#4669).
/// </summary>
/// <remarks>
/// The answer comes while the game goes on: nothing waits for it. Where GitHub cannot be asked or its answer read
/// (offline, no answer, an error), there is no UPDATE, and the failure is written to the log, nothing else: the owner's
/// ruling, 2026-12-05, that being offline must never stop the game. GitHub is asked through Godot's own HTTP and TLS,
/// not .NET's: on Android the game is .NET compiled for linux-bionic, whose TLS loads OpenSSL's libssl, which Android
/// gives no app, and it aborts the game where it finds none (#4794): through <see cref="GitHub"/>.
/// </remarks>
public sealed partial class ReleaseCheck : ISessionService
{
    /// <summary>The project's releases, newest first, as GitHub lists them.</summary>
    private const string Releases = $"/repos/{GitHub.Project}/releases?per_page=100";

    /// <summary>The project setting a release's build carries its version in, stamped by the release (tools/release.py).</summary>
    public const string VersionSetting = "application/config/version";

    /// <summary>The variable RecompLauncher sets to 1 for every game it starts.</summary>
    private const string LauncherSays = "RECOMPLAUNCHER";

    /// <summary>The project setting that names another list of releases to ask (<see cref="Feed"/>).</summary>
    public const string FeedSetting = "rebirth/update/releases";

    /// <summary>Where a newer release's game is kept once downloaded and checked.</summary>
    private const string Downloads = "user://update";

    /// <summary>
    /// The public half of the release key, which signs each release's update manifest (<see cref="UpdateRules"/>).
    /// PROTOTYPE KEY: made to test the update on Android; replaced by the key the release workflow holds before any release.
    /// </summary>
    private const string ReleaseKey = """
        -----BEGIN PUBLIC KEY-----
        MIICIjANBgkqhkiG9w0BAQEFAAOCAg8AMIICCgKCAgEApFov7yjKhytA4jpd4cn/
        r0G/WJhrOyvZSDycOgfLJtR3taup6+phyDZbuPfciLHKU6yFyf1nXC4LlXihQrfP
        tzp6W1Dg1rGEaE5hzpIjrrHgy1F3BHKn5KO9OF4jWd6qyuaFPeA17uuWvLOAcq/X
        0a5OXPfRSu0A3NJI/jgeT0kg1Z8Smk76n+SGxeOAKSY4o3R2cWYVI4gJ1pbPa77E
        pKRCy6YbJVCjlsuIwh9R2w+C9B4b2iE8Ch1aBGZoppTHu2PQNke0jNw/HVH1bhe0
        E2U3dJOccpWtaNBWEFAsBR1kflZhWbKuAsa5NgIZBtmEN1aq5UsTHbhdr5LqG1ZL
        y7I4AkR5zPvHSavJ3dNpndCSuftI0lC20yRdJCxu4CEjzDwUDSMrEw8wMfYX5vrd
        FYOm9X/o9oC77ue7G5Pn0TB4lteSLNO9AfxvqyECB6WHwQdoO0v7UrUT4D1ZZSnL
        bLIpieIMj1VGJ9qgVrLH3IKd5OAfmTW686aLgYhBeBqP+zwj+IC/ubvkPcsxylfT
        7R5L8eW+uNVNfIml/D7kHLynsLac2/1oLpa789cPjS+Ch7YRqeM466c2kJIsEb9P
        uB2WPMBpP2+yelqO+F3P3uGiZWnPBGfhDD5dZ6cd2lRTf/om7qBqhqRR00augUQe
        mhwcWL6BS1E+Tc1TG7rA1m0CAwEAAQ==
        -----END PUBLIC KEY-----
        """;

    private readonly string? _running;

    private List<GitHubReleaseData>? _releases;

    /// <summary>Whether test releases are wanted, as the title last said; what was chosen for, once chosen.</summary>
    private bool _wantsTests;
    private bool? _choseFor;

    /// <summary>Counts the choices begun, so that a download a later choice overtook is let go.</summary>
    private int _choice;

    private string? _newer;

    private string? _downloaded;

    /// <summary>A check for the version the running game was built as; for a build with none, or a game RecompLauncher started, one that asks nothing.</summary>
    public ReleaseCheck()
    {
        string running = ProjectSettings.GetSetting(VersionSetting, "").AsString();
        if (running.Length == 0 || System.Environment.GetEnvironmentVariable(LauncherSays) == "1")
            return;
        if (!RunningVersion().IsMatch(running))
            throw new InvalidOperationException($"The game was built as version \"{running}\", which is not X.Y.Z, with or without a test part.");
        _running = running;
        _ = Ask(Frames());
    }

    /// <summary>The page of the newest full release newer than the running game, once GitHub has said there is one; otherwise null.</summary>
    public string? NewerRelease => _newer;

    /// <summary>
    /// The newer release's game, downloaded and checked against the release key, where the game installs its own
    /// updates (Android); otherwise null, and UPDATE opens <see cref="NewerRelease"/>'s page.
    /// </summary>
    public string? Downloaded => _downloaded;

    /// <summary>
    /// Of <paramref name="releases"/> (each a tag and its page), the page of the newest full release, one tagged
    /// <c>vX.Y.Z</c> alone, that is newer than <paramref name="running"/>, a version <c>X.Y.Z</c> with or without a
    /// test part; null where there is none. A full release of the same <c>X.Y.Z</c> is newer than a test version of it.
    /// </summary>
    /// <exception cref="ArgumentException"><paramref name="running"/> is no version.</exception>
    public static string? NewestNewer(string running, IEnumerable<(string Tag, string Page)> releases) =>
        NewestNewer(running, releases, static release => release.Tag, tests: false) is { } newest ? newest.Page : null;

    /// <summary>
    /// Of <paramref name="releases"/>, the newest release newer than <paramref name="running"/>, each release's tag read
    /// by <paramref name="tagOf"/>: of the full releases alone, as
    /// <see cref="NewestNewer(string, IEnumerable{ValueTuple{string, string}})"/> chooses, or, where
    /// <paramref name="tests"/> (TEST UPDATES), of the test releases (<c>vX.Y.Z-anything</c>) too. Versions are ordered as
    /// NuGet orders them: a test version comes before the full release of its <c>X.Y.Z</c>. Null where there is none.
    /// </summary>
    /// <exception cref="ArgumentException"><paramref name="running"/> is no version.</exception>
    public static T? NewestNewer<T>(string running, IEnumerable<T> releases, Func<T, string> tagOf, bool tests)
    {
        ArgumentNullException.ThrowIfNull(releases);
        ArgumentNullException.ThrowIfNull(tagOf);
        if (!RunningVersion().IsMatch(running))
            throw new ArgumentException($"The running game's version \"{running}\" is not X.Y.Z, with or without a test part.", nameof(running));
        NuGetVersion own = NuGetVersion.Parse(running);
        (NuGetVersion Version, T Release)? newest = null;
        foreach (T release in releases)
        {
            string tag = tagOf(release);
            if (!FullRelease().IsMatch(tag) && !(tests && TestRelease().IsMatch(tag)))
                continue;
            NuGetVersion version = NuGetVersion.Parse(tag[1..]);
            if (version.IsAfter(own) && (newest is null || version.IsAfter(newest.Value.Version)))
                newest = (version, release);
        }

        return newest is { } found ? found.Release : default;
    }

    /// <summary>
    /// Where the releases are asked for: GitHub's list of the project's, unless the project setting
    /// <see cref="FeedSetting"/> names another list in the same form, as a test of the update does. What any list offers
    /// is installed only under the release key's signature (<see cref="Fetch"/>), so the setting trusts nothing new.
    /// </summary>
    private static string Feed => ProjectSettings.GetSetting(FeedSetting, GitHub.Api + Releases).AsString();

    /// <summary>Whether the check asks GitHub at all: in a release's build, not started by RecompLauncher.</summary>
    public bool Asks => _running is not null;

    /// <summary>
    /// Says whether test releases are wanted (TEST UPDATES), as the title does each frame it shows its menu; once the
    /// releases are known, the newer release is chosen for it again where it changed, and its game downloaded anew.
    /// </summary>
    public void Want(bool tests)
    {
        _wantsTests = tests;
        if (_releases is not null && _choseFor != tests)
            _ = Choose(tests, Frames());
    }

    /// <summary>Asks GitHub for the releases and chooses among them; a failure is logged and leaves none.</summary>
    private async Task Ask(SceneTree frames)
    {
        try
        {
            _releases = ReadReleases(System.Text.Encoding.UTF8.GetString(await GitHub.Get(Feed, frames)));
            await Choose(_wantsTests, frames);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException)
        {
            // The owner's ruling (#4586): no newer release is offered, and the failure goes to the log alone. Nothing
            // waits on this check, so whatever went wrong is caught here or never heard of.
            GD.PrintErr($"The check for a newer release could not ask GitHub: {exception}");
        }
    }

    /// <summary>
    /// Chooses the newer release, of the full releases or, where <paramref name="tests"/>, of the test releases too, and
    /// where the game installs its own updates (Android) downloads and checks its game first: UPDATE is offered once it is
    /// here and checked, or, where it cannot be, opens the release's page, as on every other system. What an earlier
    /// choice still downloads is let go once this one is begun.
    /// </summary>
    private async Task Choose(bool tests, SceneTree frames)
    {
        int choice = ++_choice;
        _choseFor = tests;
        (_newer, _downloaded) = (null, null);
        try
        {
            GitHubReleaseData? newer = NewestNewer(_running ?? throw new InvalidOperationException("A game that asks nothing chooses no release."),
                _releases ?? throw new InvalidOperationException("The releases are chosen among before they are known."), static release => release.TagName, tests);
            ForgetDownloadsBut(newer?.TagName);
            string? downloaded = null;
            if (newer is not null && OS.GetName() == "Android")
            {
                try
                {
                    downloaded = await Fetch(newer, UpdateRules.AndroidGame, frames);
                }
                catch (Exception exception) when (exception is not OutOfMemoryException)
                {
                    GD.PrintErr($"The newer release's game could not be downloaded and checked; UPDATE opens its page: {exception}");
                }
            }

            if (choice == _choice)
                (_newer, _downloaded) = (newer?.HtmlUrl, downloaded);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException)
        {
            GD.PrintErr($"The newer release could not be chosen: {exception}");
        }
    }

    /// <summary>The tree the check asks GitHub a frame at a time in.</summary>
    private static SceneTree Frames() =>
        Godot.Engine.GetMainLoop() as SceneTree ?? throw new InvalidOperationException("The game runs in no scene tree to ask GitHub a frame at a time in.");

    /// <summary>
    /// <paramref name="file"/> of <paramref name="release"/>, kept in its own folder of <see cref="Downloads"/> once the
    /// release's manifest is under the release key's signature and lists the file's very SHA-256; its path on disk. A
    /// copy an earlier start downloaded and that still has that SHA-256 is kept, not downloaded again.
    /// </summary>
    /// <exception cref="InvalidDataException">The release lacks the file, its manifest or signature; the signature is not the key's; or the file is not the one the manifest lists.</exception>
    /// <exception cref="IOException">A download failed, or the file could not be kept.</exception>
    private static async Task<string> Fetch(GitHubReleaseData release, string file, SceneTree frames)
    {
        byte[] manifest = await GitHub.Get(Asset(release, UpdateRules.ManifestName), frames);
        byte[] signature = await GitHub.Get(Asset(release, UpdateRules.SignatureName), frames);
        if (!Signed(manifest, signature))
            throw new InvalidDataException($"{release.TagName}'s update manifest is not signed by the release key.");
        string expected = UpdateRules.ExpectedHash(System.Text.Encoding.UTF8.GetString(manifest), release.TagName, file);
        string folder = ProjectSettings.GlobalizePath($"{Downloads}/{release.TagName}");
        Directory.CreateDirectory(folder);
        string path = Path.Join(folder, file);
        if (File.Exists(path) && UpdateRules.HashMatches(expected, await Sha256Of(path, frames)))
        {
            GD.Print($"{release.TagName}'s {file} was downloaded and checked before: {path}");
            return path;
        }

        await GitHub.Download(Asset(release, file), path, frames);
        if (!UpdateRules.HashMatches(expected, await Sha256Of(path, frames)))
        {
            File.Delete(path);
            throw new InvalidDataException($"{release.TagName}'s {file} is not the file its signed manifest lists.");
        }

        GD.Print($"{release.TagName}'s {file} is downloaded and checked against the release key: {path}");
        return path;
    }

    /// <summary>Where <paramref name="release"/>'s file <paramref name="name"/> is downloaded from.</summary>
    /// <exception cref="InvalidDataException">The release carries no such file, or names no https:// address for it.</exception>
    private static string Asset(GitHubReleaseData release, string name)
    {
        string? url = release.Assets.FirstOrDefault(asset => asset.Name == name)?.BrowserDownloadUrl;
        if (url is null)
            throw new InvalidDataException($"{release.TagName} carries no {name}.");
        if (!Uri.TryCreate(url, UriKind.Absolute, out Uri? address) || address.Scheme != Uri.UriSchemeHttps)
            throw new InvalidDataException($"{release.TagName}'s {name} is downloaded from \"{url}\", which is no https:// address.");
        return url;
    }

    /// <summary>Whether <paramref name="signature"/> is the release key's of <paramref name="manifest"/>.</summary>
    /// <remarks>Godot's crypto, not .NET's: on Android .NET's crypto loads OpenSSL, which the phone lacks, and aborts the game (#4794).</remarks>
    internal static bool Signed(byte[] manifest, byte[] signature)
    {
        var key = new CryptoKey();
        Expect(key.LoadFromString(ReleaseKey, publicOnly: true), "read the release key");
        using var sha256 = new HashingContext();
        sha256.Start(HashingContext.HashType.Sha256);
        sha256.Update(manifest);
        return new Crypto().Verify(HashingContext.HashType.Sha256, sha256.Finish(), signature, key);
    }

    /// <summary>
    /// The SHA-256 of the file <paramref name="path"/>, lowercase hex, by Godot's hashing for the reason
    /// <see cref="Signed"/> gives; read a part at a time, a frame between parts, so neither memory nor play is held up.
    /// </summary>
    private static async Task<string> Sha256Of(string path, SceneTree frames)
    {
        using var sha256 = new HashingContext();
        sha256.Start(HashingContext.HashType.Sha256);
        await using var file = new FileStream(path, FileMode.Open, System.IO.FileAccess.Read);
        byte[] part = new byte[4 * 1024 * 1024];
        int read;
        while ((read = await file.ReadAsync(part)) > 0)
        {
            sha256.Update(read == part.Length ? part : part[..read]);
            await frames.ToSignal(frames, SceneTree.SignalName.ProcessFrame);
        }

        return Convert.ToHexStringLower(sha256.Finish());
    }

    /// <summary>
    /// Deletes what earlier starts downloaded, but for the release tagged <paramref name="kept"/>, which may still be
    /// wanted: every other was installed by now or is no longer the newest. A failure is logged and changes nothing else.
    /// </summary>
    private static void ForgetDownloadsBut(string? kept)
    {
        try
        {
            string folder = ProjectSettings.GlobalizePath(Downloads);
            if (!Directory.Exists(folder))
                return;
            foreach (string release in Directory.GetDirectories(folder).Where(release => Path.GetFileName(release) != kept))
                Directory.Delete(release, recursive: true);
            foreach (string stray in Directory.GetFiles(folder))
                File.Delete(stray);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            GD.PrintErr($"Earlier downloads of the game could not be deleted: {exception}");
        }
    }

    /// <summary>Throws where Godot says <paramref name="doing"/> failed.</summary>
    /// <exception cref="IOException"><paramref name="error"/> is a failure.</exception>
    private static void Expect(Error error, string doing)
    {
        if (error != Error.Ok)
            throw new IOException($"The game could not {doing}: {error}.");
    }

    /// <summary>Each release GitHub lists in <paramref name="json"/>, its list of them.</summary>
    /// <exception cref="Rebirth.Json.JsonReadException">The list is not as GitHub writes it.</exception>
    private static List<GitHubReleaseData> ReadReleases(string json)
    {
        var reader = new Rebirth.Json.JsonReader(json);
        var releases = new List<GitHubReleaseData>();
        reader.BeginArray();
        while (reader.NextItem())
        {
            var release = new GitHubReleaseData();
            release.ReadJson(reader);
            releases.Add(release);
        }

        reader.End();
        return releases;
    }

    /// <inheritdoc/>
    public void BeginAgain()
    {
    }

    /// <inheritdoc/>
    public void Step(GameSession session)
    {
    }

    /// <inheritdoc/>
    public bool WantsToTakeOver => false;

    /// <inheritdoc/>
    public GameMode? TakesOver(PlayingMode playing) => null;

    [GeneratedRegex(@"^v(\d+)\.(\d+)\.(\d+)$")]
    private static partial Regex FullRelease();

    /// <summary>A test release's tag: <c>vX.Y.Z</c>, then a label NuGet can order, as <c>v2.1.0-test.3</c>.</summary>
    [GeneratedRegex(@"^v\d+\.\d+\.\d+-[0-9A-Za-z-]+(?:\.[0-9A-Za-z-]+)*$")]
    private static partial Regex TestRelease();

    [GeneratedRegex(@"^(\d+)\.(\d+)\.(\d+)(-.+)?$")]
    private static partial Regex RunningVersion();
}
