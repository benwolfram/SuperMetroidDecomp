namespace Rebirth.Values;

/// <summary>What the data file of a zoa gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ZoaValues : EnemyValues
{
    /// <summary>How near across Samus must come, in pixels, to set it off.</summary>
    public int Reach { get; set; } = 128;

    /// <summary>How far it rises each update, as a number of pixels.</summary>
    public double RiseSpeed { get; set; } = 0.5;
}
