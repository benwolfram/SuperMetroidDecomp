using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;

namespace Game.Tests.Glitches;

/// <summary>Checks of a grapple line that something asks to drop her.</summary>
public sealed class GrappleDropChecks
{
    /// <summary>
    /// A line out in the air that is asked to drop her while something holds her as she is, as a Yapping Maw's hold
    /// asks of it each update, ends and stands her within the hold, so that letting her go leaves her at rest where she
    /// is (in the air, falling) and not in the jump she was held in, as the cartridge sets the line's dropped step and
    /// its stand sets her pose while the Maw holds her (#3846).
    /// </summary>
    [Check]
    public void ALineDroppedWhileSheIsHeldStandsHerWithinTheHold()
    {
        var rows = new string[32];
        for (int row = 0; row < 32; row++)
            rows[row] = string.Concat(Enumerable.Range(0, 16).Select(column => row is 0 or 16 || (row < 16 && column is 0 or 15) ? '#' : '.'));

        using var play = new GlitchPlay(new GlitchRoom("grapple_drop_held", rows), PixelPosition.FromWhole(64, 235), Facing.Right);
        Samus samus = play.Samus;
        samus.Inventory.Grant(Equipment.GrappleBeam);
        samus.Select(Equipment.GrappleBeam);
        SamusGrapple line = samus.Grapple ?? throw new CheckFailedException("Samus has no grapple beam.");

        // Up in a jump, she fires the line.
        for (int update = 0; update < 6; update++)
            play.Step(GameAction.Jump);
        int fired = 0;
        while (!line.IsOut)
        {
            play.Step(GameAction.Jump, GameAction.Attack);
            if (++fired > 10)
                throw new CheckFailedException("The line never went out.");
        }

        Expect.True(samus.State is not (StandingState or CrouchingState), "she fires the line from the air");

        // Held as she is, the line is asked to drop her.
        PlayerState heldIn = samus.State;
        samus.HoldAsTheyAre(shownStill: false);
        line.Drop(samus);
        int waited = 0;
        while (line.IsOut)
        {
            play.Step(GameAction.Jump, GameAction.Attack);
            if (++waited > 3)
                throw new CheckFailedException("The dropped line never ended.");
        }

        Expect.True(samus.State is HeldState { Was: StandingState or CrouchingState }, "held, she is stood within the hold");
        Expect.True(samus.Velocity == PixelVelocity.Zero, "the stand clears her speeds");

        samus.Release();
        Expect.True(!ReferenceEquals(samus.State, heldIn), "let go, she is not back in the jump she was held in");
        Expect.True(samus.State is FallingState, "let go in the air, she is at rest there: falling");
    }
}
