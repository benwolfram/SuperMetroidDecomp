namespace Rebirth.Values;

/// <summary>What the data file of a torizo orb gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class TorizoOrbValues : CuedProjectileValues
{
    /// <summary>The downward speed it gains each update, as a number of pixels.</summary>
    public double Gravity { get; set; } = 0.0703125;

    /// <summary>Whether it bounces rather than bursting at once.</summary>
    public bool Bounces { get; set; }

    /// <summary>The speed across a bounce on the floor costs it.</summary>
    public double BounceDrag { get; set; } = 0.25;
}
