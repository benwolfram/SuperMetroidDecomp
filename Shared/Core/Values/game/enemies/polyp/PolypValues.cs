namespace Rebirth.Values;

/// <summary>What the data file of a polyp gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class PolypValues : EnemyValues
{
    /// <summary>How near Samus must be, in pixels across and down, for it to lob rocks.</summary>
    public int Reach { get; set; } = 64;

    /// <summary>
    /// The mark of the speed curve its lowest lob starts from; a higher lob starts up to fifteen marks further on.
    /// </summary>
    public int FirstLaunchMark { get; set; } = 28;
    /// <summary>The sixteen drifts of its rocks across.</summary>
    public List<Pixels> RockDrifts { get; set; } = [];

    /// <summary>The eight waits between its launches, in updates.</summary>
    public List<int> Cooldowns { get; set; } = [];
}
