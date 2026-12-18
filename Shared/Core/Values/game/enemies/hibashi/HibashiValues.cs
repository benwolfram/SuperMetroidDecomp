namespace Rebirth.Values;

/// <summary>What the data file of a hibashi gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class HibashiValues : EnemyValues
{
    /// <summary>How many updates it waits before its first burst.</summary>
    public int FirstWait { get; set; } = 1;

    /// <summary>Half the width of the part of the flame that hurts, in pixels.</summary>
    public int HalfWidth { get; set; } = 8;
}
