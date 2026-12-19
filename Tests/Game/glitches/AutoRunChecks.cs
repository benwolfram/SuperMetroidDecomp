using Engine.Configuration;
using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.Tests;
using Game.Data;
using Game.Settings;

namespace Game.Tests.Glitches;

/// <summary>
/// AUTO RUN (#4290, #4825): with it on, Samus runs as she does with the run button held, in every control style,
/// without the run button.
/// </summary>
public sealed class AutoRunChecks
{
    /// <summary>A long flat room to run along.</summary>
    private static GlitchRoom Floor() => GlitchRoom.Open("auto_run_floor", 64, 16, (_, row) => row >= 14);

    /// <summary>How many updates she is moved right for.</summary>
    private const int Updates = 90;

    /// <summary>Where she is after <see cref="Updates"/> updates moving right, with <paramref name="held"/> held besides.</summary>
    private static int MovedRight(string style, bool autoRun, params GameAction[] held)
    {
        using var play = new GlitchPlay(Floor(), PixelPosition.FromWhole(64, 176), Facing.Right);
        play.Session.Configuration.Update<PlaySettings>(group => group with { TasSync = false });
        play.Session.Configuration.Update<ControlSettings>(group => group with { ControlStyle = style });
        play.Session.Configuration.Update<ControlSettings>(group => group with { AutoRun = autoRun });
        play.Steps(4);
        for (int update = 0; update < Updates; update++)
            play.Step([GameAction.Right, .. held]);
        return play.Samus.Position.X.Whole;
    }

    /// <summary>With AUTO RUN on and the run button not held, she goes as far as with it held, and farther than walking.</summary>
    [Check]
    public void AutoRunRunsAsTheRunButtonDoes()
    {
        foreach (string style in new[] { "CLASSIC", "GBA", "MODERN" })
        {
            int walked = MovedRight(style, autoRun: false);
            int ran = MovedRight(style, autoRun: false, Actions.Run);
            int autoRan = MovedRight(style, autoRun: true);
            Expect.True(ran > walked, $"{style}: with the run button held she went no farther ({ran}) than walking ({walked}).");
            Expect.Equal(ran, autoRan, $"{style}: with AUTO RUN on she reached {autoRan}, not {ran} as with the run button held (walking reached {walked}).");
        }
    }
}
