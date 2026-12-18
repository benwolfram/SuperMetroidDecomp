namespace SuperMetroid.Core.Compatibility;

/// <summary>
/// The outcome of taking one frame away from a <see cref="WrappingCountdown"/>: the countdown left, and the expiry tests
/// its owner chooses between. The tests describe the countdown after the step, so a countdown stepped from zero has
/// wrapped to 65535 and reads as negative, not as zero.
/// <para>
/// <b>Frame point.</b> Made by the owner's step, once per call of the owner's update; the owner stores
/// <see cref="Remaining"/> and tests the step in the same call.
/// </para>
/// <para>
/// <b>Evidence:</b> the original game tests each timer, right after decrementing it, by zero or by sign; the full-movie
/// replays (the Ridley full movie and the 13% SMV) match the recording on every update with each owner's test taken
/// from here.
/// </para>
/// </summary>
/// <param name="Remaining">The countdown left after the step; a countdown stepped from zero has wrapped to 65535.</param>
public readonly partial record struct CountdownStep(WrappingCountdown Remaining)
{
}
