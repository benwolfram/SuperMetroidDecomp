namespace Rebirth.Values;

/// <summary>What the data file of a gamet gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class GametValues : EnemyValues
{
    /// <summary>How far it rises, and spreads, each update, in pixels.</summary>
    public int RiseSpeed { get; set; } = 1;
}
