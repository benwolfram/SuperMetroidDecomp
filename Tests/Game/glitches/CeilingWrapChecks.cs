using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Godot;

namespace Game.Tests.Glitches;

/// <summary>
/// The Speedless Speedway (Classic #410): Wave shots fired angled at Frog Speedway's ceiling, whose horizontal scan runs
/// past the ceiling and, in the room's right half, reads its top rows halfway through their blocks, where it finds
/// respawning shot blocks: each update a shot reads one, a room object is raised that lives out the block's breaking and
/// regrowing, so the room's 40 places fill, and with all of them held the Speed Booster blocks are as air. The speedrun
/// wiki: "Fire angled shots at the ceiling while holding left against the first Speed Booster block, and you can
/// simply walk through" (https://wiki.supermetroid.run/Frog_Speedway).
/// </summary>
public sealed class CeilingWrapChecks
{
    /// <summary>The Frog Speedway's scene.</summary>
    private const string FrogSpeedway = "rooms/norfair/frog_speedway.room";

    /// <summary>
    /// Classic's original-CPU Speedway traces (<c>frog-runtime-410.csv</c>, <c>frog-success-run-410.csv</c>,
    /// <c>frog-success-walk-410.csv</c>): Samus standing in Frog Speedway at (1237, 139) aiming up and left, the view at
    /// (1109, 0), holding fire, left and the angle up, and the run in two of them, every update, with Wave and Spazer
    /// (the beam word 5) or Wave, Ice and Plasma (11), and no enemy, as the probe ran none. Her place to its part of a
    /// pixel, the room's places held and the view's left edge match the original CPU's on every update: the places fill
    /// as her shots read the ceiling, she runs through the Speed Booster blocks with all 40 held, and with Wave and
    /// Spazer she is stopped at 842 as places are given back; the cartridge's pose numbers have no counterpart here.
    /// </summary>
    [Check]
    public void TheSpeedlessSpeedwayMatchesTheCartridge()
    {
        var cases = new (string Fixture, string[] Beams, bool Runs, int Updates, int EndsAt)[]
        {
            ("frog-runtime-410.csv", [Equipment.WaveBeam, Equipment.Spazer], true, 900, 842),
            ("frog-success-run-410.csv", [Equipment.WaveBeam, Equipment.IceBeam, Equipment.PlasmaBeam], true, 349, 799),
            ("frog-success-walk-410.csv", [Equipment.WaveBeam, Equipment.IceBeam, Equipment.PlasmaBeam], false, 412, 799),
        };
        var failures = new List<string>();
        foreach ((string fixture, string[] beams, bool runs, int updates, int endsAt) in cases)
        {
            // frame,x,subx,y,pose,slots,camera
            string[][] native = [.. File.ReadLines(Captures.Fixture(fixture)).Skip(1).Select(line => line.Split(','))];
            Expect.Equal(updates, native.Length, $"{fixture}: the trace's updates");
            using var play = new GlitchPlay(FrogSpeedway, PixelPosition.FromWhole(1237, 139), Facing.Left, viewAt: (1109, 0));
            Samus samus = play.Samus;

            // The original CPU's probe ran Samus, her shots and the room's objects, and no enemy.
            foreach (Enemy enemy in play.Room.Enemies.ToList())
                play.Room.Remove(enemy);
            foreach (string beam in beams)
                samus.Inventory.Grant(beam);
            GameAction[] held = runs
                ? [GameAction.Attack, GameAction.Left, Actions.AngleUp, Actions.Run]
                : [GameAction.Attack, GameAction.Left, Actions.AngleUp];
            // She stands aiming up and left as the trace begins: all but the fire button are held already.
            samus.Aim = Aim.DiagonalUp;
            play.HoldAlready([.. held.Where(action => action != GameAction.Attack)]);
            int mismatches = 0;
            for (int update = 0; update < native.Length; update++)
            {
                play.Step(held);

                string[] expected = native[update];
                string actual = $"{samus.Position.X.Whole},{samus.Position.X.Fraction},{samus.Position.Y.Whole},{play.Room.ObjectPlaces.Taken},{play.Session.Camera.Left}";
                string recorded = $"{expected[1]},{expected[2]},{expected[3]},{expected[5]},{expected[6]}";
                if (actual != recorded && mismatches++ < 6)
                    failures.Add($"{fixture} update {update}: x,subx,y,places,view expected {recorded}, got {actual}");
            }

            if (mismatches > 6)
                failures.Add($"{fixture}: {mismatches} updates differ in all");
            if (samus.Position.X.Whole != endsAt)
                failures.Add($"{fixture}: she ends at {samus.Position.X.Whole}, on the cartridge at {endsAt}");
        }

        if (failures.Count > 0)
            throw new CheckFailedException(string.Join("; ", failures));
    }
}
