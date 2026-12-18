using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.Ui;
using Game.Data;
using Game.Menus;
using Game.Randomizer;

namespace Game.Tests.Glitches;

/// <summary>
/// The pause screen's pages turn in a ring, map, equipment, options (#4438): R forward and L back, the cartridge's
/// own turns kept, so that only the presses the cartridge does nothing with reach the options.
/// </summary>
public sealed class PauseRingChecks
{
    /// <summary>The most updates any one step of the check may take before it is taken to have failed.</summary>
    private const int Most = 400;

    /// <summary>
    /// Paused on the map: L held opens the options; R from the options turns back to the pause screen; R held there
    /// turns to the equipment as the cartridge does, and on to the options; L from the options turns back to the pause
    /// screen; item select over it opens the options too.
    /// </summary>
    [Check]
    public void RAndLTurnThePauseScreensPagesInARingWithTheOptions()
    {
        GlitchRoom room = GlitchRoom.Open("pause_ring", 16, 16, (_, row) => row == 12);
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right);
        play.Step(GameAction.Pause);
        StepUntil(play, () => play.Session.Mode is PauseScreen { Doing: PauseScreen.Phase.InUse }, [], "the pause screen comes into use");
        // The options fade in as a page of the pause screen does, and take no input until they have.
        int fadeIn = ((PauseScreen)play.Session.Mode).PageFade.InUpdates;

        // L does nothing on the cartridge's map: held, it turns back round the ring to the options.
        StepUntil(play, () => play.Session.Mode is OptionsMenuMode, [Actions.MenuPageLeft], "L held on the map opens the options");
        play.Steps(fadeIn);

        // R from the options turns forward to the map, once they have faded out as a page does.
        play.Step(Actions.MenuPageRight);
        StepUntil(play, () => play.Session.Mode is PauseScreen, [], "R pressed in the options turns to the pause screen's map");

        // R held turns to the equipment, as on the cartridge, and on to the options, which R does nothing on there.
        int toOptions = StepUntil(play, () => play.Session.Mode is OptionsMenuMode, [Actions.MenuPageRight], "R held from the map turns through the equipment to the options");
        Expect.True(toOptions > 1, "the turn to the equipment came first");
        play.Steps(fadeIn);

        // L from the options turns back to the equipment.
        play.Step();
        play.Step(Actions.MenuPageLeft);
        StepUntil(play, () => play.Session.Mode is PauseScreen, [], "L pressed in the options turns to the pause screen's equipment");

        // Item select on the pause screen opens the tester's debug page alone, not the settings (#4553, #4572), and item
        // select there hands back to the pause screen.
        play.Step();
        StepUntil(play, () => play.Session.Mode is PauseScreen { Doing: PauseScreen.Phase.InUse }, [], "the pause screen is in use again");
        // Its page fades in from the turn, as it does turning from its own pages, and takes no input until it has.
        play.Steps(2 * fadeIn);
        play.Step(Actions.MenuOther);
        Expect.True(play.Session.Mode is OptionsMenuMode, "item select on the pause screen opens the debug page");
        play.Step();
        play.Step(Actions.MenuOther);
        StepUntil(play, () => play.Session.Mode is PauseScreen, [], "item select on the debug page hands back to the pause screen");
    }

    /// <summary>
    /// In a game with objectives the page that lists them lies between the options and the map (#5068): L from the map turns to
    /// it and on to the options, R from the options turns back to it and on to the map. It has a check beside the one done alone.
    /// </summary>
    [Check]
    public void AGameWithObjectivesHasTheirPageBetweenTheOptionsAndTheMap()
    {
        GlitchRoom room = GlitchRoom.Open("pause_objectives", 16, 16, (_, row) => row == 12);
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right);
        Objective[] objectives = [Objective.Kraid, Objective.Ridley];
        foreach (string fact in GameObjectives.FactsOf(objectives).Append(GameObjectives.FactOf(Objective.Ridley)))
            play.Session.Progress.Record(fact);
        play.Step(GameAction.Pause);
        StepUntil(play, () => play.Session.Mode is PauseScreen { Doing: PauseScreen.Phase.InUse }, [], "the pause screen comes into use");
        var pause = (PauseScreen)play.Session.Mode;
        int turn = pause.PageFade.InUpdates + pause.PageFade.OutUpdates;
        bool Listed() => pause.FindChild("Dash", owned: false) is not null;
        Expect.False(Listed(), "the pause opens on the map");

        StepUntil(play, Listed, [Actions.MenuPageLeft], "L held on the map turns to the objectives");
        Expect.Equal(1, pause.FindChildren("Dash*", owned: false).Count, "the objectives not done have a dash");
        play.Steps(turn);
        StepUntil(play, () => play.Session.Mode is OptionsMenuMode, [Actions.MenuPageLeft], "L held on the objectives turns to the options");
        play.Steps(turn);
        play.Step(Actions.MenuPageRight);
        StepUntil(play, () => play.Session.Mode is PauseScreen, [], "R pressed in the options turns back to the pause screen");
        Expect.True(Listed(), "which shows the objectives");
        play.Steps(turn);
        StepUntil(play, () => !Listed(), [Actions.MenuPageRight], "R held on the objectives turns to the map");
    }

    /// <summary>Cancel does not leave the pause screen's CONFIG page: while paused it leaves no menu (#4752).</summary>
    [Check]
    public void CancelDoesNotLeaveTheConfigPage()
    {
        GlitchRoom room = GlitchRoom.Open("pause_ring", 16, 16, (_, row) => row == 12);
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right);
        play.Step(GameAction.Pause);
        StepUntil(play, () => play.Session.Mode is PauseScreen { Doing: PauseScreen.Phase.InUse }, [], "the pause screen comes into use");
        PageFade fade = ((PauseScreen)play.Session.Mode).PageFade;
        StepUntil(play, () => play.Session.Mode is OptionsMenuMode, [Actions.MenuPageLeft], "L held on the map opens the options");
        play.Steps(fade.InUpdates);

        play.Step(GameAction.Cancel);
        play.Steps(fade.OutUpdates + fade.InUpdates + 2);
        Expect.True(play.Session.Mode is OptionsMenuMode, $"cancel left the CONFIG page for {play.Session.Mode.GetType().Name}");
    }

    /// <summary>
    /// Item select does not leave the pause screen's CONFIG page either, alone or on the confirm button it may be mapped
    /// to: it turned back to the map, so that confirming a row there left it (only Start, L and R leave a page of the ring).
    /// </summary>
    [Check]
    public void ItemSelectDoesNotLeaveTheConfigPage()
    {
        GlitchRoom room = GlitchRoom.Open("pause_ring", 16, 16, (_, row) => row == 12);
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right);
        play.Step(GameAction.Pause);
        StepUntil(play, () => play.Session.Mode is PauseScreen { Doing: PauseScreen.Phase.InUse }, [], "the pause screen comes into use");
        PageFade fade = ((PauseScreen)play.Session.Mode).PageFade;
        StepUntil(play, () => play.Session.Mode is OptionsMenuMode, [Actions.MenuPageLeft], "L held on the map opens the options");
        play.Steps(fade.InUpdates);

        play.Step(Actions.MenuOther);
        play.Steps(fade.OutUpdates + fade.InUpdates + 2);
        Expect.True(play.Session.Mode is OptionsMenuMode, $"item select left the CONFIG page for {play.Session.Mode.GetType().Name}");

        // MAPPING confirmed on the button item select is mapped to opens its page, as the player reported it did not.
        var options = (OptionsMenuMode)play.Session.Mode;
        play.Step(GameAction.MenuRight);
        play.Step();
        play.PointAt(Shown(play, options, "menu_mapping"), press: false);
        play.Step(GameAction.Confirm, Actions.MenuOther);
        play.Steps(fade.OutUpdates + fade.InUpdates + 2);
        Expect.True(play.Session.Mode is OptionsMenuMode, $"confirm on item select's button left the CONFIG page for {play.Session.Mode.GetType().Name}");
        Expect.True(Shows(play, options, "menu_reset_to_default"), "confirm on item select's button opened MAPPING");
    }

    /// <summary>
    /// On the pause screen's own pages, item select mapped to the confirm button is confirm: it opens no debug page,
    /// where item select alone does.
    /// </summary>
    [Check]
    public void ItemSelectOnTheConfirmButtonDoesNotOpenTheDebugPage()
    {
        GlitchRoom room = GlitchRoom.Open("pause_ring", 16, 16, (_, row) => row == 12);
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right);
        play.Step(GameAction.Pause);
        StepUntil(play, () => play.Session.Mode is PauseScreen { Doing: PauseScreen.Phase.InUse }, [], "the pause screen comes into use");
        play.Steps(((PauseScreen)play.Session.Mode).PageFade.InUpdates);

        play.Step(GameAction.Confirm, Actions.MenuOther);
        Expect.True(play.Session.Mode is PauseScreen, $"confirm on item select's button opened {play.Session.Mode.GetType().Name}");
        play.Step();
        play.Step(Actions.MenuOther);
        Expect.True(play.Session.Mode is OptionsMenuMode, "item select alone opens the debug page");
    }

    /// <summary>
    /// On the pause screen, going back from a page two deep, ADVANCED within GAMEPAD within CONTROLS as TOUCH MAPPING is
    /// within TOUCH on Android, comes back to the page that opened it, on its row; it crashed the game, looking for that
    /// row on the CONFIG page (#4863). GAMEPAD is a group of the CONTROLS tab, which ADVANCED goes back to.
    /// </summary>
    [Check]
    public void BackFromAPageTwoDeepComesBackToThePageThatOpenedIt()
    {
        GlitchRoom room = GlitchRoom.Open("pause_ring", 16, 16, (_, row) => row == 12);
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right);
        play.Step(GameAction.Pause);
        StepUntil(play, () => play.Session.Mode is PauseScreen { Doing: PauseScreen.Phase.InUse }, [], "the pause screen comes into use");
        int fadeIn = ((PauseScreen)play.Session.Mode).PageFade.InUpdates;
        StepUntil(play, () => play.Session.Mode is OptionsMenuMode, [Actions.MenuPageLeft], "L held on the map opens the options");
        play.Steps(fadeIn);
        var options = (OptionsMenuMode)play.Session.Mode;

        play.Step(GameAction.MenuRight);
        play.Step();
        for (int row = 0; !Shows(play, options, "menu_advanced") || !Banded(play, options, "menu_advanced"); row++)
        {
            Expect.True(row < 30, "the cursor comes to ADVANCED");
            play.Step(GameAction.MenuDown);
            play.Step();
        }

        play.Step(GameAction.Confirm);
        play.Step();
        Expect.True(Shows(play, options, "menu_continue"), "ADVANCED is open");
        play.Step(GameAction.Cancel);
        play.Step();
        Expect.True(play.Session.Mode is OptionsMenuMode, $"back left the options for {play.Session.Mode.GetType().Name}");
        Expect.True(Shows(play, options, "menu_advanced") && !Shows(play, options, "menu_continue"), "back came to GAMEPAD, which opened ADVANCED");
    }

    /// <summary>
    /// The CONFIGURATION page opens on its row of tabs: right turns to the next tab, down goes to its settings, where right
    /// changes the setting rather than the tab, and cancel goes back up to the row, from which right turns on again.
    /// </summary>
    [Check]
    public void TheRowOfTabsTurnsTabsAndGoesDownToTheSettings()
    {
        GlitchRoom room = GlitchRoom.Open("pause_ring", 16, 16, (_, row) => row == 12);
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right);
        play.Step(GameAction.Pause);
        StepUntil(play, () => play.Session.Mode is PauseScreen { Doing: PauseScreen.Phase.InUse }, [], "the pause screen comes into use");
        int fadeIn = ((PauseScreen)play.Session.Mode).PageFade.InUpdates;
        StepUntil(play, () => play.Session.Mode is OptionsMenuMode, [Actions.MenuPageLeft], "L held on the map opens the options");
        play.Steps(fadeIn);
        var options = (OptionsMenuMode)play.Session.Mode;
        Expect.True(Shows(play, options, "menu_lighting"), "the page opens on GRAPHICS");

        play.Step(GameAction.MenuRight);
        play.Step();
        Expect.True(Shows(play, options, "menu_haptics"), "right on the row of tabs turns to CONTROLS");

        // Down to STYLE, then on to HAPTICS, which right switches, the tab staying.
        for (int row = 0; row < 4; row++)
        {
            play.Step(GameAction.MenuDown);
            play.Step();
        }

        bool haptics = Game.Settings.PlayerSettings.Haptics.In(play.Session.Settings);
        play.Step(GameAction.MenuRight);
        play.Step();
        Expect.True(Game.Settings.PlayerSettings.Haptics.In(play.Session.Settings) != haptics, "right on HAPTICS switches it");
        Expect.True(Shows(play, options, "menu_haptics"), "right on a setting stays on CONTROLS");

        play.Step(GameAction.Cancel);
        play.Step();
        Expect.True(play.Session.Mode is OptionsMenuMode, $"cancel left the options for {play.Session.Mode.GetType().Name}");
        play.Step(GameAction.MenuRight);
        play.Step();
        Expect.True(Shows(play, options, "menu_moonwalk"), "cancel went back up to the row of tabs, and right turned to GAMEPLAY");
    }

    /// <summary>On the TEXT tab, right on LANGUAGE steps to the next language, the tab staying open, and left steps back.</summary>
    [Check]
    public void LeftAndRightOnLanguageStepThroughTheLanguages()
    {
        GlitchRoom room = GlitchRoom.Open("pause_ring", 16, 16, (_, row) => row == 12);
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right);
        play.Step(GameAction.Pause);
        StepUntil(play, () => play.Session.Mode is PauseScreen { Doing: PauseScreen.Phase.InUse }, [], "the pause screen comes into use");
        int fadeIn = ((PauseScreen)play.Session.Mode).PageFade.InUpdates;
        StepUntil(play, () => play.Session.Mode is OptionsMenuMode, [Actions.MenuPageLeft], "L held on the map opens the options");
        play.Steps(fadeIn);
        var options = (OptionsMenuMode)play.Session.Mode;

        // GRAPHICS, CONTROLS, GAMEPLAY, AUDIO, TEXT; then down to LANGUAGE.
        foreach (GameAction press in (GameAction[])[GameAction.MenuRight, GameAction.MenuRight, GameAction.MenuRight, GameAction.MenuRight, GameAction.MenuDown])
        {
            play.Step(press);
            play.Step();
        }

        string before = Game.Settings.PlayerSettings.Language.In(play.Session.Settings);
        play.Step(GameAction.MenuRight);
        play.Step();
        string after = Game.Settings.PlayerSettings.Language.In(play.Session.Settings);
        Expect.True(after != before, $"right on LANGUAGE left the language {before}");
        Expect.True(play.Session.Mode is OptionsMenuMode, $"right on LANGUAGE left the options for {play.Session.Mode.GetType().Name}");
        Expect.True(Shows(play, options, "menu_item_descriptions"), "right on LANGUAGE stays on the TEXT tab");

        play.Step(GameAction.MenuLeft);
        play.Step();
        Expect.Equal(before, Game.Settings.PlayerSettings.Language.In(play.Session.Settings));
    }

    /// <summary>
    /// Down from the row of tabs bands the tab's first row, though the tab was left from a row further down: the band is
    /// where the cursor is, and right steps the row banded.
    /// </summary>
    [Check]
    public void DownFromTheTabsBandsTheFirstRowWhereverTheTabWasLeft()
    {
        GlitchRoom room = GlitchRoom.Open("pause_ring", 16, 16, (_, row) => row == 12);
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right);
        OptionsMenuMode options = OpenOptions(play);

        // CONTROLS, down to HAPTICS, its fourth row; back to the tabs; and down again.
        foreach (GameAction press in (GameAction[])[GameAction.MenuRight, GameAction.MenuDown, GameAction.MenuDown, GameAction.MenuDown, GameAction.MenuDown, GameAction.Cancel, GameAction.MenuDown])
        {
            play.Step(press);
            play.Step();
        }

        Expect.True(Banded(play, options, "menu_style"), "down from the tabs bands STYLE, the first row");
        Expect.False(Banded(play, options, "menu_haptics"), "HAPTICS, where the tab was left, is no longer banded");
    }

    /// <summary>
    /// Over the pause screen, where the rows of GRAPHICS are more than the list shows, the list ends under the last row it
    /// shows whole: no row's words are cut through by its foot, as 3D EFFECTS was.
    /// </summary>
    [Check]
    public void NoRowIsCutByTheFootOfTheList()
    {
        GlitchRoom room = GlitchRoom.Open("pause_ring", 16, 16, (_, row) => row == 12);
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right);
        OptionsMenuMode options = OpenOptions(play);
        var rows = (Godot.Control)options.FindChild("Rows", true, false);
        Godot.Rect2 shown = rows.GetGlobalRect();
        foreach (Godot.Label label in rows.FindChildren("*", "Label", true, false).OfType<Godot.Label>().Where(label => label.IsVisibleInTree()))
        {
            Godot.Rect2 words = label.GetGlobalRect();
            Expect.False(words.Position.Y < shown.End.Y && words.End.Y > shown.End.Y,
                $"{label.Text} stands from {words.Position.Y} to {words.End.Y}, through the list's foot at {shown.End.Y}");
        }
    }

    /// <summary>A row that only reports, the Filter page's NONE, pressed, does nothing: not even to the row the cursor is on, SEARCH, which a press asks words for.</summary>
    [Check]
    public void PressingARowThatOnlyReportsChangesNothing()
    {
        GlitchRoom room = GlitchRoom.Open("pause_ring", 16, 16, (_, row) => row == 12);
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right);
        OptionsMenuMode options = OpenOptions(play);
        // FILTER is in GRAPHICS' DISPLAY group, under the rows the list shows: the cursor goes down to it.
        for (int press = 0; press < 20 && !Banded(play, options, "menu_filter"); press++)
        {
            play.Step(GameAction.MenuDown);
            play.Step();
        }

        Expect.True(Banded(play, options, "menu_filter"), "down on GRAPHICS comes to FILTER");
        play.Step(GameAction.Confirm);
        play.Step();
        Expect.True(Banded(play, options, "menu_search"), "the cursor is on SEARCH");
        play.PointAt(Shown(play, options, "menu_none"), press: true);
        play.Steps(60);
        Expect.Equal(0, options.FindChildren("*", "LineEdit", true, false).Count, "pressing NONE asked for a search");
        Expect.True(Shows(play, options, "menu_search"), "the Filter page stays");
    }

    /// <summary>
    /// R held on the map turns to the equipment: at the cartridge's pace the bar keeps the map's button lit while the map
    /// darkens, and lights the equipment's as the equipment is put in place under the black; otherwise it keeps it until the
    /// map slides away, nothing darkening. So the bar changes with the page.
    /// </summary>
    [Check]
    public void TheBarChangesWithThePageNotBeforeIt()
    {
        GlitchRoom room = GlitchRoom.Open("pause_ring", 16, 16, (_, row) => row == 12);
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right, tasSync: true);
        play.Step(GameAction.Pause);
        StepUntil(play, () => play.Session.Mode is PauseScreen { Doing: PauseScreen.Phase.InUse }, [], "the pause screen comes into use");
        var pause = (PauseScreen)play.Session.Mode;
        Godot.Node bar = BarShown(pause);

        StepUntil(play, () => pause.Covering > 0, [Actions.MenuPageRight], "R held begins to turn the page");
        Expect.True(ReferenceEquals(bar, BarShown(pause)), "the bar changed as the map began to darken");
        StepUntil(play, () => pause.Covering >= 1, [], "the map darkens to black");
        Expect.True(ReferenceEquals(bar, BarShown(pause)), "the bar changed before the map was black");
        StepUntil(play, () => !ReferenceEquals(bar, BarShown(pause)), [], "the bar changes once the page is black");
        Expect.True(pause.Covering >= 1, $"the bar changed with the page {pause.Covering:0.00} covered, not black");

        using var sliding = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right, tasSync: false);
        sliding.Step(GameAction.Pause);
        StepUntil(sliding, () => sliding.Session.Mode is PauseScreen { Doing: PauseScreen.Phase.InUse }, [], "the pause screen comes into use");
        pause = (PauseScreen)sliding.Session.Mode;
        bar = BarShown(pause);
        StepUntil(sliding, () => Pressed(pause).Count > 0, [Actions.MenuPageRight], "R held begins to turn the page");
        Expect.True(ReferenceEquals(bar, BarShown(pause)), "the bar changed before the map slid away");
        Expect.False(pause.Slides, "the map slides before the button pressed has been shown");
        sliding.Step();
        Expect.True(pause.Slides && !ReferenceEquals(bar, BarShown(pause)), "the map slides away, and the bar has changed with it");
        Expect.Equal(0f, pause.Covering);
    }

    /// <summary>With REDUCED MOTION on, nothing slides: the map darkens to black, and the equipment is put in place under it.</summary>
    [Check]
    public void WithMotionReducedAPageFadesInPlaceOfSliding()
    {
        GlitchRoom room = GlitchRoom.Open("pause_ring", 16, 16, (_, row) => row == 12);
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right, tasSync: false);
        Game.Settings.PlayerSettings.ReducedMotion.Set(play.Session.Options.Settings, true);
        play.Step(GameAction.Pause);
        StepUntil(play, () => play.Session.Mode is PauseScreen { Doing: PauseScreen.Phase.InUse }, [], "the pause screen comes into use");
        var pause = (PauseScreen)play.Session.Mode;
        Godot.Node bar = BarShown(pause);
        StepUntil(play, () => pause.Covering > 0, [Actions.MenuPageRight], "R held begins to turn the page");
        StepUntil(play, () => !ReferenceEquals(bar, BarShown(pause)), [], "the equipment is put in place");
        Expect.Equal(1f, pause.Covering);
        Expect.False(pause.Slides, "the map slides");
    }

    /// <summary>
    /// R pressed shows its shoulder button on the bar sunk and lit orange, and L its own, as the page begins to turn.
    /// </summary>
    [Check]
    public void TheShoulderButtonPressedShowsSunkAndLit()
    {
        foreach ((GameAction button, string side) in new[] { (Actions.MenuPageRight, "R"), (Actions.MenuPageLeft, "L") })
        {
            GlitchRoom room = GlitchRoom.Open("pause_ring", 16, 16, (_, row) => row == 12);
            using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right);
            play.Step(GameAction.Pause);
            StepUntil(play, () => play.Session.Mode is PauseScreen { Doing: PauseScreen.Phase.InUse }, [], "the pause screen comes into use");
            var pause = (PauseScreen)play.Session.Mode;
            Expect.True(Pressed(pause).Count == 0, $"a shoulder button showed pressed before {side} was");
            StepUntil(play, () => Pressed(pause).Count > 0, [button], $"{side} held shows its button pressed");
            Godot.Sprite2D shown = Pressed(pause).Single();
            Godot.Image picture = shown.Texture.GetImage();
            bool lit = Enumerable.Range(0, picture.GetHeight()).Any(y => Enumerable.Range(0, picture.GetWidth())
                .Any(x => picture.GetPixel(x, y) is var colour && colour.R8 == 255 && colour.G8 == 181 && colour.B8 == 0));
            Expect.True(lit, $"{side}'s button pressed shows no orange");
            float middle = shown.GlobalPosition.X + picture.GetWidth() / 2f;
            Expect.True(side == "R" ? middle > 128 : middle < 128, $"{side}'s button pressed shows at {middle}, on the other side");
        }
    }

    /// <summary>The shoulder buttons the pause screen's bar shows pressed.</summary>
    private static List<Godot.Sprite2D> Pressed(PauseScreen pause) =>
        [.. pause.FindChildren("Pressed", "Sprite2D", recursive: true, owned: false).OfType<Godot.Sprite2D>()
            .Where(sprite => sprite.IsVisibleInTree() && !sprite.IsQueuedForDeletion())];

    /// <summary>
    /// Pausing takes half the cartridge's time, and less, where play is not held to the cartridge's; held to it, as under
    /// TAS SYNC, it takes the cartridge's.
    /// </summary>
    [Check]
    public void PausingIsQuickButAtTheCartridgesPaceUnderTasSync()
    {
        int quick = UpdatesToPause(tasSync: false), cartridge = UpdatesToPause(tasSync: true);
        Expect.True(quick * 2 <= cartridge, $"pausing took {quick} updates, against the cartridge's {cartridge}");
    }

    /// <summary>How many updates the pause screen takes from the pause pressed to its coming into use.</summary>
    private static int UpdatesToPause(bool tasSync)
    {
        GlitchRoom room = GlitchRoom.Open("pause_ring", 16, 16, (_, row) => row == 12);
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right, tasSync: tasSync);
        play.Step(GameAction.Pause);
        return StepUntil(play, () => play.Session.Mode is PauseScreen { Doing: PauseScreen.Phase.InUse }, [], "the pause screen comes into use");
    }

    /// <summary>The first thing the pause screen's frame shows, which is drawn again as the bar's buttons change.</summary>
    private static Godot.Node BarShown(PauseScreen pause) =>
        (pause.FindChild("Frame", recursive: true, owned: false) ?? throw new CheckFailedException("The pause screen shows no frame."))
            .GetChildren().FirstOrDefault(part => !part.IsQueuedForDeletion()) ?? throw new CheckFailedException("The pause screen's frame shows nothing.");

    /// <summary>Pauses, and opens the options from the map with L held, its fade in played; gives them.</summary>
    private static OptionsMenuMode OpenOptions(GlitchPlay play)
    {
        play.Step(GameAction.Pause);
        StepUntil(play, () => play.Session.Mode is PauseScreen { Doing: PauseScreen.Phase.InUse }, [], "the pause screen comes into use");
        int fadeIn = ((PauseScreen)play.Session.Mode).PageFade.InUpdates;
        StepUntil(play, () => play.Session.Mode is OptionsMenuMode, [Actions.MenuPageLeft], "L held on the map opens the options");
        play.Steps(fadeIn);
        return (OptionsMenuMode)play.Session.Mode;
    }

    /// <summary>Whether the row of <paramref name="options"/> named <paramref name="words"/> has the band behind it that marks the row chosen.</summary>
    private static bool Banded(GlitchPlay play, OptionsMenuMode options, string words) =>
        Shown(play, options, words).GetParent().GetChildren().Any(part => part.Name == "Band" && !part.IsQueuedForDeletion());

    /// <summary>
    /// On the pause screen's Mapping page, a new button for the row that turns the pages turns none while it is held yet
    /// from being given, which it did as it came to give R (#5048); let go and pressed again, it turns the page.
    /// </summary>
    [Check]
    public void GivingTheTurningRowAButtonTurnsNoPage()
    {
        GlitchRoom room = GlitchRoom.Open("pause_ring", 16, 16, (_, row) => row == 12);
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(128, 171), Facing.Right);
        play.Step(GameAction.Pause);
        StepUntil(play, () => play.Session.Mode is PauseScreen { Doing: PauseScreen.Phase.InUse }, [], "the pause screen comes into use");
        PageFade fade = ((PauseScreen)play.Session.Mode).PageFade;
        StepUntil(play, () => play.Session.Mode is OptionsMenuMode, [Actions.MenuPageLeft], "L held on the map opens the options");
        play.Steps(fade.InUpdates);
        var options = (OptionsMenuMode)play.Session.Mode;

        // MAPPING is on the CONTROLS tab, the next from GRAPHICS, which the page opens on.
        play.Step(GameAction.MenuRight);
        play.Step();
        play.PointAt(Shown(play, options, "menu_mapping"), press: true);
        play.Step();
        play.PointAt(Shown(play, options, "mapping_angle_up"), press: true);
        play.Step();

        // The button goes down and is bound, and from the next update on it gives the row's action, held yet.
        play.Session.Step(new GameInput([], [], ["pad:5"]));
        Expect.Equal("pad:5", play.Session.Options.ButtonsOf(Actions.AngleUp.Name).Single(), "the row has the button");
        for (int update = 0; update < fade.OutUpdates + fade.InUpdates + 2; update++)
            play.Step(Actions.MenuPageRight);
        Expect.True(play.Session.Mode is OptionsMenuMode, $"the button given turned the page to {play.Session.Mode.GetType().Name}");
        Expect.True(Shows(play, options, "menu_reset_to_default"), "the Mapping page is shown yet");

        play.Step();
        play.Step(Actions.MenuPageRight);
        StepUntil(play, () => play.Session.Mode is PauseScreen, [], "the button let go and pressed again turns the page");
    }

    /// <summary>The label <paramref name="options"/> shows with the words named <paramref name="words"/>, a page's opener with its mark after them.</summary>
    private static Godot.Label Shown(GlitchPlay play, OptionsMenuMode options, string words) =>
        options.FindChildren("*", "Label", true, false).OfType<Godot.Label>().FirstOrDefault(label => IsOf(play, label, words))
        ?? throw new CheckFailedException($"The options show no {play.Session.Text.Get(words)}.");

    /// <summary>Whether <paramref name="options"/> shows the words named <paramref name="words"/>.</summary>
    private static bool Shows(GlitchPlay play, OptionsMenuMode options, string words) =>
        options.FindChildren("*", "Label", true, false).OfType<Godot.Label>().Any(label => IsOf(play, label, words));

    /// <summary>
    /// Whether <paramref name="label"/> is shown with the words named <paramref name="words"/>, an opener's mark after them
    /// or not: one of a page laid out before, let go of but not yet freed, as no frame passes between a check's updates, is not.
    /// </summary>
    private static bool IsOf(GlitchPlay play, Godot.Label label, string words)
    {
        for (Godot.Node? node = label; node is not null; node = node.GetParent())
        {
            if (node.IsQueuedForDeletion())
                return false;
        }

        return label.IsVisibleInTree() && label.Text.TrimEnd(' ', '>') == play.Session.Text.Get(words);
    }

    /// <summary>Plays updates with <paramref name="held"/> held until <paramref name="done"/>; returns how many it took.</summary>
    private static int StepUntil(GlitchPlay play, Func<bool> done, GameAction[] held, string what)
    {
        for (int update = 1; update <= Most; update++)
        {
            play.Step(held);
            if (done())
                return update;
        }

        throw new CheckFailedException($"Not seen within {Most} updates: {what}.");
    }
}
