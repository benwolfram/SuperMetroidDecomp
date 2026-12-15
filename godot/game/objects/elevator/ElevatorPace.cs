using Rebirth.Values;

namespace Game;

/// <summary>
/// How far an elevator moves each update of a ride: its data's pace each way (<see cref="ElevatorValues"/>), and where
/// its data gives none, its scene's own speed, the cartridge's. VARIA's fast elevators (#3027, Lioran's
/// <c>elevators_speed</c>) are such data: leaving upward and arriving at 3.5 pixels an update, and leaving downward a
/// flat 3 pixels an update for 24 updates once the door's passage is under way.
/// </summary>
public static class ElevatorPace
{
    /// <summary>
    /// How far it moves on an update of leaving, downward as a positive number; <paramref name="updatesIntoDoor"/>
    /// counts the updates since the door's passage got under way, this one included, none before.
    /// </summary>
    public static double Leaving(ElevatorValues values, double speed, bool goesDown, int updatesIntoDoor)
    {
        ArgumentNullException.ThrowIfNull(values);
        if (!goesDown)
            return -(values.LeavingUpSpeed ?? speed);
        return updatesIntoDoor <= (values.LeavingDownUpdatesIntoDoor ?? int.MaxValue) ? values.LeavingDownSpeed ?? speed : 0;
    }

    /// <summary>How far it moves on an update of coming to rest in the room reached, either way.</summary>
    public static double Arriving(ElevatorValues values, double speed)
    {
        ArgumentNullException.ThrowIfNull(values);
        return values.ArrivingSpeed ?? speed;
    }
}
