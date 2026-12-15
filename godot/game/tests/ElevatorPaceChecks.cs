using Engine.Tests;

namespace Game.Tests;

/// <summary>The pace of an elevator's ride, the cartridge's, one its data gives, and VARIA's fast elevators (#3027).</summary>
public sealed class ElevatorPaceChecks
{
    /// <summary>Super Metroid Redux's pace, as its option ELEVATOR SPEED gives it.</summary>
    private static readonly ElevatorValues Redux = new() { LeavingUpSpeed = 2.5, LeavingDownSpeed = 2, LeavingDownSpeedIntoDoor = 1, ArrivingSpeed = 2.5 };

    [Check]
    public void TheCartridgesPaceIsItsOwnSpeedEveryWay()
    {
        var stock = new ElevatorValues();
        Expect.Equal(1.5, ElevatorPace.Leaving(stock, fast: false, goesDown: true, updatesIntoDoor: 0));
        Expect.Equal(1.5, ElevatorPace.Leaving(stock, fast: false, goesDown: true, updatesIntoDoor: 40));
        Expect.Equal(-1.5, ElevatorPace.Leaving(stock, fast: false, goesDown: false, updatesIntoDoor: 0));
        Expect.Equal(1.5, ElevatorPace.Arriving(stock, fast: false));
    }

    [Check]
    public void ItsDataGivesEachStageItsOwnSpeed()
    {
        Expect.Equal(-2.5, ElevatorPace.Leaving(Redux, fast: false, goesDown: false, updatesIntoDoor: 0));
        Expect.Equal(2.0, ElevatorPace.Leaving(Redux, fast: false, goesDown: true, updatesIntoDoor: 0));
        Expect.Equal(1.0, ElevatorPace.Leaving(Redux, fast: false, goesDown: true, updatesIntoDoor: 1));
        Expect.Equal(1.0, ElevatorPace.Leaving(Redux, fast: false, goesDown: true, updatesIntoDoor: 48));
        Expect.Equal(2.5, ElevatorPace.Arriving(Redux, fast: false));
    }

    [Check]
    public void FastElevatorsGoUpAndArriveAtThreeAndAHalfAndDownAtThreeFor24UpdatesIntoTheDoor()
    {
        foreach (ElevatorValues pace in new[] { new ElevatorValues(), Redux })
        {
            Expect.Equal(-3.5, ElevatorPace.Leaving(pace, fast: true, goesDown: false, updatesIntoDoor: 0));
            Expect.Equal(3.5, ElevatorPace.Arriving(pace, fast: true));
            Expect.Equal(3.0, ElevatorPace.Leaving(pace, fast: true, goesDown: true, updatesIntoDoor: 0));
            Expect.Equal(3.0, ElevatorPace.Leaving(pace, fast: true, goesDown: true, updatesIntoDoor: 24));
            Expect.Equal(0.0, ElevatorPace.Leaving(pace, fast: true, goesDown: true, updatesIntoDoor: 25));
        }
    }
}
