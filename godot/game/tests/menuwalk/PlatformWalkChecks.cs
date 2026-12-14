using Engine.Input;
using Engine.Tests;
using Game.Menus;

namespace Game.Tests.MenuWalk;

/// <summary>
/// Walks the options menu as each machine shows it, whichever the check runs on: a Windows, Linux or macOS computer,
/// and an Android handheld (<see cref="StandInPlatform"/>). Some rows are one machine's alone: the window's and the
/// renderer's on a computer, the touch screen's on Android, ADVANCED's layout for a controller on Windows. Each machine
/// shows its own and no other's, every page it shows is opened by a row of it, and each is walked as
/// <see cref="MenuWalkChecks"/> walks the menu on the machine it runs on.
/// </summary>
public sealed class PlatformWalkChecks
{
    /// <summary>What a row that opens a page ends with (<see cref="OptionsRow.OpensMark"/>).</summary>
    private const string Opens = " " + OptionsRow.OpensMark;

    /// <summary>The machines walked.</summary>
    private static StandInPlatform[] Machines => [StandInPlatform.Windows, StandInPlatform.Linux, StandInPlatform.MacOs, StandInPlatform.Android];

    /// <summary>
    /// Over play, on each machine, the pages come to are its own and every one of them is walked: DISPLAY under GRAPHICS
    /// on a computer, with its window's and renderer's rows; TOUCH and its TOUCH MAPPING under CONTROLS on Android alone;
    /// ADVANCED under GAMEPAD on Windows alone.
    /// </summary>
    [Check]
    public void OverPlayEachMachineShowsItsOwnPagesAndRows()
    {
        foreach (StandInPlatform machine in Machines)
        {
            using var walk = new OptionsWalk(() => new BeneathScreen(), machine);
            WalkListed(walk, machine, atHome: false);
        }
    }

    /// <summary>At home, come to from the title, each machine shows its own pages and rows as over play does, every one walked.</summary>
    [Check]
    public void AtHomeEachMachineShowsItsOwnPagesAndRows()
    {
        foreach (StandInPlatform machine in Machines)
        {
            using var walk = OptionsWalk.AtHome(machine);
            WalkListed(walk, machine, atHome: true);
        }
    }

    /// <summary>
    /// As the pause screen's CONFIGURATION page, each machine's tabs hold its own rows and open its own pages, every one
    /// walked: the GRAPHICS tab the window's and renderer's rows on a computer; the CONTROLS tab TOUCH on Android and,
    /// with the gamepad's rows, ADVANCED on Windows.
    /// </summary>
    [Check]
    public void OnThePauseScreenEachMachineShowsItsOwnTabsAndPages()
    {
        foreach (StandInPlatform machine in Machines)
        {
            using var walk = new OptionsWalk(() => new PauseStandIn(), machine);
            if (machine.IsAndroid)
            {
                // The CONTROLS tab, and TOUCH from it, set to CLASSIC; back to the tabs, and left to the first.
                walk.Press(GameAction.MenuRight);
                walk.Press(GameAction.MenuDown);
                ClassicTouch(walk, machine);
                walk.Press(GameAction.Cancel);
                walk.Press(GameAction.MenuLeft);
            }

            var seen = new Dictionary<string, IReadOnlyList<string>>();
            MenuWalkChecks.WalkTabs(walk, seen);
            HoldTo(machine, "on the pause screen", seen, OnPauseScreen(machine));
        }
    }

    /// <summary>
    /// On Android, TOUCH's MAPPING is held while the scheme is MODERN, which has no buttons to map: it is dim, and taking
    /// it leaves TOUCH as it is; CLASSIC set, it opens TOUCH MAPPING.
    /// </summary>
    [Check]
    public void OnAndroidTouchMappingIsHeldWhileTheSchemeIsModern()
    {
        StandInPlatform machine = StandInPlatform.Android;
        using var walk = new OptionsWalk(() => new BeneathScreen(), machine);
        Open(walk, machine, Words("menu_controls"));
        Open(walk, machine, Words("menu_touch"));
        int mapping = RowOf(walk, machine, Words("menu_mapping") + Opens);
        Expect.True(walk.Shown.Dim[mapping], $"{machine}: TOUCH's MAPPING is dim while the scheme is MODERN");
        MenuWalkChecks.GoTo(walk, mapping);
        walk.Press(GameAction.Confirm);
        Expect.Equal(Words("menu_touch"), walk.Shown.Page, $"{machine}: TOUCH's MAPPING taken while the scheme is MODERN leaves TOUCH as it is");

        MenuWalkChecks.GoTo(walk, RowOf(walk, machine, Words("menu_scheme")));
        walk.Press(GameAction.MenuRight);
        Expect.False(walk.Shown.Dim[mapping], $"{machine}: TOUCH's MAPPING is no longer dim with CLASSIC set");
        MenuWalkChecks.GoTo(walk, mapping);
        walk.Press(GameAction.Confirm);
        Expect.Equal(Words("menu_touch_mapping"), walk.Shown.Page, $"{machine}: TOUCH's MAPPING opens TOUCH MAPPING with CLASSIC set");
    }

    /// <summary>
    /// On Windows, ADVANCED's CONTINUE, taken with no controller connected, has nothing to lay out: the page stays as it
    /// is, the cursor still moves, and back goes back to GAMEPAD, on ADVANCED. A layout made with a controller is not
    /// walked: no check has one.
    /// </summary>
    [Check]
    public void OnWindowsAdvancedWithNoControllerLeavesThePageAsItIs()
    {
        StandInPlatform machine = StandInPlatform.Windows;
        using var walk = new OptionsWalk(() => new BeneathScreen(), machine);
        Open(walk, machine, Words("menu_controls"));
        Open(walk, machine, Words("menu_gamepad"));
        Open(walk, machine, Words("menu_advanced"));
        IReadOnlyList<string> rows = walk.Shown.Rows;
        MenuWalkChecks.GoTo(walk, RowOf(walk, machine, Words("menu_continue")));
        walk.Press(GameAction.Confirm);
        for (int update = 0; update < 10; update++)
            walk.Wait();
        Expect.Equal(Words("menu_advanced"), walk.Shown.Page, $"{machine}: CONTINUE with no controller stays on ADVANCED");
        Expect.Equal(string.Join(", ", rows), string.Join(", ", walk.Shown.Rows), $"{machine}: CONTINUE with no controller leaves ADVANCED's rows as they were");
        Expect.Equal(Words("menu_continue"), walk.Shown.Rows[walk.Shown.Row], $"{machine}: CONTINUE with no controller leaves the cursor on it");
        walk.Press(GameAction.MenuDown);
        Expect.Equal(Words("menu_exit"), walk.Shown.Rows[walk.Shown.Row], $"{machine}: after CONTINUE with no controller, down still moves the cursor");
        walk.Press(GameAction.Cancel);
        Expect.Equal(Words("menu_gamepad"), walk.Shown.Page, $"{machine}: after CONTINUE with no controller, back goes back to GAMEPAD");
        Expect.Equal(Words("menu_advanced") + Opens, walk.Shown.Rows[walk.Shown.Row], $"{machine}: back from ADVANCED comes back to its row");
    }

    /// <summary>
    /// On a computer whose renderer is chosen in the game, RENDERER steps round AUTO and that machine's own renderers,
    /// four on Windows and two on Linux, OpenGL first, whatever the check runs on; RESTART shows under it while a renderer
    /// other than OpenGL, the one the game started with, is chosen, and goes once AUTO comes round again.
    /// </summary>
    [Check]
    public void RendererStepsRoundTheMachinesOwnRenderersAndRestartShowsWhileOneIsChosen()
    {
        foreach ((StandInPlatform machine, int renderers) in new[] { (StandInPlatform.Windows, 4), (StandInPlatform.Linux, 2) })
        {
            using var walk = new OptionsWalk(() => new BeneathScreen(), machine);
            Open(walk, machine, Words("menu_graphics"));
            Open(walk, machine, Words("menu_display"));
            string restart = Words("menu_restart");
            Expect.False(walk.Shown.Rows.Contains(restart), $"{machine}: DISPLAY shows no RESTART with AUTO chosen");
            MenuWalkChecks.GoTo(walk, RowOf(walk, machine, Words("menu_renderer")));
            for (int step = 1; step <= renderers + 1; step++)
            {
                walk.Press(GameAction.MenuRight);
                string chosen = step == 1 ? "chooses OpenGL, which it started with, and RESTART stays away"
                    : step <= renderers ? "chooses another renderer, and RESTART shows"
                    : "comes round to AUTO, and RESTART goes";
                Expect.Equal(step > 1 && step <= renderers, walk.Shown.Rows.Contains(restart), $"{machine}: RENDERER stepped {step} times {chosen}");
                Expect.Equal(Words("menu_renderer"), walk.Shown.Rows[walk.Shown.Row], $"{machine}: RENDERER stepped keeps the cursor on it");
            }
        }
    }

    /// <summary>Walks the menu drawn as a list, as <paramref name="machine"/> shows it, and holds it to the pages and rows that machine shows.</summary>
    private static void WalkListed(OptionsWalk walk, StandInPlatform machine, bool atHome)
    {
        if (machine.IsAndroid)
        {
            Open(walk, machine, Words("menu_controls"));
            ClassicTouch(walk, machine);
            walk.Press(GameAction.Cancel);
        }

        var seen = new Dictionary<string, IReadOnlyList<string>>();
        MenuWalkChecks.Walk(walk, [], passesDim: false, onTab: false, seen);
        HoldTo(machine, atHome ? "at home" : "over play", seen, Listed(machine, atHome));
    }

    /// <summary>
    /// From CONTROLS, opens TOUCH and sets its scheme to CLASSIC, so that its MAPPING opens TOUCH MAPPING and that page
    /// is walked too; and goes back to CONTROLS.
    /// </summary>
    private static void ClassicTouch(OptionsWalk walk, StandInPlatform machine)
    {
        Open(walk, machine, Words("menu_touch"));
        MenuWalkChecks.GoTo(walk, RowOf(walk, machine, Words("menu_scheme")));
        walk.Press(GameAction.MenuRight);
        walk.Press(GameAction.Cancel);
    }

    /// <summary>Opens the page the row <paramref name="page"/> opens on the page shown.</summary>
    private static void Open(OptionsWalk walk, StandInPlatform machine, string page)
    {
        MenuWalkChecks.GoTo(walk, RowOf(walk, machine, page + Opens));
        walk.Press(GameAction.Confirm);
    }

    /// <summary>The row of the page shown named <paramref name="name"/>.</summary>
    private static int RowOf(OptionsWalk walk, StandInPlatform machine, string name)
    {
        ShownMenu shown = walk.Shown;
        int row = shown.Rows.ToList().IndexOf(name);
        return row >= 0 ? row : throw new CheckFailedException($"{machine}: {shown.Page} shows no {name}; it shows {string.Join(", ", shown.Rows)}.");
    }

    /// <summary>
    /// Holds the pages <paramref name="seen"/>, by the pages opened to come to each, to those <paramref name="expected"/>
    /// names, in the order walked; and the rows of each it gives rows for.
    /// </summary>
    private static void HoldTo(StandInPlatform machine, string where, Dictionary<string, IReadOnlyList<string>> seen, (string Page, string[]? Rows)[] expected)
    {
        Expect.Equal(string.Join("; ", expected.Select(page => page.Page)), string.Join("; ", seen.Keys), $"{machine} {where}: the pages come to, in turn");
        foreach ((string page, string[]? rows) in expected)
        {
            if (rows is not null)
                Expect.Equal(string.Join(", ", rows), string.Join(", ", seen[page]), $"{machine} {where}: the rows of {page}");
        }
    }

    /// <summary>
    /// The pages <paramref name="machine"/> shows drawn as a list, over play or at home, by the pages opened to come to
    /// each, in the order the walk comes to them; with the rows of those whose rows go by the machine.
    /// </summary>
    private static (string Page, string[]? Rows)[] Listed(StandInPlatform machine, bool atHome)
    {
        string first = Words("menu_options"), graphics = $"{first} > {Words("menu_graphics")}", controls = $"{first} > {Words("menu_controls")}";
        string gamepad = $"{controls} > {Words("menu_gamepad")}", touch = $"{controls} > {Words("menu_touch")}";
        return
        [
            (first, [.. Openers("menu_graphics", "menu_controls", "menu_gameplay", "menu_audio", "menu_text"), .. atHome ? Named("menu_exit") : Named("menu_quit_to_title")]),
            (graphics, [.. Openers("menu_lighting", "menu_filter"), .. Computer(machine, Openers("menu_display")), .. Named("menu_back")]),
            ($"{graphics} > {Words("menu_lighting")}", null),
            ($"{graphics} > {Words("menu_filter")}", null),
            .. Computer<(string, string[]?)>(machine, [($"{graphics} > {Words("menu_display")}", [.. Display(machine), .. Named("menu_back")])]),
            (controls, [.. Named("menu_style"), .. Openers("menu_mapping"), .. Named("menu_auto_run", "menu_haptics"), .. Openers("menu_gamepad"),
                .. machine.IsAndroid ? Openers("menu_touch") : [], .. Named("menu_back")]),
            ($"{controls} > {Words("menu_mapping")}", null),
            (gamepad, [.. Gamepad(machine), .. Named("menu_back")]),
            .. machine.IsWindows ? [($"{gamepad} > {Words("menu_advanced")}", Named("menu_continue", "menu_exit"))] : Array.Empty<(string, string[]?)>(),
            .. machine.IsAndroid ? [(touch, [.. Touch, .. Named("menu_back")]), ($"{touch} > {Words("menu_touch_mapping")}", null)] : Array.Empty<(string, string[]?)>(),
            ($"{first} > {Words("menu_gameplay")}", null),
            ($"{first} > {Words("menu_audio")}", null),
            ($"{first} > {Words("menu_text")}", null),
        ];
    }

    /// <summary>
    /// The pages <paramref name="machine"/> shows as the pause screen's CONFIGURATION page, by the tab, then the pages
    /// opened, to come to each, in the order the walk comes to them; with the rows of those whose rows go by the machine.
    /// </summary>
    private static (string Page, string[]? Rows)[] OnPauseScreen(StandInPlatform machine)
    {
        string controls = Words("menu_controls"), touch = $"{controls} > {Words("menu_touch")}";
        return
        [
            (Words("menu_graphics"), [.. Named("menu_enable_lights", "menu_darkness", "menu_visor_light", "menu_3d_effects", "menu_search", "menu_none"),
                .. Computer(machine, Display(machine))]),
            (controls, [.. Named("menu_style"), .. Openers("menu_mapping"), .. Named("menu_auto_run", "menu_haptics"), .. machine.IsAndroid ? Openers("menu_touch") : [],
                .. Gamepad(machine)]),
            ($"{controls} > {Words("menu_mapping")}", null),
            .. machine.IsWindows ? [($"{controls} > {Words("menu_advanced")}", Named("menu_continue", "menu_exit"))] : Array.Empty<(string, string[]?)>(),
            .. machine.IsAndroid ? [(touch, [.. Touch, .. Named("menu_back")]), ($"{touch} > {Words("menu_touch_mapping")}", null)] : Array.Empty<(string, string[]?)>(),
            (Words("menu_gameplay"), null),
            (Words("menu_audio"), null),
            (Words("menu_text"), null),
        ];
    }

    /// <summary>The window's rows, a computer's alone, and the renderer's, Windows' and Linux's alone, as DISPLAY lists them.</summary>
    private static string[] Display(StandInPlatform machine) =>
        [.. Named("menu_aspect_ratio", "menu_resolution", "menu_full_screen"), .. machine.RenderersChosen ? Named("menu_renderer", "menu_in_use") : []];

    /// <summary>The touch screen's rows, Android's alone, as TOUCH lists them.</summary>
    private static string[] Touch => [.. Named("menu_touch_controls", "menu_scheme"), .. Openers("menu_mapping")];

    /// <summary>The gamepad's rows as GAMEPAD lists them on <paramref name="machine"/>, ADVANCED on Windows alone.</summary>
    private static string[] Gamepad(StandInPlatform machine) =>
        [.. Named("menu_deadzone", "menu_diagonal", "menu_background_input"), .. machine.IsWindows ? Openers("menu_advanced") : []];

    /// <summary><paramref name="what"/> on a computer; nothing on a handheld.</summary>
    private static T[] Computer<T>(StandInPlatform machine, T[] what) => machine.WindowIsSettable ? what : [];

    /// <summary>Rows that open the pages named <paramref name="names"/>.</summary>
    private static string[] Openers(params string[] names) => [.. names.Select(name => Words(name) + Opens)];

    /// <summary>Rows named by the words named <paramref name="names"/>.</summary>
    private static string[] Named(params string[] names) => [.. names.Select(Words)];

    /// <summary>The game's own words named <paramref name="name"/>, in English, as the stand-in assets give them.</summary>
    private static string Words(string name) => Rebirth.Shared.OwnWords.English[name];
}
