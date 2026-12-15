namespace Rebirth.Values;

/// <summary>
/// What the data file of an elevator gives it: how far it moves each update of a ride, each way. Where a pace is not
/// given, the elevator moves at its scene's own speed, as the cartridge's do; a mod gives them to change the ride, as
/// VARIA's fast elevators do (#3027).
/// </summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ElevatorValues : RoomObjectValues
{
    /// <summary>Pixels an update it moves leaving upward.</summary>
    public double? LeavingUpSpeed { get; set; }

    /// <summary>Pixels an update it moves leaving downward.</summary>
    public double? LeavingDownSpeed { get; set; }

    /// <summary>How many updates of the door's passage a ride leaving downward still moves, then stops; on through the passage where not given.</summary>
    public int? LeavingDownUpdatesIntoDoor { get; set; }

    /// <summary>Pixels an update it moves coming to rest in the room the ride reaches, either way.</summary>
    public double? ArrivingSpeed { get; set; }
}
