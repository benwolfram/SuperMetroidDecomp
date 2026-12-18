namespace Rebirth.Values;

/// <summary>What the data file of a swooper gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class SwooperValues : EnemyValues
{
    /// <summary>How near across Samus must come, in pixels, to set it off.</summary>
    public int Reach { get; set; } = 192;

    /// <summary>How far it travels across each update of a swoop, as a number of pixels.</summary>
    public double AcrossSpeed { get; set; } = 1;

    /// <summary>The downward speed a swoop starts with.</summary>
    public double DiveSpeed { get; set; } = 7;

    /// <summary>
    /// The downward speed a slow swoop starts with; the same as the other for one that never swoops slowly.
    /// </summary>
    public double SlowDiveSpeed { get; set; } = 7;

    /// <summary>The downward speed a swoop loses each update.</summary>
    public double Lift { get; set; } = 0.125;

    /// <summary>The upward speed its climb back starts with.</summary>
    public double ReturnSpeed { get; set; } = 0.00390625;

    /// <summary>The sound of a swoop beginning, by name.</summary>
    public string DiveSound { get; set; } = "";

    /// <summary>The sound of the climb back beginning, by name.</summary>
    public string ReturnSound { get; set; } = "";

    /// <summary>
    /// Whether it shows its idle on every update it stays perched. One that does not goes back to its idle only when a
    /// timeline it is showing finishes, keeping its climb and its flames until then.
    /// </summary>
    public bool IdlesWheneverPerched { get; set; }
}
