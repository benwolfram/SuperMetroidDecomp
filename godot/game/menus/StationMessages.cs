using Engine.Core;
using Engine.Shared;
using Engine.Ui;
using Game.Settings;

namespace Game.Menus;

/// <summary>
/// The stations' and the gunship's messages with the VISOR HUD: their notices written out for the visor's orange band, in
/// place of the cartridge's box, and a station's work read out on the visor in place of its done message. With the CLASSIC
/// and FLOATING HUDs they are the cartridge's own.
/// </summary>
public static class StationMessages
{
    /// <summary>The notices a station or the gunship shows, each whether it asks yes or no.</summary>
    private static readonly IReadOnlyDictionary<string, bool> Notices = new Dictionary<string, bool>
    {
        ["save_confirmation"] = true,
        ["gunship_save_confirmation"] = true,
        ["save_completed"] = false,
        ["energy_recharge_completed"] = false,
        ["missile_recharge_completed"] = false,
        ["map_data_access_completed"] = false,
    };

    /// <summary>What the work of a station is read out as, by its done message: its words at work, and done.</summary>
    private static readonly IReadOnlyDictionary<string, (string Working, string Finished)> Readouts = new Dictionary<string, (string, string)>
    {
        ["save_completed"] = ("station_saving", "station_save_complete"),
        ["energy_recharge_completed"] = ("station_recharging", "station_energy_full"),
        ["missile_recharge_completed"] = ("station_reloading", "station_missiles_full"),
        ["map_data_access_completed"] = ("station_downloading", "station_map_updated"),
    };

    /// <summary>
    /// The words the work of a station whose done message is <paramref name="doneMessage"/> is read out in, at work and
    /// done; null for a station that reads out none, or with a HUD other than VISOR.
    /// </summary>
    public static (string Working, string Finished)? Readout(GameSession session, string doneMessage)
    {
        ArgumentNullException.ThrowIfNull(session);
        GameText text = session.Text;
        return Readouts.TryGetValue(doneMessage, out var words) && PlayerSettings.MessagesOnVisor(session.Settings) && text.Has(words.Working) && text.Has(words.Finished)
            ? (text.Get(words.Working), text.Get(words.Finished))
            : null;
    }

    /// <summary>
    /// The notice named <paramref name="message"/> written out for the visor, its lines as the game's words break them
    /// and, where it asks, the words of its answers; null for a message that is no station's notice, or with a HUD other
    /// than VISOR.
    /// </summary>
    public static WrittenMessage? Notice(GameSession session, string message)
    {
        ArgumentNullException.ThrowIfNull(session);
        GameText text = session.Text;
        if (!Notices.TryGetValue(message, out bool asks) || !PlayerSettings.MessagesOnVisor(session.Settings) || !text.Has(message))
            return null;
        var lines = text.Get(message).Split('\n').Select(line => (IReadOnlyList<WrittenPiece>)[WrittenPiece.Of(line)]).ToList();
        return new WrittenMessage("", lines)
        {
            OnVisor = true, Notice = true, Answers = asks ? (text.Get("message_yes"), text.Get("message_no")) : null,
        };
    }
}
