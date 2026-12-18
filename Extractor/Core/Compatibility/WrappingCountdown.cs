namespace SuperMetroid.Core.Compatibility;

/// <summary>
/// A frame countdown that keeps counting past zero instead of stopping there, as every timer of the game does.
/// <para>
/// <b>Behaviour reproduced.</b> A countdown holds 0 through 65535 frames. Stepping it with <see cref="Decrement"/> takes
/// one frame away and wraps a countdown already at zero to 65535, so a timer that is stepped once more than its owner
/// expected does not stop: it waits 65535 further steps before it reaches zero again. Each owner decides how its timer
/// expires, and the choice is gameplay-observable:
/// <list type="bullet">
/// <item><b>Expires on reaching zero</b> (<c>CountdownStep.IsZero</c>): a timer started at N expires on its Nth
/// step. A timer started at zero wraps instead and waits 65535 steps.</item>
/// <item><b>Expires on running past zero</b> (<c>CountdownStep.IsNegative</c>): a timer started at N expires on
/// step N + 1; a timer started at zero expires on the first step.</item>
/// <item><b>Expires on either</b> (<c>CountdownStep.IsZeroOrNegative</c>).</item>
/// <item><b>Stops at zero</b> (<c>DecrementToZero</c>): the one form that never wraps.</item>
/// </list>
/// </para>
/// <para>
/// <b>Negative.</b> A countdown at 32768 or more is negative (<c>IsNegative</c>): it has run past zero, and an owner
/// that tests for expiry by sign treats it as expired. A timer started that high therefore reads as already expired to
/// such an owner while it keeps counting for tens of thousands of frames to an owner that waits for zero.
/// </para>
/// <para>
/// <b>Sustained.</b> A producer that renews a running timer every update without restarting it (<c>Sustained</c>)
/// keeps it in the later half of a round of twice the sustained frames, so the timer never runs out while the producer
/// renews it and runs out within one round once it stops: rising lava's and the Tourian statues' earthquakes, and the
/// plant that holds Samus invincible.
/// </para>
/// <para>
/// <b>Frame point.</b> The countdown has none of its own: its owner advances it once per call of the owner's update (an
/// enemy's AI, a projectile's frame behaviour, a frontend phase's update) and tests the step there.
/// </para>
/// <para>
/// <b>Evidence:</b> the original game's timers are sixteen-bit words its routines decrement and test by sign or by zero,
/// with no clamp; the full-movie replays (the Ridley full movie and the 13% SMV) step every enemy, boss, Samus and frontend
/// countdown through this type and match the recording on every update. The wrap itself is observable where a timer is
/// stepped from zero: the Ceres hall's debris waits as long as the elevator shaft's last turn step reads as a countdown
/// (<c>ShaftTurnSetsDebrisWait</c>).
/// </para>
/// <para>
/// Gameplay reads a countdown only through these named tests and the <c>RemainingFrames</c> it has left; checks and
/// codecs read its stored count through test-support.
/// </para>
/// </summary>
public readonly partial record struct WrappingCountdown
{
    /// <summary>
    /// The most frames a countdown can start at, 65535: one less than the frames a countdown started at zero waits
    /// after wrapping. A duration or delay that is only ever loaded into a countdown is bounded by it.
    /// </summary>
    public const int LongestStart = (1 << 16) - 1;

    /// <summary>The countdown's count, 0 through 65535.</summary>
    private readonly ushort count;

    /// <summary>Stores <paramref name="frames"/> exactly; callers use <see cref="Start"/>.</summary>
    private WrappingCountdown(ushort frames) => count = frames;

    /// <summary>Whether the countdown has no frames left.</summary>
    public bool IsZero => count == 0;

    /// <summary>
    /// Starts a countdown at <paramref name="frames"/>, 0 through 65535, kept exactly: a duration of 32768 or more starts
    /// a countdown that already reads as run past zero (<c>IsNegative</c>).
    /// </summary>
    public static WrappingCountdown Start(int frames) =>
        new((ushort)Ensure.BetweenInclusive(0, ushort.MaxValue, frames));

    /// <summary>
    /// Takes one frame away, wrapping a countdown at zero to 65535. Store <see cref="CountdownStep.Remaining"/> and test
    /// the owner's expiry rule on the step: <c>CountdownStep.IsZero</c> for a timer that expires on reaching zero,
    /// <c>CountdownStep.IsNegative</c> for one that expires on running past it, or
    /// <c>CountdownStep.IsZeroOrNegative</c> for either.
    /// </summary>
    public CountdownStep Decrement() => WrappingCounter.Decrement(count);

    /// <inheritdoc />
    public override string ToString() => $"{count} frames";
}
