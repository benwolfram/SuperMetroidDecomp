using Engine.Content;

namespace Engine.Tests.Content;

/// <summary>Checks of the argument that has the game read its assets from another folder (<see cref="ContentLibrary.FolderArgument"/>).</summary>
public sealed class AssetsFolderArgumentChecks
{
    [Check]
    public void NoArgumentAsksForNoFolder()
    {
        Expect.Equal(null, ContentLibrary.AskedFolder(["--play=x.json", "--record"]));
    }

    [Check]
    public void TheFolderNamedIsGivenAsAnAbsolutePath()
    {
        using var assets = new TempAssets();

        Expect.Equal(Path.GetFullPath(assets.Folder), ContentLibrary.AskedFolder(["--record", $"--assets={assets.Folder}"]));
    }

    [Check]
    public void AnArgumentNamingNoFolderFails()
    {
        Expect.Throws<ArgumentException>(() => ContentLibrary.AskedFolder(["--assets="]));
    }

    [Check]
    public void AFolderThatIsNotThereFails()
    {
        string missing = Path.Combine(Path.GetTempPath(), "engine-checks", Guid.NewGuid().ToString("N"));

        Expect.Throws<DirectoryNotFoundException>(() => ContentLibrary.AskedFolder([$"--assets={missing}"]));
    }
}
