namespace Rebirth.Values;

/// <summary>What the data file of a ceres elevator door gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class CeresElevatorDoorValues : RoomObjectValues
{
    /// <summary>The picture of it shut.</summary>
    [Rebirth.Json.JsonName("blocked")]
    public string BlockedPicture { get; set; } = "";

    /// <summary>The effect of a blast, by the data file of its timeline.</summary>
    [Rebirth.Json.JsonName("explosion")]
    public string ExplosionEffect { get; set; } = "";

    /// <summary>The effect of a burst of smoke.</summary>
    [Rebirth.Json.JsonName("smoke")]
    public string SmokeEffect { get; set; } = "";

    /// <summary>The sound of a blast, by name.</summary>
    public string ExplosionSound { get; set; } = "";
    /// <summary>The steps of the room's glow, in order; at least one.</summary>
    public List<ColourChangeData> Glow { get; set; } = [];
}
