namespace Rebirth.Values;

/// <summary>What the data file of a torizo super missile gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class TorizoSuperMissileValues : CuedProjectileValues
{
    /// <summary>The speed it is thrown at, in pixels an update.</summary>
    public int ThrowSpeed { get; set; } = 4;

    /// <summary>The downward speed it gains each update, as a number of pixels.</summary>
    public double Gravity { get; set; } = 0.0625;
}
