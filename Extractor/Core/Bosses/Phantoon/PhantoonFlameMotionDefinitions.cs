namespace SuperMetroid.Core.Bosses.Phantoon;

/// <summary>How Phantoon's enraged and spiral flames move and sound.</summary>
internal static partial class PhantoonFlameMotionDefinitions
{
    /// <summary>
    /// The gravity on a falling or bouncing casual flame and a falling rain flame, each update. A flame lands when its
    /// terrain probe finds a block, at the latest as it leaves the room, and a bounce restarts it at three pixels an
    /// update upward.
    /// </summary>
    internal static readonly SignedEightEight FlameGravity = SignedEightEight.FromPixelFraction(1, 16);
    /// <summary>
    /// The updates from an intro flame's orbit starting to the first on which its circle may close; it circles at its full
    /// radius on every update before it.
    /// </summary>
    internal const int IntroCircleHoldUpdates = 181;
    /// <summary>The radius, in pixels, an intro flame starts circling at; it closes by one at the orbit's closing cadence.</summary>
    internal const int IntroCircleRadius = 48;
    /// <summary>Sound requested when rain starts falling and when it hits terrain.</summary>
    internal static SoundEffectId RainFallSound => RoomSound.PhantoonFlame;
}
