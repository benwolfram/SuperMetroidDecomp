namespace Rebirth.Values;

/// <summary>What the data file of a torizo egg gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class TorizoEggValues : CuedProjectileValues
{
    /// <summary>How many updates it bounces before it hatches.</summary>
    public int HatchUpdates { get; set; } = 67;

    /// <summary>The speed it gains each update, falling or charging, as a number of pixels.</summary>
    public double Quickening { get; set; } = 0.1875;

    /// <summary>The speed across a bounce on the floor costs it.</summary>
    public double BounceDrag { get; set; } = 0.125;
}
