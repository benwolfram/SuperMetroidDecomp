using Engine.Tests;
using Engine.Tests.Core;
using Game.Menus;
using Game.Settings;

namespace Game.Tests;

/// <summary>The title at rest: a press to begin, SETTINGS and QUIT in its corner, and QUIT asking first.</summary>
public sealed class TitleRestChecks
{
    private static readonly TitleRest Offering = default;
    private static readonly TitleRest Asking = new(Asking: true);

    [Check]
    public void StartConfirmOrThePointerAnywhereBeginsAndNothingPressedStays()
    {
        Expect.Equal((Offering, TitleTake.SavedGames, TitleSound.Select), Offering.After(new TitlePress(Start: true), updateOffered: false));
        Expect.Equal((Offering, TitleTake.SavedGames, TitleSound.Select), Offering.After(new TitlePress(Taken: TitleSpot.Elsewhere), updateOffered: false));
        Expect.Equal((Offering, TitleTake.None, TitleSound.None), Offering.After(new TitlePress(), updateOffered: false));
        Expect.Equal((Offering, TitleTake.None, TitleSound.None), Offering.After(new TitlePress(Across: true), updateOffered: false));
    }

    [Check]
    public void TheSettingsButtonOpensTheSettingsAndWinsOverGoingBackOnTheKeyTheyShare()
    {
        Expect.Equal(TitleTake.Settings, Offering.After(new TitlePress(Settings: true), updateOffered: false).Take);
        Expect.Equal(TitleTake.Settings, Offering.After(new TitlePress(Settings: true, Back: true), updateOffered: false).Take);
        Expect.Equal(TitleTake.Settings, Offering.After(new TitlePress(Taken: TitleSpot.Settings), updateOffered: false).Take);
    }

    [Check]
    public void QuitOrGoingBackAsksFirstWithNoChosen()
    {
        foreach (TitlePress press in new[] { new TitlePress(Quit: true), new TitlePress(Back: true), new TitlePress(Taken: TitleSpot.Quit) })
            Expect.Equal((Asking, TitleTake.None, TitleSound.Select), Offering.After(press, updateOffered: false));
    }

    [Check]
    public void AStrayConfirmInTheBoxClosesItWithoutQuitting()
    {
        Expect.Equal((Offering, TitleTake.None, TitleSound.Select), Asking.After(new TitlePress(Start: true), updateOffered: false));
    }

    [Check]
    public void AcrossChoosesYesAndConfirmThenQuits()
    {
        (TitleRest yes, TitleTake take, TitleSound sound) = Asking.After(new TitlePress(Across: true), updateOffered: false);
        Expect.True(yes.YesChosen);
        Expect.Equal(TitleTake.None, take);
        Expect.Equal(TitleSound.Move, sound);
        Expect.Equal(TitleTake.Quit, yes.After(new TitlePress(Start: true), updateOffered: false).Take);
        Expect.False(yes.After(new TitlePress(Across: true), updateOffered: false).Next.YesChosen);
    }

    [Check]
    public void GoingBackOrQuitAgainClosesTheBoxEvenWithYesChosen()
    {
        var yes = new TitleRest(Asking: true, YesChosen: true);
        Expect.Equal(Offering, yes.After(new TitlePress(Back: true), updateOffered: false).Next);
        Expect.Equal(Offering, yes.After(new TitlePress(Quit: true), updateOffered: false).Next);
        Expect.Equal(TitleTake.None, yes.After(new TitlePress(Back: true), updateOffered: false).Take);
    }

    [Check]
    public void ThePointerMarksAndTakesTheBoxsChoicesAndElsewhereDoesNothing()
    {
        Expect.Equal(TitleTake.Quit, Asking.After(new TitlePress(Taken: TitleSpot.Yes), updateOffered: false).Take);
        Expect.Equal((Offering, TitleTake.None, TitleSound.Select), Asking.After(new TitlePress(Taken: TitleSpot.No), updateOffered: false));
        Expect.True(Asking.After(new TitlePress(Marked: TitleSpot.Yes), updateOffered: false).Next.YesChosen);
        Expect.Equal((Asking, TitleTake.None, TitleSound.None), Asking.After(new TitlePress(Marked: TitleSpot.No), updateOffered: false));
        Expect.Equal((Asking, TitleTake.None, TitleSound.None), Asking.After(new TitlePress(Taken: TitleSpot.Elsewhere), updateOffered: false));
    }

    [Check]
    public void UpdateIsTakenOnlyWhileANewerReleaseIsOffered()
    {
        Expect.Equal(TitleTake.Update, Offering.After(new TitlePress(Update: true), updateOffered: true).Take);
        Expect.Equal(TitleTake.Update, Offering.After(new TitlePress(Taken: TitleSpot.Update), updateOffered: true).Take);
        Expect.Equal(TitleTake.None, Offering.After(new TitlePress(Update: true), updateOffered: false).Take);
        Expect.Equal(TitleTake.None, Asking.After(new TitlePress(Update: true), updateOffered: true).Take);
    }

    [Check]
    public void TheSettingsButtonDoesNothingWhileTheBoxAsks()
    {
        Expect.Equal((Asking, TitleTake.None, TitleSound.None), Asking.After(new TitlePress(Settings: true), updateOffered: false));
    }

    [Check]
    public void TheCornerIsMarkedByTheGamesOwnGlyphsExceptByTouchAlone()
    {
        Expect.Equal(TitleMark.Glyph, TitleRest.MarkOf(controllerConnected: true, mobile: true));
        Expect.Equal(TitleMark.Glyph, TitleRest.MarkOf(controllerConnected: true, mobile: false));
        Expect.Equal(TitleMark.Glyph, TitleRest.MarkOf(controllerConnected: false, mobile: false));
        Expect.Equal(TitleMark.None, TitleRest.MarkOf(controllerConnected: false, mobile: true));
    }

    [Check]
    public void PressStartIsUnseenAtFirstThenFadesInThenBlinks()
    {
        Expect.Equal(0f, TitleRestLook.PromptAlpha(0));
        Expect.Equal(0f, TitleRestLook.PromptAlpha(TitleRestLook.PromptWait));
        float half = TitleRestLook.PromptAlpha(TitleRestLook.PromptWait + TitleRestLook.PromptFadeIn / 2);
        Expect.True(half > 0.4f && half < 0.6f);
        int blinking = TitleRestLook.PromptWait + TitleRestLook.PromptFadeIn;
        Expect.Equal(1f, TitleRestLook.PromptAlpha(blinking));
        Expect.Equal(1f, TitleRestLook.PromptAlpha(blinking + TitleRestLook.PromptShown - 1));
        Expect.Equal(0f, TitleRestLook.PromptAlpha(blinking + TitleRestLook.PromptShown));
        Expect.Equal(1f, TitleRestLook.PromptAlpha(blinking + TitleRestLook.PromptShown + TitleRestLook.PromptHidden));
    }

    [Check]
    public void TheCornerFadesInWithPressStartAndThenStaysWithoutBlinking()
    {
        int blinking = TitleRestLook.PromptWait + TitleRestLook.PromptFadeIn;
        foreach (int age in new[] { 0, TitleRestLook.PromptWait, TitleRestLook.PromptWait + TitleRestLook.PromptFadeIn / 2, blinking })
            Expect.Equal(TitleRestLook.PromptAlpha(age), TitleRestLook.CornerAlpha(age));
        Expect.Equal(0f, TitleRestLook.PromptAlpha(blinking + TitleRestLook.PromptShown));
        Expect.Equal(1f, TitleRestLook.CornerAlpha(blinking + TitleRestLook.PromptShown));
    }

    [Check]
    public void TheTitleIsRemadeByDefaultAndTheCartridgesWithRebirthIntroOffOrUnderTasSync()
    {
        using var game = new StandInGame();
        Expect.True(TitleMode.Remade(game.Session), "REBIRTH INTRO is on by default");
        PlayerSettings.RebirthIntro.Set(game.Session.Options.Settings, false);
        Expect.False(TitleMode.Remade(game.Session), "REBIRTH INTRO off gives the cartridge's title");
        PlayerSettings.RebirthIntro.Set(game.Session.Options.Settings, true);
        PlayerSettings.TasSync.Set(game.Session.Options.Settings, true);
        Expect.False(TitleMode.Remade(game.Session), "under TAS SYNC the title is the cartridge's");
    }
}
