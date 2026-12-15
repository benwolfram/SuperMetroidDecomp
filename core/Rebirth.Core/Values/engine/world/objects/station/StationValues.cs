namespace Rebirth.Values;

/// <summary>What the data file of a station gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class StationValues : RoomObjectValues
{
    /// <summary>The inventory amounts a refilling station fills to their capacity as it finishes, by name.</summary>
    public List<string> Refills { get; set; } = [];

    /// <summary>
    /// Whether a refilling station takes the player when every amount it fills is full already, and works and says it
    /// is done all the same. The cartridge's turns them away.
    /// </summary>
    public bool WorksWhenFull { get; set; }
}
