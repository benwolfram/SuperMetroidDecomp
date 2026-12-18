namespace Rebirth.Values;

/// <summary>What the data file of a cacatac gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class CacatacValues : EnemyValues
{
    /// <summary>How fast a spike thrown straight across or straight up or down flies.</summary>
    public double SpikeSpeed { get; set; } = 2;

    /// <summary>How fast a spike thrown diagonally flies along each axis.</summary>
    public double DiagonalSpikeSpeed { get; set; } = 1.5;

    /// <summary>Out of 256, how many of the numbers that can be drawn set off an attack.</summary>
    public int AttackChances { get; set; } = 3;
}
