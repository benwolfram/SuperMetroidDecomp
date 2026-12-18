namespace Rebirth.Values;

/// <summary>What the data file of an eye door eye gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class EyeDoorEyeValues : EnemyValues
{
    /// <summary>How many missiles destroy it.</summary>
    public int HitsToDestroy { get; set; } = 3;

    /// <summary>The sound of a missile hurting it.</summary>
    public string HitSound { get; set; } = "";

    /// <summary>The sound of a shot that does nothing to it.</summary>
    public string DudSound { get; set; } = "";

    /// <summary>The sound of it spitting.</summary>
    public string SpitSound { get; set; } = "";

    /// <summary>The effect of the smoke a hit knocks out of it.</summary>
    public string SmokeEffect { get; set; } = "";

    /// <summary>The effect of the puff of smoke of its destruction.</summary>
    public string PuffEffect { get; set; } = "";
    /// <summary>How near in blocks Samus wakes it.</summary>
    public Point WakeReach { get; set; } = new();

    /// <summary>How near in blocks Samus is in front of it.</summary>
    public Point InFrontReach { get; set; } = new();

    /// <summary>How near in blocks Samus makes it pulse.</summary>
    public Point PulseReach { get; set; } = new();

    /// <summary>Where its spit leaves it, facing each way.</summary>
    public EyeDoorSidesData SpitFrom { get; set; } = new();

    /// <summary>Where its sweat leaves it.</summary>
    public Point SweatFrom { get; set; } = new();

    /// <summary>The speeds its sweat is launched at.</summary>
    public EyeDoorLaunchData SweatLaunch { get; set; } = new();

    /// <summary>Where its smoke is scattered.</summary>
    public ScatterData Smoke { get; set; } = new();

    /// <summary>Where its puff is shown.</summary>
    public Point PuffAt { get; set; } = new();
}
