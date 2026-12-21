using Engine.Content;
using Engine.Tests;
using Game.Menus;

namespace Game.Tests;

/// <summary>
/// Checks of what the game reads of a repository's mods (#4860): the project's list of them, the branch it is read on, the
/// game's versions as NuGet writes them, and that a file Git LFS keeps elsewhere is refused.
/// </summary>
public sealed class ModRepositoryChecks
{
    /// <summary>
    /// The project's list of its mods names nothing a mod is not described by: a name the game does not know is passed over,
    /// and a mod has no versions.
    /// </summary>
    [Check]
    public void TheProjectsListOfModsHasOnlyWhatAModIsDescribedBy()
    {
        string file = Engine.Tests.RepositoryFolder.Of(ModRepository.Folder, ModRepository.Manifest);
        var manifest = (Rebirth.Json.JsonObject)Rebirth.Json.JsonValue.Parse(File.ReadAllText(file));
        Expect.Equal("mods", string.Join(" ", manifest.Members.Select(member => member.Key)));
        string[] mod = ["name", "author", "description", "revision", "options", "tags", "previews"], option = ["id", "name", "description", "on"];
        foreach ((string id, Rebirth.Json.JsonValue described) in ((Rebirth.Json.JsonObject)manifest["mods"]!).Members)
        {
            var given = (Rebirth.Json.JsonObject)described;
            Expect.Equal("", string.Join(" ", given.Members.Select(member => member.Key).Except(mod)), id);
            foreach (Rebirth.Json.JsonValue part in (given["options"] as Rebirth.Json.JsonArray)?.Items ?? [])
                Expect.Equal("", string.Join(" ", ((Rebirth.Json.JsonObject)part).Members.Select(member => member.Key).Except(option)), id);
        }
    }

    /// <summary>The game's versions are ordered as NuGet orders them, a missing number 0 and a pre-release before its release.</summary>
    [Check]
    public void VersionsAreOrderedAsNuGetOrdersThem()
    {
        string[] ordered = ["0.9", "1.0.0-alpha", "1.0.0-alpha.2", "1.0.0-alpha.10", "1.0.0-beta", "1.0.0", "1.0.1", "1.2", "1.10.0", "2.0.0.1"];
        for (int at = 1; at < ordered.Length; at++)
            Expect.True(NuGetVersion.Parse(ordered[at]).IsAfter(NuGetVersion.Parse(ordered[at - 1])), $"{ordered[at]} comes after {ordered[at - 1]}");
        Expect.True(NuGetVersion.Parse("1.5").Equals(NuGetVersion.Parse("1.5.0")), "1.5 is 1.5.0");
        Expect.True(NuGetVersion.Parse("1.5.0-TEST.1").Equals(NuGetVersion.Parse("1.5.0-test.1")), "a label's letters are taken whatever their case");
        Expect.True(NuGetVersion.Parse("1.5.0+build.7").Equals(NuGetVersion.Parse("1.5.0")), "the build's part changes nothing");
        foreach (string wrong in (string[])["", "v1", "1.", "1.2.3.4.5", "1.0-", "1..2"])
            Expect.Throws<FormatException>(() => NuGetVersion.Parse(wrong));
    }

    /// <summary>The project's mods are read on the branch the game was released from: a release's own branch, main for an unstable build or a developer's.</summary>
    [Check]
    public void TheProjectsModsAreReadOnTheBranchTheGameWasReleasedFrom()
    {
        Expect.Equal("release/v2.0.0", ModRepository.ProjectBranch(NuGetVersion.Parse("2.0.0")), "2.0.0");
        Expect.Equal("release/v2.0.0", ModRepository.ProjectBranch(NuGetVersion.Parse("2.0.8")), "2.0.8");
        Expect.Equal("release/v1.3.0", ModRepository.ProjectBranch(NuGetVersion.Parse("1.3.12")), "1.3.12");
        Expect.Equal("main", ModRepository.ProjectBranch(NuGetVersion.Parse("2.1.0-unstable.9")), "2.1.0-unstable.9");
        Expect.Equal("main", ModRepository.ProjectBranch(null), "a developer's build");
    }

    /// <summary>
    /// A mod installed by a game before 2.1.0, whose manifest gives no revision, is offered the repository's as an update,
    /// which MOD ERROR offers where that mod stops play (#5389); one at the repository's revision is not.
    /// </summary>
    [Check]
    public void AModInstalledWithNoRevisionIsOfferedTheRepositorys()
    {
        using var play = new GameModsChecks.ModPlay();
        var offered = new RepositoryMod("tree", "commit", new Rebirth.Values.ModManifestData { Id = "older", Name = "Older", Revision = 3 });
        play.Install("older", static _ => { });
        Expect.True(offered.Updates(play.Mods.Find("older")), "one with no revision is updated");
        play.Install("older", static _ => { }, "\"revision\": 3");
        Expect.False(offered.Updates(play.Mods.Find("older")), "one at the same revision is not");
    }

    /// <summary>A file downloaded is never taken as Git LFS's pointer to one.</summary>
    [Check]
    public void APointerOfGitLfsIsRefused()
    {
        ModRepository.RefusePointer("hello\n"u8.ToArray(), "Mods/a/Release/hello.txt");
        Expect.Throws<InvalidDataException>(() => ModRepository.RefusePointer("version https://git-lfs.github.com/spec/v1\noid sha256:00\nsize 1\n"u8.ToArray(), "Mods/a/Release/music.pcm"));
    }
}
