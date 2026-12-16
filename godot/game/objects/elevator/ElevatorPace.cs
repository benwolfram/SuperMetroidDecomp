namespace Game;

/// <summary>
/// How far an elevator moves each update of a ride: the cartridge's own speed every way, or fast (#3027), as Super Metroid
/// Redux's do ($A3:9581 to $A3:95EB): 2.5 pixels an update leaving upward and arriving either way; and leaving downward 2
/// before the door's wait begins and 1 through it.
/// </summary>
public static class ElevatorPace
{
    /// <summary>The fast elevators' speed leaving upward and arriving, in pixels an update.</summary>
    public const double FastSpeed = 2.5;

    /// <summary>The fast elevators' step leaving downward, in pixels an update.</summary>
    public const double FastDownStep = 2;

    /// <summary>The fast elevators' step leaving downward while the door waits, in pixels an update.</summary>
    public const double FastDownStepIntoDoor = 1;

    /// <summary>
    /// How far it moves on an update of leaving, downward as a positive number: at <paramref name="speed"/>, the
    /// cartridge's, or fast; <paramref name="intoDoor"/> says the door it leads to has been reached and waits.
    /// </summary>
    public static double Leaving(double speed, bool fast, bool goesDown, bool intoDoor)
    {
        if (!fast)
            return goesDown ? speed : -speed;
        if (!goesDown)
            return -FastSpeed;
        return intoDoor ? FastDownStepIntoDoor : FastDownStep;
    }

    /// <summary>How far it moves on an update of coming to rest in the room reached, either way.</summary>
    public static double Arriving(double speed, bool fast) => fast ? FastSpeed : speed;
}
