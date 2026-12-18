namespace Rebirth.Values;

/// <summary>What the data file of a powamp gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class PowampValues : EnemyValues
{
    /// <summary>How far above where it rests it climbs by itself, in pixels.</summary>
    public int RiseDistance { get; set; } = 64;

    /// <summary>How many updates it rests between climbs.</summary>
    public int RestUpdates { get; set; } = 60;

    /// <summary>How many updates its balloon takes to fill, and to empty.</summary>
    public int InflationUpdates { get; set; } = 10;

    /// <summary>How many updates pass between a fatal hit and its bursting.</summary>
    public int DeathDelay { get; set; } = 32;

    /// <summary>How many updates each step of its wobble lasts.</summary>
    public int WiggleStepUpdates { get; set; } = 5;

    /// <summary>How far it climbs each update, as a number of pixels.</summary>
    public double RiseSpeed { get; set; } = 0.5;

    /// <summary>How far it sinks each update, as a number of pixels.</summary>
    public double SinkSpeed { get; set; } = 1;

    /// <summary>The speed each spike gains each update along each way it flies, as a number of pixels.</summary>
    public double SpikeQuickening { get; set; } = 0.125;

    /// <summary>
    /// The death it dies in once it has burst, by the data file of its timeline: the one named when its burst's last
    /// spike took the first of the room's places for what the enemies launch, or any place after the third, or none.
    /// </summary>
    public string BurstDeath { get; set; } = "";

    /// <summary>The death it dies in when its burst's last spike took the second of the room's places.</summary>
    public string BurstDeathSecondPlace { get; set; } = "";

    /// <summary>The death it dies in when its burst's last spike took the third of the room's places.</summary>
    public string BurstDeathThirdPlace { get; set; } = "";
    /// <summary>The height of its balloon in each pose, by the pose's name.</summary>
    public Dictionary<string, int> BalloonHeights { get; set; } = [];

    /// <summary>The offsets of its wiggle, in order; at least one.</summary>
    public List<int> Wiggle { get; set; } = [];
}
