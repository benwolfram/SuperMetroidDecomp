namespace Rebirth.Values;

/// <summary>What the data file of a rio gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class RioValues : EnemyValues
{
    /// <summary>How near across Samus must come, in pixels, to set it off.</summary>
    public int Reach { get; set; } = 160;

    /// <summary>How far it travels across each update of a swoop, as a number of pixels.</summary>
    public double AcrossSpeed { get; set; } = 1.5;

    /// <summary>The downward speed a swoop starts with.</summary>
    public double DiveSpeed { get; set; } = 5.5;

    /// <summary>The downward speed a swoop loses each update.</summary>
    public double Lift { get; set; } = 0.09375;

    /// <summary>The upward speed its climb back starts with.</summary>
    public double ReturnSpeed { get; set; } = 0.00390625;

    /// <summary>
    /// The sound of a swoop beginning, by name: heard only from one inside the window in which enemies take turns.
    /// </summary>
    public string DiveSound { get; set; } = "";
}
