using Engine.Actors;
using Engine.Shared;
using Engine.Tests;
using Engine.World.Objects;
using Game.Data;

namespace Game.Tests.Glitches;

/// <summary>
/// The grey door of the hall of the golden statue at the way into Tourian, which shuts behind Samus as she comes in
/// from the hallway. On the cartridge it waits for the statue to finish: once the guardians rest, whatever bosses are
/// beaten, it can be shot open again, so a player who has not beaten all four can leave the way they came.
/// </summary>
public sealed class StatueHallDoorChecks
{
    private const string Hall = "rooms/crateria/statues.room";

    /// <summary>Long enough for every beaten boss's guardian to be let go and the hall to settle.</summary>
    private const int Updates = 2400;

    /// <summary>
    /// With none, one or three of the four bosses beaten, the door that shut behind Samus is held shut while the
    /// guardians glow, and is no longer held once they rest: she is not shut in (the reported softlock).
    /// </summary>
    [Check]
    public void TheDoorBackIsLetGoOnceTheStatueRestsWithBossesLeft()
    {
        string[][] beaten = [[], [Bosses.Kraid], [Bosses.Kraid, Bosses.Phantoon, Bosses.Draygon]];
        foreach (string[] bosses in beaten)
        {
            using var play = new GlitchPlay(Hall, PixelPosition.FromWhole(64, 160), Facing.Right);
            foreach (string boss in bosses)
                play.Session.Progress.Record(Bosses.Defeated(boss));
            play.RestartThrough("ToStatuesHallway", Facing.Right);
            Barrier door = play.Room.GetNodeOrNull<Barrier>("GreyCap")
                ?? throw new CheckFailedException("The statue hall has no barrier named \"GreyCap\".");

            string beatenNames = bosses.Length == 0 ? "no boss" : string.Join(", ", bosses);
            bool wasSealed = false;
            for (int update = 0; update < Updates; update++)
            {
                play.Step();
                wasSealed |= door.IsSealed;
            }

            Expect.True(wasSealed, $"With {beatenNames} beaten, the door back was never held shut behind Samus.");
            Expect.False(door.IsSealed, $"With {beatenNames} beaten, the door back is still held shut {Updates} updates after Samus came in.");
            Expect.False(play.Session.Progress.Has(StoryEvents.TourianUnlocked), $"With {beatenNames} beaten, Tourian was unlocked.");
        }
    }
}
