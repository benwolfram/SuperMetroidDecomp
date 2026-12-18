namespace Rebirth.Values;

/// <summary>What the data file of a torizo drool gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class TorizoDroolValues : CuedProjectileValues
{
    /// <summary>The downward speed it gains each update, as a number of pixels.</summary>
    public double Gravity { get; set; } = 0.0625;

    /// <summary>The speed across it loses each update.</summary>
    public double Drag { get; set; } = 0.015625;

    /// <summary>The speed across it is left with once the drag has carried it past rest.</summary>
    public double Drift { get; set; } = 0.01171875;
}
