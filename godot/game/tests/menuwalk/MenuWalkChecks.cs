using Engine.Input;
using Engine.Tests;

namespace Game.Tests.MenuWalk;

/// <summary>
/// Walks every page of the game's own options menu, the real one, on stand-in assets with no ROM, reading it as the
/// player does: every row is come to, every page opened, and back goes back to where it was opened from. The menus are
/// what is most often reported broken (a row the cursor cannot reach, back going to the wrong page); this finds such a
/// fault on every page at once.
/// </summary>
public sealed class MenuWalkChecks
{
    /// <summary>What a row that opens a page ends with (<see cref="Game.Menus.OptionsRow.OpensMark"/>).</summary>
    private const string Opens = " " + Game.Menus.OptionsRow.OpensMark;

    /// <summary>What the row a page is left by may say.</summary>
    private static readonly string[] Leaving = [Words("menu_back"), Words("menu_exit")];

    /// <summary>
    /// Over play, every row that opens a page opens the page it names; up and down come to every row of a page in turn
    /// and round again, the row the cursor is on drawn; and back, and the row a page is left by, go back to the page it
    /// was opened from, the cursor on the row that opened it.
    /// </summary>
    [Check]
    public void OverPlayEveryRowIsComeToAndBackGoesBackToWhereItWasOpened()
    {
        using var walk = new OptionsWalk(() => new BeneathScreen());
        Expect.Equal(Words("menu_options"), walk.Shown.Page, "the options open on their first page");
        Walk(walk, [], passesDim: false, onTab: false);
    }

    /// <summary>
    /// At home, come to from the title's OPTIONS, the first page lists a row for each kind of setting, each opening its
    /// page, and nothing else: QUIT TO TITLE is over play alone. Every row is come to and every page opened as over play,
    /// the Graphics page laid out beside the picture of the game; and back from the first page goes back to the title at
    /// rest, on OPTIONS.
    /// </summary>
    [Check]
    public void AtHomeEveryRowIsComeToAndBackGoesBackToTheTitle()
    {
        using var walk = OptionsWalk.AtHome();
        Expect.Equal(Words("menu_options"), walk.Shown.Page, "the options open on their first page");
        string[] rows = [.. new[] { "menu_graphics", "menu_controls", "menu_gameplay", "menu_audio", "menu_text" }.Select(kind => Words(kind) + Opens), Words("menu_exit")];
        Expect.Equal(string.Join(", ", rows), string.Join(", ", walk.Shown.Rows), "the rows of the first page at home");
        Walk(walk, [], passesDim: false, onTab: false);

        // Back leaves for the title, and so does EXIT, the first page's last row.
        walk.Press(GameAction.Cancel);
        BackAtTitle(walk, "back from the first page");
        walk.Press(GameAction.Confirm);
        walk.UntilOpen();
        GoTo(walk, walk.Shown.Rows.Count - 1);
        walk.Press(GameAction.Confirm);
        BackAtTitle(walk, "EXIT on the first page");
    }

    /// <summary>The title comes back to its rest, on OPTIONS, the choice that opened the options.</summary>
    private static void BackAtTitle(OptionsWalk walk, string what)
    {
        walk.Until(() => walk.Session.Mode is Game.Menus.TitleMode && walk.Title.AtRest, $"{what}: the title coming back to its rest");
        Expect.Equal(ShownTitle.Options, walk.Title.Chosen, $"{what} comes back to the title on OPTIONS");
    }

    /// <summary>
    /// As the pause screen's CONFIGURATION page, left and right come to every tab; down goes into a tab's settings, and
    /// up from its first and back go back to the tabs; within a tab, and the pages it opens, the same holds as over play,
    /// but that the cursor may pass over a dim row.
    /// </summary>
    [Check]
    public void OnThePauseScreenEveryTabAndRowIsComeToAndBackGoesBackToWhereItWasOpened()
    {
        using var walk = new OptionsWalk(() => new PauseStandIn());
        List<string> tabs = WalkTabs(walk);
        string[] kinds = [.. new[] { "menu_graphics", "menu_controls", "menu_gameplay", "menu_audio", "menu_text" }.Select(Words)];
        Expect.Equal(string.Join(", ", kinds), string.Join(", ", tabs), "the tabs right comes to, in turn");
    }

    /// <summary>
    /// Comes to every tab of the pause screen's CONFIGURATION page in turn, and walks each as <see cref="Walk"/> does,
    /// noting each page's rows in <paramref name="seen"/>; gives the tabs in the order right comes to them.
    /// </summary>
    internal static List<string> WalkTabs(OptionsWalk walk, IDictionary<string, IReadOnlyList<string>>? seen = null)
    {
        var tabs = new List<string>();
        while (true)
        {
            ShownMenu tab = walk.Shown;
            Expect.True(tab.OnTabs, $"{tab.Page}: the cursor is on the row of tabs");
            Expect.False(tabs.Contains(tab.Page), $"{tab.Page}: right comes to each tab once");
            tabs.Add(tab.Page);

            walk.Press(GameAction.MenuDown);
            Expect.False(walk.Shown.OnTabs, $"{tab.Page}: down goes into the tab's settings");
            Expect.Equal(tab.Page, walk.Shown.Page, $"{tab.Page}: down stays on the tab");
            int first = walk.Shown.Row;
            Walk(walk, [], passesDim: true, onTab: true, seen);

            GoTo(walk, first);
            walk.Press(GameAction.MenuUp);
            Expect.True(walk.Shown.OnTabs, $"{tab.Page}: up from the first row goes back to the tabs");
            walk.Press(GameAction.MenuDown);
            walk.Press(GameAction.Cancel);
            Expect.True(walk.Shown.OnTabs, $"{tab.Page}: back goes back to the tabs");
            Expect.Equal(tab.Page, walk.Shown.Page, $"{tab.Page}: back stays on the tab");

            walk.Press(GameAction.MenuRight);
            if (walk.Shown.Page == tab.Page)
                break;
        }

        return tabs;
    }

    /// <summary>Comes to every row of the page shown, and opens each page it opens, walking that one too and coming back.</summary>
    /// <param name="passesDim">Whether the cursor may pass over a dim row, as on the pause screen.</param>
    /// <param name="onTab">Whether the page is a tab of the pause screen, where up from its first row leaves for the tabs.</param>
    /// <param name="seen">Where each page walked is noted with its rows, by the pages opened to come to it.</param>
    internal static void Walk(OptionsWalk walk, List<string> trail, bool passesDim, bool onTab, IDictionary<string, IReadOnlyList<string>>? seen = null)
    {
        ShownMenu shown = walk.Shown;
        string page = shown.Page, where = string.Join(" > ", [.. trail, page]);
        IReadOnlyList<string> rows = shown.Rows;
        seen?.Add(where, rows);
        Expect.True(shown.RowDrawn, $"{where}: the row the cursor is on, {Named(rows, shown.Row)}, is drawn");

        // Down comes to every row in turn, but a dim one it may pass over, and round to where it began; up the same the
        // other way, but on a tab, where up from the first row goes to the tabs.
        var stops = new List<int>();
        foreach (GameAction move in onTab ? [GameAction.MenuDown] : new[] { GameAction.MenuDown, GameAction.MenuUp })
        {
            int from = walk.Shown.Row, by = move == GameAction.MenuDown ? 1 : -1;
            var cameTo = new List<int>();
            do
            {
                walk.Press(move);
                ShownMenu now = walk.Shown;
                Expect.Equal(page, now.Page, $"{where}: {move} stays on the page");
                Expect.False(now.OnTabs, $"{where}: {move} from {Named(rows, cameTo.Count > 0 ? cameTo[^1] : from)} stays among the rows, not going to the tabs");
                Expect.True(now.RowDrawn, $"{where}: {move} to {Named(rows, now.Row)}: the row the cursor is on is drawn");
                Expect.True(now.RowsClear, $"{where}: {move} to {Named(rows, now.Row)}: every row shown stands on the screen, clear of the heading and the other rows");
                cameTo.Add(now.Row);
                if (cameTo.Count > rows.Count)
                    throw new CheckFailedException($"{where}: {move} never comes back round to {Named(rows, from)}; it comes to {string.Join(", ", cameTo.Select(row => rows[row]))}");
            }
            while (cameTo[^1] != from);

            int[] expected = [.. Enumerable.Range(1, rows.Count).Select(step => (((from + by * step) % rows.Count) + rows.Count) % rows.Count)
                .Where(row => cameTo.Contains(row) || !(passesDim && shown.Dim[row]))];
            Expect.Equal(string.Join(", ", expected.Select(row => rows[row])), string.Join(", ", cameTo.Select(row => rows[row])), $"{where}: the rows {move} comes to");
            stops = cameTo;
        }

        foreach (int row in stops.Order())
        {
            if (!rows[row].EndsWith(Opens, StringComparison.Ordinal))
                continue;
            string opens = rows[row][..^Opens.Length];
            GoTo(walk, row);
            walk.Press(GameAction.Confirm);
            // A row may name the page it opens short, by the name after the page it stands on: TOUCH's MAPPING opens TOUCH MAPPING.
            if (walk.Shown.Page == $"{page} {opens}")
                opens = walk.Shown.Page;
            Expect.Equal(opens, walk.Shown.Page, $"{where}: {rows[row]} opens the page it names");
            Walk(walk, [.. trail, page], passesDim, onTab: false, seen);

            walk.Press(GameAction.Cancel);
            BackAt(walk, page, rows, row, $"{where} > {opens}: back");

            // The row a page is left by, its last, goes back as back does.
            walk.Press(GameAction.Confirm);
            IReadOnlyList<string> opened = walk.Shown.Rows;
            Expect.True(Leaving.Contains(opened[^1]), $"{where} > {opens}: the last row, {opened[^1]}, leaves the page");
            GoTo(walk, opened.Count - 1);
            walk.Press(GameAction.Confirm);
            BackAt(walk, page, rows, row, $"{where} > {opens}: its last row");
        }
    }

    /// <summary>The cursor is back on <paramref name="page"/>, on <paramref name="row"/>, the row that opened the page left.</summary>
    private static void BackAt(OptionsWalk walk, string page, IReadOnlyList<string> rows, int row, string what)
    {
        ShownMenu shown = walk.Shown;
        Expect.Equal(page, shown.Page, $"{what} goes back to the page it was opened from");
        Expect.Equal(rows[row], Named(shown.Rows, shown.Row), $"{what} comes back to the row that opened it");
        Expect.True(shown.RowDrawn, $"{what}: the row it comes back to is drawn");
    }

    /// <summary>Moves the cursor down to <paramref name="row"/>.</summary>
    internal static void GoTo(OptionsWalk walk, int row)
    {
        for (int press = 0; walk.Shown.Row != row; press++)
        {
            if (press > walk.Shown.Rows.Count)
                throw new CheckFailedException($"{walk.Shown.Page}: down never comes to {walk.Shown.Rows[row]}.");
            walk.Press(GameAction.MenuDown);
        }
    }

    /// <summary>The name of <paramref name="row"/> of <paramref name="rows"/>, or the row of tabs, which is no row of a page.</summary>
    private static string Named(IReadOnlyList<string> rows, int row) => row >= 0 ? rows[row] : "the row of tabs";

    /// <summary>The game's own words named <paramref name="name"/>, in English, as the stand-in assets give them.</summary>
    private static string Words(string name) => Rebirth.Shared.OwnWords.English[name];
}
