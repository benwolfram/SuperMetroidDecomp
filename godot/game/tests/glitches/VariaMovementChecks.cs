using Engine.Actors;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;

namespace Game.Tests.Glitches;

/// <summary>
/// VARIA's movement options, each an option of the VARIA Tweaks mod and set aside under TAS SYNC: respin (#3028),
/// speedkeep (#3029) and the infinite Space Jump (#3030).
/// </summary>
public sealed class VariaMovementChecks
{
    /// <summary>The most updates a step of a check may take before it is taken to have failed.</summary>
    private const int Most = 400;

    /// <summary>A tall room with a floor at the bottom, to fall far in.</summary>
    private static GlitchRoom Shaft() => GlitchRoom.Open("varia_shaft", 32, 48, (_, row) => row >= 46);

    /// <summary>A play in the shaft, high up, with the VARIA Tweaks mod's <paramref name="options"/> on, none of it with none, and TAS SYNC as asked.</summary>
    private static GlitchPlay HighUp(GlitchRoom room, string[] options, int y = 64, bool tasSync = false) =>
        new(room, PixelPosition.FromWhole(256, y), Facing.Right,
            projectMods: options.Length > 0 ? [new ProjectMod("varia_tweaks", options)] : [], tasSync: tasSync);

    /// <summary>The infinite Space Jump is a rule, so a physics mod's window laid over it, Redux's, leaves it on.</summary>
    [Check]
    public void TheInfiniteSpaceJumpHoldsUnderRedux()
    {
        using var play = new GlitchPlay(Shaft(), PixelPosition.FromWhole(256, 64), Facing.Right,
            projectMods: [new ProjectMod("redux", "physics"), new ProjectMod("varia_tweaks", "infinite_space_jump")], tasSync: false);
        Expect.True(play.Samus.Rules.SpaceJumpAtAnyFall == true, "Redux's physics over VARIA Tweaks leave the infinite Space Jump on");
    }

    /// <summary>Plays updates with <paramref name="held"/> held until <paramref name="done"/>.</summary>
    private static void StepUntil(GlitchPlay play, Func<bool> done, GameAction[] held, string what)
    {
        for (int update = 0; update < Most; update++)
        {
            play.Step(held);
            if (done())
                return;
        }

        throw new CheckFailedException($"Not seen within {Most} updates: {what}.");
    }

    [Check]
    public void WithSpeedkeepALandingWithSpeedAcrossRunsOn()
    {
        GlitchRoom room = Shaft();
        foreach (bool on in new[] { true, false })
        {
            using GlitchPlay play = HighUp(room, on ? ["speedkeep"] : [], y: 600);
            Samus samus = play.Samus;
            StepUntil(play, () => samus.State is FallingState, [GameAction.Right], "she falls");
            StepUntil(play, () => samus.IsOnGround && samus.State is not FallingState, [GameAction.Right], "she lands");
            if (on)
            {
                Expect.True(samus.State is RunningState, "with speedkeep she lands running");
                Expect.False(samus.Velocity.X.IsZero, "with speedkeep she keeps her speed across");
            }
            else
            {
                Expect.True(samus.Velocity.X.IsZero, $"without speedkeep the landing takes her speed across, not {samus.Velocity.X}");
            }
        }

        // TAS SYNC sets it aside.
        using GlitchPlay held = HighUp(room, ["speedkeep"], y: 600, tasSync: true);
        StepUntil(held, () => held.Samus.State is FallingState, [GameAction.Right], "she falls");
        StepUntil(held, () => held.Samus.IsOnGround && held.Samus.State is not FallingState, [GameAction.Right], "she lands");
        Expect.True(held.Samus.Velocity.X.IsZero, "under TAS SYNC the landing takes her speed across, as on the cartridge");
    }

    [Check]
    public void WithRespinAFreshPressOfJumpInAFallSpinsHer()
    {
        GlitchRoom room = Shaft();
        foreach (bool on in new[] { true, false })
        {
            using GlitchPlay play = HighUp(room, on ? ["respin"] : []);
            Samus samus = play.Samus;
            StepUntil(play, () => samus.State is FallingState, [], "she falls");
            play.Step(GameAction.Jump);
            if (on)
                Expect.True(samus.State is SpinJumpingState, "with respin a press of jump in a fall spins her");
            else
                Expect.True(samus.State is FallingState, "without respin a press of jump in a fall does nothing");
        }
    }

    [Check]
    public void WithTheInfiniteSpaceJumpAFastFallCanStillBeSpaceJumpedOutOf()
    {
        GlitchRoom room = Shaft();
        foreach (bool on in new[] { true, false })
        {
            using GlitchPlay play = HighUp(room, on ? ["respin", "infinite_space_jump"] : ["respin"]);
            Samus samus = play.Samus;
            samus.Inventory.Grant(Equipment.SpaceJump);

            // A long fall reaches the most speed the game's own Space Jump window allows in air, 5 pixels an update
            // (samus/samus.json), which the mod opens wide; a respin puts her in its spin.
            StepUntil(play, () => samus.Velocity.Y >= Pixels.FromWhole(5), [], "she falls at the top of the game's own window");
            play.Step(GameAction.Jump);
            Expect.True(samus.State is SpinJumpingState, "the respin spins her");
            play.Step();
            play.Step(GameAction.Jump);
            play.Step(GameAction.Jump);
            if (on)
                Expect.True(samus.IsRising, "with the infinite Space Jump she jumps out of a fast fall");
            else
                Expect.False(samus.IsRising, "without it a fall too fast for the window cannot be space jumped out of");
        }
    }
}
