using Engine.Tests;
using Game.Menus;

namespace Game.Tests;

/// <summary>Checks of which GitHub release the title's UPDATE offers (#4586).</summary>
public sealed class ReleaseCheckChecks
{
    private static readonly (string Tag, string Page)[] Listed =
    [
        ("v1.2.0-test.13", "test13"), ("v1.1.0", "full110"), ("v1.0.0", "full100"), ("v0.9.8", "full098"),
    ];

    /// <summary>Only a full release newer than the running game is offered, with its version; test versions never are.</summary>
    [Check]
    public void OnlyANewerFullReleaseIsOffered()
    {
        Expect.Equal<ReleaseCheck.Release?>(null, ReleaseCheck.NewestNewer("1.1.0", Listed));
        Expect.Equal<ReleaseCheck.Release?>(new("1.1.0", "full110"), ReleaseCheck.NewestNewer("1.0.0", Listed));
        Expect.Equal<ReleaseCheck.Release?>(new("1.1.0", "full110"), ReleaseCheck.NewestNewer("0.9.8", Listed));
        Expect.Equal<ReleaseCheck.Release?>(null, ReleaseCheck.NewestNewer("1.2.0-test.13", Listed));
    }

    /// <summary>The full release of the same version is newer than a test version of it, and the newest of several is offered.</summary>
    [Check]
    public void TheNewestFullReleaseIsOfferedOverATestVersionOfIt()
    {
        (string Tag, string Page)[] released = [("v1.2.0", "full120"), ("v1.3.0-test.1", "test130"), ("v1.1.5", "full115"), .. Listed];
        Expect.Equal<ReleaseCheck.Release?>(new("1.2.0", "full120"), ReleaseCheck.NewestNewer("1.2.0-test.13", released));
        Expect.Equal<ReleaseCheck.Release?>(new("1.2.0", "full120"), ReleaseCheck.NewestNewer("1.1.0", released));
        Expect.Equal<ReleaseCheck.Release?>(null, ReleaseCheck.NewestNewer("1.2.0", released));
    }
}
