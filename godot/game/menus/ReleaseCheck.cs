using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Engine.Core;
using Godot;

namespace Game.Menus;

/// <summary>
/// Whether a full release newer than the running game is on GitHub, for the title's UPDATE (#4586): asked once, as
/// the game starts, of the project's releases. A full release is one whose version is <c>X.Y.Z</c> alone; test
/// versions (<c>X.Y.Z-anything</c>) are never offered. A game built with no release version, as every build but a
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

    /// <summary>The variable RecompLauncher sets to 1 for every game it starts.</summary>
    private const string LauncherSays = "RECOMPLAUNCHER";

    private Release? _newer;

    /// <summary>A full release: its version, <c>X.Y.Z</c>, and its page on GitHub.</summary>
    public readonly record struct Release(string Version, string Page);

    /// <summary>A check for the version the running game was built as; for a build with none, or a game RecompLauncher started, one that asks nothing.</summary>
    public ReleaseCheck()
    {
        string running = ProjectSettings.GetSetting(Engine.Content.NuGetVersion.VersionSetting, "").AsString();
        if (running.Length == 0 || System.Environment.GetEnvironmentVariable(LauncherSays) == "1")
            return;
        if (!RunningVersion().IsMatch(running))
            throw new InvalidOperationException($"The game was built as version \"{running}\", which is not X.Y.Z, with or without a test part.");
        _ = Ask(running, Godot.Engine.GetMainLoop() as SceneTree ?? throw new InvalidOperationException("The game runs in no scene tree to ask GitHub a frame at a time in."));
    }

    /// <summary>The newest full release newer than the running game, once GitHub has said there is one; otherwise null.</summary>
    public Release? NewerRelease => _newer;

    /// <summary>
    /// Of <paramref name="releases"/> (each a tag and its page), the newest full release, one tagged
    /// <c>vX.Y.Z</c> alone, that is newer than <paramref name="running"/>, a version <c>X.Y.Z</c> with or without a
    /// test part; null where there is none. A full release of the same <c>X.Y.Z</c> is newer than a test version of it.
    /// </summary>
    /// <exception cref="ArgumentException"><paramref name="running"/> is no version.</exception>
    public static Release? NewestNewer(string running, IEnumerable<(string Tag, string Page)> releases)
    {
        ArgumentNullException.ThrowIfNull(releases);
        Match own = RunningVersion().Match(running);
        if (!own.Success)
            throw new ArgumentException($"The running game's version \"{running}\" is not X.Y.Z, with or without a test part.", nameof(running));
        Version ownCore = new(int.Parse(own.Groups[1].Value), int.Parse(own.Groups[2].Value), int.Parse(own.Groups[3].Value));
        bool isTest = own.Groups[4].Success;
        (Version Core, string Page)? newest = null;
        foreach ((string tag, string page) in releases)
        {
            Match full = FullRelease().Match(tag);
            if (!full.Success)
                continue;
            Version core = new(int.Parse(full.Groups[1].Value), int.Parse(full.Groups[2].Value), int.Parse(full.Groups[3].Value));
            bool newer = core > ownCore || (core == ownCore && isTest);
            if (newer && (newest is null || core > newest.Value.Core))
                newest = (core, page);
        }

        return newest is { } found ? new Release(found.Core.ToString(), found.Page) : null;
    }

    /// <summary>Asks GitHub for the releases and keeps the newer one's page; a failure is logged and leaves none.</summary>
    private async Task Ask(string running, SceneTree frames)
    {
        try
        {
            _newer = NewestNewer(running, ReadReleases(System.Text.Encoding.UTF8.GetString(await GitHub.Get(GitHub.Api + Releases, frames))));
        }
        catch (Exception exception) when (exception is IOException or Rebirth.Json.JsonReadException or InvalidOperationException or InvalidDataException)
        {
            // The owner's ruling (#4586): no newer release is offered, and the failure goes to the log alone.
            GD.PrintErr($"The check for a newer release could not ask GitHub: {exception}");
        }
    }

    /// <summary>Each release GitHub lists in <paramref name="json"/>, its list of them: its tag and its page.</summary>
    /// <exception cref="Rebirth.Json.JsonReadException">The list is not as GitHub writes it.</exception>
    private static List<(string Tag, string Page)> ReadReleases(string json)
    {
        var reader = new Rebirth.Json.JsonReader(json);
        var releases = new List<(string Tag, string Page)>();
        reader.BeginArray();
        while (reader.NextItem())
        {
            var release = new GitHubReleaseData();
            release.ReadJson(reader);
            releases.Add((release.TagName, release.HtmlUrl));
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

    [GeneratedRegex(@"^(\d+)\.(\d+)\.(\d+)(-.+)?$")]
    private static partial Regex RunningVersion();
}
