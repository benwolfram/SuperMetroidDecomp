using Engine.Content;

namespace Game;

/// <summary>
/// The pause screen's data file (<see cref="PauseScreen"/>), and what play and the title read of it without a pause: the
/// equipment its equipment page switches, which a game loaded or warped mends by.
/// </summary>
public static class PauseFile
{
    /// <summary>The data file of what the pause screen shows.</summary>
    public const string Name = "pause/pause.json";

    /// <summary>
    /// What the pause screen shows, read without a pause: the title at rest takes the options page's bullet for its quit
    /// box and the equipment page's headings' lettering for its corner.
    /// </summary>
    public static PauseData Read(ContentLibrary content)
    {
        ArgumentNullException.ThrowIfNull(content);
        var data = new PauseData();
        content.ReadData(Name, data.Deserialize);
        return data;
    }

    /// <summary>
    /// The equipment the equipment page switches: each of its controls' and the reserve tanks, whose mode it sets. What
    /// it has no switch for (the Grapple Beam, the X-ray Scope) is on from its pickup, to be selected from the HUD.
    /// </summary>
    public static IReadOnlyList<string> SwitchedEquipment(ContentLibrary content) =>
        [.. Read(content).Equipment.Controls.Keys, Data.Equipment.ReserveTank];
}
