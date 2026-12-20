using Engine.Configuration;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Data;
using Game.Settings;

namespace Game.Tests.Glitches;

/// <summary>
/// How the Ceres escape shaft's tilt is shown: as the cartridge steps it with 3D EFFECTS off; swinging with weight,
/// knocked by blasts and thrown back and forth with it on; and gently, never knocked, where the player asked for less
/// motion.
/// </summary>
public sealed class CeresShaftTiltChecks
{
    /// <summary>How long the shaft is watched: its first swing all the way over and back, and a good while after.</summary>
    private const int Watched = 1500;

    /// <summary>
    /// The countdown left as the shaft begins to turn, in hundredths of a second: little enough that the station is
    /// near its end, as hard as it strains, and enough that it does not run out while the shaft is watched.
    /// </summary>
    private const int CountdownLeft = 2600;

    /// <summary>The cartridge's furthest tilt, in radians.</summary>
    private const double FullTilt = 34 / 256.0;

    /// <summary>
    /// With 3D EFFECTS off the shaft is shown as the cartridge turns it: about its own centre, by whole steps of a 256th
    /// of a radian, never past its furthest, never knocked aside.
    /// </summary>
    [Check]
    public void WithThreeDEffectsOffTheShaftTurnsAsTheCartridgeDoes()
    {
        RoomTurn[] shown = Watch(effects3D: false, reducedMotion: false);
        Expect.True(shown.Any(turn => Math.Abs(turn.Radians) == FullTilt), "it turns all the way over");
        foreach (RoomTurn turn in shown)
        {
            double steps = turn.Radians * 256;
            Expect.True(Math.Abs(steps - Math.Round(steps)) < 1e-9 && Math.Abs(steps) <= 34,
                $"it turns by the cartridge's whole steps, not {steps}");
            Expect.Equal(PixelPosition.FromWhole(128, 1008), turn.Centre, "the centre it turns about");
            Expect.Equal(Godot.Vector2I.Zero, turn.Moved, "how far it is knocked aside");
        }
    }

    /// <summary>
    /// With 3D EFFECTS on, once the shaft has swung all the way over it is thrown about and no longer follows the
    /// cartridge's swing: at times it leans one way while the cartridge's leans well the other. Blasts knock it aside.
    /// However far it is thrown, even as the countdown runs out, it leans little further than the cartridge's furthest
    /// tilt, with the swing past it.
    /// </summary>
    [Check]
    public void WithThreeDEffectsOnTheShaftIsThrownBackAndForth()
    {
        RoomTurn[] cartridge = Watch(effects3D: false, reducedMotion: false);
        RoomTurn[] shown = Watch(effects3D: true, reducedMotion: false);
        bool against = Enumerable.Range(0, Watched).Any(update =>
            Math.Abs(cartridge[update].Radians) > 0.05 && Math.Abs(shown[update].Radians) > 0.05
            && Math.Sign(cartridge[update].Radians) != Math.Sign(shown[update].Radians));
        Expect.True(against, "at times it leans well against the cartridge's tilt");
        Expect.True(shown.Any(turn => turn.Moved != Godot.Vector2I.Zero), "blasts knock it aside");
        double most = shown.Max(turn => Math.Abs(turn.Radians));
        Expect.True(most <= FullTilt * 1.15, $"it leans at most a little past the cartridge's furthest tilt, not {most / FullTilt:0.00} of it");
    }

    /// <summary>
    /// With 3D EFFECTS on but less motion asked for, the shaft follows the cartridge's swing, a third as far, and is
    /// never knocked aside.
    /// </summary>
    [Check]
    public void WithReducedMotionTheShaftSwingsGentlyAndIsNeverKnocked()
    {
        RoomTurn[] shown = Watch(effects3D: true, reducedMotion: true);
        Expect.True(shown.All(turn => turn.Moved == Godot.Vector2I.Zero), "it is never knocked aside");
        double most = shown.Max(turn => Math.Abs(turn.Radians));
        Expect.True(most > FullTilt / 4 && most <= FullTilt / 3 + 1e-9, $"it leans a third as far as the cartridge, not {most / FullTilt:0.00} of it");
    }

    /// <summary>
    /// The shaft's turn as shown each update for <see cref="Watched"/> updates from when it first turns, the way to the
    /// elevator blown open, the countdown near its end and Samus standing on its floor, with the settings given.
    /// </summary>
    private static RoomTurn[] Watch(bool effects3D, bool reducedMotion)
    {
        using var play = new GlitchPlay("rooms/ceres/ceres_elevator.room", PixelPosition.FromWhole(128, 660), Facing.Right, tasSync: false);
        play.Session.Configuration.Update<DisplaySettings>(display => display with { Lights = true, Effects3D = effects3D, ReducedMotion = reducedMotion });
        play.Session.Progress.Record(Bosses.Defeated(Bosses.CeresRidley));
        play.Session.Progress.Record(StoryEvents.CeresSelfDestructStarted);
        play.Session.Progress.Record(StoryEvents.CeresElevatorDoorDestroyed);
        play.Restart(PixelPosition.FromWhole(128, 660), Facing.Right);
        play.Session.Service<Escape>().Begin(CountdownLeft);
        for (int update = 0; play.Room.ShownTurn is null; update++)
        {
            Expect.True(update < 600, "the shaft begins to turn");
            play.Step();
        }

        var shown = new RoomTurn[Watched];
        for (int update = 0; update < Watched; update++)
        {
            play.Step();
            shown[update] = play.Room.ShownTurn!.Value;
        }

        return shown;
    }
}
