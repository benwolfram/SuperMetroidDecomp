namespace Rebirth.Values;

/// <summary>What the data file of a mochtroid gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class MochtroidValues : EnemyValues
{
    /// <summary>The fastest it flies, in pixels an update.</summary>
    public int FastestFlight { get; set; } = 3;

    /// <summary>How far it creeps toward Samus each update while it touches her, in pixels.</summary>
    public int AttachedSpeed { get; set; } = 1;

    /// <summary>How many updates of touching Samus pass between its bites.</summary>
    public int BiteEvery { get; set; } = 80;

    /// <summary>How many updates pass between the sounds of it feeding.</summary>
    public int FeedingSoundEvery { get; set; } = 8;

    /// <summary>The least energy Samus must have for its feeding to be heard.</summary>
    public int FeedingSoundLeastEnergy { get; set; } = 30;

    /// <summary>The sound of it feeding, by name.</summary>
    public string FeedingSound { get; set; } = "";
}
