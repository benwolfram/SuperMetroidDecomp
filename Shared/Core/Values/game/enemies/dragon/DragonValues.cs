namespace Rebirth.Values;

/// <summary>What the data file of a dragon gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class DragonValues : EnemyValues
{
    /// <summary>How many updates it takes to rise, and to sink, a pixel each update.</summary>
    public int RiseUpdates { get; set; } = 49;

    /// <summary>How many fireballs it spits each time it is up.</summary>
    public int ShotsPerAttack { get; set; } = 3;

    /// <summary>How many updates it waits after its last fireball before sinking.</summary>
    public int WaitBeforeSinking { get; set; } = 96;

    /// <summary>How many updates it waits below before rising again.</summary>
    public int WaitBeforeRising { get; set; } = 129;

    /// <summary>Where a fireball leaves from when it faces right, across from its middle, in pixels.</summary>
    public int MuzzleAcross { get; set; } = 12;

    /// <summary>How far above its middle a fireball leaves from, in pixels.</summary>
    public int MuzzleUp { get; set; } = 28;

    /// <summary>The upward speed a fireball leaves with, as a number of pixels.</summary>
    public double FireballRise { get; set; } = 961.0 / 256;

    /// <summary>
    /// The sound of each fireball it spits, by name: heard though the room has no place for the fireball.
    /// </summary>
    public string SpitSound { get; set; } = "";
}
