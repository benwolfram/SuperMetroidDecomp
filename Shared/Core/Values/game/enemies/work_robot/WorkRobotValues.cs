namespace Rebirth.Values;

/// <summary>What the data file of a work robot gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class WorkRobotValues : EnemyValues
{
    /// <summary>The downward speed a powered one gains each update in the air, as a number of pixels.</summary>
    public double Gravity { get; set; } = 0.5;

    /// <summary>How far its touch pushes Samus away from its middle, in pixels.</summary>
    public int TouchPush { get; set; } = 4;

    /// <summary>The fewest updates between lasers; by chance up to 31 more.</summary>
    public int LaserCooldown { get; set; } = 16;

    /// <summary>How many updates turning round adds to its cooldown.</summary>
    public int TurnDelay { get; set; } = 8;

    /// <summary>How many updates being shot adds to its cooldown.</summary>
    public int RecoilDelay { get; set; } = 64;

    /// <summary>How far in front of its middle its lasers leave from, in pixels.</summary>
    public int MuzzleAhead { get; set; } = 4;

    /// <summary>How far above its middle its lasers leave from, in pixels.</summary>
    public int MuzzleAbove { get; set; } = 16;

    /// <summary>How fast a slanting laser rises or falls, as a number of pixels an update.</summary>
    public double LaserSlantSpeed { get; set; } = 0.5;

    /// <summary>The sound of its step, by name, heard only from where its steps can be heard.</summary>
    public string FootstepSound { get; set; } = "";

    /// <summary>The sound of its laser, by name, heard only from where its lasers can be heard.</summary>
    public string LaserSound { get; set; } = "";
    /// <summary>The steps of its glow; none for one without power.</summary>
    public ColourStepsData? Glow { get; set; }
}
