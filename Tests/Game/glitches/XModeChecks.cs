using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Engine.World;
using Game.Data;

namespace Game.Tests.Glitches;

/// <summary>
/// X-Mode: the X-ray scope holding time still about Samus's own control, the cartridge's scope taken up on the update
/// a knockback ends, the knockback's end outranking the scope's pose (#4352; Classic #637,
/// https://wiki.supermetroid.run/X-Mode).
/// </summary>
public sealed class XModeChecks
{
    /// <summary>
    /// Classic's X-Mode fixture (#637, <c>VerifySamusXray</c>, from frame 522 of the supplied
    /// <c>x-mode max upward jump speed store.smv</c>): Samus running left in her own pose through a knockback that keeps
    /// her low, the scope selected, and run pressed on its last update. The scope's beam opens and time stands still,
    /// but her pose and her control stay her own: she is still running, not in the scope's state, and the beam runs
    /// its own course (it warms up and is looked along). While time stands still she stays where she is, whatever she
    /// holds. Run let go, the beam closes and finishes, which stands her up, and time runs again.
    /// </summary>
    [Check]
    public void AScopeTakenUpAsAKnockbackEndsHoldsTimeAboutHerOwnControl()
    {
        using GlitchPlay play = EnterXMode();
        Samus samus = play.Samus;

        // In frozen time she answers her input but does not move, and the beam goes on with its course.
        PixelPosition held = samus.Position;
        bool looked = false;
        for (int update = 0; update < 30; update++)
        {
            play.Step(update % 2 == 0 ? [GameAction.Left, Actions.Run] : [GameAction.Right, Actions.Run]);
            Expect.Equal(held, samus.Position, $"update {update} of frozen time leaves her where she was");
            Expect.True(samus.State is not XrayState, $"update {update} keeps her out of the scope's state");
            looked |= samus.Xray!.IsLooking;
        }

        Expect.True(looked, "the beam warms up and is looked along");

        // Run let go, the beam closes and finishes, standing her up, and time runs again.
        for (int update = 0; update < 40 && samus.Xray!.IsOpen; update++)
            play.Step();
        Expect.True(samus.Xray is { IsOpen: false, HoldsTime: false }, "the beam has finished");
        Expect.False(samus.Stops.HasFlag(Stopped.Enemies), "time runs again");
        Expect.True(samus.State is StandingState, $"the scope's end stands her up, in {samus.State.GetType().Name}");
    }

    /// <summary>
    /// In X-Mode a crouch is locked (https://wiki.supermetroid.run/X-Mode): crouched in frozen time, her input goes to
    /// the scope's turning alone, as the cartridge's frozen time gives the crouch's input to it (<c>$91:FCAF</c>) and
    /// not to the crouch's list. Up, the jump and the way she faces leave her crouched; the way behind her turns her
    /// into the scope's own state, crouched, under the same beam. Run let go once the turn is done, the beam's end
    /// leaves her crouched.
    /// </summary>
    [Check]
    public void ACrouchInXModeIsLockedButForTheScopesTurn()
    {
        using GlitchPlay play = EnterXMode();
        Samus samus = play.Samus;
        for (int update = 0; update < 10 && samus.State is not CrouchingState; update++)
            play.Step(GameAction.Down, Actions.Run);
        Expect.True(samus.State is CrouchingState, $"she crouches in frozen time, in {samus.State.GetType().Name}");

        foreach (GameAction[] held in new GameAction[][] { [GameAction.Up, Actions.Run], [GameAction.Jump, Actions.Run], [GameAction.Left, Actions.Run], [Actions.Run] })
        {
            play.Step(held);
            Expect.True(samus.State is CrouchingState, $"{string.Join("+", held.Select(action => action.ToString()))} leaves her crouched, in {samus.State.GetType().Name}");
        }

        play.Step(GameAction.Right, Actions.Run);
        Expect.True(samus.State is XrayState { IsTurning: true }, $"the way behind her turns her in the scope, in {samus.State.GetType().Name}");
        Expect.Equal(Facing.Right, samus.Facing, "she faces the way she turned");
        Expect.True(samus.Xray is { IsOpen: true, HoldsTime: true }, "the beam is the one open from before");

        // The turn done, crouched in the scope, run is let go.
        for (int update = 0; update < 20 && samus.State is XrayState { IsTurning: true }; update++)
            play.Step(Actions.Run);
        Expect.True(samus.State is XrayState { IsTurning: false }, $"the turn is done, in {samus.State.GetType().Name}");
        for (int update = 0; update < 40 && samus.Xray!.IsOpen; update++)
            play.Step();
        Expect.True(samus.Xray is { IsOpen: false }, "the beam has finished");
        Expect.True(samus.State is CrouchingState, $"the scope's end leaves her crouched, in {samus.State.GetType().Name}");
    }

    /// <summary>
    /// A jump in X-Mode stores its speed (https://wiki.supermetroid.run/X-Mode): Samus standing at rest on a floor at
    /// (512, 491.99), the scope selected, run held from update 10, on which the scope opens holding time still about her
    /// own pose, as the probe took the scope's pose command away there as a knockback's end would; then the jump pressed
    /// on update 20 (scenario 0), or held from 20 to 40 (1), or nothing (2), and run let go on update 40. Her place on
    /// every update to 120 matches the original CPU's (#4365, <c>xmode-4365.zip</c>, entry <c>xmode-jump-4365.csv</c>,
    /// 3 cases): frozen, the jump takes its speed up without moving her; the beam's end stands her up, and she rises
    /// from there by the speed it stored.
    /// </summary>
    [Check]
    public void AJumpInXModeStoresItsSpeedAsOnTheCartridge()
    {
        string[] lines = Captures.Lines("xmode-4365.zip", "xmode-jump-4365.csv");
        string[] header = lines[0].Split(',');
        int Column(string name) => Array.IndexOf(header, name) is var at and >= 0 ? at
            : throw new CheckFailedException($"The capture has no column \"{name}\".");
        (int scenarioAt, int frameAt, int inputAt, int xAt, int yAt) = (Column("scenario"), Column("frame"), Column("input"), Column("x"), Column("y"));
        GlitchRoom room = GlitchRoom.Open("x_mode_jump", 64, 64, (_, row) => row is >= 32 and < 36);
        var failures = new List<string>();
        foreach (var scenario in lines.Skip(1).Select(line => line.Split(',')).GroupBy(fields => fields[scenarioAt]))
        {
            using var play = new GlitchPlay(room, PixelPosition.FromWhole(512, 480), Facing.Right);
            Samus samus = play.Samus;
            samus.Inventory.Grant(Equipment.XrayScope);
            samus.Inventory.SetCapacity(Amounts.Energy, 99);
            samus.Inventory.Fill(Amounts.Energy);
            samus.Select(Equipment.XrayScope);
            for (int update = 0; update < 30; update++)
                play.Step();
            samus.Position = new PixelPosition(Pixels.FromWhole(512), Pixels.FromParts(491, 0xFFFF));
            foreach (string[] fields in scenario.OrderBy(fields => int.Parse(fields[frameAt], System.Globalization.CultureInfo.InvariantCulture)))
            {
                int frame = int.Parse(fields[frameAt], System.Globalization.CultureInfo.InvariantCulture);
                if (frame == 10)
                    samus.Xray!.Open(samus, holdsTime: true);
                play.Step(Captures.ActionsHeld(fields[inputAt]));
                string actual = $"{Captures.Hex(samus.Position.X.Whole)}{Captures.Hex(samus.Position.X.Fraction)},{Captures.Hex(samus.Position.Y.Whole)}{Captures.Hex(samus.Position.Y.Fraction)}";
                string expected = $"{fields[xAt]},{fields[yAt]}";
                if (actual != expected)
                {
                    failures.Add($"scenario {scenario.Key} update {frame}: x,y expected {expected}, got {actual}, in {samus.State.GetType().Name} as {samus.Form}, moving down {samus.Velocity.Y}, rising {samus.IsRising}, beam open {samus.Xray?.IsOpen}");
                    break;
                }
            }
        }

        Expect.Equal(0, failures.Count, string.Join("; ", failures));
    }

    /// <summary>
    /// A shine stored in X-Mode (https://wiki.supermetroid.run/X-Mode): Samus running right at full boost, with a dash of
    /// 7 and a speed of 2 across, on a floor at (512, 427.99), the scope selected and run held, on whose first update
    /// the scope opens holding time still about her own pose, as the probe took the scope's pose command away there;
    /// Down from update 5 to 7 crouches her and stores a shine, and run is let go on update 30. Her place, and whether
    /// she holds a shine, on every update to 250 match the original CPU's (#4365, <c>xmode-4365.zip</c>, entry
    /// <c>xmode-shine-4365.csv</c>): the shine is stored in frozen time and counts down through it as after it, and
    /// the scope's end lets the crouch move once by the dash, which then ends.
    /// </summary>
    [Check]
    public void AShineStoredInXModeCountsDownAsOnTheCartridge()
    {
        string[] lines = Captures.Lines("xmode-4365.zip", "xmode-shine-4365.csv");
        string[] header = lines[0].Split(',');
        int Column(string name) => Array.IndexOf(header, name) is var at and >= 0 ? at
            : throw new CheckFailedException($"The capture has no column \"{name}\".");
        (int frameAt, int inputAt, int xAt, int yAt, int shineAt) = (Column("frame"), Column("input"), Column("x"), Column("y"), Column("shine"));
        GlitchRoom room = GlitchRoom.Open("x_mode_shine", 128, 32, (_, row) => row is >= 28 and < 32);
        using var play = new GlitchPlay(room, PixelPosition.FromWhole(512, 420), Facing.Right);
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.SpeedBooster);
        samus.Inventory.Grant(Equipment.XrayScope);
        samus.Inventory.SetCapacity(Amounts.Energy, 99);
        samus.Inventory.Fill(Amounts.Energy);
        samus.Select(Equipment.XrayScope);
        for (int update = 0; update < 30; update++)
            play.Step();

        // The probe's run at full boost, set as the first update begins, the scope open over it.
        samus.Position = new PixelPosition(Pixels.FromWhole(512), Pixels.FromParts(427, 0xFFFF));
        samus.ChangeState(new RunningState());
        samus.Velocity = new PixelVelocity(Pixels.FromWhole(2), Pixels.Zero);
        samus.BeGivenDash(Pixels.FromWhole(7));
        samus.HasMomentum = true;
        samus.BoostFully();
        samus.Xray!.Open(samus, holdsTime: true);
        play.HoldAlready(GameAction.Right, Actions.Run);
        foreach (string[] fields in lines.Skip(1).Select(line => line.Split(',')))
        {
            int frame = int.Parse(fields[frameAt], System.Globalization.CultureInfo.InvariantCulture);
            play.Step(Captures.ActionsHeld(fields[inputAt]));
            string actual = $"{Captures.Hex(samus.Position.X.Whole)}{Captures.Hex(samus.Position.X.Fraction)},{Captures.Hex(samus.Position.Y.Whole)}{Captures.Hex(samus.Position.Y.Fraction)},{samus.HasStoredShine}";
            string expected = $"{fields[xAt]},{fields[yAt]},{fields[shineAt] != "0000"}";
            Expect.Equal(expected, actual, $"update {frame}: x,y,shine in {samus.State.GetType().Name}");
        }
    }

    /// <summary>
    /// Puts Samus in X-Mode as Classic's fixture had her: running left on a floor with the scope selected, through a
    /// low knockback of three updates, run pressed on its last; checks she is left running, the beam open holding time.
    /// </summary>
    private static GlitchPlay EnterXMode()
    {
        GlitchRoom room = GlitchRoom.Open("x_mode", 32, 16, (_, row) => row >= 12);
        var play = new GlitchPlay(room, PixelPosition.FromWhole(256, 160), Facing.Left);
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.XrayScope);
        samus.Inventory.SetCapacity(Amounts.Energy, 99);
        samus.Inventory.Fill(Amounts.Energy);
        samus.Select(Equipment.XrayScope);

        // She lands, and runs.
        for (int update = 0; update < 20; update++)
            play.Step();
        for (int update = 0; update < 4; update++)
            play.Step(GameAction.Left);
        Expect.True(samus.State is RunningState, $"she runs before the knockback, in {samus.State.GetType().Name}");

        // The knockback that keeps her in her own pose: a low throw of three updates, the way she runs held.
        samus.BeThrown(new Throw(Facing.Right, 3, low: true, PlayerState.KnockedBackMoves));
        play.Step(GameAction.Left);
        play.Step(GameAction.Left);
        Expect.Equal(1, samus.Thrown?.UpdatesLeft ?? 0, "the throw's last update comes next");
        Expect.True(samus.Xray is { IsOpen: false }, "the scope is not open before run is pressed");
        play.Step(GameAction.Left, Actions.Run);
        Expect.True(samus.Thrown is null, "the knockback is over");
        Expect.True(samus.State is RunningState, $"she keeps her own pose, in {samus.State.GetType().Name}");
        Expect.True(samus.Xray is { IsOpen: true, HoldsTime: true }, "the scope's beam is open, holding time still");
        Expect.True(samus.Stops.HasFlag(Stopped.Enemies), "time stands still");
        return play;
    }
}
