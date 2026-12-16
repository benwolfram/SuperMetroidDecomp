using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using static Game.Tests.Glitches.Captures;

namespace Game.Tests.Glitches;

/// <summary>
/// Spinjump buffering out of an elevator's arrival (#4187; Classic #474, https://wiki.supermetroid.run/Spinjump): the
/// jump held through the ride, and the way to spin added after the elevator lets her go.
/// </summary>
public sealed class ElevatorChecks
{
    /// <summary>
    /// An elevator arriving in Blue Brinstar's Morph Ball room, Green Brinstar's main shaft or Lower Norfair's main
    /// hall, Samus on it facing forward as the departure left her, the jump held throughout, and Left added 0, 1, 4 or
    /// 8 updates after the update it lets her go on. The update it lets her go on, and her place on that update and on
    /// each of the 40 after, as she turns and spins up from the elevator, match the original CPU's (#4187,
    /// <c>elevator-spinjump-474.zip</c>, entry <c>elevator-spinjump-474.csv</c>, 12 cases). The probe loaded each room
    /// as the cartridge loads it with the elevator arriving, and put Samus on it as the cartridge's departure leaves
    /// her (Samus command 7); the check's ride is brought in through the elevator's door the same way
    /// (<see cref="ElevatorJourney"/>, <see cref="GlitchPlay.RestartThrough"/>), so that the door she came by does not
    /// take her back. She has the Varia Suit, as the probe's had, so that Lower Norfair's heat does her no harm.
    /// </summary>
    [Check]
    public void SpinJumpsOutOfAnElevatorsArrivalMatchTheCartridge()
    {
        string[] lines = Lines("elevator-spinjump-474.zip", "elevator-spinjump-474.csv");
        string[] header = lines[0].Split(',');
        int Column(string name) => Array.IndexOf(header, name) is var at and >= 0 ? at
            : throw new CheckFailedException($"The capture has no column \"{name}\".");
        (int roomAt, int delayAt, int xAt, int yAt, int alfaAt) = (Column("room"), Column("delay"), Column("x"), Column("y"), Column("alfa"));
        var scenes = new Dictionary<string, (string Scene, string Door)>
        {
            ["9E9F"] = ("rooms/brinstar/morph_ball.room", "ToElevatorToBlueBrinstar"),
            ["9AD9"] = ("rooms/brinstar/green_brinstar_main_shaft.room", "ToGreenBrinstarElevator"),
            ["B236"] = ("rooms/norfair/main_hall.room", "ToLowerNorfairElevator"),
        };
        var failures = new List<string>();
        foreach (var group in lines.Skip(1).Select(line => line.Split(',')).GroupBy(fields => (Room: fields[roomAt], Delay: int.Parse(fields[delayAt], System.Globalization.CultureInfo.InvariantCulture))))
        {
            string[][] rows = [.. group];
            int released = Enumerable.Range(1, rows.Length - 1).First(at => rows[at][alfaAt] == "E695" && rows[at - 1][alfaAt] != "E695");
            (string scene, string door) = scenes[group.Key.Room];
            using var play = new GlitchPlay(scene, PixelPosition.FromWhole(64, 64), Facing.Right);
            Samus samus = play.Samus;
            samus.Inventory.Grant(Game.Data.Equipment.VariaSuit);
            var journey = ElevatorJourney.Of(play.Session);
            journey.Begin(goesDown: true);
            journey.PassDoor();
            samus.ChangeState(new RidingElevatorState());
            play.RestartThrough(door, Facing.Right);
            play.HoldAlready(GameAction.Jump);

            int? letGo = null;
            string label = $"{group.Key.Room} delay {group.Key.Delay}";
            for (int update = 0; update < rows.Length; update++)
            {
                bool left = letGo is { } at && update >= at + 1 + group.Key.Delay;
                play.Step(left ? [GameAction.Jump, GameAction.Left] : [GameAction.Jump]);
                if (letGo is null && samus.State is not RidingElevatorState)
                {
                    letGo = update;
                    if (update != released)
                    {
                        failures.Add($"{label}: let go on update {update}, the cartridge's on {released}");
                        break;
                    }
                }

                if (letGo is null)
                    continue;
                string actual = $"{Hex(samus.Position.X.Whole)}{Hex(samus.Position.X.Fraction)},{Hex(samus.Position.Y.Whole)}{Hex(samus.Position.Y.Fraction)}";
                string expected = $"{rows[update][xAt]},{rows[update][yAt]}";
                if (actual != expected)
                {
                    failures.Add($"{label} update {update} ({update - released} after the release): x,y expected {expected}, got {actual}, in {samus.State.GetType().Name}");
                    break;
                }
            }

            if (letGo is null)
                failures.Add($"{label}: never let go in {rows.Length} updates");
        }

        Expect.Equal(0, failures.Count, string.Join("; ", failures));
    }

    /// <summary>
    /// The heat of Lower Norfair's main hall over an elevator's arrival there, Samus with no heat suit and 99 energy,
    /// nothing held: her energy on every update of the ride and the ten after it lets her go matches the original CPU's
    /// (#4366, <c>elevator-spinjump-474.zip</c>, entry <c>elevator-heat-4366.csv</c>). The heat gathers through the
    /// ride and is taken all at once on the update she is let go, as the cartridge's ride leaves out the handler that
    /// takes her periodic damage. The probe was #4187's, with the room's palette effects, which carry its heat.
    /// </summary>
    [Check]
    public void ARidesHeatIsTakenAsTheElevatorLetsHerGoAsOnTheCartridge()
    {
        string[] lines = Lines("elevator-spinjump-474.zip", "elevator-heat-4366.csv");
        string[] header = lines[0].Split(',');
        int healthAt = Array.IndexOf(header, "health") is var at and >= 0 ? at : throw new CheckFailedException("The capture has no column \"health\".");
        using var play = new GlitchPlay("rooms/norfair/main_hall.room", PixelPosition.FromWhole(64, 64), Facing.Right);
        Samus samus = play.Samus;
        samus.Inventory.SetCapacity(Game.Data.Amounts.Energy, 99);
        samus.Inventory.Fill(Game.Data.Amounts.Energy);
        var journey = ElevatorJourney.Of(play.Session);
        journey.Begin(goesDown: true);
        journey.PassDoor();
        samus.ChangeState(new RidingElevatorState());
        play.RestartThrough("ToLowerNorfairElevator", Facing.Right);
        string[][] rows = [.. lines.Skip(1).Select(line => line.Split(','))];
        for (int update = 0; update < rows.Length; update++)
        {
            play.Step();
            int energy = samus.Inventory.Amount(Game.Data.Amounts.Energy);
            Expect.Equal(int.Parse(rows[update][healthAt], System.Globalization.CultureInfo.InvariantCulture), energy, $"update {update}: energy, in {samus.State.GetType().Name}");
            if (energy == 0)
                break;
        }
    }
}
