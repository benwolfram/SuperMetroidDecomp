using Engine.Input;
using Engine.Tests;
using Game.Menus;

namespace Game.Tests.MenuWalk;

/// <summary>
/// Walks binding buttons as the player does, on the options' Mapping page (CONTROLS &gt; MAPPING) and on the
/// cartridge's own page of buttons under TAS SYNC, each pressed with a key or a controller's button as the devices give
/// it, and read from what the page draws: a row confirmed waits for its button, the button pressed becomes the row's,
/// Start stops the wait, a button another action has is swapped, RESET TO DEFAULT puts the standard buttons back, the
/// buttons are kept for the next start, and a key bound drives its action.
/// </summary>
public sealed class MappingWalkChecks
{
    /// <summary>The words of the Mapping page's rows of the cartridge's controls, as the stand-in assets give them.</summary>
    private static readonly string Shot = MappingWalk.Words("mapping_shot"), Jump = MappingWalk.Words("mapping_jump"),
        Dash = MappingWalk.Words("mapping_dash"), ItemCancel = MappingWalk.Words("mapping_item_cancel"), Down = MappingWalk.Words("mapping_down"),
        Left = MappingWalk.Words("mapping_left"), Waiting = MappingWalk.Words("menu_waiting"), None = MappingWalk.Words("mapping_none"),
        Reset = MappingWalk.Words("menu_reset_to_default"), Mapping = MappingWalk.Words("menu_mapping");

    /// <summary>The rows of the cartridge's controls, which no two share a button on.</summary>
    private static readonly string[] PlayRows =
        [.. new[] { "shot", "jump", "dash", "item_select", "item_cancel", "angle_up", "angle_down" }.Select(name => MappingWalk.Words("mapping_" + name))];

    /// <summary>The key the menus confirm with, as a new player has it.</summary>
    private const string ConfirmKey = "key:X";

    /// <summary>
    /// On the Mapping page a row confirmed shows that it waits, and nothing else changes; the next key pressed becomes
    /// the row's, the row named by it; Start stops the wait, the row as it was; a key another action of play has swaps
    /// the two, no two rows left on one key; a controller's button becomes the row's too, and the rows then name the
    /// controller's buttons, until a key is pressed again; and a key given to DOWN moves the cursor down, as it did not
    /// before.
    /// </summary>
    [Check]
    public void OnTheMappingPageARowWaitsForItsKeyOrButtonAndTakesIt()
    {
        using var walk = MappingWalk.Open();
        IReadOnlyDictionary<string, string> standard = walk.Values;
        Expect.Equal("C", standard[Dash], "DASH's key, as a new player has it");
        Expect.Equal("Z", standard[Shot], "SHOT's key, as a new player has it");
        Expect.Equal("X", standard[Jump], "JUMP's key, as a new player has it");

        // Confirmed, DASH waits for its key; nothing else changes, and waiting a while binds nothing.
        walk.GoTo(Dash);
        walk.PressButton(ConfirmKey);
        Expect.Equal(Waiting, walk.Values[Dash], "DASH confirmed shows that it waits for its button");
        Unchanged(standard, walk.Values, [Dash], "DASH confirmed");
        for (int update = 0; update < 30; update++)
            walk.Wait();
        Expect.Equal(Waiting, walk.Values[Dash], "DASH, left alone, still waits");

        // The key pressed becomes DASH's; the cursor stays on it.
        walk.PressButton("key:Q");
        Expect.Equal("Q", walk.Values[Dash], "DASH after Q is pressed as it waits");
        Unchanged(standard, walk.Values, [Dash], "Q given to DASH");
        Expect.Equal(Dash, walk.Shown.Rows[walk.Shown.Row], "the row the cursor is on after DASH takes its key");

        // Start stops the wait: DASH keeps its key, and the page stays.
        walk.PressButton(ConfirmKey);
        Expect.Equal(Waiting, walk.Values[Dash], "DASH confirmed again");
        walk.PressButton("key:Enter");
        Expect.Equal("Q", walk.Values[Dash], "DASH after Start is pressed as it waits");
        Expect.Equal(Mapping, walk.Shown.Page, "the page after Start stops the wait");
        Expect.Equal(Dash, walk.Shown.Row >= 0 ? walk.Shown.Rows[walk.Shown.Row] : "no row", "the row the cursor is on after Start stops the wait");

        // SHOT's key given to DASH swaps them: DASH takes Z, SHOT the key DASH had.
        walk.PressButton(ConfirmKey);
        walk.PressButton("key:Z");
        Expect.Equal("Z", walk.Values[Dash], "DASH given SHOT's key");
        Expect.Equal("Q", walk.Values[Shot], "SHOT after DASH takes its key");
        NoneShared(walk.Values, "DASH given SHOT's key");

        // A controller's button pressed for JUMP becomes its own: the one ITEM CANCEL is on, so the two swap. The rows
        // name the controller's buttons now, as it was last pressed, by the letters an Xbox's has.
        walk.GoTo(Jump);
        walk.PressButton(ConfirmKey);
        Expect.Equal(Waiting, walk.Values[Jump], "JUMP confirmed");
        walk.PressButton(Engine.Core.Options.FaceButton(2));
        Expect.Equal("X", walk.Values[Jump], "JUMP after the controller's left face button is pressed as it waits");
        Expect.Equal("B", walk.Values[ItemCancel], "ITEM CANCEL after JUMP takes its button");
        NoneShared(walk.Values, "JUMP given ITEM CANCEL's button");

        // A key pressed again (the confirm key, JUMP waiting again, and Start to stop it), the rows name the keys again,
        // the two swapped: JUMP has ITEM CANCEL's S, and ITEM CANCEL has the X JUMP had.
        walk.PressButton(ConfirmKey);
        walk.PressButton("key:Enter");
        Expect.Equal("S", walk.Values[Jump], "JUMP, named by its key once a key is pressed again");
        Expect.Equal("X", walk.Values[ItemCancel], "ITEM CANCEL, named by its key once a key is pressed again");

        // K moves nothing; given to DOWN, it moves the cursor down a row, as DOWN does.
        walk.GoTo(Down);
        walk.PressButton("key:K");
        Expect.Equal(Down, walk.Shown.Rows[walk.Shown.Row], "the row the cursor is on after K, bound to nothing, is pressed");
        walk.PressButton(ConfirmKey);
        walk.PressButton("key:K");
        Expect.Equal("K", walk.Values[Down], "DOWN after K is pressed as it waits");
        Expect.Equal(Down, walk.Shown.Rows[walk.Shown.Row], "the row the cursor is on after DOWN takes K");
        walk.PressButton("key:K");
        Expect.Equal(Left, walk.Shown.Rows[walk.Shown.Row], "the row K moves the cursor to once it is DOWN's");
    }

    /// <summary>
    /// A walk that binds a key leaves Godot's map of keys, the whole program's, as it found it once it ends: the next
    /// check reads the keys it began with, not the walk's.
    /// </summary>
    [Check]
    public void AWalkThatBindsAKeyLeavesTheProgramsKeysAsItFoundThem()
    {
        string before = KeysOfEveryAction();
        using (var walk = MappingWalk.Open())
        {
            walk.GoTo(Dash);
            walk.PressButton(ConfirmKey);
            walk.PressButton("key:Q");
            Expect.Equal("Q", walk.Values[Dash], "DASH takes Q in the walk");
            Expect.False(before == KeysOfEveryAction(), "the walk's binding is in Godot's map of keys while it runs");
        }

        Expect.Equal(before, KeysOfEveryAction(), "Godot's map of keys once the walk has ended");
    }

    /// <summary>Every action in Godot's map of keys, with the keys it is bound to, in a line.</summary>
    private static string KeysOfEveryAction() =>
        string.Join("; ", Godot.InputMap.GetActions().Select(action => action.ToString()).Order()
            .Select(action => $"{action}: {string.Join(", ", Godot.InputMap.ActionGetEvents(action).Select(@event => @event.AsText()))}"));

    /// <summary>
    /// The buttons bound are kept: leaving the options for the title and opening the Mapping page again shows them, and
    /// so does the game started again from the options it saved; there RESET TO DEFAULT puts the standard buttons back,
    /// and those are kept for the next start in turn.
    /// </summary>
    [Check]
    public void TheButtonsBoundAreKeptAndResetToDefaultPutsTheStandardOnesBack()
    {
        IReadOnlyDictionary<string, string> standard, bound;
        string kept;
        using (var walk = MappingWalk.Open())
        {
            standard = walk.Values;
            walk.GoTo(Dash);
            walk.PressButton(ConfirmKey);
            walk.PressButton("key:Q");
            walk.GoTo(Jump);
            walk.PressButton(ConfirmKey);
            walk.PressButton("key:C");
            bound = walk.Values;
            Expect.Equal("Q", bound[Dash], "DASH after Q is pressed as it waits");
            Expect.Equal("C", bound[Jump], "JUMP after DASH's old key, C, is pressed as it waits");
            Unchanged(standard, bound, [Dash, Jump], "Q given to DASH and C to JUMP");

            LeaveForTitle(walk);
            walk.OpenMapping();
            Expect.Equal(Describe(bound), Describe(walk.Values), "the Mapping page opened again from the title");
            LeaveForTitle(walk);
            kept = Kept(walk, "leaving the options with buttons bound");
        }

        using (var again = MappingWalk.Open(kept))
        {
            Expect.Equal(Describe(bound), Describe(again.Values), "the Mapping page of the game started again");
            again.GoTo(Reset);
            again.PressButton(ConfirmKey);
            Expect.Equal(Describe(standard), Describe(again.Values), "the Mapping page after RESET TO DEFAULT");
            LeaveForTitle(again);
            kept = Kept(again, "leaving the options after RESET TO DEFAULT");
        }

        using var third = MappingWalk.Open(kept);
        Expect.Equal(Describe(standard), Describe(third.Values), "the Mapping page of the game started again after RESET TO DEFAULT");
    }

    /// <summary>
    /// Under TAS SYNC, on the cartridge's own page of buttons, the key pressed on an action's row becomes that action's
    /// at once, the cursor staying; up and down move the cursor and are no action's; a key another action has swaps the
    /// two; Start is no action's either; a controller's button becomes the row's; the key bound gives its action; END and
    /// the page opened again show the buttons as bound, and the options saved as the choice of saved game is gone back to
    /// keep them; and RESET TO DEFAULT puts the standard buttons back.
    /// </summary>
    [Check]
    public void UnderTasSyncTheCartridgesPageOfButtonsTakesTheButtonPressedOnARow()
    {
        using var walk = new NewGameWalk(tasSync: true);
        GoTo(walk, $"{FileWords("stand_in_samus_b")}: {FileWords("stand_in_no_data")}");
        walk.Press(GameAction.Confirm);
        string controllerPage = FileWords("stand_in_controller_settings");
        GoTo(walk, controllerPage);
        walk.Press(GameAction.Confirm);
        Expect.Equal(controllerPage, walk.CartridgeOptions.Page, "the page CONTROLLER SETTING MODE goes to");
        string[] actions = [.. Data.Actions.Play.Select(action => FileWords("stand_in_action_" + action.Name))];
        string shot = actions[0], jump = actions[1], dash = actions[2];
        IReadOnlyDictionary<string, string> standard = Buttons(walk);
        Expect.Equal("KEY Z", standard[shot], "SHOT's key, as a new player has it");
        Expect.Equal("KEY X", standard[jump], "JUMP's key, as a new player has it");

        // Q pressed on SHOT's row is SHOT's at once; the cursor stays.
        walk.PressButton("key:Q");
        Expect.Equal("KEY Q", Buttons(walk)[shot], "SHOT after Q is pressed on its row");
        Unchanged(standard, Buttons(walk), [shot], "Q given to SHOT");
        Expect.Equal(shot, OnRow(walk), "the row the cursor is on after SHOT takes Q");

        // Down moves the cursor, and binds nothing.
        IReadOnlyDictionary<string, string> before = Buttons(walk);
        walk.PressButton("key:Down");
        Expect.Equal(jump, OnRow(walk), "the row the down key moves the cursor to");
        Expect.Equal(Describe(before), Describe(Buttons(walk)), "the buttons after the down key is pressed");

        // SHOT's Q pressed on JUMP's row swaps them.
        walk.PressButton("key:Q");
        Expect.Equal("KEY Q", Buttons(walk)[jump], "JUMP after SHOT's Q is pressed on its row");
        Expect.Equal("KEY X", Buttons(walk)[shot], "SHOT after JUMP takes its key");
        Expect.Equal(actions.Length, actions.Select(action => Buttons(walk)[action]).Distinct().Count(), $"no two actions share a button: {Describe(Buttons(walk))}");

        // Start is no action's button: pressed on a row, it changes nothing.
        before = Buttons(walk);
        walk.PressButton("key:Enter");
        Expect.Equal(Describe(before), Describe(Buttons(walk)), "the buttons after Start is pressed on JUMP's row");
        Expect.Equal(jump, OnRow(walk), "the row the cursor is on after Start");

        // A controller's button pressed on DASH's row is DASH's.
        walk.PressButton("key:Down");
        Expect.Equal(dash, OnRow(walk), "the row the down key moves the cursor to from JUMP");
        walk.PressButton(Engine.Core.Options.FaceButton(3));
        Expect.Equal("FACE 3", Buttons(walk)[dash], "DASH after the controller's top face button is pressed on its row");

        // The key bound gives its action, and no longer the one it was taken from.
        Expect.True(DevicePress.Gives(walk.Session, "key:Q").Contains(GameAction.Jump), "Q gives JUMP once bound to it");
        Expect.False(DevicePress.Gives(walk.Session, "key:Q").Contains(GameAction.Attack), "Q no longer gives SHOT once JUMP takes it");

        // END, and the page opened again, shows them as bound.
        IReadOnlyDictionary<string, string> bound = Buttons(walk);
        GoTo(walk, FileWords("stand_in_end"));
        walk.Press(GameAction.Confirm);
        GoTo(walk, controllerPage);
        walk.Press(GameAction.Confirm);
        Expect.Equal(Describe(bound), Describe(Buttons(walk)), "the page of buttons opened again");

        // Back to the choice of saved game, the options are saved with the buttons as bound.
        GoTo(walk, FileWords("stand_in_end"));
        walk.Press(GameAction.Confirm);
        walk.Press(GameAction.Cancel);
        Expect.Equal(nameof(FileSelectMode), walk.Screen, "the screen back on the cartridge's options goes to");
        Engine.Core.Options saved = Engine.Core.Options.Load(walk.OptionsFile, Data.Actions.StandardBindings);
        Expect.Equal("key:Q", saved.ButtonsOf(GameAction.Jump.Name).FirstOrDefault() ?? "none", "JUMP's button in the options saved");
        Expect.Equal("face:3", saved.ButtonsOf(Data.Actions.Run.Name).FirstOrDefault() ?? "none", "DASH's button in the options saved");

        // RESET TO DEFAULT puts the standard keys back.
        walk.Press(GameAction.Confirm);
        GoTo(walk, controllerPage);
        walk.Press(GameAction.Confirm);
        GoTo(walk, FileWords("stand_in_reset"));
        walk.Press(GameAction.Confirm);
        Expect.Equal(Describe(standard), Describe(Buttons(walk)), "the page of buttons after RESET TO DEFAULT");
    }

    /// <summary>Every row of <paramref name="now"/> but <paramref name="changed"/> shows what it showed in <paramref name="before"/>.</summary>
    private static void Unchanged(IReadOnlyDictionary<string, string> before, IReadOnlyDictionary<string, string> now, string[] changed, string what)
    {
        foreach ((string row, string value) in before)
        {
            if (!changed.Contains(row))
                Expect.Equal(value, now[row], $"{row} after {what}");
        }
    }

    /// <summary>No two rows of the cartridge's controls name one button.</summary>
    private static void NoneShared(IReadOnlyDictionary<string, string> values, string what)
    {
        string[] named = [.. PlayRows.Select(row => values[row]).Where(value => value != None)];
        Expect.Equal(named.Length, named.Distinct().Count(), $"no two of the cartridge's controls share a button after {what}: {Describe(values)}");
    }

    /// <summary>The options the game has saved, as it next starts reads them, after <paramref name="what"/>.</summary>
    private static string Kept(MappingWalk walk, string what)
    {
        Expect.True(System.IO.File.Exists(walk.OptionsFile), $"the options are saved after {what}");
        return System.IO.File.ReadAllText(walk.OptionsFile);
    }

    /// <summary>Leaves the Mapping page, the page CONTROLS and the options, for the title.</summary>
    private static void LeaveForTitle(MappingWalk walk)
    {
        foreach (string _ in new[] { "MAPPING", "CONTROLS", "the options" })
            walk.Press(GameAction.Cancel);
        walk.Until(() => walk.Session.Mode is TitleMode, "The title coming back from the options");
    }

    /// <summary>The cartridge's page of buttons, each action's row by its words, and what it names.</summary>
    private static IReadOnlyDictionary<string, string> Buttons(NewGameWalk walk) =>
        walk.CartridgeOptions.Rows.Where(row => row.Contains(": ", StringComparison.Ordinal))
            .ToDictionary(row => row.Split(": ", 2)[0], row => row.Split(": ", 2)[1]);

    /// <summary>The words of the cartridge's options' row the cursor is on, what it names left off.</summary>
    private static string OnRow(NewGameWalk walk) => walk.CartridgeOptions.OnRow?.Split(": ", 2)[0] ?? "no row";

    /// <summary>Moves the cursor of the choice of saved game, or the cartridge's options, down onto the row <paramref name="row"/>.</summary>
    private static void GoTo(NewGameWalk walk, string row)
    {
        ShownCartridgePage Shown() => walk.Session.Mode is OptionsMode ? walk.CartridgeOptions : walk.FileSelect;
        for (int press = 0; Shown().OnRow != row && Shown().OnRow?.Split(": ", 2)[0] != row; press++)
        {
            if (press > 12)
                throw new CheckFailedException($"{walk.Screen}: down never comes to {row}; the screen shows {Shown()}.");
            walk.Press(GameAction.MenuDown);
        }
    }

    private static string Describe(IReadOnlyDictionary<string, string> values) => string.Join(", ", values.Select(pair => $"{pair.Key}: {pair.Value}"));

    private static string FileWords(string name) =>
        StandInFileSelectAssets.Words.TryGetValue(name, out string? words) ? words : Rebirth.Shared.OwnWords.English[name];
}
