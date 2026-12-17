using Engine.Actors;
using Engine.Core;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Tests.Glitches;

namespace Game.Tests;

/// <summary>The pace of an elevator's ride, the cartridge's and the fast elevators', which are Super Metroid Redux's (#3027).</summary>
public sealed class ElevatorPaceChecks
{
    [Check]
    public void TheCartridgesPaceIsItsOwnSpeedEveryWay()
    {
        Expect.Equal(1.5, ElevatorPace.Leaving(1.5, fast: false, goesDown: true, intoDoor: false));
        Expect.Equal(1.5, ElevatorPace.Leaving(1.5, fast: false, goesDown: true, intoDoor: true));
        Expect.Equal(-1.5, ElevatorPace.Leaving(1.5, fast: false, goesDown: false, intoDoor: false));
        Expect.Equal(1.5, ElevatorPace.Arriving(1.5, fast: false));
    }

    [Check]
    public void FastElevatorsMoveAsReduxs()
    {
        Expect.Equal(-2.5, ElevatorPace.Leaving(1.5, fast: true, goesDown: false, intoDoor: false));
        Expect.Equal(2.5, ElevatorPace.Arriving(1.5, fast: true));
        Expect.Equal(2.0, ElevatorPace.Leaving(1.5, fast: true, goesDown: true, intoDoor: false));
        Expect.Equal(1.0, ElevatorPace.Leaving(1.5, fast: true, goesDown: true, intoDoor: true));
    }

    /// <summary>
    /// A ride down from Crateria's Green Brinstar elevator to Green Brinstar's main shaft: fast, the elevator leaves at 2
    /// pixels an update, at 1 for each of the 48 updates it goes on behind its door, and comes to rest at 2.5; otherwise at
    /// the cartridge's 1.5 throughout.
    /// </summary>
    [Check]
    public void AFastRideDownReachesItsDoorSooner()
    {
        Ride fast = RideDown(Game.Settings.PlayerSettings.FastElevators), own = RideDown();
        Expect.Equal("2 1 2.5", $"{Paces(fast.Leaving)} {Paces(fast.IntoDoor)} {Paces(fast.Arriving)}", "fast: leaving, behind the door and arriving");
        Expect.Equal("1.5 1.5 1.5", $"{Paces(own.Leaving)} {Paces(own.IntoDoor)} {Paces(own.Arriving)}", "the cartridge's");
        Expect.Equal((48, 48), (fast.IntoDoor.Count, own.IntoDoor.Count), "the updates behind the door");
        Expect.True(fast.Leaving.Count < own.Leaving.Count, $"{fast.Leaving.Count} updates against {own.Leaving.Count}");
    }

    /// <summary>How far the elevator moved on each update of a ride's stages, in pixels.</summary>
    private sealed record Ride(List<double> Leaving, List<double> IntoDoor, List<double> Arriving);

    /// <summary>
    /// The average pace of <paramref name="steps"/> over each pair of updates, the cartridge's 1.5 being a step of 1 and
    /// one of 2, each pair's written once where all agree.
    /// </summary>
    private static string Paces(List<double> steps)
    {
        Expect.True(steps.Count >= 2, "the stage lasts two updates");
        var paces = new SortedSet<double>();
        for (int at = 0; at + 1 < steps.Count; at += 2)
            paces.Add((steps[at] + steps[at + 1]) / 2);
        return string.Join("/", paces.Select(pace => pace.ToString(System.Globalization.CultureInfo.InvariantCulture)));
    }

    /// <summary>
    /// Rides the Green Brinstar elevator down with <paramref name="settingsOn"/> on: how
    /// far it moved on each update of leaving before the door, behind it, and of coming to rest in the room reached.
    /// </summary>
    private static Ride RideDown(params Game.Settings.FlagSetting[] settingsOn)
    {
        using var play = new GlitchPlay("rooms/crateria/green_brinstar_elevator.room", PixelPosition.FromWhole(128, 136), Facing.Right,
            tasSync: false, settingsOn: settingsOn);
        Samus samus = play.Samus;
        var journey = ElevatorJourney.Of(play.Session);
        Elevator elevator = play.Room.Objects.OfType<Elevator>().Single();
        samus.ChangeState(new RidingElevatorState());
        journey.Begin(goesDown: true);
        var ride = new Ride([], [], []);
        double y = elevator.Position.Y.ToNumber();
        for (int update = 0; update < 1000; update++)
        {
            bool wasInPlay = play.Session.Mode is PlayingMode;
            play.Step();
            if (play.Session.Mode is not PlayingMode playing)
            {
                // The door's wait: the elevator left behind moves on until the passage begins. On the update the door is
                // reached it took its turn before Samus's step down met the door, as one of leaving.
                if (play.Session.Mode is Game.DoorTransitionMode { PassageBegun: false })
                {
                    (wasInPlay ? ride.Leaving : ride.IntoDoor).Add(elevator.Position.Y.ToNumber() - y);
                    y = elevator.Position.Y.ToNumber();
                }

                continue;
            }

            if (playing.Room.Objects.OfType<Elevator>().Single() is var now && now != elevator)
            {
                // The elevator of the room reached, set at the height rides arrive at.
                elevator = now;
                y = elevator.Position.Y.ToNumber();
                continue;
            }

            double step = elevator.Position.Y.ToNumber() - y;
            y = elevator.Position.Y.ToNumber();
            if (journey.Status == ElevatorJourney.Stage.Leaving)
                ride.Leaving.Add(step);
            else if (journey.Status == ElevatorJourney.Stage.Returning)
                ride.Arriving.Add(Math.Abs(step));
            else if (journey.Status == ElevatorJourney.Stage.None)
                return ride;
        }

        throw new CheckFailedException("The ride never ended.");
    }
}

/// <summary>The elevator pad's slow blink in place of the cartridge's strobe.</summary>
public sealed class ElevatorLightChecks
{
    private static readonly FrameTimeline Cartridge = new(
        [new("objects/elevator/elevator_pad_unlit.png", 2, []), new("objects/elevator/elevator_pad_lit.png", 2, [])], 0);

    [Check]
    public void ThePadBlinksLitFirstForHalfASecondEach()
    {
        FrameTimeline blink = ElevatorLight.SlowBlink(Cartridge);
        Expect.Equal("objects/elevator/elevator_pad_lit.png", blink.Steps[0].Picture);
        Expect.Equal("objects/elevator/elevator_pad_unlit.png", blink.Steps[1].Picture);
        Expect.Equal(30, blink.Steps[0].Updates);
        Expect.Equal(30, blink.Steps[1].Updates);
        Expect.Equal(0, blink.LoopsTo ?? -1);
    }
}
