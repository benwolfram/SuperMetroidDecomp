namespace Rebirth.Values;

/// <summary>What the data file of a squeept gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SqueeptValues : EnemyValues
{
    /// <summary>The downward speed it gains each update, as a number of pixels.</summary>
    public double Gravity { get; set; } = 0.21875;

    /// <summary>The upward speed, in pixels an update, it must have slowed to before it starts to flip.</summary>
    public double FlipSpeed { get; set; } = 4;

    /// <summary>
    /// How tall one screen of a room is, in pixels; it is back in the lava in the lowest block of one.
    /// </summary>
    public int ScreenHeight { get; set; } = 256;

    /// <summary>How tall the lowest block of a screen is, in pixels.</summary>
    public int BlockHeight { get; set; } = 16;

    /// <summary>The sound of it leaping, by name.</summary>
    public string JumpSound { get; set; } = "";
    /// <summary>Its four launch speeds.</summary>
    public List<Pixels> LaunchSpeeds { get; set; } = [];
}
