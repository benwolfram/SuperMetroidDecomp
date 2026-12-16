using Engine.Content;
using Engine.Tests;
using Game.Menus;

namespace Game.Tests;

/// <summary>
/// Checks of what the game reads of a repository's mods (#4860): versions and ranges of game versions as NuGet writes
/// them, and each file downloaded taken only as the one GitHub hashed.
/// </summary>
public sealed class ModRepositoryChecks
{
    /// <summary>
    /// The project's version manifest names nothing that games released before 2.1.0 do not know: they read it from the
    /// project's newest commit, and one name they refuse leaves every one of them with no mods to browse.
    /// </summary>
    [Check]
    public void TheProjectsManifestHasOnlyWhatReleasedGamesRead()
    {
        string file = Path.Combine(Godot.ProjectSettings.GlobalizePath("res://"), "..", ModRepository.Folder, ModRepository.Manifest);
        var manifest = (Rebirth.Json.JsonObject)Rebirth.Json.JsonValue.Parse(File.ReadAllText(file));
        Expect.Equal("mods", string.Join(" ", manifest.Members.Select(member => member.Key)));
        string[] mod = ["name", "author", "description", "versions", "options", "tags", "previews"], option = ["id", "name", "description", "on"];
        foreach ((string id, Rebirth.Json.JsonValue described) in ((Rebirth.Json.JsonObject)manifest["mods"]!).Members)
        {
            var given = (Rebirth.Json.JsonObject)described;
            Expect.Equal("", string.Join(" ", given.Members.Select(member => member.Key).Except(mod)), id);
            foreach (Rebirth.Json.JsonValue part in (given["options"] as Rebirth.Json.JsonArray)?.Items ?? [])
                Expect.Equal("", string.Join(" ", ((Rebirth.Json.JsonObject)part).Members.Select(member => member.Key).Except(option)), id);
        }
    }

    /// <summary>Versions are ordered as NuGet orders them, a missing number 0 and a pre-release before its release.</summary>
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

    /// <summary>A range takes in the versions NuGet's would: a bare version and every later one, brackets taking their end in or leaving it out.</summary>
    [Check]
    public void RangesTakeInTheVersionsNuGetsWould()
    {
        (string Range, string Version, bool In)[] cases =
        [
            ("1.5.0", "1.5.0", true), ("1.5.0", "3.0", true), ("1.5.0", "1.4.9", false), ("1.5.0", "1.5.0-test.3", false),
            ("1.5.0-test", "1.5.0-test.3", true), ("[1.5.0, 2.0.0)", "1.9.9", true), ("[1.5.0, 2.0.0)", "2.0.0", false),
            ("[1.5.0, 2.0.0]", "2.0.0", true), ("(1.5.0, 2.0.0)", "1.5.0", false), ("(, 2.0.0]", "0.1", true),
            ("(, 2.0.0]", "2.0.1", false), ("[1.5.0, )", "9.0", true), ("[1.5.0]", "1.5", true), ("[1.5.0]", "1.5.1", false),
        ];
        foreach ((string range, string version, bool taken) in cases)
            Expect.Equal(taken, VersionRange.Parse(range).Takes(NuGetVersion.Parse(version)), $"{range} takes in {version}");
        Expect.True(VersionRange.Parse("[1.5.0]").Takes(null), "a developer's build, with no version, is in every range");
        foreach (string wrong in (string[])["", "[1.5.0", "(1.5.0)", "(1.5.0]", "[,]", "[2.0, 1.0]", "(1.0, 1.0)", "[1, 2, 3]"])
            Expect.Throws<FormatException>(() => VersionRange.Parse(wrong));
    }

    /// <summary>A file downloaded is taken only as the one whose git hash GitHub gave, and never as Git LFS's pointer to one.</summary>
    [Check]
    public void AFileIsTakenOnlyAsTheOneGitHubHashed()
    {
        ModRepository.Check("hello\n"u8.ToArray(), "Mods/a/1/hello.txt", "ce013625030ba8dba906f756967f9e9ca394464a");
        ModRepository.Check([], "Mods/a/1/empty.txt", "E69DE29BB2D1D6434B8B29AE775AD8C2E48C5391");
        Expect.Throws<InvalidDataException>(() => ModRepository.Check("hello!\n"u8.ToArray(), "Mods/a/1/hello.txt", "ce013625030ba8dba906f756967f9e9ca394464a"));
        byte[] pointer = "version https://git-lfs.github.com/spec/v1\noid sha256:00\nsize 1\n"u8.ToArray();
        string pointerSha = Convert.ToHexStringLower(System.Security.Cryptography.SHA1.HashData([.. System.Text.Encoding.ASCII.GetBytes($"blob {pointer.Length}\0"), .. pointer]));
        Expect.Throws<InvalidDataException>(() => ModRepository.Check(pointer, "Mods/a/1/music.pcm", pointerSha));
    }
}
