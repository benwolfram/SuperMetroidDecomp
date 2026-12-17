using Engine.Core;
using Engine.Shared;
using Engine.Tests;
using Engine.Ui;
using Game.Settings;

namespace Game.Tests.Glitches;

/// <summary>
/// The stations on the visor: with the VISOR HUD, and with it alone, their notices are on the visor's orange band and a
/// station's work is read out at the top of the visor in place of its done message.
/// </summary>
public sealed class StationReadoutChecks
{
    /// <summary>The notices a station or the gunship shows, and whether each asks.</summary>
    private static readonly (string Message, bool Asks)[] Notices =
    [
        ("save_confirmation", true), ("gunship_save_confirmation", true), ("save_completed", false),
        ("energy_recharge_completed", false), ("missile_recharge_completed", false), ("map_data_access_completed", false),
    ];

    /// <summary>A play on a floor, with the HUD style <paramref name="style"/>.</summary>
    private static GlitchPlay Standing(string style)
    {
        var play = new GlitchPlay(GlitchRoom.Open("station_floor", 32, 16, (_, row) => row >= 14), PixelPosition.FromWhole(256, 176), Rebirth.Shared.Facing.Right);
        PlayerSettings.HudStyle.Set(play.Session.Options.Settings, style);
        play.Step();
        return play;
    }

    /// <summary>
    /// With the CLASSIC and FLOATING HUDs every station's notice is the cartridge's box, as no message is written for it;
    /// with VISOR's each is written for the visor as a notice, a question with the language's YES and NO, and laid on the
    /// band it chooses its answer in place.
    /// </summary>
    [Check]
    public void AStationsNoticeIsOnTheVisorWithTheVisorHudAlone()
    {
        using GlitchPlay play = Standing(PlayerSettings.ClassicHud);
        GameSession session = play.Session;
        MessageLettering lettering = MessageBoxStyle.Read(session.Content, session.Definition.MessageBoxFile).Lettering;
        foreach (string style in new[] { PlayerSettings.ClassicHud, PlayerSettings.FloatingHud })
        {
            PlayerSettings.HudStyle.Set(session.Options.Settings, style);
            foreach ((string message, _) in Notices)
                Expect.True(session.Definition.WritesMessage(session, message, lettering) is null, $"with the {style} HUD \"{message}\" is the cartridge's box");
        }

        PlayerSettings.HudStyle.Set(session.Options.Settings, PlayerSettings.VisorHud);
        foreach ((string message, bool asks) in Notices)
        {
            WrittenMessage written = session.Definition.WritesMessage(session, message, lettering)
                ?? throw new CheckFailedException($"With the VISOR HUD \"{message}\" is not written for the visor.");
            Expect.True(written.OnVisor && written.Notice, $"\"{message}\" is a notice on the visor");
            Expect.Equal(asks ? (session.Text.Get("message_yes"), session.Text.Get("message_no")) : null, written.Answers);
        }

        WrittenMessage question = session.Definition.WritesMessage(session, "save_confirmation", lettering)!;
        VisorBand band = VisorBand.LayNotice(question, lettering, session.Content, 112, 32, 0);
        try
        {
            Expect.True(band.Chooses, "the question's band chooses its answer in place");
            var (yes, no) = (band.FindChild("Yes", true, false) as PixelText, band.FindChild("No", true, false) as PixelText);
            if (yes is null || no is null)
                throw new CheckFailedException("The question's band writes no answers.");
            Expect.True(yes.Modulate == Godot.Colors.White && no.Modulate != Godot.Colors.White, "YES is chosen at first");
            band.Choose(false);
            Expect.True(no.Modulate == Godot.Colors.White && yes.Modulate != Godot.Colors.White, "NO is chosen in place");
        }
        finally
        {
            band.Free();
        }
    }

    /// <summary>The done messages of the stations whose work is read out.</summary>
    private static readonly string[] ReadOut = ["save_completed", "energy_recharge_completed", "missile_recharge_completed", "map_data_access_completed"];

    /// <summary>The readout over <paramref name="play"/>, or null for none.</summary>
    private static StationReadout? Readout(GlitchPlay play) =>
        (play.Session.Mode as PlayingMode ?? throw new CheckFailedException("The game is not in play."))
            .GetNodeOrNull<StationReadout>($"{StationReadout.LayerName}/{StationReadout.NodeName}");

    /// <summary>Play's HUD.</summary>
    private static GameHud HudOf(GlitchPlay play) =>
        (play.Session.Mode as PlayingMode ?? throw new CheckFailedException("The game is not in play.")).Hud
            ?? throw new CheckFailedException("Play shows no HUD.");

    /// <summary>Plays <paramref name="updates"/> updates of a station's work, each <paramref name="done"/> along.</summary>
    private static void Working(GlitchPlay play, int updates, float done)
    {
        for (int update = 0; update < updates; update++)
        {
            play.Session.StationWork = ("SAVING", "SAVE COMPLETE", done);
            play.Step();
        }
    }

    /// <summary>
    /// With the CLASSIC and FLOATING HUDs no station's work is read out, and its done message shows as on the cartridge;
    /// with VISOR's each station's work is read out in the language's words, and a question is never.
    /// </summary>
    [Check]
    public void AStationsWorkIsReadOutWithTheVisorHudAlone()
    {
        using GlitchPlay play = Standing(PlayerSettings.ClassicHud);
        GameSession session = play.Session;
        foreach (string style in new[] { PlayerSettings.ClassicHud, PlayerSettings.FloatingHud })
        {
            PlayerSettings.HudStyle.Set(session.Options.Settings, style);
            foreach (string done in ReadOut)
                Expect.True(session.Definition.ReadsOutStationWork(session, done) is null, $"with the {style} HUD \"{done}\" shows as its message");
        }

        PlayerSettings.HudStyle.Set(session.Options.Settings, PlayerSettings.VisorHud);
        foreach (string done in ReadOut)
            Expect.True(session.Definition.ReadsOutStationWork(session, done) is not null, $"with the VISOR HUD \"{done}\" is read out");
        Expect.Equal(((string, string)?)(session.Text.Get("station_saving"), session.Text.Get("station_save_complete")), session.Definition.ReadsOutStationWork(session, "save_completed"));
        Expect.True(session.Definition.ReadsOutStationWork(session, "save_confirmation") is null, "a question is not read out");
    }

    /// <summary>
    /// In every language the readout's words, at work and done, fit across it in the letters it writes them in, English
    /// in the HUD's large ones; and its percentage at 100 ends within it.
    /// </summary>
    [Check]
    public void EveryLanguagesReadoutWordsFitTheReadout()
    {
        using GlitchPlay play = Standing(PlayerSettings.VisorHud);
        Engine.Content.ContentLibrary content = play.Session.Content;
        PixelFont large = PixelFont.Read(content, StationReadout.WordsFont), figures = PixelFont.Read(content, StationReadout.FiguresFont);
        Expect.True(StationReadout.FiguresEnd(figures) <= StationReadout.WordsRoom / 2, $"100% ends at {StationReadout.FiguresEnd(figures)}, within the readout");
        foreach (string language in new[] { "english", "spanish", "brazilian_portuguese", "french", "italian" })
        {
            GameText text = GameText.Read(content, $"{play.Session.Definition.LanguagesFolder}/{language}.json");
            foreach (string name in text.Names.Where(name => name.StartsWith("station_", StringComparison.Ordinal)))
            {
                string said = text.Get(name);
                PixelFont words = StationReadout.Lettering(content, said, said);
                Expect.True(said.All(words.Has), $"{language} \"{said}\" is written in the readout's letters");
                Expect.True(words.WidthOf(said) <= StationReadout.WordsRoom, $"{language} \"{said}\" is {words.WidthOf(said)} pixels wide, in {StationReadout.WordsRoom}");
                if (language == "english")
                    Expect.True(large.WidthOf(said) <= StationReadout.WordsRoom, $"English \"{said}\" is in the large letters");
            }
        }
    }

    /// <summary>
    /// Work that begins and ends in one update, of which play hears only that it is done, is read out all the same: it
    /// flashes done, says so, holds, then powers off and is gone, and the HUD has its place back.
    /// </summary>
    [Check]
    public void WorkThatEndsAtOnceIsStillReadOut()
    {
        using GlitchPlay play = Standing(PlayerSettings.VisorHud);
        play.Session.StationWork = ("SAVING", "SAVE COMPLETE", 1f);
        play.Step();
        StationReadout readout = Readout(play) ?? throw new CheckFailedException("Work that ended at once is not read out.");
        Expect.True(readout.Clock.Flashing && readout.Clock.Percent == 100, "it flashes done at once");
        Expect.True(HudOf(play).TopReadoutShows, "the HUD makes way for it");
        play.Steps(StationReadoutClock.Flash);
        Expect.True(readout.Clock.Finished, "it says the work is done after its flash");
        play.Steps(StationReadoutClock.Hold + StationReadoutClock.Off);
        Expect.True(Readout(play) is null, "it is gone once it has held and powered off");
        Expect.False(HudOf(play).TopReadoutShows, "the HUD has its place back");
    }

    /// <summary>
    /// The readout lies just over the HUD and under the pause screen, and holds still while the pause screen shows:
    /// it plays on play's updates alone.
    /// </summary>
    [Check]
    public void TheReadoutIsUnderThePauseScreenAndHoldsThroughIt()
    {
        using GlitchPlay play = Standing(PlayerSettings.VisorHud);
        Working(play, 20, 0.5f);
        StationReadout readout = Readout(play) ?? throw new CheckFailedException("The work is not read out.");
        int hudLayer = HudOf(play).Layer;
        play.Session.RequestPause(PauseAsker.Room);
        for (int update = 0; update < 30 && play.Session.Mode is PlayingMode; update++)
            play.Step();
        if (play.Session.Mode is not Game.PauseScreen pause)
            throw new CheckFailedException($"The game is not paused, but in {play.Session.Mode.GetType().Name}.");
        // The pause screen is built once the screen has faded to black.
        for (int update = 0; update < 120 && pause.FindChild("Screen", true, false) is null; update++)
            play.Step();
        var screen = pause.FindChild("Screen", true, false) as Godot.CanvasLayer ?? throw new CheckFailedException("The pause screen has no layer.");
        var layer = (Godot.CanvasLayer)readout.GetParent();
        Expect.True(layer.Layer > hudLayer && layer.Layer < screen.Layer, $"the readout's layer {layer.Layer} is over the HUD's {hudLayer} and under the pause screen's {screen.Layer}");
        StationReadoutClock paused = readout.Clock;
        play.Steps(20);
        Expect.Equal(paused, readout.Clock);
    }

    /// <summary>
    /// With the VISOR HUD the readout takes the escape countdown's place while it shows, the two never at once: at the top
    /// of the display's middle, its letters' top level with the countdown's words, or with WEAPON OFF under the map, its
    /// right edge at the countdown's; on the narrowest display and on wider and taller ones. It stays on the display, clear
    /// of the map, of her energy's ink at its widest and of the weapon readout. The countdown rests meanwhile, and comes
    /// back as it goes.
    /// </summary>
    [Check]
    public void TheReadoutTakesTheCountdownsPlaceAndGivesItBack()
    {
        // A display taller than the standard screen shows more rows of the room, the HUD keeping to its top; a wider one
        // more columns, her energy keeping to its left edge and the map and the countdown under it to its right.
        foreach ((string weapon, Godot.Vector2I bigger) in new[]
                 {
                     (PlayerSettings.SmallReadout, Godot.Vector2I.Zero), (PlayerSettings.LargeReadout, Godot.Vector2I.Zero), (PlayerSettings.NoReadout, Godot.Vector2I.Zero),
                     (PlayerSettings.LargeReadout, new Godot.Vector2I(0, 32)), (PlayerSettings.LargeReadout, new Godot.Vector2I(144, 0)), (PlayerSettings.NoReadout, new Godot.Vector2I(144, 0)),
                 })
        {
            string where = $"WEAPON {weapon}, display {bigger} bigger";
            using GlitchPlay play = Standing(PlayerSettings.VisorHud);
            Engine.World.ShownView display = play.Session.Shown;
            display.Resize(Engine.Core.GameSession.StandardScreen + bigger);
            PlayerSettings.Weapon.Set(play.Session.Options.Settings, weapon);
            play.Samus.Inventory.SetCapacity(Game.Data.Amounts.Missiles, 10);
            play.Session.Service<Game.Escape>().Begin(18000);
            play.Steps(40);
            GameHud hud = HudOf(play);
            Godot.Node2D timer = hud.FindChild("Timer", true, false) as Godot.Node2D ?? throw new CheckFailedException("The HUD shows no countdown.");
            Expect.True(timer.IsVisibleInTree(), $"{where}: the countdown shows before the work");
            Godot.Vector2 countdown = timer.GetGlobalTransformWithCanvas().Origin;

            Working(play, 20, 0.5f);
            StationReadout readout = Readout(play) ?? throw new CheckFailedException("The work is not read out.");
            Expect.False(timer.IsVisibleInTree(), $"{where}: the countdown rests while the readout shows");
            Godot.Vector2 at = readout.GetGlobalTransformWithCanvas().Origin;
            Expect.Equal(countdown.Y - Game.Hud.CountdownInkAbove, at.Y, $"{where}: the readout's letters' top is level with the countdown's words");
            if (weapon == PlayerSettings.NoReadout)
                Expect.Equal(countdown.X + Game.Hud.CountdownCorner.X + Game.Hud.CountdownSize.X, at.X + StationReadout.Shown.End.X, $"{where}: the readout's right edge is the countdown's");
            else
            {
                Expect.Equal(countdown.X, at.X, $"{where}: the readout is centred where the countdown is");
                Expect.Equal(Game.Hud.VisorCountdownTop - bigger.Y / 2, (int)at.Y, $"{where}: the readout is at the top of the display");
            }

            Godot.Rect2 shown = readout.GetGlobalTransformWithCanvas() * new Godot.Rect2(StationReadout.Shown.Position, StationReadout.Shown.Size);
            var onDisplay = new Godot.Rect2(-display.Margin.X, -display.Margin.Y, display.Size.X, display.Size.Y);
            Expect.True(onDisplay.Encloses(shown), $"{where}: the readout at {shown} is on the display at {onDisplay}");

            // Clear of the HUD's parts at the top, and of the weapon readout, as the display shows them.
            foreach (string part in new[] { "MapControl", "EnergyControl", "ReadoutControl" })
            {
                var control = hud.GetNode<Godot.Control>(part);
                // Her energy's part is wider than its ink, which reaches no further than the AUTO after her last reserve.
                Godot.Vector2 size = part == "EnergyControl"
                    ? new Godot.Vector2(Game.EnergyReadout.ReservesFrom + 6 * Game.EnergyReadout.MostReserves + 1 + Game.EnergyReadout.Auto[0].Length, control.Size.Y)
                    : control.Size;
                Godot.Rect2 area = control.GetGlobalTransformWithCanvas() * new Godot.Rect2(Godot.Vector2.Zero, size);
                Expect.False(control.Visible && shown.Intersects(area), $"{where}: the readout at {shown} is clear of the {part} at {area}");
            }

            play.Session.StationWork = ("SAVING", "SAVE COMPLETE", 1f);
            play.Step();
            play.Steps(StationReadoutClock.Flash + StationReadoutClock.Hold + StationReadoutClock.Off + 40);
            Expect.True(Readout(play) is null, "the readout is gone");
            Expect.True(timer.IsVisibleInTree(), $"{where}: the countdown shows again as the readout goes");
        }
    }
}
