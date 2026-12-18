namespace SuperMetroid.Core.Compatibility;

/// <summary>
/// The Speed Booster running cadence the game never authored (#1473), timed by what Ceres Ridley's getaway left behind
/// (#1338). The game authors five boost cadences, one per boost stage, and picks the next one from what the boost's echo
/// sound request reports. When that request finds five sounds already queued, it reports a sixth cadence that does not
/// exist: the run's first frame after the advance is timed by a delay read past the authored cadences, and the boost's
/// cadence countdown restarts at zero, the value read past the authored restart values. Later frames take the full
/// stage's own cadence. The delays read past the authored cadences are what the getaway's wing animation leaves behind
/// when it redraws the floor: before any getaway they are all zero, and each wing frame the getaway draws replaces them
/// with that frame's delays, one per running frame, for the rest of the session. The capsule's frames leave them as they were.
/// </summary>
/// <remarks>
/// Owned by the session (<c>FrontendSession</c>), which outlives every gameplay runtime as the game's memory does, and
/// handed to each runtime, whose room loader and attract demo give it to every Samus they build and to every room's
/// enemies, and to the opening cinematic for its flashbacks' Samus.
/// Recorded during the enemy pass, when the getaway's floor update advances the wing animation (every eighth frame of
/// the frame counter); consulted by Samus's running animation after movement, when the boost stage advances to full
/// while the echo finds the sound queue full, for the delay of the run's first frame. Evidence: the
/// original's sixth cadence entry (<c>$91:0303</c>) lies in the floor update queue the getaway's descriptors fill, and
/// the restart table's sixth entry reads the zero facing and movement bytes of the first pose record. The #1338
/// inventory of every queuer found that only the getaway's wing frames, queued after the capsule's two descriptors,
/// reach that far, and that nothing but power-on clears it; <c>--speed-booster-stage-five-residue</c> rebuilds the
/// queue the getaway leaves from the retail cartridge and confirms the delays. Every recording that starts a new game
/// passes through the getaway, so its delays hold from there on; the unauthored cadence itself is reached only when the
/// echo meets a full sound queue.
/// </remarks>
public sealed partial class UnauthoredBoostCadence
{
    /// <summary>The running frames the cadence times; the run's loop closes after the last.</summary>
    public const int FrameCount = 10;

    /// <summary>
    /// The longest delay, in ticks, one running frame of the cadence can take: a running frame's delay is added to Samus's
    /// animation frame timer, a countdown that takes any count up to its longest start (#1627).
    /// </summary>
    public const int LongestDelay = WrappingCountdown.LongestStart;
}
