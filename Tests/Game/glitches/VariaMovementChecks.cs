using Engine.Configuration;
using Engine.Actors;
using Engine.Core;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Game.Settings;

namespace Game.Tests.Glitches;

/// <summary>
/// VARIA's movement options, each off by default and set aside under TAS SYNC: respin (#3028), speedkeep (#3029) and
/// the infinite Space Jump (#3030).
/// </summary>
public sealed class VariaMovementChecks
{
    /// <summary>The most updates a step of a check may take before it is taken to have failed.</summary>
    private const int Most = 400;

    /// <summary>A tall room with a floor at the bottom, to fall far in.</summary>
    private static GlitchRoom Shaft() => GlitchRoom.Open("varia_shaft", 32, 48, (_, row) => row >= 46);

    /// <summary>A play in the shaft, high up, with TAS SYNC off and <paramref name="option"/> set as asked.</summary>
    private static GlitchPlay HighUp(GlitchRoom room, Func<PlaySettings, bool, PlaySettings> option, bool on, int y = 64)
    {
        var play = new GlitchPlay(room, PixelPosition.FromWhole(256, y), Facing.Right);
        play.Session.Configuration.Update<PlaySettings>(group => option(group with { TasSync = false }, on));
        return play;
    }

    /// <summary>Speedkeep set on or off.</summary>
    private static PlaySettings Speedkeep(PlaySettings play, bool on) => play with { Speedkeep = on };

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
            using GlitchPlay play = HighUp(room, Speedkeep, on, y: 600);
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
        using GlitchPlay held = HighUp(room, Speedkeep, on: true, y: 600);
        held.Session.Configuration.Update<PlaySettings>(group => group with { TasSync = true });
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
            using GlitchPlay play = HighUp(room, static (play, on) => play with { Respin = on }, on);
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
            using GlitchPlay play = HighUp(room, static (play, on) => play with { InfiniteSpaceJump = on }, on);
            play.Session.Configuration.Update<PlaySettings>(group => group with { Respin = true });
            Samus samus = play.Samus;
            samus.Inventory.Grant(Equipment.SpaceJump);

            // A long fall reaches the most speed the Space Jump's window allows; a respin puts her in its spin.
            StepUntil(play, () => samus.Velocity.Y >= samus.Medium.Speed(SpinJumpingState.SpaceJumpMostFall), [], "she falls at the top of the window");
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
