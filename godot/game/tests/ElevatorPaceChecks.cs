using Engine.Shared;
using Engine.Tests;
using Game.Tests.Glitches;
using Rebirth.Values;

namespace Game.Tests;

/// <summary>The pace of an elevator's ride: its scene's speed, the cartridge's, and the paces its data gives, as VARIA's fast elevators do (#3027).</summary>
public sealed class ElevatorPaceChecks
{
    /// <summary>The VARIA Tweaks mod's fast elevators' data.</summary>
    private static readonly ElevatorValues Fast = new()
    {
        LeavingUpSpeed = 3.5, LeavingDownSpeed = 3, LeavingDownUpdatesIntoDoor = 24, ArrivingSpeed = 3.5,
    };

    [Check]
    public void WithNoPaceInItsDataItMovesAtItsOwnSpeedEveryWay()
    {
        var own = new ElevatorValues();
        Expect.Equal(1.5, ElevatorPace.Leaving(own, 1.5, goesDown: true, updatesIntoDoor: 0));
        Expect.Equal(1.5, ElevatorPace.Leaving(own, 1.5, goesDown: true, updatesIntoDoor: 40));
        Expect.Equal(-1.5, ElevatorPace.Leaving(own, 1.5, goesDown: false, updatesIntoDoor: 0));
        Expect.Equal(1.5, ElevatorPace.Arriving(own, 1.5));
    }

    [Check]
    public void FastElevatorsGoUpAndArriveAtThreeAndAHalfAndDownAtThreeFor24UpdatesIntoTheDoor()
    {
        Expect.Equal(-3.5, ElevatorPace.Leaving(Fast, 1.5, goesDown: false, updatesIntoDoor: 0));
        Expect.Equal(3.5, ElevatorPace.Arriving(Fast, 1.5));
        Expect.Equal(3.0, ElevatorPace.Leaving(Fast, 1.5, goesDown: true, updatesIntoDoor: 0));
        Expect.Equal(3.0, ElevatorPace.Leaving(Fast, 1.5, goesDown: true, updatesIntoDoor: 24));
        Expect.Equal(0.0, ElevatorPace.Leaving(Fast, 1.5, goesDown: true, updatesIntoDoor: 25));
    }

    [Check]
    public void TheVariaTweaksFastElevatorsLayTheFastPaceOverTheElevatorsData()
    {
        var own = new ElevatorValues();
        using (var stock = new GlitchPlay(Floor(), PixelPosition.FromWhole(64, 176), Facing.Right, tasSync: false))
            stock.Session.Content.ReadData("objects/elevator.json", own.Deserialize);
        Expect.True(own.LeavingUpSpeed is null && own.ArrivingSpeed is null, "the game's own elevator gives no pace");

        using var play = new GlitchPlay(Floor(), PixelPosition.FromWhole(64, 176), Facing.Right,
            projectMods: [new ProjectMod("varia_tweaks", "fast_elevators")], tasSync: false);
        var laid = new ElevatorValues();
        play.Session.Content.ReadData("objects/elevator.json", laid.Deserialize);
        Expect.Equal(Fast.LeavingUpSpeed, laid.LeavingUpSpeed);
        Expect.Equal(Fast.LeavingDownSpeed, laid.LeavingDownSpeed);
        Expect.Equal(Fast.LeavingDownUpdatesIntoDoor, laid.LeavingDownUpdatesIntoDoor);
        Expect.Equal(Fast.ArrivingSpeed, laid.ArrivingSpeed);
        Expect.True(laid.Timelines is { Count: > 0 }, "the elevator's own data is kept under the pace");
    }

    /// <summary>A small room to play in.</summary>
    private static GlitchRoom Floor() => GlitchRoom.Open("elevator_pace", 16, 16, (_, row) => row >= 14);
}
