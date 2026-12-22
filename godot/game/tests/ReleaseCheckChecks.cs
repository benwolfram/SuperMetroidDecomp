using System.Threading;
using System.Threading.Tasks;
using Engine.Tests;
using Game.Menus;
using Godot;

namespace Game.Tests;

/// <summary>Checks of which GitHub release the title's UPDATE offers (#4586).</summary>
public sealed class ReleaseCheckChecks
{
    private static readonly (string Tag, string Page)[] Listed =
    [
        ("v1.2.0-test.13", "test13"), ("v1.1.0", "full110"), ("v1.0.0", "full100"), ("v0.9.8", "full098"),
    ];

    /// <summary>Only a full release newer than the running game is offered; test versions never are.</summary>
    [Check]
    public void OnlyANewerFullReleaseIsOffered()
    {
        Expect.Equal<string?>(null, ReleaseCheck.NewestNewer("1.1.0", Listed));
        Expect.Equal<string?>("full110", ReleaseCheck.NewestNewer("1.0.0", Listed));
        Expect.Equal<string?>("full110", ReleaseCheck.NewestNewer("0.9.8", Listed));
        Expect.Equal<string?>(null, ReleaseCheck.NewestNewer("1.2.0-test.13", Listed));
    }

    /// <summary>The full release of the same version is newer than a test version of it, and the newest of several is offered.</summary>
    [Check]
    public void TheNewestFullReleaseIsOfferedOverATestVersionOfIt()
    {
        (string Tag, string Page)[] released = [("v1.2.0", "full120"), ("v1.3.0-test.1", "test130"), ("v1.1.5", "full115"), .. Listed];
        Expect.Equal<string?>("full120", ReleaseCheck.NewestNewer("1.2.0-test.13", released));
        Expect.Equal<string?>("full120", ReleaseCheck.NewestNewer("1.1.0", released));
        Expect.Equal<string?>(null, ReleaseCheck.NewestNewer("1.2.0", released));
    }

    /// <summary>The release chosen is the release itself, not found again by its page, which several releases may share.</summary>
    [Check]
    public void TheChosenReleaseIsTheNewestEvenWherePagesAreTheSame()
    {
        (string Tag, string Page)[] samePage = [("v1.0.0", ""), ("v1.2.0", ""), ("v1.1.0", "")];
        Expect.Equal("v1.2.0", ReleaseCheck.NewestNewer("1.0.0", samePage, static release => release.Tag, tests: false).Tag);
    }

    /// <summary>
    /// With TEST UPDATES on, a test release newer than the running game is offered as a full one is, ordered as NuGet
    /// orders them: test.10 after test.9, and the full release after every test version of it.
    /// </summary>
    [Check]
    public void TestReleasesAreOfferedOnlyWhenWanted()
    {
        (string Tag, string Page)[] released = [("v2.1.0-test.9", "t9"), ("v2.1.0-test.10", "t10"), ("v2.0.1", "full201"), ("v2.0.0", "full200")];
        Expect.Equal("full201", ReleaseCheck.NewestNewer("2.0.0", released, static release => release.Tag, tests: false).Page);
        Expect.Equal("t10", ReleaseCheck.NewestNewer("2.0.0", released, static release => release.Tag, tests: true).Page);
        Expect.Equal("t10", ReleaseCheck.NewestNewer("2.1.0-test.9", released, static release => release.Tag, tests: true).Page);
        Expect.Equal<string?>(null, ReleaseCheck.NewestNewer("2.1.0-test.10", released, static release => release.Tag, tests: true).Page);
        (string Tag, string Page)[] withFull = [("v2.1.0", "full210"), .. released];
        Expect.Equal("full210", ReleaseCheck.NewestNewer("2.1.0-test.10", withFull, static release => release.Tag, tests: true).Page);
        Expect.Equal("full210", ReleaseCheck.NewestNewer("2.1.0-test.10", withFull, static release => release.Tag, tests: false).Page);
    }

    /// <summary>Switching TEST UPDATES off never offers an older full release to a game on a newer test version.</summary>
    [Check]
    public void AGameOnATestVersionIsNeverOfferedAnOlderFullRelease()
    {
        (string Tag, string Page)[] released = [("v2.1.0-test.3", "t3"), ("v2.0.1", "full201")];
        Expect.Equal<string?>(null, ReleaseCheck.NewestNewer("2.1.0-test.3", released, static release => release.Tag, tests: false).Page);
    }

    /// <summary>A tag NuGet cannot order is passed over, never offered, with TEST UPDATES on or off.</summary>
    [Check]
    public void AnUnorderableTagIsPassedOver()
    {
        (string Tag, string Page)[] released = [("v2.1.0-test_1", "bad"), ("v2.1.0-", "bad2"), ("v99999999999.0.0", "huge"), ("v2.0.1", "full201")];
        Expect.Equal("full201", ReleaseCheck.NewestNewer("2.0.0", released, static release => release.Tag, tests: true).Page);
    }

    /// <summary>
    /// A start keeps the downloads of the newest full release and the newest test release, so switching TEST UPDATES
    /// back and forth never throws a finished download away; an older release's, or one no longer newer, goes.
    /// </summary>
    [Check]
    public void TheDownloadsKeptAreTheNewestFullAndTestReleases()
    {
        (string Tag, string Page)[] released = [("v2.1.0-test.2", ""), ("v2.1.0-test.1", ""), ("v2.0.2", ""), ("v2.0.1", ""), ("v2.0.0", "")];
        IReadOnlySet<string> kept = ReleaseCheck.KeptDownloads("2.0.0", released, static release => release.Tag);
        Expect.Equal(2, kept.Count);
        Expect.True(kept.Contains("v2.0.2"));
        Expect.True(kept.Contains("v2.1.0-test.2"));
        Expect.Equal(0, ReleaseCheck.KeptDownloads("2.1.0-test.2", released, static release => release.Tag).Count);
    }
    /// <summary>
    /// A downloaded update is hashed as many parts a frame as the frame's budget allows, not one part a frame: a file
    /// of several parts that hashes well inside the budget is hashed before the first frame passes, to the SHA-256 it
    /// has. The checks run before any frame, so a hash that waits for one never finishes here.
    /// </summary>
    [Check]
    public void AnUpdateIsHashedManyPartsAFrame()
    {
        string path = Path.Join(Path.GetTempPath(), $"release-check-{Guid.NewGuid():N}.bin");
        byte[] contents = new byte[3 * 64 * 1024 + 1000]; // four parts, the last short
        new Random(4586).NextBytes(contents);
        File.WriteAllBytes(path, contents);
        try
        {
            SceneTree frames = TestRunner.Stage.GetTree();
            _ = ReleaseCheck.Sha256Of(path, frames, CancellationToken.None); // the first, untimed, readies the code
            ulong from = Time.GetTicksUsec();
            Task<string> hashing = ReleaseCheck.Sha256Of(path, frames, CancellationToken.None);
            ulong took = Time.GetTicksUsec() - from;
            // A machine too slow to hash the file inside one frame's budget rightly waits for a frame, which never comes here.
            Expect.True(hashing.IsCompleted || took >= GitHub.FrameBudget);
            if (hashing.IsCompleted)
                Expect.Equal(Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(contents)), hashing.Result);
        }
        finally
        {
            try
            {
                File.Delete(path);
            }
            catch (IOException)
            {
                // A hash still waiting for a frame holds the file open where that blocks deleting it; it is temporary.
            }
        }
    }
}
