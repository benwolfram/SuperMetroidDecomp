namespace Rebirth.Values;

/// <summary>What the data file of a pirate claw gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class PirateClawValues
{
    /// <summary>The speed it loses each update going out, and gains coming back, as a number of pixels.</summary>
    public double SpeedChange { get; set; } = 0.125;

    /// <summary>How far it sinks each update, in pixels.</summary>
    public int Sink { get; set; } = 1;
}
