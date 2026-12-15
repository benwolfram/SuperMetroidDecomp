namespace Rebirth.Values;

/// <summary>What the data file of an elevator gives it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ElevatorValues : RoomObjectValues
{
    /// <summary>How far it moves each update of leaving upward, in pixels.</summary>
    public double LeavingUpSpeed { get; set; } = 1.5;

    /// <summary>How far it moves each update of leaving downward until its door's wait begins, in pixels.</summary>
    public double LeavingDownSpeed { get; set; } = 1.5;

    /// <summary>
    /// How far it moves each update of leaving downward while its door waits, in pixels. One leaving upward holds still
    /// from the update its door is reached.
    /// </summary>
    public double LeavingDownSpeedIntoDoor { get; set; } = 1.5;

    /// <summary>How far it moves each update of coming to rest in the room reached, either way, in pixels.</summary>
    public double ArrivingSpeed { get; set; } = 1.5;
}
