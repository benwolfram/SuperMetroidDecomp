using Engine.Input;
using Engine.Tests;
using Godot;

namespace Game.Tests.MenuWalk;

/// <summary>
/// Walks what the page of mods asks the player to type, on a computer's keyboard as the window passes its keys to the
/// game, and to choose in the system's file chooser, answered here as the player would: SEARCH FOR, ADD REPOSITORY and
/// IMPORT.
/// </summary>
public sealed partial class ModsWalkChecks
{
    /// <summary>
    /// SEARCH FOR asks for words in a box beneath the rows, in capitals as they are typed; Enter puts the box away, the
    /// cursor back on SEARCH FOR, which shows what was searched for, and SEARCH lists the mods offered whose name, maker,
    /// id, description or a tag holds it, and only those, or says none is found; the words cleared list none again. Escape
    /// puts the box away and keeps what was searched for before, the page and the cursor staying. Neither key does
    /// anything more on the page: Enter, the game's Start too, does not choose SEARCH FOR again.
    /// </summary>
    [Check]
    public void SearchForListsTheModsWhoseWordsOrTagsHoldWhatIsTyped()
    {
        using var walk = new ModsWalk(StandInMods.Installing, StandInMods.Offered);
        string search = Words("mods_search"), tag = Words("mods_tag"), back = Words("menu_back"), zeta = StandInMods.OfferedOnlyName;
        Open(walk, search, search);

        // A tag alone: ZETA SHOTS is the one mod tagged with it, and nothing else of it holds the word.
        Searches(walk, "beams", "BEAMS", [zeta]);

        // Words already searched for are in the box as it opens, and go as they are rubbed out.
        Ask(walk, search, "BEAMS");
        for (int letter = 0; letter < "BEAMS".Length; letter++)
            walk.PressKey(Key.Backspace);
        Expect.Equal<string?>("", Typed(walk), "SEARCH FOR: BEAMS rubbed out leaves the box empty");
        walk.Type("pack");
        Entered(walk, search, "PACK");
        string alpha = walk.Shown.Rows.Single(row => row.EndsWith(StandInMods.OptionedName, StringComparison.Ordinal));
        Expect.Equal(string.Join(", ", search, tag, alpha, back), string.Join(", ", walk.Shown.Rows), "SEARCH FOR PACK lists the mod of that name alone");

        // A word of both mods' descriptions lists both; one of neither lists none, and says so.
        Searches(walk, "does", "DOES", [alpha, zeta]);
        Searches(walk, "nowhere", "NOWHERE", []);
        Expect.Equal(Words("mods_found_none"), string.Join(" ", walk.Shown.Lines), "SEARCH FOR NOWHERE says none is found");

        // The words cleared, nothing is searched for: none is listed, and nothing is said.
        Ask(walk, search, "NOWHERE");
        for (int letter = 0; letter < "NOWHERE".Length; letter++)
            walk.PressKey(Key.Backspace);
        Entered(walk, search, "");
        Expect.Equal(string.Join(", ", search, tag, back), string.Join(", ", walk.Shown.Rows), "SEARCH FOR, cleared, lists no mods");
        Expect.Equal("", walk.Shown.Values[0], "SEARCH FOR, cleared, shows nothing searched for");
        Expect.Equal("", string.Join(" ", walk.Shown.Lines), "SEARCH FOR, cleared, says nothing");

        // Escape puts the box away and searches for nothing new.
        Searches(walk, "zeta", "ZETA", [zeta]);
        Ask(walk, search, "ZETA");
        walk.Type("x");
        walk.PressKey(Key.Escape);
        PutAway(walk, search, search, "Escape");
        Expect.Equal("ZETA", walk.Shown.Values[0], "SEARCH FOR, Escape: what was searched for before is kept");
        Expect.Equal(string.Join(", ", search, tag, zeta, back), string.Join(", ", walk.Shown.Rows), "SEARCH FOR, Escape: the mods found before are listed");

        // A mod found opens its page, and back goes back to it on SEARCH.
        Open(walk, zeta, zeta);
        Leave(walk, search, zeta);
    }

    /// <summary>
    /// ADD REPOSITORY asks for a repository's name in a box beneath the rows. One GitHub has, named as it is or by its
    /// address, is added after those listed, said added, and opens its own page; one GitHub has not, or none, says why it
    /// failed, and one listed already is not listed twice; Escape adds nothing. Each puts the box away and leaves the
    /// cursor on the page of repositories.
    /// </summary>
    [Check]
    public void AddRepositoryAddsARepositoryGitHubHasAndNothingElse()
    {
        using var walk = new ModsWalk(StandInMods.Installing, StandInMods.Offered);
        string repositories = Words("mods_repositories"), add = Words("mods_add_repository"), back = Words("menu_back");
        string added = StandInMods.Added.ToUpperInvariant(), findable = StandInMods.Findable.ToUpperInvariant();
        Open(walk, repositories, repositories);
        string projectRow = walk.Shown.Rows[0];
        string listed = string.Join(", ", projectRow, added, add, back);
        Expect.Equal(listed, string.Join(", ", walk.Shown.Rows), "REPOSITORIES' rows");

        // A repository GitHub has not: the failure is said, and nothing is added.
        GoTo(walk, add);
        Ask(walk, add, "");
        walk.Type("nobody/nothing");
        Expect.Equal<string?>("NOBODY/NOTHING", Typed(walk), "ADD REPOSITORY: the box shows what is typed");
        walk.PressKey(Key.Enter);
        Failed(walk, "ADD REPOSITORY NOBODY/NOTHING");
        Unchanged(walk, listed, add, "ADD REPOSITORY NOBODY/NOTHING");

        // None typed: the failure is said, and nothing is added.
        Ask(walk, add, "");
        walk.PressKey(Key.Enter);
        Failed(walk, "ADD REPOSITORY with nothing typed");
        Unchanged(walk, listed, add, "ADD REPOSITORY with nothing typed");

        // One listed already: still listed once.
        Ask(walk, add, "");
        walk.Type(StandInMods.Added);
        walk.PressKey(Key.Enter);
        WorkEnds(walk, $"ADD REPOSITORY {added}");
        Expect.Equal(repositories, walk.Shown.Page, $"ADD REPOSITORY {added} stays on the page");
        Expect.Equal(listed, string.Join(", ", walk.Shown.Rows), $"ADD REPOSITORY {added}, listed already, lists it once");

        // Escape: nothing is added, the cursor staying on ADD REPOSITORY.
        GoTo(walk, add);
        Ask(walk, add, "");
        walk.Type(StandInMods.Findable.ToLowerInvariant());
        walk.PressKey(Key.Escape);
        PutAway(walk, repositories, add, "ADD REPOSITORY, Escape");
        Unchanged(walk, listed, add, "ADD REPOSITORY, Escape");

        // One GitHub has, by its address: added after the others, said added, the cursor on it.
        Ask(walk, add, "");
        walk.Type("github.com/" + StandInMods.Findable.ToLowerInvariant());
        walk.PressKey(Key.Enter);
        WorkEnds(walk, $"ADD REPOSITORY {findable}");
        Expect.Equal(Words("mods_added").Replace("{repository}", findable, StringComparison.Ordinal), string.Join(" ", walk.Shown.Lines), $"ADD REPOSITORY {findable} says it is added");
        Expect.Equal<string?>(null, walk.Shown.Typed, $"ADD REPOSITORY {findable}: the box is put away");
        Expect.Equal(string.Join(", ", projectRow, added, findable, add, back), string.Join(", ", walk.Shown.Rows), $"REPOSITORIES lists {findable}, added, after the others");
        Expect.Equal(findable, walk.Shown.RowName, $"ADD REPOSITORY {findable}: the cursor is on the repository added");
        Expect.True(walk.Shown.RowDrawn, $"ADD REPOSITORY {findable}: the row the cursor is on is drawn");
        Open(walk, findable, findable);
        Expect.Equal(string.Join(", ", Words("mods_remove"), back), string.Join(", ", walk.Shown.Rows), $"{findable}, added, can be removed");
        Leave(walk, repositories, findable);

        // Added, typed in other letters than GitHub writes it: still listed once.
        GoTo(walk, add);
        Ask(walk, add, "");
        walk.Type(StandInMods.Findable.ToLowerInvariant());
        walk.PressKey(Key.Enter);
        WorkEnds(walk, $"ADD REPOSITORY {findable} again");
        Expect.Equal(string.Join(", ", projectRow, added, findable, add, back), string.Join(", ", walk.Shown.Rows), $"ADD REPOSITORY {findable} again lists it once");
    }

    /// <summary>
    /// IMPORT opens the system's file chooser. A mod's zip, a shader pack's zip with no manifest and a single shader are
    /// each installed, the page saying so, and INSTALLED lists them; a zip that is no mod and holds no shader pack, a mod
    /// whose manifest is wrong, a file that is no zip, a PNG that is no picture, an empty file and one gone each say why,
    /// and install nothing; a chooser closed with a file marked in it does nothing, and one that cannot be shown says so.
    /// The cursor stays on IMPORT throughout.
    /// </summary>
    [Check]
    public void ImportInstallsEachKindOfFileAndNothingElse()
    {
        using var files = new Engine.Tests.Content.TempAssets();
        using var walk = new ModsWalk();
        string import = Words("mods_import"), top = Words("mods_heading");
        string Write(string name, byte[] bytes)
        {
            string path = Path.Combine(files.Folder, name);
            File.WriteAllBytes(path, bytes);
            return path;
        }

        GoTo(walk, import);

        // The chooser closed, a mod marked in it: nothing is said or installed.
        walk.Offers.Answer(Write("closed.zip", Zip(("mod.json", Manifest("closed", "CLOSED MOD", "1.0.0")))), chose: false);
        walk.Press(GameAction.Confirm);
        walk.Wait(); // The chooser answers once closed, an update after it is shown.
        AtImport(walk, "IMPORT, the chooser closed");
        Expect.Equal("", string.Join(" ", walk.Shown.Lines), "IMPORT, the chooser closed, says nothing");

        // A chooser that cannot be shown says so.
        walk.Press(GameAction.Confirm);
        AtImport(walk, "IMPORT, no chooser");
        Expect.Equal(Words("menu_chooser_failed").Replace("{error}", $"{Error.Unavailable}".ToUpperInvariant(), StringComparison.Ordinal), string.Join(" ", walk.Shown.Lines), "IMPORT with no chooser says it could not be shown");

        // Each kind of file that installs.
        Imports(walk, Write("my mod.zip", Zip(("pack/mod.json", Manifest("imported", "IMPORTED MOD", "1.2.0")), ("pack/notes.txt", "NOTES"))), "IMPORTED MOD", "1.2.0");
        Imports(walk, Write("shaders_glsl.zip", Zip(("crt/zfast.glslp", "shaders = 1\nshader0 = \"zfast.glsl\"\n"), ("crt/zfast.glsl", "void main() {}"))), "CRT", "1");
        Imports(walk, Write("scanline.slang", System.Text.Encoding.UTF8.GetBytes("#version 450\nvoid main() {}\n")), "SCANLINE", "1");

        // Each that does not, saying why.
        Refuses(walk, Write("notes.zip", Zip(("notes/readme.txt", "NOTHING HERE"))), "a zip with no mod and no shader pack");
        Refuses(walk, Write("wrong.zip", Zip(("mod.json", Manifest("wrong", "WRONG MOD", "not a version")))), "a mod whose version is no version");
        Refuses(walk, Write("broken.zip", System.Text.Encoding.UTF8.GetBytes("NO ZIP AT ALL")), "a file that is no zip");
        Refuses(walk, Write("sheet.png", System.Text.Encoding.UTF8.GetBytes("NO PICTURE AT ALL")), "a PNG that is no picture");
        Refuses(walk, Write("empty.zip", []), "an empty file", Words("mods_file_unreadable").Split('{')[0]);
        Refuses(walk, Path.Combine(files.Folder, "gone.zip"), "a file that is gone", Words("mods_file_unreadable").Split('{')[0]);

        string installed = Words("mods_installed_list");
        Open(walk, installed, installed);
        Expect.Equal(string.Join(", ", "IMPORTED MOD", "CRT", "SCANLINE", Words("menu_back")), string.Join(", ", walk.Shown.Rows), "INSTALLED lists the mods imported, and nothing refused");
        Leave(walk, top, installed);
    }

    /// <summary>Chooses SEARCH FOR, types <paramref name="typed"/> and Enter, and SEARCH then lists <paramref name="found"/> alone, in order.</summary>
    private static void Searches(ModsWalk walk, string typed, string shown, IReadOnlyList<string> found)
    {
        string search = Words("mods_search");
        Ask(walk, search, walk.Shown.Values[0]);
        for (int letter = 0; letter < walk.Shown.Values[0].Length; letter++)
            walk.PressKey(Key.Backspace);
        walk.Type(typed);
        Entered(walk, search, shown);
        Expect.Equal(string.Join(", ", [search, Words("mods_tag"), .. found, Words("menu_back")]), string.Join(", ", walk.Shown.Rows), $"SEARCH FOR {shown} lists the mods that hold it alone");
    }

    /// <summary>
    /// Chooses the row the cursor is on, <paramref name="row"/>, which asks for words: the page stays, saying what it asks
    /// for beneath the rows, and the box shows <paramref name="already"/>.
    /// </summary>
    private static void Ask(ModsWalk walk, string row, string already)
    {
        string? page = walk.Shown.Page;
        Expect.Equal(row, walk.Shown.RowName, $"{page}: the cursor is on {row}");
        walk.Press(GameAction.Confirm);
        Expect.Equal(page, walk.Shown.Page, $"{page}: {row} asks on the page");
        Expect.Equal<string?>(already, Typed(walk), $"{page}: {row} shows a box holding what was typed before");
        string asks = row == Words("mods_search") ? Words("mods_search_prompt") : Words("mods_repository");
        Expect.Equal(asks, string.Join(" ", walk.Shown.Lines), $"{page}: {row} says what it asks for");
        walk.Press(GameAction.MenuDown);
        Expect.Equal(row, walk.Shown.RowName, $"{page}: while the box is shown, the cursor does not move");
    }

    /// <summary>
    /// The box shows <paramref name="typed"/>; Enter puts it away, the page and the cursor staying on <paramref name="row"/>,
    /// which shows <paramref name="typed"/>; the box stays away.
    /// </summary>
    private static void Entered(ModsWalk walk, string row, string typed)
    {
        string? page = walk.Shown.Page;
        Expect.Equal<string?>(typed, Typed(walk), $"{page}: the box shows what is typed");
        walk.PressKey(Key.Enter);
        PutAway(walk, page, row, $"Enter on {typed}");
        Expect.Equal(typed, walk.Shown.Values[walk.Shown.Row], $"{page}: {row} shows {typed}, entered");
    }

    /// <summary>The box is put away and stays away, the page <paramref name="page"/> shown, the cursor on <paramref name="row"/>.</summary>
    private static void PutAway(ModsWalk walk, string? page, string row, string what)
    {
        for (int update = 0; update < 3; update++)
        {
            Expect.Equal<string?>(null, walk.Shown.Typed, $"{page}: {what} puts the box away, and it stays away");
            Expect.Equal(page, walk.Shown.Page, $"{page}: {what} stays on the page");
            Expect.Equal(row, walk.Shown.RowName, $"{page}: {what} leaves the cursor on {row}");
            Expect.True(walk.Shown.RowDrawn, $"{page}: {what}: the row the cursor is on is drawn");
            walk.Wait();
        }
    }

    /// <summary>The work ends in failure, said.</summary>
    private static void Failed(ModsWalk walk, string what)
    {
        WorkEnds(walk, what);
        string failed = Words("mods_failed").Split('{')[0];
        Expect.True(string.Join(" ", walk.Shown.Lines).StartsWith(failed, StringComparison.Ordinal) && string.Join(" ", walk.Shown.Lines).Length > failed.Length,
            $"{what} says why it failed: {string.Join(" / ", walk.Shown.Lines)}");
    }

    /// <summary>
    /// Plays updates until the work the page began apart from play has ended and it no longer says it is working, running
    /// between them what the game's own thread was asked to run once the work ended, as the frame's end would: no frame
    /// ends during a check. Fails as <paramref name="what"/> did not end within ten seconds.
    /// </summary>
    private static void WorkEnds(ModsWalk walk, string what)
    {
        var waited = System.Diagnostics.Stopwatch.StartNew();
        while (string.Join(" ", walk.Shown.Lines) == Words("mods_working"))
        {
            if (waited.Elapsed > TimeSpan.FromSeconds(10))
                throw new CheckFailedException($"{what}: the work did not end within ten seconds.");
            System.Threading.Thread.Sleep(1);
            (System.Threading.SynchronizationContext.Current as GodotSynchronizationContext)?.ExecutePendingContinuations();
            walk.Wait();
        }
    }

    /// <summary>The page of repositories lists <paramref name="listed"/>, the cursor on <paramref name="row"/>, and the box is away.</summary>
    private static void Unchanged(ModsWalk walk, string listed, string row, string what)
    {
        Expect.Equal(Words("mods_repositories"), walk.Shown.Page, $"{what} stays on the page");
        Expect.Equal(listed, string.Join(", ", walk.Shown.Rows), $"{what} adds nothing");
        Expect.Equal(row, walk.Shown.RowName, $"{what} leaves the cursor on {row}");
        Expect.Equal<string?>(null, walk.Shown.Typed, $"{what} puts the box away");
    }

    /// <summary>IMPORT of the file at <paramref name="path"/> installs the mod <paramref name="name"/>, of <paramref name="version"/>, saying so.</summary>
    private static void Imports(ModsWalk walk, string path, string name, string version)
    {
        string file = Path.GetFileName(path);
        walk.Offers.Answer(path);
        walk.Press(GameAction.Confirm);
        walk.Wait();
        WorkEnds(walk, $"IMPORT {file}");
        Expect.Equal(Words("mods_installed").Replace("{name}", name, StringComparison.Ordinal).Replace("{version}", version, StringComparison.Ordinal), string.Join(" ", walk.Shown.Lines), $"IMPORT {file} says what it installed");
        AtImport(walk, $"IMPORT {file}");
    }

    /// <summary>IMPORT of the file at <paramref name="path"/>, <paramref name="what"/>, says why it is refused, beginning <paramref name="saying"/>, the mods' failure by default.</summary>
    private static void Refuses(ModsWalk walk, string path, string what, string? saying = null)
    {
        string begins = saying ?? Words("mods_failed").Split('{')[0];
        walk.Offers.Answer(path);
        walk.Press(GameAction.Confirm);
        walk.Wait();
        WorkEnds(walk, $"IMPORT of {what}");
        string said = string.Join(" ", walk.Shown.Lines);
        Expect.True(said.StartsWith(begins, StringComparison.Ordinal) && said.Length > begins.Length, $"IMPORT of {what} says why it is refused, beginning {begins}: {said}");
        AtImport(walk, $"IMPORT of {what}");
    }

    /// <summary>
    /// What the box words are typed in holds, as it shows it once the frame ends: in capitals, which the box makes of
    /// what is typed as the frame ends, and no frame ends during a check.
    /// </summary>
    private static string? Typed(ModsWalk walk) => walk.Shown.Typed?.ToUpperInvariant();

    /// <summary>The page of mods' own page is shown, the cursor on IMPORT.</summary>
    private static void AtImport(ModsWalk walk, string what)
    {
        Expect.Equal(Words("mods_heading"), walk.Shown.Page, $"{what} stays on the page");
        Expect.Equal(Words("mods_import"), walk.Shown.RowName, $"{what} leaves the cursor on IMPORT");
    }

    /// <summary>The manifest of a mod made for every version of the game.</summary>
    private static string Manifest(string id, string name, string version) => new Rebirth.Values.ModManifestData
    {
        Id = id, Name = name, Version = version, Author = "SOMEONE", Description = $"{name} DOES SOMETHING.", GameVersions = "0",
    }.Serialize();

    /// <summary>A zip of the files given, each its path and its words.</summary>
    private static byte[] Zip(params (string Path, string Words)[] files)
    {
        using var bytes = new MemoryStream();
        using (var zip = new System.IO.Compression.ZipArchive(bytes, System.IO.Compression.ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach ((string path, string words) in files)
            {
                using var writer = new StreamWriter(zip.CreateEntry(path).Open());
                writer.Write(words);
            }
        }

        return bytes.ToArray();
    }
}
