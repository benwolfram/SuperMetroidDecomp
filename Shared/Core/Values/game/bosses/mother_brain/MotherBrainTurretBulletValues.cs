namespace Rebirth.Values;

/// <summary>What the data file of a mother brain turret bullet gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class MotherBrainTurretBulletValues
{
    /// <summary>The timeline of the smoke it becomes when it is shot or touches Samus.</summary>
    public string SmokeTimeline { get; set; } = "";
}
