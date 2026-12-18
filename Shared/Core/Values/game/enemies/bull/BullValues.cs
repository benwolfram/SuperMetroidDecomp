namespace Rebirth.Values;

/// <summary>What the data file of a bull gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class BullValues : EnemyValues
{
    /// <summary>How many updates it waits before each drift.</summary>
    public int WaitUpdates { get; set; } = 16;

    /// <summary>How much its gain of speed itself grows each time, as a number of pixels.</summary>
    public double AccelerationStep { get; set; } = 0.09375;

    /// <summary>How far off its line Samus must be, in 256ths of a turn, for it to slow down.</summary>
    public int OffTargetTurn { get; set; } = 48;

    /// <summary>The speed a shot that cannot hurt it knocks it away with.</summary>
    public double KickSpeed { get; set; } = 6;

    /// <summary>The loss of speed a knock starts with.</summary>
    public double KickAcceleration { get; set; } = 1;

    /// <summary>How many updates after a knock another cannot move it.</summary>
    public int KickGuardUpdates { get; set; } = 48;
}
