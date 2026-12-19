using Engine.Configuration;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Game.Schemes;
using Game.Settings;

namespace Game.Tests.Glitches;

/// <summary>The grapple beam fired out of a spin jump by a scheme's own grapple button (#5244).</summary>
public sealed class SpinGrappleChecks
{
    /// <summary>
    /// #5244: in a spin jump under MODERN, a press of the grapple's own button turns the spin into an aimed jump, as a
    /// press of the attack with the grapple selected does, and the line goes out on the update after, as the cartridge
    /// fires it out of a spin (#4107).
    /// </summary>
    [Check]
    public void TheGrapplesOwnButtonFiresTheLineOutOfASpin()
    {
        using var play = new GlitchPlay(GlitchRoom.Open("spin_grapple_floor", 64, 16, (_, row) => row >= 14), PixelPosition.FromWhole(256, 176), Facing.Right, tasSync: false);
        play.Session.Configuration.Update<ControlSettings>(group => group with { ControlStyle = ModernScheme.Called });
        play.Samus.Inventory.Grant(Equipment.GrappleBeam);
        for (int update = 0; update < 60; update++)
            play.StepInputs();
        for (int update = 0; update < 10; update++)
            play.StepInputs("right");
        for (int update = 0; update < 30 && play.Samus.State is not SpinJumpingState; update++)
            play.StepInputs("right", "jump");
        Expect.True(play.Samus.State is SpinJumpingState, $"she spins, as she is {play.Samus.State.GetType().Name}");

        SamusGrapple grapple = play.Samus.Grapple ?? throw new CheckFailedException("Samus has no grapple beam.");
        play.StepInputs("right", "jump", PlayInputs.Grapple);
        Expect.False(play.Samus.State is SpinJumpingState, "the press turns the spin into an aimed jump");
        Expect.False(grapple.IsOut, "the line is not out on the press's own update");
        play.StepInputs("right", "jump", PlayInputs.Grapple);
        Expect.True(grapple.IsOut, "the line goes out on the update after the press");
    }
}
