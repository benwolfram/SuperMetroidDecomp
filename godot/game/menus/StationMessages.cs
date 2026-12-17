using Engine.Core;
using Engine.Shared;
using Engine.World.Objects;
using Game.Settings;

namespace Game.Menus;

/// <summary>
/// The stations' and the gunship's messages with the VISOR HUD: their notices on the visor's orange band, in place of the
/// cartridge's box; and, while play is not held to the cartridge's, the bar of their work (<see cref="StationBar"/>) telling
/// that it is done, in place of the message that says so. With the CLASSIC and FLOATING HUDs they are the cartridge's own.
/// </summary>
public static class StationMessages
{
    /// <summary>The notices a station or the gunship shows.</summary>
    private static readonly HashSet<string> Notices = new(StringComparer.Ordinal)
    {
        "save_confirmation", "gunship_save_confirmation", "save_completed", "energy_recharge_completed", "missile_recharge_completed", "map_data_access_completed",
    };

    /// <summary>
    /// Whether the visor's bar tells that a thing's work is done in place of <paramref name="doneMessage"/>: with the VISOR
    /// HUD, for a message the bar has words for, unless play is held to the cartridge's, whose message holds play a while
    /// (<see cref="CartridgePlay.Holds"/>).
    /// </summary>
    public static bool BarReplacesMessage(GameSession session, string doneMessage)
    {
        ArgumentNullException.ThrowIfNull(session);
        return PlayerSettings.HudStyle.In(session.Settings) == PlayerSettings.VisorHud && !CartridgePlay.Holds(session)
            && Hud.StylesOf(session.Content).Station.Works.ContainsKey(doneMessage);
    }

    /// <summary>
    /// The notice named <paramref name="message"/> for the visor's band, its lines as the game's words break them and, where
    /// it <paramref name="asks"/>, the words of its answers; null for a message that is no station's notice.
    /// </summary>
    public static BandMessage? ForBand(GameSession session, string message, bool asks)
    {
        ArgumentNullException.ThrowIfNull(session);
        if (!Notices.Contains(message))
            return null;
        GameText text = session.Text;
        return new BandMessage("", [.. text.Get(message).Split('\n').Select(line => (IReadOnlyList<BandPiece>)[new BandPiece(line)])], [],
            Answers: asks ? (text.Get("message_yes"), text.Get("message_no")) : null);
    }
}
