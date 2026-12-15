using Engine.Actors;
using Engine.Core;
using Engine.Shared;
using Engine.Tests;
using Engine.World;

namespace Game.Tests.Glitches;

/// <summary>
/// Super Metroid Redux's faster elevators as an option of the project's mod <c>redux</c>, ELEVATOR SPEED: how far the
/// elevator moves each update of a ride, given in its data.
/// </summary>
public sealed class ReduxElevatorSpeedChecks
{
    /// <summary>The project's mod of Super Metroid Redux, with its elevator speed on and its other options off.</summary>
    private static readonly ProjectMod Speed = new("redux", "elevator_speed");

    /// <summary>The project's mod of Super Metroid Redux, with its elevator speed off.</summary>
    private static readonly ProjectMod Without = new("redux", "one_shot_doors");

    /// <summary>
    /// A ride down from Crateria's Green Brinstar elevator to Green Brinstar's main shaft: with the option, the elevator
    /// leaves at 2 pixels an update, at 1 for each of the 48 updates it goes on behind its door, and comes to rest at
    /// 2.5, as Redux's ($A3:9581, $A3:95D1); without it at the cartridge's 1.5 throughout.
    /// </summary>
    [Check]
    public void ReduxsElevatorsRideFaster()
    {
        Ride redux = RideDown(Speed);
        Expect.Equal("2", Paces(redux.Leaving), "leaving with the option");
        Expect.Equal("1", Paces(redux.IntoDoor), "behind the door with the option");
        Expect.Equal(48, redux.IntoDoor.Count, "the updates behind the door with the option");
        Expect.Equal("2.5", Paces(redux.Arriving), "arriving with the option");

        Ride stock = RideDown(Without);
        Expect.Equal("1.5", Paces(stock.Leaving), "leaving without the option");
        Expect.Equal("1.5", Paces(stock.IntoDoor), "behind the door without the option");
        Expect.Equal(48, stock.IntoDoor.Count, "the updates behind the door without the option");
        Expect.Equal("1.5", Paces(stock.Arriving), "arriving without the option");
        Expect.True(redux.Leaving.Count < stock.Leaving.Count, $"the ride down reaches its door sooner: {redux.Leaving.Count} updates against {stock.Leaving.Count}");
    }

    /// <summary>
    /// The player's fast elevators win over the option: the same ride leaves at a flat 3 pixels an update, stops 24
    /// updates behind the door, and comes to rest at 3.5, with the option on or off.
    /// </summary>
    [Check]
    public void FastElevatorsWinOverTheOption()
    {
        foreach (ProjectMod mod in new[] { Speed, Without })
        {
            Ride fast = RideDown(mod, Game.Settings.PlayerSettings.FastElevators);
            string label = mod == Speed ? "with the option" : "without it";
            Expect.Equal("3", Paces(fast.Leaving), $"leaving {label}");
            Expect.Equal(string.Join(",", Enumerable.Repeat("3", 24).Concat(Enumerable.Repeat("0", 24))),
                string.Join(",", fast.IntoDoor.Select(step => step.ToString(System.Globalization.CultureInfo.InvariantCulture))), $"behind the door {label}");
            Expect.Equal("3.5", Paces(fast.Arriving), $"arriving {label}");
        }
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
    /// Rides the Green Brinstar elevator down with <paramref name="mod"/> laid and <paramref name="settingsOn"/> on: how
    /// far it moved on each update of leaving before the door, behind it, and of coming to rest in the room reached.
    /// </summary>
    private static Ride RideDown(ProjectMod mod, params Game.Settings.FlagSetting[] settingsOn)
    {
        using var play = new GlitchPlay("res://game/rooms/crateria/green_brinstar_elevator.tscn", PixelPosition.FromWhole(128, 136), Facing.Right,
            projectMods: [mod], tasSync: false, settingsOn: settingsOn);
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
