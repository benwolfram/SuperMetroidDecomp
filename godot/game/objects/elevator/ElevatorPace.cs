namespace Game;

/// <summary>
/// How far an elevator moves each update of a ride: as its data gives for each stage, the cartridge's 1.5 pixels at
/// every one where a mod gives none, or VARIA's fast elevators (#3027, Lioran's <c>elevators_speed</c>), which win over
/// its data: leaving upward and arriving either way at 3.5 pixels an update (the whole part of the step 3 in place of
/// 1, its half kept), and leaving downward a flat 3 pixels an update, which goes on for 24 updates once the door's
/// passage is under way and then stops, as the patch's own count has it.
/// </summary>
/// <remarks>
/// A ride down goes on behind its door for the door's wait, and its data gives that stage its own speed, so that a mod
/// can have elevators leave downward slower once the door's passage is under way. A ride up holds still from the update
/// its door is reached.
/// </remarks>
public static class ElevatorPace
{
    /// <summary>The fast elevators' speed leaving upward and arriving, in pixels an update.</summary>
    public const double FastSpeed = 3.5;

    /// <summary>The fast elevators' flat step leaving downward, in pixels an update.</summary>
    public const double FastDownStep = 3;

    /// <summary>How many updates a fast elevator going down still moves once the door's passage is under way.</summary>
    public const int FastDownUpdatesIntoDoor = 24;

    /// <summary>
    /// How far it moves on an update of leaving, downward as a positive number: at the speeds <paramref name="pace"/>
    /// gives, or fast; <paramref name="updatesIntoDoor"/> counts the updates since the door's passage got under way,
    /// this one included, none before.
    /// </summary>
    public static double Leaving(ElevatorValues pace, bool fast, bool goesDown, int updatesIntoDoor)
    {
        ArgumentNullException.ThrowIfNull(pace);
        if (!fast)
        {
            if (!goesDown)
                return -pace.LeavingUpSpeed;
            return updatesIntoDoor > 0 ? pace.LeavingDownSpeedIntoDoor : pace.LeavingDownSpeed;
        }

        if (!goesDown)
            return -FastSpeed;
        return updatesIntoDoor <= FastDownUpdatesIntoDoor ? FastDownStep : 0;
    }

    /// <summary>How far it moves on an update of coming to rest in the room reached, either way.</summary>
    public static double Arriving(ElevatorValues pace, bool fast)
    {
        ArgumentNullException.ThrowIfNull(pace);
        return fast ? FastSpeed : pace.ArrivingSpeed;
    }
}
