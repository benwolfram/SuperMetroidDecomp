using Engine.Core;
using Engine.Shared;
using Engine.Tests;
using Engine.Ui;
using Game.Settings;

namespace Game.Tests.Glitches;

/// <summary>
/// The stations on the visor: with the VISOR HUD, and with it alone, their notices are on the visor's orange band.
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
}
