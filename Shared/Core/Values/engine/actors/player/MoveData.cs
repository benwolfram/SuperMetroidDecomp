namespace Rebirth.Values;

/// <summary>How the player gains and loses speed across in one state of moving.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class MoveData
{
    /// <summary>The speed gained each update, in pixels.</summary>
    public double Acceleration { get; set; }

    /// <summary>The speed gained no more than.</summary>
    public double TopSpeed { get; set; }

    /// <summary>The speed lost each update once nothing moves the player on.</summary>
    public double Deceleration { get; set; }
}
