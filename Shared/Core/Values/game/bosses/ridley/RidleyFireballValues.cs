namespace Rebirth.Values;

/// <summary>What the data file of a ridley fireball gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class RidleyFireballValues
{
    /// <summary>What it is: "fireball", "flare" or "flame".</summary>
    public string Is { get; set; } = "fireball";

    /// <summary>
    /// The data file of the shot of a flare whose flames run across, left where a fireball strikes a floor.
    /// </summary>
    public string FlareAcross { get; set; } = "";

    /// <summary>
    /// The data file of the shot of a flare whose flames run up and down, left where a fireball strikes a wall.
    /// </summary>
    public string FlareDown { get; set; } = "";

    /// <summary>The data file of the shot of a flame.</summary>
    public string Flame { get; set; } = "";

    /// <summary>The timeline of a flame dying where its surface ends.</summary>
    public string FinalTimeline { get; set; } = "";

    /// <summary>How fast a flame races away, in pixels an update.</summary>
    public int FlameSpeed { get; set; } = 14;
}
