namespace Rebirth.Values;

/// <summary>What the data file of a mother brain bomb gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class MotherBrainBombValues
{
    /// <summary>The data file of the shot of the fire it leaves.</summary>
    public string Flare { get; set; } = "";

    /// <summary>The damage the flames of the fire it leaves deal: that of the fire of its room's area.</summary>
    public int FlameDamage { get; set; }

    /// <summary>The effect it leaves when one of Samus's bombs destroys it.</summary>
    public string DustEffect { get; set; } = "";

    /// <summary>The effect of its burst.</summary>
    public string ExplosionEffect { get; set; } = "";

    /// <summary>The sound of its burst.</summary>
    public string ExplosionSound { get; set; } = "";

    /// <summary>How far down the room the floor it bounces on is.</summary>
    public int Floor { get; set; } = 208;

    /// <summary>How far across the room the wall it turns back at is.</summary>
    public int RightWall { get; set; } = 240;
}
