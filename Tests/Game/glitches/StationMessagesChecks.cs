using Engine.Configuration;
using Engine.Actors;
using Engine.Content;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.Ui;
using Game.Data;
using Game.Menus;
using Game.Settings;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// The stations with the VISOR HUD: their notices are on the visor's orange band and, while play is not held to the
/// cartridge's, the bar of a station's work at the top of the visor tells that it is done in place of its message
/// (<see cref="StationMessages"/>, <see cref="StationBar"/>). While play is held to it every style takes the same updates.
/// </summary>
public sealed class StationMessagesChecks
{
    private static readonly HudStyle[] Styles = [HudStyle.Classic, HudStyle.Floating, HudStyle.Visor];

    /// <summary>The notices a station or the gunship shows, and whether each asks.</summary>
    private static readonly (string Message, bool Asks)[] Notices =
    [
        ("save_confirmation", true), ("gunship_save_confirmation", true), ("save_completed", false),
        ("energy_recharge_completed", false), ("missile_recharge_completed", false), ("map_data_access_completed", false),
    ];

    /// <summary>A play on a floor, with the HUD style <paramref name="style"/>.</summary>
    private static GlitchPlay Standing(HudStyle style)
    {
        var play = new GlitchPlay(GlitchRoom.Open("station_floor", 32, 16, (_, row) => row >= 14), PixelPosition.FromWhole(256, 176), Facing.Right, tasSync: false);
        play.Session.Configuration.Update<DisplaySettings>(group => group with { HudStyle = style });
        play.Step();
        return play;
    }

    /// <summary>
    /// With MODERN BANNERS, on by default, every station's notice is on the band whatever the HUD, curved with the visor's
    /// glass with the VISOR HUD alone, a question with both its answers, the one chosen lit in place; without it each is
    /// the cartridge's box (#5306).
    /// </summary>
    [Check]
    public void AStationsNoticeIsOnTheBandWithModernBannersWhateverTheHud()
    {
        using GlitchPlay play = Standing(HudStyle.Classic);
        GameSession session = play.Session;
        MessageBoxStyle look = MessageBoxStyle.Read(session.Content, session.Definition.MessageBoxFile);
        Expect.True(session.Configuration.Get<DisplaySettings>().ModernBanners, "MODERN BANNERS is on by default");
        foreach (bool banners in new[] { true, false })
        {
            foreach (HudStyle style in Styles)
            {
                session.Configuration.Update<DisplaySettings>(group => group with { HudStyle = style, ModernBanners = banners });
                foreach ((string message, bool asks) in Notices)
                {
                    ShownMessage? shown = session.Definition.ShowsMessage(session, message, asks, look);
                    Expect.Equal(banners, shown is VisorBand, $"with MODERN BANNERS {(banners ? "on" : "off")} and the {style} HUD \"{message}\" is on the band");
                    if (shown is VisorBand band)
                        Expect.Equal(style == HudStyle.Visor, band.Curve > 0, $"with the {style} HUD \"{message}\"'s band is curved with the visor's glass");
                    if (shown is not null)
                        Expect.Equal(asks, shown.AnswerArea(true) is not null, $"\"{message}\" has answers where it asks");
                    shown?.Free();
                }
            }
        }

        session.Configuration.Update<DisplaySettings>(group => group with { HudStyle = HudStyle.Classic, ModernBanners = true });

        ShownMessage question = session.Definition.ShowsMessage(session, "save_confirmation", asks: true, look)!;
        try
        {
            var (yes, no) = (question.FindChild("Yes", true, false) as BandWord, question.FindChild("No", true, false) as BandWord);
            if (yes is null || no is null)
                throw new CheckFailedException("The question's band writes no answers.");
            Expect.True(yes.Ink == Colors.White && no.Ink != Colors.White, "YES is chosen at first");
            question.Choose(false);
            Expect.True(no.Ink == Colors.White && yes.Ink != Colors.White, "NO is chosen in place");
        }
        finally
        {
            question.Free();
        }
    }

    /// <summary>
    /// The save settings ease the game's saves each as it says, by default only NO SAVE PAUSE; a no is always asked again
    /// once Samus steps out and back in; and none of it holds while play is held to the cartridge's.
    /// </summary>
    [Check]
    public void EachSaveSettingEasesSavesAsItSaysAndNoneInHeldPlay()
    {
        using GlitchPlay play = Standing(HudStyle.Classic);
        GameSession session = play.Session;
        Engine.World.Objects.SaveEase always = Engine.World.Objects.SaveEase.AsksAgain;
        Expect.Equal(Engine.World.Objects.SaveEase.NoPause | always, session.Definition.SaveEaseOf(session), "by default");
        (string Name, Func<PlaySettings, bool, PlaySettings> Set, Engine.World.Objects.SaveEase Ease)[] each =
        [
            ("FAST SAVES", static (play, on) => play with { FastSaves = on }, Engine.World.Objects.SaveEase.Fast),
            ("NO SAVE PROMPT", static (play, on) => play with { NoSavePrompt = on }, Engine.World.Objects.SaveEase.NoPrompt),
            ("NO SAVE PAUSE", static (play, on) => play with { NoSavePause = on }, Engine.World.Objects.SaveEase.NoPause),
        ];
        foreach ((string name, _, Engine.World.Objects.SaveEase ease) in each)
        {
            foreach ((string other, Func<PlaySettings, bool, PlaySettings> set, _) in each)
                session.Configuration.Update<PlaySettings>(play => set(play, other == name));
            Expect.Equal(ease | always, session.Definition.SaveEaseOf(session), $"{name} alone");
            session.Configuration.Update<PlaySettings>(group => group with { TasSync = true });
            Expect.Equal(Engine.World.Objects.SaveEase.None, session.Definition.SaveEaseOf(session), $"{name} under TAS SYNC");
            session.Configuration.Update<PlaySettings>(group => group with { TasSync = false });
        }
    }

    /// <summary>The done messages of the stations whose work the bar tells of.</summary>
    private static readonly string[] Told = ["save_completed", "energy_recharge_completed", "missile_recharge_completed", "map_data_access_completed"];

    /// <summary>The bar tells that work is done with the VISOR HUD alone, and never while play is held to the cartridge's.</summary>
    [Check]
    public void TheBarReplacesTheDoneMessageWithTheVisorHudAloneAndNeverInHeldPlay()
    {
        using GlitchPlay play = Standing(HudStyle.Classic);
        GameSession session = play.Session;
        foreach (bool held in new[] { false, true })
        {
            session.Configuration.Update<PlaySettings>(group => group with { TasSync = held });
            foreach (HudStyle style in Styles)
            {
                session.Configuration.Update<DisplaySettings>(group => group with { HudStyle = style });
                foreach (string done in Told)
                    Expect.Equal(held || style != HudStyle.Visor, session.Definition.ShowsDoneMessage(session, done), $"with the {style} HUD, TAS SYNC {held}, \"{done}\" shows as its message");
                Expect.True(session.Definition.ShowsDoneMessage(session, "bombs"), "another message shows as it is");
            }
        }
    }

    /// <summary>In every language the bar's words, at work and done, fit across it, English in the HUD's large letters; and its percentage at 100 ends within it.</summary>
    [Check]
    public void EveryLanguagesWordsFitTheBar()
    {
        using GlitchPlay play = Standing(HudStyle.Visor);
        ContentLibrary content = play.Session.Content;
        HudStationData data = Hud.StylesOf(content).Station;
        StationBarLook look = StationBarLook.Read(content, data);
        Expect.True(StationBar.FiguresEnd(data.Bar, look.Figures) <= data.Bar.Half, "100% ends within the bar");
        foreach (string language in new[] { "english", "spanish", "brazilian_portuguese", "french", "italian" })
        {
            GameText text = GameText.Read(content, $"{play.Session.Definition.LanguagesFolder}/{language}.json");
            foreach (HudStationWordsData words in data.Works.Values)
            {
                (string working, string finished) = (text.Get(words.Working), text.Get(words.Finished));
                PixelFont letters = look.LettersFor(working, finished);
                foreach (string said in new[] { working, finished })
                {
                    Expect.True(said.All(letters.Has), $"{language} \"{said}\" is written in the bar's letters");
                    Expect.True(letters.WidthOf(said) <= 2 * data.Bar.Half, $"{language} \"{said}\" is {letters.WidthOf(said)} pixels wide, in {2 * data.Bar.Half}");
                    if (language == "english")
                        Expect.True(look.Large.WidthOf(said) <= 2 * data.Bar.Half, $"English \"{said}\" is in the large letters");
                }
            }
        }
    }

    /// <summary>The bar fills as the work goes on, flashes and tells that it is done, holds, powers off and is gone; where it does not tell, it powers off as the work ends.</summary>
    [Check]
    public void TheBarFillsTellsAndPowersOff()
    {
        HudStationBarData bar = Bar();
        var clock = new StationBarClock(bar);
        for (int update = 0; update < 60; update++)
            clock = clock.Step(update / 60f, tells: true, moves: true);
        Expect.True(clock.Percent is > 80 and < 100 && !clock.Ending, $"nearly done it shows {clock.Percent}%");
        clock = clock.Step(1, tells: true, moves: true);
        Expect.True(clock.Flashing && clock.Percent == 100, "it flashes as the work is done");
        for (int update = 0; update < bar.Flash; update++)
            clock = clock.Step(null, tells: true, moves: true);
        Expect.True(clock.Finished && !clock.Gone, "it says the work is done after its flash");
        for (int update = 0; update < bar.Hold + bar.Off; update++)
            clock = clock.Step(null, tells: true, moves: true);
        Expect.True(clock.Gone, "it is gone once it has held and powered off");

        var untold = new StationBarClock(bar).Step(0.9f, tells: false, moves: true);
        Expect.False(untold.Ending, "it shows the work while it goes on");
        untold = untold.Step(1, tells: false, moves: true);
        Expect.True(untold.Ending && !untold.Finished, "where the message tells, the bar powers off as the work is done, telling nothing itself");
    }

    /// <summary>For a player who asked for less motion the bar has all its cells from its first update, and is gone as it ends (#5152).</summary>
    [Check]
    public void WithReducedMotionTheBarIsWholeAtOnceAndGoneAsItEnds()
    {
        HudStationBarData bar = Bar();
        StationBarClock still = new StationBarClock(bar).Step(0.1f, tells: true, moves: false), moving = new StationBarClock(bar).Step(0.1f, tells: true, moves: true);
        Expect.Equal(bar.Cells, still.CellsShown, "every cell shows on its first update");
        Expect.Equal(0, moving.CellsShown, "where it moves, its cells come on after it powers on");
        for (int update = 0; update <= bar.Flash + bar.Hold; update++)
            (still, moving) = (still.Step(update == 0 ? 1 : null, tells: true, moves: false), moving.Step(update == 0 ? 1 : null, tells: true, moves: true));
        Expect.True(still.Ending && still.Gone, "it is gone as it ends");
        Expect.True(moving.Ending && !moving.Gone, "where it moves, it powers off first");
    }

    /// <summary>
    /// A station whose done message the bar has no words for, as a mod's may be, shows its message and lets Samus go with
    /// every HUD: with VISOR it has no bar (#5162).
    /// </summary>
    [Check]
    public void AStationTheBarHasNoWordsForShowsItsMessageWithEveryHud()
    {
        foreach (HudStyle style in Styles)
        {
            using var play = new GlitchPlay("rooms/brinstar/green_brinstar_missile_refill.room", PixelPosition.FromWhole(130, 150), Facing.Left, tasSync: false);
            play.Session.Configuration.Update<DisplaySettings>(group => group with { HudStyle = style });
            play.Samus.Inventory.SetCapacity(Amounts.Missiles, 10);
            play.Samus.Inventory.Restore(Amounts.Missiles, 2);
            Engine.World.Objects.Station station = play.Room.Objects.OfType<Engine.World.Objects.Station>().Single();
            station.DoneMessage = "charge_beam";
            play.Steps(30);
            bool shown = false;
            for (int update = 0; update < 1200 && (update < 60 || play.Samus.State is UsingStationState || play.Session.Mode is not PlayingMode); update++)
            {
                shown |= play.Session.Mode is MessageBoxMode;
                Expect.False(PlayingHud(play).FindChild("StationBar", true, false) is not null, $"with the {style} HUD the station has no bar");
                if (update % 2 == 0)
                    play.Step(GameAction.Left, GameAction.Confirm, GameAction.Jump);
                else
                    play.Step(GameAction.Left);
            }

            Expect.True(shown, $"with the {style} HUD the station shows its message");
            Expect.True(play.Session.Mode is PlayingMode && play.Samus.State is not UsingStationState, $"with the {style} HUD she is let go");
        }
    }

    /// <summary>
    /// With TAS SYNC on, and in a movie, a missile station holds Samus, and a map station works until the pause screen opens, the same number
    /// of updates with every HUD: the visor's bar and band take no update of play.
    /// </summary>
    [Check]
    public void AStationTakesTheSameUpdatesWithEveryHudInHeldPlay()
    {
        // Confirm is pressed on every other update, beginning with the first and then with the second, so that a style an
        // update slower than another is seen whichever update the cartridge takes it on (#5164).
        foreach ((string room, int x, GameAction toward) in new[]
                 {
                     ("rooms/brinstar/green_brinstar_missile_refill.room", 130, GameAction.Left), ("rooms/crateria/crateria_map.room", 110, GameAction.Right),
                 })
        {
            foreach (bool odd in new[] { false, true })
            {
                int classic = Took(room, x, toward, HudStyle.Classic, movie: false, odd);
                foreach (bool movie in new[] { false, true })
                {
                    Expect.Equal(classic, Took(room, x, toward, HudStyle.Floating, movie, odd), $"{room} with the FLOATING HUD, as a movie {movie}, pressed on {(odd ? "odd" : "even")} updates");
                    Expect.Equal(classic, Took(room, x, toward, HudStyle.Visor, movie, odd), $"{room} with the VISOR HUD, as a movie {movie}, pressed on {(odd ? "odd" : "even")} updates");
                }
            }
        }
    }

    /// <summary>
    /// How many updates pass from a station in <paramref name="room"/> taking Samus until it lets her go or the game pauses,
    /// every message dismissed as soon as it can be: confirm pressed on every other update, beginning with the first, or the
    /// second where <paramref name="odd"/>. Play is held to the cartridge's by TAS SYNC unless it is a <paramref name="movie"/>,
    /// or, where <paramref name="held"/> is false, by neither. <paramref name="atEnd"/> is told of the play as it ends.
    /// </summary>
    private static int Took(string room, int x, GameAction toward, HudStyle style, bool movie, bool odd = false, bool held = true, Action<GlitchPlay>? atEnd = null)
    {
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(x, 150), toward == GameAction.Left ? Facing.Left : Facing.Right, tasSync: held && !movie);
        ((GlitchGame)play.Session.Definition).Movie = movie;
        play.Session.Configuration.Update<DisplaySettings>(group => group with { HudStyle = style });
        play.Samus.Inventory.SetCapacity(Amounts.Missiles, 10);
        play.Samus.Inventory.Restore(Amounts.Missiles, 2);
        play.Steps(30);
        for (int update = 0; play.Samus.State is not UsingStationState; update++)
        {
            if (update == 60)
                throw new CheckFailedException($"{room}: the station does not take her.");
            play.Step(toward);
        }

        int updates = 0;
        for (; play.Samus.State is UsingStationState && play.Session.Mode is not PauseScreen; updates++)
        {
            if (updates == 1200)
                throw new CheckFailedException($"{room} with the {style} HUD: the station is not done with her after 1200 updates, in {play.Session.Mode.GetType().Name}.");
            if (updates % 2 == (odd ? 1 : 0))
                play.Step(GameAction.Confirm, GameAction.Jump);
            else
                play.Step();
        }

        atEnd?.Invoke(play);
        return updates;
    }

    /// <summary>
    /// Once the map screen has opened after a map station, no bar of its work is left up over it (#5151): with the VISOR HUD,
    /// play held to the cartridge's by TAS SYNC, as a movie, and not held.
    /// </summary>
    [Check]
    public void NoBarIsUpOverTheMapScreen()
    {
        foreach ((bool held, bool movie) in new[] { (true, false), (false, true), (false, false) })
        {
            Took("rooms/crateria/crateria_map.room", 110, GameAction.Right, HudStyle.Visor, movie, held: held, atEnd: play =>
            {
                Expect.True(play.Session.Mode is PauseScreen, "the map screen is open");
                play.Steps(3);
                Expect.False(play.Session.Mode.FindChild("StationBar", true, false) is StationBar { } bar && bar.IsVisibleInTree() && !bar.IsQueuedForDeletion(),
                    $"no bar is up over the map screen, TAS SYNC {held}, as a movie {movie}");
                Expect.False(PlayingHud(play).FindChild("StationBar", true, false) is StationBar { } left && left.IsVisibleInTree() && !left.IsQueuedForDeletion(),
                    $"the HUD over the map screen shows no bar, TAS SYNC {held}, as a movie {movie}");
            });
        }
    }

    /// <summary>The bar's sizes and timing, as the project's data gives them.</summary>
    private static HudStationBarData Bar() => Hud.StylesOf(ContentLibrary.ForProject()).Station.Bar;

    /// <summary>The HUD of the play under whatever is shown now.</summary>
    private static GameHud PlayingHud(GlitchPlay play)
    {
        for (GameMode? mode = play.Session.Mode; mode is not null; mode = mode.Keeps)
        {
            if (mode is PlayingMode { Hud: { } hud })
                return hud;
        }

        throw new CheckFailedException("No play is under what is shown.");
    }

    /// <summary>
    /// With the VISOR HUD and TAS SYNC off, a missile station lets her go as its work is done, no message shown, and the bar
    /// stands in the escape countdown's place, the countdown resting meanwhile and back as it goes.
    /// </summary>
    [Check]
    public void TheBarStandsInTheCountdownsPlaceAndGivesItBack()
    {
        using var play = new GlitchPlay("rooms/brinstar/green_brinstar_missile_refill.room", PixelPosition.FromWhole(130, 150), Facing.Left, tasSync: false);
        play.Session.Configuration.Update<DisplaySettings>(group => group with { HudStyle = HudStyle.Visor });
        play.Samus.Inventory.SetCapacity(Amounts.Missiles, 10);
        play.Samus.Inventory.Restore(Amounts.Missiles, 2);
        play.Session.Service<Escape>().Begin(18000);
        play.Steps(30);
        GameHud hud = ((PlayingMode)play.Session.Mode).Hud ?? throw new CheckFailedException("Play shows no HUD.");
        Node2D timer = hud.FindChild("Timer", true, false) as Node2D ?? throw new CheckFailedException("The HUD shows no countdown.");
        Expect.True(timer.IsVisibleInTree(), "the countdown shows before the work");
        for (int update = 0; update < 60 && play.Samus.State is not UsingStationState; update++)
            play.Step(GameAction.Left);
        play.Steps(10);
        StationBar bar = hud.FindChild("StationBar", true, false) as StationBar ?? throw new CheckFailedException("The work has no bar.");
        Expect.False(timer.IsVisibleInTree(), "the countdown rests while the bar shows");
        Expect.Equal(timer.Position.X, bar.Position.X, "the bar stands where the countdown does");
        for (int update = 0; update < 600 && !bar.Clock.Finished; update++)
        {
            Expect.True(play.Session.Mode is PlayingMode, "no message stops play");
            play.Step();
        }

        Expect.True(bar.Clock.Finished && play.Samus.State is not UsingStationState, "the bar tells that it is done, and she is free");
        play.Steps(Bar().Hold + Bar().Off + 2);
        Expect.True(bar.IsQueuedForDeletion(), "the bar is gone");
        Expect.True(timer.IsVisibleInTree(), "the countdown shows again");
    }

    /// <summary>An item's message is up for the same updates with every HUD, TAS SYNC on or off: the band keeps the cartridge's window's time.</summary>
    [Check]
    public void AMessageOnTheBandIsDismissedOnTheSameUpdateAsInTheBox()
    {
        int classic = Shown(HudStyle.Classic);
        Expect.Equal(classic, Shown(HudStyle.Floating), "with the FLOATING HUD");
        Expect.Equal(classic, Shown(HudStyle.Visor), "with the VISOR HUD");

        static int Shown(HudStyle style)
        {
            using GlitchPlay play = Standing(style);
            play.Session.RequestMessage("charge_beam", holdUpdates: 20);
            play.Step();
            int updates = 0;
            for (; play.Session.Mode is not PlayingMode; updates++)
            {
                if (updates == 600)
                    throw new CheckFailedException($"with the {style} HUD the message is still up after 600 updates.");
                if (updates % 2 == 0)
                    play.Step(GameAction.Confirm, GameAction.Jump);
                else
                    play.Step();
            }

            return updates;
        }
    }
}
