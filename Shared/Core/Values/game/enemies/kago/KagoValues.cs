namespace Rebirth.Values;

/// <summary>What the data file of a kago gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class KagoValues : EnemyValues
{
    /// <summary>How hard each hit shakes the room.</summary>
    public int ShakeStrength { get; set; } = 1;

    /// <summary>How many updates each hit shakes the room for.</summary>
    public int ShakeUpdates { get; set; } = 16;

    /// <summary>The way each hit shakes the room.</summary>
    public ShakeWay ShakeWay { get; set; } = ShakeWay.Across;

    /// <summary>What of the room each hit shakes.</summary>
    public ShakeReach ShakeReach { get; set; } = ShakeReach.Tiles;
}
