namespace Rebirth.Values;

/// <summary>What the data file of a crawler gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class CrawlerValues : EnemyValues
{
    /// <summary>The speed it takes on landing from a fall when it was placed with none.</summary>
    public double LandingSpeed { get; set; } = 0.5;

    /// <summary>Whether it turns toward Samus when it is free to go either way along its surface.</summary>
    public bool Pursues { get; set; }
    /// <summary>The shake of the room it falls with; none for one that falls with none.</summary>
    public RoomShakeData? FallsWithShake { get; set; }
}
