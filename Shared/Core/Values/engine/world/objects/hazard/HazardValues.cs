namespace Rebirth.Values;

/// <summary>What the data file of a hazard gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class HazardValues : RoomObjectValues
{
    /// <summary>The damage of the hit it delivers on contact; zero for none.</summary>
    public int HitDamage { get; set; }

    /// <summary>
    /// Whether its contact is a hit even when the hit does no damage: the player is knocked back, and safe for a
    /// moment, all the same.
    /// </summary>
    public bool HitsWithoutDamage { get; set; }
}
