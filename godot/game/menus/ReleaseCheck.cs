using System.Text.RegularExpressions;
using System.Threading;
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
    /// The public halves of the release keys, either of which may sign a release's update manifest (<see cref="UpdateRules"/>):
    /// the key the release workflow signs with, then a spare, kept as a secret of its own, which it signs with only once
    /// the first is lost or leaked. Each game trusts both, so a release signed with the spare installs over any game,
    /// and the next release names a new spare (tools/release.py refuses to sign with a key the game does not trust).
    /// PROTOTYPE KEY: both made to test the update on Android; replaced by the workflow's keys before any release.
    /// </summary>
    private static readonly string[] ReleaseKeys =
    [
        """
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
        """,
        """
        -----BEGIN PUBLIC KEY-----
        MIICIjANBgkqhkiG9w0BAQEFAAOCAg8AMIICCgKCAgEAxkCa/gI36+4I7HJjeGZa
        BBfSA5k46hAx1L/ebzzjOQRQxZHHWV6iAUQghXzA8rldOSZvWoIP1g2/qyIL6OYA
        C9ZOCOKi5H0s99nB8TtrXGcjvC/LRM9UoH3QR7TLBMLFo6t6ioB+xxpkXlttrznj
        nr4gBEzZKV74gLlUiA76nuhQI0IIOgNy4Nh6l2wcsQR2yNfz35PVKATeLUeI7qxB
        qFWAj5SvOpPtDvx10FIP+N/Fc2be57adRt7m2OJkWea9O74+566P81k+Fx1ylHo6
        V5++aGSYh54QGA2kmmtRYSngXTAC7EiMavbGHuSB32fj6FsIwGanExPrC0c3nQbP
        kOAoCOami7KtDrZUpiKg6a2c0tIb5VLJYWSWypPHKrNIuy4lnAJ9DoTDCFv0TgY7
        rwge1NUEPvoWB7uSHoUDpZ3FuSxd/L2vn8qvO+qE5wkXpqNfkZfeZYqaLCqoZZFd
        AVWTBjC5TBoHd0PKrk0ucs+6ELSPaijFH25CBrrCofSkD+UytLhTuofatUxvchEq
        e/KU2vJ2Sh3lPaePPprSGPZtNiKC/t/8dbp+zQQ1nVntZw3PS0GEvXqRCqtiWNdj
        /E/Ei3MKfGfr9ZHEf2F6uYp3SLasEGNK3jLEh8iQFs//79esNdKU4dofN1epNYW3
        AkuXOflWef3wZ+Pks56lL8kCAwEAAQ==
        -----END PUBLIC KEY-----
        """,
    ];

    private readonly string? _running;

    private List<GitHubReleaseData>? _releases;

    /// <summary>Whether test releases are wanted, as the title last said; what was chosen for, once chosen.</summary>
    private bool _wantsTests;
    private bool? _choseFor;

    private GitHubReleaseData? _newer;

    /// <summary>Whether GitHub is being asked for the releases now; whether it was last asked and could not answer.</summary>
    private bool _asking, _askFailed;

    /// <summary>How far the newer release's game has come down, from 0 to 1, while it is downloaded; null while it is not.</summary>
    private double? _progress;

    /// <summary>Cancels the download under way (<see cref="Cancel"/>); null while none is.</summary>
    private CancellationTokenSource? _cancel;

    /// <summary>Whether the last download failed, for the page of the update to say so until it is taken again.</summary>
    private bool _failed;

    /// <summary>Whether RESTART TO UPDATE is putting the downloaded game in place; whether it last could not.</summary>
    private bool _installing, _installFailed;

    /// <summary>A release's game downloaded and checked this session, and where it is kept; null before one is.</summary>
    private (GitHubReleaseData Release, string Path)? _ready;

    /// <summary>When the title or the update's page last showed the update (<see cref="Want"/>), in Godot's ticks; whatever the download opens, it opens only then.</summary>
    private ulong _titleSeen;

    /// <summary>A check for the version the running game was built as; for a build with none, or a game RecompLauncher started, one that asks nothing.</summary>
    public ReleaseCheck()
    {
        string running = ProjectSettings.GetSetting(VersionSetting, "").AsString();
        if (running.Length == 0 || System.Environment.GetEnvironmentVariable(LauncherSays) == "1")
            return;
        if (!RunningVersion().IsMatch(running))
            throw new InvalidOperationException($"The game was built as version \"{running}\", which is not X.Y.Z, with or without a test part.");
        _running = running;
        if (Kind == UpdateKind.Restart)
            DesktopUpdate.ForgetAside(GameFolder);
        _ = Ask(Frames(), forget: true);
    }

    /// <summary>How the running game takes an update.</summary>
    public enum UpdateKind
    {
        /// <summary>The release's page opens in the web browser: a system the game installs nothing of its own on.</summary>
        Page,

        /// <summary>Android: the game downloads the release's APK and opens the system's installer on it.</summary>
        Install,

        /// <summary>Windows and Linux: the game downloads the release's game, then puts it in place of its own and starts again (<see cref="DesktopUpdate"/>).</summary>
        Restart,
    }

    /// <summary>What GitHub last said of the releases, for CHECK FOR UPDATES.</summary>
    public enum CheckState
    {
        /// <summary>It is being asked now.</summary>
        Checking,

        /// <summary>It could not be asked or answered.</summary>
        Failed,

        /// <summary>It answered, and no newer release is offered.</summary>
        UpToDate,

        /// <summary>It answered, and a newer release is offered (<see cref="NewerVersion"/>).</summary>
        Found,
    }

    /// <summary>How the running game takes an update, on this system.</summary>
    public static UpdateKind Kind => OS.GetName() switch
    {
        "Android" => UpdateKind.Install,
        "Windows" or "Linux" => UpdateKind.Restart,
        _ => UpdateKind.Page,
    };

    /// <summary>The page of the newest release newer than the running game, once GitHub has said there is one; otherwise null.</summary>
    public string? NewerRelease => _newer?.HtmlUrl;

    /// <summary>The version of the newer release offered, as <c>2.0.1</c>; null where none is.</summary>
    public string? NewerVersion => _newer?.TagName[1..];

    /// <summary>The newer release's notes, as plain lines (<see cref="UpdateRules.PlainNotes"/>); empty where it has none or none is offered.</summary>
    public IReadOnlyList<string> NewerNotes => UpdateRules.PlainNotes(_newer?.Body);

    /// <summary>How far UPDATE's download of the newer release's game has come, from 0 to 1, while it comes; otherwise null.</summary>
    public double? Progress => _progress;

    /// <summary>Whether the newer release's game is downloaded and checked, waiting for the player to install it.</summary>
    public bool Ready => _ready is { } ready && _newer is { } newer && ready.Release.TagName == newer.TagName;

    /// <summary>Whether the last download of the newer release's game failed or was found not to be it.</summary>
    public bool Failed => _failed;

    /// <summary>Whether RESTART TO UPDATE is putting the downloaded game in place, before the game starts again.</summary>
    public bool Installing => _installing;

    /// <summary>Whether RESTART TO UPDATE last could not put the downloaded game in place, and left the game as it was.</summary>
    public bool InstallFailed => _installFailed;

    /// <summary>What GitHub last said of the releases.</summary>
    public CheckState State => _asking ? CheckState.Checking
        : _askFailed ? CheckState.Failed
        : _newer is null ? CheckState.UpToDate
        : CheckState.Found;

    /// <summary>
    /// The update's page's first row, taken. Where the game installs its own updates, the newer release's game is
    /// downloaded now, as the player asked, never before (the owner's ruling, 2026-12-16), and checked against the
    /// release keys. On Android the system's installer then opens on it, and the player confirms there, the system
    /// holding it to the same signing key. On Windows and Linux it waits for the row to be taken again, RESTART TO
    /// UPDATE, which puts it in place of the game's own files and starts the game again (<see cref="DesktopUpdate"/>).
    /// Elsewhere, or where any of that fails, the release's page opens in the web browser, the failure logged. Taken
    /// again while the download comes, it does nothing more. Neither the installer nor the page opens over play: where
    /// the player left the title while the download came, a failure is logged alone, and a game downloaded waits.
    /// </summary>
    /// <exception cref="InvalidOperationException">No newer release is known.</exception>
    public void Take()
    {
        GitHubReleaseData newer = _newer ?? throw new InvalidOperationException("UPDATE is taken with no newer release.");
        if (_progress is not null || _installing)
            return;
        if (Kind == UpdateKind.Page)
        {
            OS.ShellOpen(newer.HtmlUrl);
            return;
        }

        _failed = _installFailed = false;
        if (_ready is { } ready && Ready)
        {
            if (Kind == UpdateKind.Install)
                Open(ready.Release, ready.Path);
            else
                _ = Restart(ready.Release, ready.Path);
        }
        else
        {
            _ = Download(newer, Frames());
        }
    }

    /// <summary>Cancels the download under way, if one is; what came of it is deleted, and nothing opens.</summary>
    public void Cancel() => _cancel?.Cancel();

    /// <summary>
    /// CHECK FOR UPDATES: asks GitHub for the releases again, as the game did as it started, unless it is being asked
    /// now or a download is under way, whose release stays the one offered until it is done.
    /// </summary>
    public void Recheck()
    {
        if (_running is null || _asking || _progress is not null || _installing)
            return;
        _ = Ask(Frames(), forget: false);
    }

    /// <summary>Downloads and checks <paramref name="release"/>'s game, then, on Android, opens the installer on it, as <see cref="Take"/> says.</summary>
    private async Task Download(GitHubReleaseData release, SceneTree frames)
    {
        _progress = 0;
        using var cancel = _cancel = new CancellationTokenSource();
        try
        {
            string file = UpdateRules.GameFile(OS.GetName()) ?? throw new InvalidOperationException($"The game installs no update of its own on {OS.GetName()}.");
            string path = await Fetch(release, file, frames, done => _progress = done, cancel.Token);
            // Cancelled as the last of it was checked, it is kept, but the installer does not open on it.
            _ready = (release, path);
            cancel.Token.ThrowIfCancellationRequested();
            if (Kind == UpdateKind.Install && TitleShows)
                Open(release, path);
        }
        catch (OperationCanceledException)
        {
            GD.Print($"The download of {release.TagName}'s game was cancelled.");
        }
        catch (Exception exception) when (exception is not OutOfMemoryException)
        {
            _failed = true;
            GD.PrintErr($"The newer release's game could not be downloaded and checked: {exception}");
            if (TitleShows)
                OS.ShellOpen(release.HtmlUrl);
        }
        finally
        {
            _progress = null;
            _cancel = null;
        }
    }

    /// <summary>
    /// RESTART TO UPDATE: unpacks <paramref name="release"/>'s game, kept at <paramref name="archive"/>, beside the game's
    /// own files, puts it in their place, and starts it, this game quitting. Where that fails, the game's files are as they
    /// were, and the release's page opens.
    /// </summary>
    private async Task Restart(GitHubReleaseData release, string archive)
    {
        _installing = true;
        // Read before the swap: on Linux the running program's path follows it as it is renamed aside.
        string program = OS.GetExecutablePath(), game = GameFolder, staging = Path.Join(game, DesktopUpdate.Staging);
        try
        {
            // Unpacked and put in place away from the frames, so the page goes on as it is, however long a file held open
            // keeps the swap waiting.
            await Task.Run(() =>
            {
                DesktopUpdate.Unpack(archive, staging, CancellationToken.None);
                DesktopUpdate.Swap(staging, game);
            });
        }
        catch (Exception exception) when (exception is not OutOfMemoryException)
        {
            _installFailed = true;
            GD.PrintErr($"{release.TagName}'s game could not be put in place; the game is as it was, and the release's page opens: {exception}");
            try
            {
                if (Directory.Exists(staging))
                    Directory.Delete(staging, recursive: true);
            }
            catch (Exception left) when (left is IOException or UnauthorizedAccessException)
            {
                GD.PrintErr($"The update's unpacking is left until the next start: {left.Message}");
            }

            OS.ShellOpen(release.HtmlUrl);
            _installing = false;
            return;
        }

        // In place: the game starts again as the new one, with what it was started with, and this one quits. Where it
        // cannot be started, this one quits all the same: the next start is the new game.
        int started = OS.CreateProcess(program, UpdateRules.RestartArguments(OS.GetCmdlineArgs(), OS.GetCmdlineUserArgs()));
        if (started < 0)
            GD.PrintErr($"{release.TagName} is in place, but could not be started; it starts as the game is next started.");
        else
            GD.Print($"{release.TagName} is in place; the game starts again as it.");
        Frames().Quit();
    }

    /// <summary>The folder the running game's program is in, which RESTART TO UPDATE puts the new game in.</summary>
    private static string GameFolder => Path.GetDirectoryName(OS.GetExecutablePath()) ?? throw new InvalidOperationException("The running game's program is in no folder.");

    /// <summary>Opens the system's installer on <paramref name="release"/>'s game, kept at <paramref name="path"/>; where it cannot, the release's page.</summary>
    private static void Open(GitHubReleaseData release, string path)
    {
        Error opened = OS.ShellOpen(path);
        if (opened == Error.Ok)
            return;
        GD.PrintErr($"The system's installer could not open {path}: {opened}; the release's page opens instead.");
        OS.ShellOpen(release.HtmlUrl);
    }

    /// <summary>Whether the title or the update's page showed the update a moment ago, and so shows it still (<see cref="UpdateRules.TitleShows"/>).</summary>
    private bool TitleShows => UpdateRules.TitleShows(_titleSeen, Time.GetTicksMsec());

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
            NuGetVersion version;
            try
            {
                version = NuGetVersion.Parse(tag[1..]);
            }
            catch (OverflowException)
            {
                // A number too big to order (v99999999999.0.0) is passed over, not let stop every other release being offered.
                continue;
            }

            if (version.IsAfter(own) && (newest is null || version.IsAfter(newest.Value.Version)))
                newest = (version, release);
        }

        return newest is { } found ? found.Release : default;
    }

    /// <summary>
    /// Where the releases are asked for: GitHub's list of the project's, unless the project setting
    /// <see cref="FeedSetting"/> names another list in the same form, as a test of the update does. What any list offers
    /// is installed only under a release key's signature (<see cref="Fetch"/>), so the setting trusts nothing new.
    /// </summary>
    private static string Feed => ProjectSettings.GetSetting(FeedSetting, GitHub.Api + Releases).AsString();

    /// <summary>Whether the check asks GitHub at all: in a release's build, not started by RecompLauncher.</summary>
    public bool Asks => _running is not null;

    /// <summary>
    /// Says whether test releases are wanted (TEST UPDATES), as the title does each frame it shows its menu; once the
    /// releases are known, the newer release is chosen for it again where it changed.
    /// </summary>
    public void Want(bool tests)
    {
        _titleSeen = Time.GetTicksMsec();
        _wantsTests = tests;
        // Not while UPDATE's download comes: the release it downloads stays the one offered until it is done.
        if (_releases is not null && _choseFor != tests && _progress is null && !_installing)
            Choose(tests);
    }

    /// <summary>
    /// Asks GitHub for the releases and chooses among them; a failure is logged and leaves what was known before. As the
    /// game starts (<paramref name="forget"/>), what earlier starts downloaded is deleted but for what may still be offered.
    /// </summary>
    private async Task Ask(SceneTree frames, bool forget)
    {
        _asking = true;
        try
        {
            _releases = ReadReleases(System.Text.Encoding.UTF8.GetString(await GitHub.Get(Feed, frames)));
            _askFailed = false;
            if (forget)
                ForgetDownloadsBut(KeptDownloads(_running!, _releases));
            // Not while a download or RESTART TO UPDATE is under way: its release stays the one offered until it is done,
            // and the title chooses again from what came once it is (Want).
            if (_progress is null && !_installing)
                Choose(_wantsTests);
            else
                _choseFor = null;
        }
        catch (Exception exception) when (exception is not OutOfMemoryException)
        {
            // The owner's ruling (#4586): no newer release is offered, and the failure goes to the log alone. Nothing
            // waits on this check, so whatever went wrong is caught here or never heard of.
            _askFailed = true;
            GD.PrintErr($"The check for a newer release could not ask GitHub: {exception}");
        }
        finally
        {
            _asking = false;
        }
    }

    /// <summary>
    /// Chooses the newer release, of the full releases or, where <paramref name="tests"/>, of the test releases too; its
    /// game is downloaded only once UPDATE is taken (<see cref="Take"/>). Nothing downloaded is deleted here: switching
    /// TEST UPDATES back and forth keeps each release's download, and the installer may still be reading one.
    /// </summary>
    private void Choose(bool tests)
    {
        _choseFor = tests;
        try
        {
            _newer = NewestNewer(_running ?? throw new InvalidOperationException("A game that asks nothing chooses no release."),
                _releases ?? throw new InvalidOperationException("The releases are chosen among before they are known."), static release => release.TagName, tests);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException)
        {
            _newer = null;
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
    private static async Task<string> Fetch(GitHubReleaseData release, string file, SceneTree frames, Action<double> progress, CancellationToken cancel)
    {
        byte[] manifest = await GitHub.Get(Asset(release, UpdateRules.ManifestName), frames, cancel);
        byte[] signature = await GitHub.Get(Asset(release, UpdateRules.SignatureName), frames, cancel);
        if (!Signed(manifest, signature))
            throw new InvalidDataException($"{release.TagName}'s update manifest is not signed by the release key.");
        string expected = UpdateRules.ExpectedHash(System.Text.Encoding.UTF8.GetString(manifest), release.TagName, file);
        string folder = ProjectSettings.GlobalizePath($"{Downloads}/{release.TagName}");
        Directory.CreateDirectory(folder);
        string path = Path.Join(folder, file);
        if (File.Exists(path))
        {
            // Downloaded at an earlier start: it is all here, and is checked again before it is trusted.
            progress(1);
            if (UpdateRules.HashMatches(expected, await Sha256Of(path, frames, cancel)))
            {
                GD.Print($"{release.TagName}'s {file} was downloaded and checked before: {path}");
                return path;
            }

            File.Delete(path);
            progress(0);
        }

        // It comes down beside where it is kept, and is put there only once checked, so that what is kept is only ever
        // the very file: a download cut off, the game closed while it came, or a file not the manifest's leaves none
        // there, and nothing part written is left for long (ForgetDownloadsBut).
        string url = Asset(release, file), part = path + UpdateRules.PartSuffix;
        long size = release.Assets.First(asset => asset.Name == file).Size, received = 0;
        try
        {
            // How far it has come, of the size GitHub gives; where it gives none, it is told only as done.
            await GitHub.Download(url, part, frames, length =>
            {
                received += length;
                if (size > 0)
                    progress(Math.Min(1, (double)received / size));
            }, cancel);
            progress(1);
            if (!UpdateRules.HashMatches(expected, await Sha256Of(part, frames, cancel)))
                throw new InvalidDataException($"{release.TagName}'s {file} is not the file its signed manifest lists.");
            File.Move(part, path, overwrite: true);
        }
        finally
        {
            File.Delete(part);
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

    /// <summary>Whether <paramref name="signature"/> is either release key's of <paramref name="manifest"/>.</summary>
    /// <remarks>Godot's crypto, not .NET's: on Android .NET's crypto loads OpenSSL, which the phone lacks, and aborts the game (#4794).</remarks>
    internal static bool Signed(byte[] manifest, byte[] signature)
    {
        using var sha256 = new HashingContext();
        sha256.Start(HashingContext.HashType.Sha256);
        sha256.Update(manifest);
        byte[] hash = sha256.Finish();
        var crypto = new Crypto();
        return ReleaseKeys.Any(pem =>
        {
            var key = new CryptoKey();
            Expect(key.LoadFromString(pem, publicOnly: true), "read a release key");
            return crypto.Verify(HashingContext.HashType.Sha256, hash, signature, key);
        });
    }

    /// <summary>
    /// The SHA-256 of the file <paramref name="path"/>, lowercase hex, by Godot's hashing for the reason
    /// <see cref="Signed"/> gives; read a part at a time, for a part of each frame (<see cref="GitHub.FrameBudget"/>), so
    /// neither memory nor play is held up. Each part is read at once, not awaited: an awaited read would come back
    /// only at the next frame, one part a frame, whatever the budget.
    /// </summary>
    internal static async Task<string> Sha256Of(string path, SceneTree frames, CancellationToken cancel)
    {
        using var sha256 = new HashingContext();
        sha256.Start(HashingContext.HashType.Sha256);
        using var file = new FileStream(path, FileMode.Open, System.IO.FileAccess.Read);
        byte[] part = new byte[64 * 1024];
        int read;
        ulong frameFrom = Time.GetTicksUsec();
        while ((read = file.Read(part)) > 0)
        {
            sha256.Update(read == part.Length ? part : part[..read]);
            if (Time.GetTicksUsec() - frameFrom < GitHub.FrameBudget)
                continue;
            await frames.ToSignal(frames, SceneTree.SignalName.ProcessFrame);
            cancel.ThrowIfCancellationRequested();
            frameFrom = Time.GetTicksUsec();
        }

        return Convert.ToHexStringLower(sha256.Finish());
    }

    /// <summary>
    /// The tags of the releases whose downloads an earlier start left are kept at this one: the newest full release
    /// newer than <paramref name="running"/>, and the newest test release, either of which UPDATE may offer as TEST
    /// UPDATES is set. Every other was installed by now or is no longer the newest.
    /// </summary>
    public static IReadOnlySet<string> KeptDownloads<T>(string running, IEnumerable<T> releases, Func<T, string> tagOf) =>
        new[] { false, true }.Select(tests => NewestNewer(running, releases, tagOf, tests))
            .Where(release => !EqualityComparer<T>.Default.Equals(release, default)) // none, as a value type has it too
            .Select(release => tagOf(release!)).ToHashSet(StringComparer.Ordinal);

    private static IReadOnlySet<string> KeptDownloads(string running, IEnumerable<GitHubReleaseData> releases) =>
        KeptDownloads(running, releases, static release => release.TagName);

    /// <summary>
    /// Deletes what earlier starts downloaded, but for the releases tagged <paramref name="kept"/>, and every download
    /// left part written, as the game starts and before any download of its own. A failure is logged and changes nothing else.
    /// </summary>
    private static void ForgetDownloadsBut(IReadOnlySet<string> kept)
    {
        try
        {
            string folder = ProjectSettings.GlobalizePath(Downloads);
            if (!Directory.Exists(folder))
                return;
            foreach (string release in Directory.GetDirectories(folder).Where(release => !kept.Contains(Path.GetFileName(release))))
                Directory.Delete(release, recursive: true);
            foreach (string stray in Directory.GetFiles(folder))
                File.Delete(stray);
            // A download the game was closed during, of a release kept, is begun again from nothing.
            foreach (string part in Directory.GetFiles(folder, "*" + UpdateRules.PartSuffix, SearchOption.AllDirectories))
                File.Delete(part);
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
