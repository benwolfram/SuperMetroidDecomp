namespace Rebirth.Values;

/// <summary>What the data file of an alcoon fireball gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class AlcoonFireballValues
{
    /// <summary>The speed across it loses each update, as a number of pixels.</summary>
    public double Slowing { get; set; } = 0.25;

    /// <summary>The speed across it slows to and keeps.</summary>
    public double SteadySpeed { get; set; } = 2;
}
