using Engine.Input;
using Engine.Tests;
using Game.Menus;

namespace Game.Tests.MenuWalk;

/// <summary>
/// Walks the page of mods, the real one, as MODS on the title opens it, on stand-in assets with no ROM and stand-in
/// repositories with no network, reading it as the player does: every row is come to, every page a row opens is opened,
/// and back goes back to the row that opened it; switching a mod or its option shows it switched; and leaving goes back
/// to the title at its rest, MODS chosen.
/// </summary>
public sealed partial class ModsWalkChecks
{
    /// <summary>The page's own rows, top to bottom.</summary>
    private static readonly string[] TopRows = [.. new[] { "mods_installed_list", "mods_browse", "mods_search", "mods_repositories", "mods_import", "menu_back" }.Select(Words)];

    /// <summary>The project's repository as REPOSITORIES lists it.</summary>
    private static string Project => GitHub.Project.ToUpperInvariant();

    /// <summary>
    /// With no mods installed and none offered, up and down come to every row of each page in turn and round again;
    /// INSTALLED, BROWSE, SEARCH, REPOSITORIES and the project's repository open their pages, saying where there is
    /// nothing, and back, and each page's BACK, go back to the row that opened it; back from the page goes to the title at
    /// its rest, MODS chosen.
    /// </summary>
    [Check]
    public void WithNoModsEveryRowIsComeToAndBackGoesBackToTheRowThatOpenedIt()
    {
        using var walk = new ModsWalk();
        string top = Words("mods_heading");
        Expect.Equal(top, walk.Shown.Page, "the page of mods opens on its own page");
        Expect.Equal(string.Join(", ", TopRows), string.Join(", ", walk.Shown.Rows), "the page's rows");
        Expect.Equal(TopRows[0], walk.Shown.RowName, "the cursor begins on the first row");
        Cycle(walk, top);

        Open(walk, Words("mods_installed_list"), Words("mods_installed_list"));
        Expect.Equal(Words("menu_back"), string.Join(", ", walk.Shown.Rows), "INSTALLED, with none installed, has BACK alone");
        Expect.Equal(Words("mods_none"), string.Join(" ", walk.Shown.Lines), "INSTALLED, with none installed, says so");
        Leave(walk, top, Words("mods_installed_list"));

        Open(walk, Words("mods_browse"), Words("mods_browse"));
        Expect.Equal(Words("menu_back"), string.Join(", ", walk.Shown.Rows), "BROWSE, with none offered, has BACK alone");
        Expect.Equal(Words("mods_found_none"), string.Join(" ", walk.Shown.Lines), "BROWSE, with none offered, says so");
        Leave(walk, top, Words("mods_browse"));

        Open(walk, Words("mods_search"), Words("mods_search"));
        Expect.Equal(string.Join(", ", Words("mods_search"), Words("menu_back")), string.Join(", ", walk.Shown.Rows), "SEARCH, with no tags offered, has SEARCH and BACK");
        Cycle(walk, Words("mods_search"));
        Leave(walk, top, Words("mods_search"));

        string repositories = Words("mods_repositories");
        Open(walk, repositories, repositories);
        string projectRow = walk.Shown.Rows[0];
        Expect.True(projectRow.Length > 0 && Project.StartsWith(projectRow, StringComparison.Ordinal), $"REPOSITORIES lists the project's first, not {projectRow}");
        Expect.Equal(string.Join(", ", projectRow, Words("mods_add_repository"), Words("menu_back")), string.Join(", ", walk.Shown.Rows), "REPOSITORIES' rows");
        Cycle(walk, repositories);
        GoTo(walk, projectRow);
        walk.Press(GameAction.Confirm);
        Expect.True(walk.Shown.Page is { } named && Project.StartsWith(named, StringComparison.Ordinal), $"the project's repository opens its page, not {walk.Shown.Page}");
        Expect.Equal(string.Join(" ", Project, Words("mods_default")), string.Join(" ", walk.Shown.Details), "the project's repository's page names it whole, the default");
        Expect.Equal(Words("menu_back"), string.Join(", ", walk.Shown.Rows), "the project's repository cannot be removed");
        Leave(walk, repositories, projectRow);
        Leave(walk, top, repositories);

        walk.Press(GameAction.Cancel);
        TitleWithModsChosen(walk, "back from the page of mods");
    }

    /// <summary>
    /// With mods installed, more than a page holds: INSTALLED comes to every one, the page moving on to show the row the
    /// cursor is on, each switched ON, the one with a newer version offered marked; a mod opens its rows, which ENABLED
    /// and each option switch, shown at once and as INSTALLED lists the mod; DETAILS and PREVIEWS open their pages, and
    /// back comes back to the row, MORE turning the details' page; MOVE DOWN moves it down the list and UNINSTALL takes it off. BROWSE and SEARCH list the
    /// mods offered, and a mod opened from either goes back to it. A repository the player added opens its page, and
    /// REMOVE takes it off. BACK leaves for the title at its rest, MODS chosen.
    /// </summary>
    [Check]
    public void WithModsInstalledEveryModIsComeToSwitchedAndOpened()
    {
        using var walk = new ModsWalk(StandInMods.Installing, StandInMods.Offered);
        string top = Words("mods_heading"), installed = Words("mods_installed_list");
        string[] plain = [.. StandInMods.Plain.Select(StandInMods.NameOf)];

        Open(walk, installed, installed);
        ShownModsPage list = walk.Shown;
        Expect.Equal(StandInMods.Plain.Length + 2, list.Rows.Count, "INSTALLED lists each mod installed, then BACK");
        Expect.True(list.Rows[0].EndsWith(StandInMods.OptionedName, StringComparison.Ordinal) && list.Rows[0] != StandInMods.OptionedName,
            $"the mod of which a newer version is offered is listed first, marked: {list.Rows[0]}");
        Expect.Equal(string.Join(", ", plain), string.Join(", ", list.Rows.Skip(1).SkipLast(1)), "the mods installed, in order");
        Expect.Equal(Words("menu_back"), list.Rows[^1], "INSTALLED's last row");
        Expect.True(list.Values.SkipLast(1).All(value => value == Words("menu_on")), $"each mod is listed switched on: {string.Join(", ", list.Values)}");
        Cycle(walk, installed);

        // A plain mod: switched off on its page, and so listed.
        string bravo = plain[0];
        Open(walk, bravo, bravo);
        string[] plainRows = [.. new[] { "mods_enabled", "mods_details", "mods_move_up", "mods_move_down", "mods_uninstall", "menu_back" }.Select(Words)];
        Expect.Equal(string.Join(", ", plainRows), string.Join(", ", walk.Shown.Rows), $"{bravo}'s rows");
        Cycle(walk, bravo);
        Switches(walk, bravo, Words("mods_enabled"), wasOn: true);
        walk.Press(GameAction.Cancel);
        BackAt(walk, installed, bravo, $"{installed} > {bravo}: back");
        Expect.Equal(Words("menu_off"), walk.Shown.Values[walk.Shown.Row], $"{installed}: {bravo}, switched off, is listed OFF");
        Open(walk, bravo, bravo);
        Leave(walk, installed, bravo);

        // The mod with options and a preview: more rows than a page holds.
        string alpha = list.Rows[0];
        Open(walk, alpha, StandInMods.OptionedName);
        string[] alphaRows = [Words("mods_enabled"), StandInMods.FirstOption, StandInMods.SecondOption, .. new[] { "mods_details", "mods_previews", "mods_move_up", "mods_move_down", "mods_update", "mods_uninstall", "menu_back" }.Select(Words)];
        Expect.Equal(string.Join(", ", alphaRows), string.Join(", ", walk.Shown.Rows), $"{StandInMods.OptionedName}'s rows");
        Cycle(walk, StandInMods.OptionedName);
        GoTo(walk, StandInMods.FirstOption);
        Expect.Equal(StandInMods.FirstOptionDoes, string.Join(" ", walk.Shown.Lines), $"{StandInMods.FirstOption}: what it does is said beneath it");
        Switches(walk, StandInMods.OptionedName, StandInMods.FirstOption, wasOn: true);
        Switches(walk, StandInMods.OptionedName, StandInMods.SecondOption, wasOn: false);

        Open(walk, Words("mods_details"), StandInMods.OptionedName);
        Expect.Equal(Words("mods_version").Replace("{version}", StandInMods.Installed, StringComparison.Ordinal) + " " + Words("mods_author").Replace("{author}", "SOMEONE", StringComparison.Ordinal),
            walk.Shown.Details.FirstOrDefault(), $"{StandInMods.OptionedName} > DETAILS: its first line, its version and maker");
        Expect.Equal(string.Join(", ", Words("mods_more"), Words("menu_back")), string.Join(", ", walk.Shown.Rows), "DETAILS, more than a page of them, has MORE");
        string firstLine = walk.Shown.Details[0];
        walk.Press(GameAction.Confirm);
        Expect.Equal(StandInMods.OptionedName, walk.Shown.Page, "MORE stays on the details");
        Expect.True(walk.Shown.Details.Count > 0 && walk.Shown.Details[0] != firstLine, $"MORE shows the next page of the details: {string.Join(" / ", walk.Shown.Details)}");
        Expect.Equal(Words("menu_back"), string.Join(", ", walk.Shown.Rows), "the last page of the details has BACK alone");
        Leave(walk, StandInMods.OptionedName, Words("mods_details"));

        GoTo(walk, Words("mods_previews"));
        walk.Press(GameAction.Confirm);
        Expect.True(walk.Shown.Preview, $"{StandInMods.OptionedName} > PREVIEWS: its preview is shown");
        Expect.Equal<string?>(null, walk.Shown.Page, $"{StandInMods.OptionedName} > PREVIEWS: the preview fills the screen, with no heading");
        walk.Press(GameAction.Cancel);
        BackAt(walk, StandInMods.OptionedName, Words("mods_previews"), $"{StandInMods.OptionedName} > PREVIEWS: back");
        Expect.False(walk.Shown.Preview, $"{StandInMods.OptionedName} > PREVIEWS: back puts the preview away");

        GoTo(walk, Words("mods_move_down"));
        walk.Press(GameAction.Confirm);
        BackAt(walk, StandInMods.OptionedName, Words("mods_move_down"), $"{StandInMods.OptionedName} > MOVE DOWN");
        walk.Press(GameAction.Cancel);
        BackAt(walk, installed, alpha, $"{installed} > {StandInMods.OptionedName}, moved down: back");
        Expect.Equal(1, walk.Shown.Row, $"{installed}: {StandInMods.OptionedName}, moved down, is listed second");
        Expect.Equal(bravo, walk.Shown.Rows[0], $"{installed}: the mod below {StandInMods.OptionedName} comes up first");

        // The last mod uninstalled: gone from the list, and said so.
        string hotel = plain[^1];
        Open(walk, hotel, hotel);
        GoTo(walk, Words("mods_uninstall"));
        walk.Press(GameAction.Confirm);
        Expect.Equal(installed, walk.Shown.Page, $"{hotel} > UNINSTALL goes back to {installed}");
        Expect.False(walk.Shown.Rows.Contains(hotel), $"{installed}: {hotel}, uninstalled, is no longer listed");
        Expect.Equal(StandInMods.Plain.Length + 1, walk.Shown.Rows.Count, $"{installed}: one row fewer");
        Expect.Equal(Words("mods_uninstalled").Replace("{name}", hotel, StringComparison.Ordinal), string.Join(" ", walk.Shown.Lines), $"{installed}: {hotel}'s uninstalling is said");
        Expect.True(walk.Shown.RowDrawn, $"{installed}: after {hotel} is uninstalled, the row the cursor is on is drawn");
        GoTo(walk, Words("menu_back"));
        walk.Press(GameAction.Confirm);
        BackAt(walk, top, installed, $"{installed}: its last row");

        // BROWSE: the mods offered, each opening its own rows.
        string browse = Words("mods_browse");
        Open(walk, browse, browse);
        Expect.Equal(3, walk.Shown.Rows.Count, "BROWSE lists the two mods offered, then BACK");
        string newer = walk.Shown.Rows[0], zeta = walk.Shown.Rows[1];
        Expect.True(newer.EndsWith(StandInMods.OptionedName, StringComparison.Ordinal) && newer != StandInMods.OptionedName, $"BROWSE marks the newer version of a mod installed: {newer}");
        Expect.Equal(StandInMods.OfferedOnlyName, zeta, "BROWSE lists the mod offered that is not installed");
        Cycle(walk, browse);
        Open(walk, zeta, zeta);
        Expect.Equal(string.Join(", ", new[] { "mods_details", "mods_install", "menu_back" }.Select(Words)), string.Join(", ", walk.Shown.Rows), $"{zeta}'s rows");
        Cycle(walk, zeta);
        Open(walk, Words("mods_details"), zeta);
        Leave(walk, zeta, Words("mods_details"));
        Leave(walk, browse, zeta);
        Open(walk, newer, StandInMods.OptionedName);
        Expect.Equal(string.Join(", ", new[] { "mods_details", "mods_update", "mods_uninstall", "menu_back" }.Select(Words)), string.Join(", ", walk.Shown.Rows), $"{StandInMods.OptionedName}, offered newer, has UPDATE");
        Leave(walk, browse, newer);
        Leave(walk, top, browse);

        // SEARCH: TAG goes through the tags offered and lists the mods with the tag chosen; a mod opened goes back to SEARCH.
        string search = Words("mods_search");
        Open(walk, search, search);
        Expect.Equal(string.Join(", ", search, Words("mods_tag"), Words("menu_back")), string.Join(", ", walk.Shown.Rows), "SEARCH, nothing searched for, lists no mods");
        Expect.Equal(Words("mods_all"), walk.Shown.Values[1], "TAG shows ALL");
        Cycle(walk, search);
        GoTo(walk, Words("mods_tag"));
        walk.Press(GameAction.Confirm);
        Expect.Equal(StandInMods.Tag.ToUpperInvariant(), walk.Shown.Values[walk.Shown.Row], "TAG chosen shows the first tag offered");
        Expect.Equal(string.Join(", ", search, Words("mods_tag"), zeta, Words("menu_back")), string.Join(", ", walk.Shown.Rows), "SEARCH lists the mod with the tag");
        Cycle(walk, search);
        Open(walk, zeta, zeta);
        Leave(walk, search, zeta);
        GoTo(walk, Words("mods_tag"));
        walk.Press(GameAction.Confirm);
        Expect.Equal(Words("mods_all"), walk.Shown.Values[walk.Shown.Row], "TAG past the last tag shows ALL again");
        Leave(walk, top, search);

        // REPOSITORIES: the one the player added opens its page, and REMOVE takes it off the list.
        string repositories = Words("mods_repositories"), added = StandInMods.Added.ToUpperInvariant();
        Open(walk, repositories, repositories);
        Expect.Equal(4, walk.Shown.Rows.Count, $"REPOSITORIES lists the project's and the one added, ADD REPOSITORY and BACK: {string.Join(", ", walk.Shown.Rows)}");
        Expect.Equal(added, walk.Shown.Rows[1], "REPOSITORIES lists the one added after the project's");
        Cycle(walk, repositories);
        Open(walk, added, added);
        Expect.Equal(string.Join(", ", Words("mods_remove"), Words("menu_back")), string.Join(", ", walk.Shown.Rows), $"{added}'s rows");
        Expect.Equal(added, string.Join(" ", walk.Shown.Details), $"{added}'s page names it");
        Leave(walk, repositories, added);
        walk.Press(GameAction.Confirm);
        GoTo(walk, Words("mods_remove"));
        walk.Press(GameAction.Confirm);
        Expect.Equal(repositories, walk.Shown.Page, $"{added} > REMOVE goes back to {repositories}");
        Expect.False(walk.Shown.Rows.Contains(added), $"{repositories}: {added}, removed, is no longer listed");
        Expect.Equal(Words("mods_removed").Replace("{repository}", added, StringComparison.Ordinal), string.Join(" ", walk.Shown.Lines), $"{repositories}: {added}'s removal is said");
        walk.Press(GameAction.Cancel);
        BackAt(walk, top, repositories, $"{top} > {repositories}: back");

        GoTo(walk, Words("menu_back"));
        walk.Press(GameAction.Confirm);
        TitleWithModsChosen(walk, "BACK on the page of mods");
    }

    /// <summary>
    /// INSTALL on a mod offered installs it, saying so, and INSTALLED then lists it; UPDATE on a mod installed of which a
    /// newer version is offered updates it, saying so, and its mark of a newer version goes. Nothing is downloaded: the
    /// stand-in repositories install a mod's manifest alone.
    /// </summary>
    [Check]
    public void InstallAndUpdateSayWhatTheyDidAndInstalledListsIt()
    {
        using var walk = new ModsWalk(StandInMods.Installing, StandInMods.Offered);
        string top = Words("mods_heading"), browse = Words("mods_browse"), installed = Words("mods_installed_list");
        string zeta = StandInMods.OfferedOnlyName;

        Open(walk, browse, browse);
        Open(walk, zeta, zeta);
        GoTo(walk, Words("mods_install"));
        walk.Press(GameAction.Confirm);
        Said(walk, Words("mods_installed").Replace("{name}", zeta, StringComparison.Ordinal).Replace("{version}", StandInMods.OfferedOnlyVersion, StringComparison.Ordinal), $"{zeta} > INSTALL");
        Expect.True(walk.Shown.Rows.Contains(Words("mods_uninstall")), $"{zeta}, installed, can be uninstalled: {string.Join(", ", walk.Shown.Rows)}");
        Leave(walk, browse, zeta);
        Leave(walk, top, browse);

        Open(walk, installed, installed);
        Expect.True(walk.Shown.Rows.Contains(zeta), $"INSTALLED lists {zeta}, installed: {string.Join(", ", walk.Shown.Rows)}");
        string marked = walk.Shown.Rows[0];
        Open(walk, marked, StandInMods.OptionedName);
        GoTo(walk, Words("mods_update"));
        walk.Press(GameAction.Confirm);
        Said(walk, Words("mods_installed").Replace("{name}", StandInMods.OptionedName, StringComparison.Ordinal).Replace("{version}", StandInMods.Newer, StringComparison.Ordinal), $"{StandInMods.OptionedName} > UPDATE");
        walk.Press(GameAction.Cancel);
        BackAt(walk, installed, StandInMods.OptionedName, $"{installed} > {StandInMods.OptionedName}, updated: back");
        Expect.False(walk.Shown.Rows.Contains(marked), $"INSTALLED no longer marks {StandInMods.OptionedName} as having a newer version: {string.Join(", ", walk.Shown.Rows)}");
    }

    /// <summary>Waits out the work a row began, then the page says <paramref name="said"/>.</summary>
    private static void Said(ModsWalk walk, string said, string what)
    {
        string working = Words("mods_working");
        walk.Until(() => string.Join(" ", walk.Shown.Lines) != working, $"{what}: the work ending");
        Expect.Equal(said, string.Join(" ", walk.Shown.Lines), $"{what} says what it did");
    }

    /// <summary>
    /// From the row the cursor is on, down comes to every row of the page in turn and round to it again, and up the same
    /// the other way, the page staying and the row the cursor is on drawn.
    /// </summary>
    private static void Cycle(ModsWalk walk, string page)
    {
        IReadOnlyList<string> rows = walk.Shown.Rows;
        int from = walk.Shown.Row;
        foreach ((GameAction move, int by) in new[] { (GameAction.MenuDown, 1), (GameAction.MenuUp, -1) })
        {
            var cameTo = new List<string>();
            for (int step = 1; step <= rows.Count; step++)
            {
                walk.Press(move);
                ShownModsPage now = walk.Shown;
                Expect.Equal(page, now.Page, $"{page}: {move} stays on the page");
                cameTo.Add(now.RowName);
                Expect.True(now.RowDrawn, $"{page}: {move} to {now.RowName}: the row the cursor is on is drawn");
            }

            string expected = string.Join(", ", Enumerable.Range(1, rows.Count).Select(step => rows[(((from + by * step) % rows.Count) + rows.Count) % rows.Count]));
            Expect.Equal(expected, string.Join(", ", cameTo), $"{page}: the rows {move} comes to, round to {rows[from]} again");
        }
    }

    /// <summary>Moves the cursor down to the row named <paramref name="row"/>.</summary>
    private static void GoTo(ModsWalk walk, string row)
    {
        for (int press = 0; walk.Shown.RowName != row; press++)
        {
            if (press > walk.Shown.Rows.Count)
                throw new CheckFailedException($"{walk.Shown.Page}: down never comes to {row}; the rows are {string.Join(", ", walk.Shown.Rows)}.");
            walk.Press(GameAction.MenuDown);
        }
    }

    /// <summary>Chooses the row <paramref name="row"/>, which opens the page headed <paramref name="page"/>, its first row chosen.</summary>
    private static void Open(ModsWalk walk, string row, string page)
    {
        string from = walk.Shown.Page ?? "the preview";
        GoTo(walk, row);
        walk.Press(GameAction.Confirm);
        ShownModsPage opened = walk.Shown;
        Expect.Equal(page, opened.Page, $"{from}: {row} opens its page");
        Expect.Equal(0, opened.Row, $"{from} > {page}: the cursor begins on the first row");
        Expect.True(opened.RowDrawn, $"{from} > {page}: the row the cursor is on is drawn");
    }

    /// <summary>
    /// Leaves the page shown, opened by <paramref name="row"/> of <paramref name="from"/>, by back, which goes back to
    /// that row; then opens it again and leaves it by its last row, BACK, which does the same.
    /// </summary>
    private static void Leave(ModsWalk walk, string from, string row)
    {
        string page = walk.Shown.Page ?? "the preview";
        walk.Press(GameAction.Cancel);
        BackAt(walk, from, row, $"{from} > {page}: back");
        walk.Press(GameAction.Confirm);
        Expect.Equal(page, walk.Shown.Page, $"{from}: {row} opens its page again");
        Expect.Equal(Words("menu_back"), walk.Shown.Rows[^1], $"{from} > {page}: the last row");
        GoTo(walk, Words("menu_back"));
        walk.Press(GameAction.Confirm);
        BackAt(walk, from, row, $"{from} > {page}: BACK");
    }

    /// <summary>The page <paramref name="page"/> is shown, the cursor on <paramref name="row"/>, drawn.</summary>
    private static void BackAt(ModsWalk walk, string page, string row, string what)
    {
        ShownModsPage shown = walk.Shown;
        Expect.Equal(page, shown.Page, $"{what} goes back to the page it was opened from");
        Expect.Equal(row, shown.Row >= 0 ? shown.RowName : "no row", $"{what} comes back to the row that opened it");
        Expect.True(shown.RowDrawn, $"{what}: the row it comes back to is drawn");
    }

    /// <summary>Chooses <paramref name="row"/> of <paramref name="page"/>, shown ON or OFF as <paramref name="wasOn"/>, which then shows the other, the cursor staying on it.</summary>
    private static void Switches(ModsWalk walk, string page, string row, bool wasOn)
    {
        GoTo(walk, row);
        Expect.Equal(Words(wasOn ? "menu_on" : "menu_off"), walk.Shown.Values[walk.Shown.Row], $"{page}: {row} before it is chosen");
        walk.Press(GameAction.Confirm);
        Expect.Equal(page, walk.Shown.Page, $"{page}: {row} stays on the page");
        Expect.Equal(row, walk.Shown.RowName, $"{page}: {row} keeps the cursor");
        Expect.Equal(Words(wasOn ? "menu_off" : "menu_on"), walk.Shown.Values[walk.Shown.Row], $"{page}: {row} chosen shows it switched");
    }

    /// <summary>The page of mods, left, gives way to the title at its rest, MODS chosen.</summary>
    private static void TitleWithModsChosen(ModsWalk walk, string what)
    {
        ShownTitle title = walk.TitleAtRest();
        Expect.True(title.Choices.Contains(ShownTitle.Mods), $"{what}: the title offers MODS: {string.Join(", ", title.Choices)}");
        Expect.Equal(ShownTitle.Mods, title.Chosen, $"{what} goes to the title, MODS chosen");
    }

    /// <summary>The game's own words named <paramref name="name"/>, in English, as the stand-in assets give them.</summary>
    private static string Words(string name) => Rebirth.Shared.OwnWords.English[name];
}
