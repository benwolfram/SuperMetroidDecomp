using Engine.Core;
using Engine.Input;
using Engine.Tests;
using Game.Cinematics;
using Game.Menus;

namespace Game.Tests.MenuWalk;

/// <summary>
/// Walks the choice of saved game, the real one, on stand-in assets with no ROM, reading it as the player does, and the
/// pages a new game opens on from it, of difficulties and of the randomizer, or under TAS SYNC the cartridge's options:
/// every row is come to, copying and clearing ask their questions and back goes back a question at a time, leaving goes
/// to the title, and a new game goes through its pages to its opening and back. Choosing a saved game that holds one starts it, which needs the ROM, and is not
/// walked; nor are the title and the opening, which need it to be shown, but that they are gone to.
/// </summary>
public sealed class FileSelectWalkChecks
{
    private static readonly string SamusData = Words("stand_in_samus_data"), Exit = Words("menu_exit"),
        CopyWhich = Words("stand_in_copy_which"), ClearWhich = Words("stand_in_clear_which"), DataCopy = Words("stand_in_data_copy"), DataClear = Words("stand_in_data_clear"),
        Yes = Words("stand_in_yes"), No = Words("stand_in_no");

    /// <summary>A saved game's row, holding nothing.</summary>
    private static string Empty(char letter) => $"{Words("stand_in_samus_" + char.ToLowerInvariant(letter))}: {Words("stand_in_no_data")}";

    /// <summary>A saved game's row, holding a game.</summary>
    private static string Saved(char letter) => $"{Words("stand_in_samus_" + char.ToLowerInvariant(letter))}: {Words("stand_in_energy")}";

    /// <summary>
    /// With nothing saved, the choice opens on the saved game chosen last; up and down come to every saved game and EXIT,
    /// but not copying and clearing, which there is nothing for, and round again; and back goes to the title.
    /// </summary>
    [Check]
    public void WithNothingSavedEverySavedGameAndExitIsComeToAndBackGoesToTheTitle()
    {
        using var walk = new NewGameWalk(saves => saves.ChosenSlot = 2);
        ShownCartridgePage shown = walk.FileSelect;
        Expect.Equal(SamusData, shown.Page, "the page the choice opens on");
        Expect.Equal(string.Join(", ", Empty('A'), Empty('B'), Empty('C'), Exit), string.Join(", ", shown.Rows), "the rows of the first page, nothing saved");
        Expect.Equal(Empty('B'), shown.OnRow, "the choice opens on the saved game chosen last");
        Round(walk, [Empty('A'), Empty('B'), Empty('C'), Exit]);

        walk.PressLeavingFor<TitleMode>(GameAction.Cancel, "back on the first page");
    }

    /// <summary>EXIT goes to the title.</summary>
    [Check]
    public void ExitGoesToTheTitle()
    {
        using var walk = new NewGameWalk();
        GoTo(walk, Exit);
        walk.PressLeavingFor<TitleMode>(GameAction.Confirm, "EXIT");
    }

    /// <summary>
    /// With a game saved, its row shows it, and up and down come to every saved game, DATA COPY, DATA CLEAR and EXIT,
    /// and round again.
    /// </summary>
    [Check]
    public void WithAGameSavedCopyingAndClearingAreComeToToo()
    {
        using var walk = new NewGameWalk(SaveA);
        ShownCartridgePage shown = walk.FileSelect;
        Expect.Equal(string.Join(", ", Saved('A'), Empty('B'), Empty('C'), DataCopy, DataClear, Exit), string.Join(", ", shown.Rows), "the rows of the first page, A saved");
        Expect.Equal(Saved('A'), shown.OnRow, "the choice opens on the saved game chosen last, the first");
        Round(walk, [Saved('A'), Empty('B'), Empty('C'), DataCopy, DataClear, Exit]);
    }

    /// <summary>
    /// DATA COPY asks which saved game, of those that hold one, then over which of the other two, then whether; back,
    /// and NO, go back a question at a time, the cursor on the row the question was answered with, and back from the
    /// first, and its EXIT, go back to the first page on DATA COPY; YES copies, says so, and any button goes back to the
    /// first page, where the copy is shown.
    /// </summary>
    [Check]
    public void CopyingAsksWhichOverWhichAndWhetherAndBackGoesBackAQuestionAtATime()
    {
        using var walk = new NewGameWalk(SaveA);
        GoTo(walk, DataCopy);

        // Which: only the saved game that holds one, and EXIT; the cursor stops at each end.
        walk.Press(GameAction.Confirm);
        At(walk, CopyWhich, Saved('A'), "DATA COPY");
        Expect.Equal(string.Join(", ", Exit), string.Join(", ", Stops(walk, GameAction.MenuDown)), "the rows down comes to from A, asked which to copy");
        Expect.Equal(string.Join(", ", Saved('A')), string.Join(", ", Stops(walk, GameAction.MenuUp)), "the rows up comes to from EXIT, asked which to copy");
        walk.Press(GameAction.Cancel);
        At(walk, SamusData, DataCopy, "back, asked which to copy");
        walk.Press(GameAction.Confirm);
        GoTo(walk, Exit);
        walk.Press(GameAction.Confirm);
        At(walk, SamusData, DataCopy, "EXIT, asked which to copy");

        // Over which: the other two, and EXIT.
        walk.Press(GameAction.Confirm);
        walk.Press(GameAction.Confirm);
        string toWhere = Fill("stand_in_copy_to_where", 'A');
        At(walk, toWhere, Empty('B'), "A, asked which to copy");
        Expect.Equal(string.Join(", ", Empty('C'), Exit), string.Join(", ", Stops(walk, GameAction.MenuDown)), "the rows down comes to from B, asked over which");
        Expect.Equal(string.Join(", ", Empty('C'), Empty('B')), string.Join(", ", Stops(walk, GameAction.MenuUp)), "the rows up comes to from EXIT, asked over which");
        walk.Press(GameAction.Cancel);
        At(walk, CopyWhich, Saved('A'), "back, asked over which");
        walk.Press(GameAction.Confirm);
        GoTo(walk, Exit);
        walk.Press(GameAction.Confirm);
        At(walk, SamusData, DataCopy, "EXIT, asked over which");

        // Whether: YES and NO, up and down each going to the other.
        walk.Press(GameAction.Confirm);
        walk.Press(GameAction.Confirm);
        GoTo(walk, Empty('C'));
        walk.Press(GameAction.Confirm);
        string whether = Fill("stand_in_copy_whether", 'A', 'C');
        At(walk, whether, Yes, "C, asked over which");
        walk.Press(GameAction.MenuDown);
        At(walk, whether, No, "down, asked whether to copy");
        walk.Press(GameAction.MenuDown);
        At(walk, whether, Yes, "down from NO, asked whether to copy");
        walk.Press(GameAction.MenuUp);
        At(walk, whether, No, "up from YES, asked whether to copy");
        walk.Press(GameAction.Confirm);
        At(walk, toWhere, Empty('C'), "NO, asked whether to copy");
        walk.Press(GameAction.Confirm);
        walk.Press(GameAction.Cancel);
        At(walk, toWhere, Empty('C'), "back, asked whether to copy");

        walk.Press(GameAction.Confirm);
        walk.Press(GameAction.Confirm);
        At(walk, Fill("stand_in_copied", 'A', 'C'), null, "YES, asked whether to copy");
        walk.Press(GameAction.Confirm);
        ShownCartridgePage main = At(walk, SamusData, Saved('A'), "a button, the copy done");
        Expect.Equal(string.Join(", ", Saved('A'), Empty('B'), Saved('C'), DataCopy, DataClear, Exit), string.Join(", ", main.Rows), "the rows of the first page, A copied over C");
    }

    /// <summary>
    /// DATA CLEAR asks which saved game, of those that hold one, then whether; back, and NO, go back a question at a
    /// time, and back from the first, and its EXIT, go back to the first page on DATA CLEAR; YES clears it, says so, and
    /// any button goes back to the first page, which shows it holding nothing, and with nothing saved offers neither
    /// copying nor clearing.
    /// </summary>
    [Check]
    public void ClearingAsksWhichAndWhetherAndBackGoesBackAQuestionAtATime()
    {
        using var walk = new NewGameWalk(saves =>
        {
            SaveA(saves);
            saves.Copy(1, 3);
        });
        GoTo(walk, DataClear);

        walk.Press(GameAction.Confirm);
        At(walk, ClearWhich, Saved('A'), "DATA CLEAR");
        Expect.Equal(string.Join(", ", Saved('C'), Exit), string.Join(", ", Stops(walk, GameAction.MenuDown)), "the rows down comes to from A, asked which to clear");
        Expect.Equal(string.Join(", ", Saved('C'), Saved('A')), string.Join(", ", Stops(walk, GameAction.MenuUp)), "the rows up comes to from EXIT, asked which to clear");
        walk.Press(GameAction.Cancel);
        At(walk, SamusData, DataClear, "back, asked which to clear");
        walk.Press(GameAction.Confirm);
        GoTo(walk, Exit);
        walk.Press(GameAction.Confirm);
        At(walk, SamusData, DataClear, "EXIT, asked which to clear");

        walk.Press(GameAction.Confirm);
        GoTo(walk, Saved('C'));
        walk.Press(GameAction.Confirm);
        string whether = Fill("stand_in_clear_whether", 'C');
        At(walk, whether, Yes, "C, asked which to clear");
        walk.Press(GameAction.MenuUp);
        At(walk, whether, No, "up, asked whether to clear");
        walk.Press(GameAction.Confirm);
        At(walk, ClearWhich, Saved('C'), "NO, asked whether to clear");
        walk.Press(GameAction.Confirm);
        walk.Press(GameAction.Cancel);
        At(walk, ClearWhich, Saved('C'), "back, asked whether to clear");

        walk.Press(GameAction.Confirm);
        walk.Press(GameAction.Confirm);
        At(walk, Fill("stand_in_cleared", 'C'), null, "YES, asked whether to clear");
        walk.Press(GameAction.Cancel);
        ShownCartridgePage main = At(walk, SamusData, Saved('A'), "back, the clearing done");
        Expect.Equal(string.Join(", ", Saved('A'), Empty('B'), Empty('C'), DataCopy, DataClear, Exit), string.Join(", ", main.Rows), "the rows of the first page, C cleared");

        GoTo(walk, DataClear);
        walk.Press(GameAction.Confirm);
        walk.Press(GameAction.Confirm);
        walk.Press(GameAction.Confirm);
        walk.Press(GameAction.Confirm);
        main = At(walk, SamusData, Empty('A'), "a button, the last saved game cleared");
        Expect.Equal(string.Join(", ", Empty('A'), Empty('B'), Empty('C'), Exit), string.Join(", ", main.Rows), "the rows of the first page, nothing left saved");
    }

    /// <summary>
    /// Choosing a saved game that holds nothing opens the page of difficulties, where up and down come to NORMAL, HARD and
    /// BACK and round again, the lines beneath saying what each difficulty is; back, and BACK, go back to the choice on
    /// that saved game; and a difficulty chosen, with no mod giving the randomizer, goes to the opening.
    /// </summary>
    [Check]
    public void ANewGameOpensTheDifficultiesWhoseBackGoesBackToItsSavedGame()
    {
        using var walk = new NewGameWalk(SaveA);
        GoTo(walk, Empty('B'));
        walk.Press(GameAction.Confirm);
        Difficulties(walk);

        walk.Press(GameAction.Cancel);
        At(walk, SamusData, Empty('B'), "back on the page of difficulties");
        walk.Press(GameAction.Confirm);
        GoTo(walk, Words("menu_back"));
        walk.Press(GameAction.Confirm);
        At(walk, SamusData, Empty('B'), "BACK on the page of difficulties");

        walk.Press(GameAction.Confirm);
        Expect.Equal(nameof(DifficultyMode), walk.Screen, "the screen B, chosen again, goes to");
        walk.PressLeavingFor<Intro>(GameAction.Confirm, "NORMAL, no mod giving the randomizer");
    }

    /// <summary>
    /// While a mod gives the randomizer, a difficulty chosen opens its page, where up and down come to ITEMS, ROOM
    /// RANDOMIZE, START and BACK and round again, each beginning as the mod's settings have it; confirm turns ITEMS on and
    /// off and steps ROOM RANDOMIZE round NONE, MAP and AREAS, which right steps on and left back, saying what each does;
    /// back, and BACK, go back to the page of difficulties; and START, every feature off, goes to the opening.
    /// </summary>
    [Check]
    public void WithTheRandomizerADifficultyOpensItsPageWhoseBackGoesBackToTheDifficulties()
    {
        using var walk = new NewGameWalk(randomizer: true);
        walk.Press(GameAction.Confirm);
        GoTo(walk, Words("difficulty_hard"));
        walk.Press(GameAction.Confirm);

        string on = Words("menu_on"), off = Words("menu_off");
        string items = Words("randomizer_items"), rooms = Words("randomizer_rooms");
        string start = Words("randomizer_start"), back = Words("menu_back");
        (string Choice, string Said)[] choices =
        [
            (Words("menu_none"), Words("randomizer_rooms_none_description")),
            (Words("randomizer_map"), Words("randomizer_map_description")),
            (Words("randomizer_areas"), Words("randomizer_areas_description")),
        ];
        ShownPage page = walk.Page;
        Expect.Equal(Words("randomizer_heading"), page.Heading, "the page HARD goes to");
        string[] rows = [$"{items} {on}", $"{rooms} {choices[0].Choice}", start, back];
        Expect.Equal(string.Join(", ", rows), string.Join(", ", page.Rows), "the randomizer's rows, as its settings have them");
        Expect.Equal(rows[0], page.OnRow, "the row the randomizer's page opens on");
        RoundPage(walk, rows, new Dictionary<string, string>
        {
            [rows[0]] = Words("randomizer_items_description"),
            [rows[1]] = choices[0].Said,
            [start] = "",
            [back] = "",
        });

        // Confirm turns ITEMS on and off.
        GoTo(walk, $"{items} {on}");
        walk.Press(GameAction.Confirm);
        Expect.Equal($"{items} {off}", walk.Page.OnRow, "ITEMS, confirmed once");
        walk.Press(GameAction.Confirm);
        Expect.Equal($"{items} {on}", walk.Page.OnRow, "ITEMS, confirmed again");

        // Confirm and right step ROOM RANDOMIZE on round its choices, and left back, each saying what it does.
        GoTo(walk, rows[1]);
        foreach ((GameAction press, int by) in new[] { (GameAction.Confirm, 1), (GameAction.MenuRight, 1), (GameAction.MenuLeft, -1) })
        {
            for (int step = 1; step <= choices.Length; step++)
            {
                walk.Press(press);
                (string choice, string said) = choices[(((by * step) % choices.Length) + choices.Length) % choices.Length];
                Expect.Equal($"{rooms} {choice}", walk.Page.OnRow, $"ROOM RANDOMIZE, {press} pressed {step} times");
                Expect.Equal(said, walk.Page.Said, $"what is said beneath ROOM RANDOMIZE on {choice}");
            }
        }

        walk.Press(GameAction.Cancel);
        Expect.Equal(nameof(DifficultyMode), walk.Screen, "the screen back on the randomizer's page goes to");
        walk.Press(GameAction.Confirm);
        GoTo(walk, back);
        walk.Press(GameAction.Confirm);
        Expect.Equal(nameof(DifficultyMode), walk.Screen, "the screen BACK on the randomizer's page goes to");

        walk.Press(GameAction.Confirm);
        Expect.Equal(nameof(RandomizerMode), walk.Screen, "the screen NORMAL goes to");
        walk.Press(GameAction.Confirm);
        Expect.Equal($"{items} {off}", walk.Page.OnRow, "ITEMS, turned off");
        GoTo(walk, start);
        walk.PressLeavingFor<Intro>(GameAction.Confirm, "START, every feature off");
    }

    /// <summary>
    /// Where play is held to the cartridge's (TAS SYNC), a saved game that holds nothing chosen goes to the cartridge's
    /// options, not the page of difficulties. Up and down come to every row of its first page and round again; CONTROLLER
    /// SETTING MODE and SPECIAL SETTING MODE open their pages, where the same holds, confirm changes a special setting,
    /// and END, EXIT and back on the special page go back to the first page, shown from its top; back on the first page
    /// goes back to the choice on that saved game; and START GAME goes to the opening.
    /// </summary>
    [Check]
    public void UnderTasSyncANewGameOpensTheCartridgesOptionsWhoseBackGoesBackToItsSavedGame()
    {
        using var walk = new NewGameWalk(tasSync: true);
        GoTo(walk, Empty('B'));
        walk.Press(GameAction.Confirm);
        string optionMode = Words("stand_in_option_mode");
        string[] primary = [.. StandInFileSelectAssets.PrimaryRows.Select(row => Words("stand_in_" + row))];
        OnOptions(walk, optionMode, primary, "B chosen under TAS SYNC");
        Round(walk, primary);

        // The page of buttons: an action a row, END and RESET TO DEFAULT; END goes back.
        GoTo(walk, Words("stand_in_controller_settings"));
        walk.Press(GameAction.Confirm);
        string[] actions = [.. Data.Actions.Play.Select(action => Words("stand_in_action_" + action.Name))];
        ShownCartridgePage controller = walk.CartridgeOptions;
        Expect.Equal(Words("stand_in_controller_settings"), controller.Page, "the page CONTROLLER SETTING MODE goes to");
        Expect.Equal(string.Join(", ", [.. actions, .. StandInFileSelectAssets.ButtonsLastRows.Select(Words)]),
            string.Join(", ", controller.Rows.Select(row => row.Split(": ")[0])), "the rows of the page of buttons");
        Expect.True(controller.Rows.Take(actions.Length).All(row => row.Contains(": KEY ", StringComparison.Ordinal)), $"each action's row names the key it is on: {controller}");
        Expect.Equal(controller.Rows[0], controller.OnRow, "the row the page of buttons opens on");
        Round(walk, [.. controller.Rows]);
        GoTo(walk, Words("stand_in_end"));
        walk.Press(GameAction.Confirm);
        OnOptions(walk, optionMode, primary, "END");

        // The page of special settings: confirm turns one on and off; EXIT and back go back.
        string specials = Words("stand_in_special_settings"), on = Words("menu_on"), off = Words("menu_off");
        string iconCancel = Words("stand_in_icon_cancel"), moonwalk = Words("stand_in_moonwalk");
        string[] special = [$"{iconCancel}: {off}", $"{moonwalk}: {off}", Exit];
        GoTo(walk, specials);
        walk.Press(GameAction.Confirm);
        OnOptions(walk, specials, special, "SPECIAL SETTING MODE");
        Round(walk, special);
        foreach (string setting in new[] { iconCancel, moonwalk })
        {
            GoTo(walk, $"{setting}: {off}");
            walk.Press(GameAction.Confirm);
            Expect.Equal($"{setting}: {on}", walk.CartridgeOptions.OnRow, $"{setting}, confirmed once");
            walk.Press(GameAction.Confirm);
            Expect.Equal($"{setting}: {off}", walk.CartridgeOptions.OnRow, $"{setting}, confirmed again");
        }

        walk.Press(GameAction.Cancel);
        OnOptions(walk, optionMode, primary, "back on SPECIAL SETTING MODE");
        GoTo(walk, specials);
        walk.Press(GameAction.Confirm);
        GoTo(walk, Exit);
        walk.Press(GameAction.Confirm);
        OnOptions(walk, optionMode, primary, "EXIT on SPECIAL SETTING MODE");

        walk.Press(GameAction.Cancel);
        At(walk, SamusData, Empty('B'), "back on the cartridge's options");
        walk.Press(GameAction.Confirm);
        OnOptions(walk, optionMode, primary, "B chosen again");
        walk.PressLeavingFor<Intro>(GameAction.Confirm, "START GAME, a new game under TAS SYNC");
    }

    /// <summary>The cartridge's options show the page that says <paramref name="page"/>, with <paramref name="rows"/>, the cursor on the first, after <paramref name="what"/>.</summary>
    private static void OnOptions(NewGameWalk walk, string page, string[] rows, string what)
    {
        Expect.Equal(nameof(OptionsMode), walk.Screen, $"the screen {what} goes to");
        ShownCartridgePage shown = walk.CartridgeOptions;
        Expect.Equal(page, shown.Page, $"the page {what} goes to");
        Expect.Equal(string.Join(", ", rows), string.Join(", ", shown.Rows), $"the rows of the page {what} goes to");
        Expect.Equal(rows[0], shown.OnRow, $"the row the cursor is on after {what}");
    }

    /// <summary>The page of difficulties shows NORMAL, HARD and BACK, opens on NORMAL, and up and down come to each in turn and round again.</summary>
    private static void Difficulties(NewGameWalk walk)
    {
        Expect.Equal(nameof(DifficultyMode), walk.Screen, "the screen an empty saved game goes to");
        ShownPage page = walk.Page;
        Expect.Equal(Words("difficulty_heading"), page.Heading, "the page an empty saved game goes to");
        string[] rows = [Words("difficulty_normal"), Words("difficulty_hard"), Words("menu_back")];
        Expect.Equal(string.Join(", ", rows), string.Join(", ", page.Rows), "the rows of the page of difficulties");
        Expect.Equal(rows[0], page.OnRow, "the row the page of difficulties opens on");
        RoundPage(walk, rows, new Dictionary<string, string>
        {
            [rows[0]] = Words("difficulty_normal_description"),
            [rows[1]] = Words("difficulty_hard_description"),
            [rows[2]] = "",
        });
    }

    /// <summary>
    /// Down comes to each of <paramref name="rows"/> in turn from the first and round to it, and up the same the other
    /// way, the lines beneath saying of each what <paramref name="said"/> gives.
    /// </summary>
    private static void RoundPage(NewGameWalk walk, string[] rows, IReadOnlyDictionary<string, string> said)
    {
        string heading = walk.Page.Heading;
        foreach (GameAction move in new[] { GameAction.MenuDown, GameAction.MenuUp })
        {
            int by = move == GameAction.MenuDown ? 1 : -1;
            for (int step = 1; step <= rows.Length; step++)
            {
                walk.Press(move);
                ShownPage now = walk.Page;
                string expected = rows[(((by * step) % rows.Length) + rows.Length) % rows.Length];
                Expect.Equal(heading, now.Heading, $"{heading}: {move} stays on the page");
                Expect.Equal(expected, now.OnRow, $"{heading}: the row {move} comes to, {step} times pressed");
                Expect.Equal(said[expected], now.Said, $"{heading}: what is said beneath the rows on {expected}");
            }
        }
    }

    /// <summary>
    /// Down comes to each of <paramref name="rows"/> in turn from where the cursor is and round to it, and up the same
    /// the other way, on the page shown of the choice of saved game or of the cartridge's options.
    /// </summary>
    private static void Round(NewGameWalk walk, string[] rows)
    {
        ShownCartridgePage shown = Cartridge(walk);
        string from = shown.OnRow ?? throw new CheckFailedException($"{shown.Page}: no cursor is shown.");
        int at = Array.IndexOf(rows, from);
        foreach (GameAction move in new[] { GameAction.MenuDown, GameAction.MenuUp })
        {
            int by = move == GameAction.MenuDown ? 1 : -1;
            for (int step = 1; step <= rows.Length; step++)
            {
                walk.Press(move);
                ShownCartridgePage now = Cartridge(walk);
                Expect.Equal(shown.Page, now.Page, $"{shown.Page}: {move} stays on the page");
                Expect.Equal(rows[(((at + by * step) % rows.Length) + rows.Length) % rows.Length], now.OnRow, $"{shown.Page}: the row {move} comes to from {from}, {step} times pressed");
            }
        }
    }

    /// <summary>What the choice of saved game, or the cartridge's options, shows.</summary>
    private static ShownCartridgePage Cartridge(NewGameWalk walk) => walk.Session.Mode is OptionsMode ? walk.CartridgeOptions : walk.FileSelect;

    /// <summary>Presses <paramref name="move"/> until the cursor stops, and says the rows it came to on the way.</summary>
    private static List<string?> Stops(NewGameWalk walk, GameAction move)
    {
        var cameTo = new List<string?>();
        for (string? row = walk.FileSelect.OnRow; ; )
        {
            walk.Press(move);
            string? now = walk.FileSelect.OnRow;
            if (now == row)
                return cameTo;
            cameTo.Add(row = now);
            if (cameTo.Count > walk.FileSelect.Rows.Count)
                throw new CheckFailedException($"{move} never stops: it comes to {string.Join(", ", cameTo)}.");
        }
    }

    /// <summary>Moves the cursor down to the row <paramref name="row"/>, on the choice of saved game or a page of a new game.</summary>
    private static void GoTo(NewGameWalk walk, string row)
    {
        bool page = walk.Session.Mode is DifficultyMode or RandomizerMode;
        for (int press = 0; (page ? walk.Page.OnRow : Cartridge(walk).OnRow) != row; press++)
        {
            if (press > 12)
                throw new CheckFailedException($"{walk.Screen}: down never comes to {row}; the screen shows {(page ? walk.Page : Cartridge(walk))}.");
            walk.Press(GameAction.MenuDown);
        }
    }

    /// <summary>The choice of saved game shows the page that says <paramref name="page"/>, the cursor on <paramref name="row"/>, or none, after <paramref name="what"/>.</summary>
    private static ShownCartridgePage At(NewGameWalk walk, string page, string? row, string what)
    {
        Expect.Equal(nameof(FileSelectMode), walk.Screen, $"the screen {what} goes to");
        ShownCartridgePage shown = walk.FileSelect;
        Expect.Equal(page, shown.Page, $"the page {what} goes to");
        Expect.Equal(row ?? "no row", shown.OnRow ?? "no row", $"the row the cursor is on after {what}, on {shown}");
        return shown;
    }

    /// <summary>Writes a game into the first slot as the game saves one, with 99 energy and an hour and a quarter played.</summary>
    private static void SaveA(SaveFile saves) => saves.Write(1, new SaveData
    {
        Amounts = new() { [Data.Amounts.Energy] = 99 },
        Capacities = new() { [Data.Amounts.Energy] = 99 },
        PlayUpdates = 75 * 3600,
    });

    /// <summary>The stand-in words named <paramref name="name"/> with the letters of saved games written in their placeholders.</summary>
    private static string Fill(string name, char source, char destination = 'A') =>
        Words(name).Replace("{source}", source.ToString(), StringComparison.Ordinal).Replace("{destination}", destination.ToString(), StringComparison.Ordinal);

    /// <summary>The words named <paramref name="name"/>, in English, as the stand-in assets give them.</summary>
    private static string Words(string name) =>
        StandInFileSelectAssets.Words.TryGetValue(name, out string? words) ? words : Rebirth.Shared.OwnWords.English[name];
}
