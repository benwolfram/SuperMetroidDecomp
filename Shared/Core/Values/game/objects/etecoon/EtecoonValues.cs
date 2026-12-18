namespace Rebirth.Values;

/// <summary>What the data file of an etecoon gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class EtecoonValues : RoomObjectValues
{
    /// <summary>Its cry as it wakes, by name.</summary>
    public string WakeSound { get; set; } = "";

    /// <summary>The sound of it hopping.</summary>
    public string JumpSound { get; set; } = "";

    /// <summary>The sound of it kicking off a wall.</summary>
    public string WallSound { get; set; } = "";
}
