using Engine.Content;

namespace Engine.Tests.Content;

/// <summary>Checks of what a library remembers of the files in its assets folder (#4439).</summary>
public sealed class KnownFilesChecks
{
    /// <summary>
    /// A file not found is looked for again, as one written meanwhile, an asset extracted while the game runs, is there;
    /// a file found is found by the library and those made from it.
    /// </summary>
    [Check]
    public void AFileNotFoundIsLookedForAgainAndOneFoundIsFoundByEveryLibraryMadeFromIt()
    {
        using var assets = new TempAssets();
        Expect.True(!assets.Library.Has("data/late.json"), "a file never written is found");

        assets.With("data/late.json", "{}");
        Expect.True(assets.Library.Has("data/late.json"), "a file written after it was looked for is not found");
        Expect.True(assets.Library.DrawnWith("set").Has("data/late.json"), "a library made for a set of graphics does not find it");
    }
}
