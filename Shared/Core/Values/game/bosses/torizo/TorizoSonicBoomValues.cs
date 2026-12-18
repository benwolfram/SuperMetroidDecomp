namespace Rebirth.Values;

/// <summary>What the data file of a torizo sonic boom gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class TorizoSonicBoomValues : CuedProjectileValues
{
    /// <summary>The speed it gains each update, as a number of pixels.</summary>
    public double Quickening { get; set; } = 0.0625;
}
