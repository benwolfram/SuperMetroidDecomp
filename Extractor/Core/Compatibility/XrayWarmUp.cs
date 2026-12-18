namespace SuperMetroid.Core.Compatibility;

/// <summary>
/// X-ray's warm-up (#1631): once X-ray starts, its beam spends eight updates of frozen time before its first step reads
/// whether Run is still held, and the room shows the X-ray's blend from the third of those updates on. The game
/// spent the eight updates preparing the reveal's picture, work this simulation does not need, but the count is
/// gameplay-observable: every update of the warm-up is a whole update of frozen gameplay with its own random draw, and the
/// beam's widening, aiming and ending, with Samus's release from X-ray, all start only once it is over.
/// </summary>
/// <remarks>
/// Started when X-ray is admitted, spent once by each of the beam's updates until it is over, and read by the frame's
/// display for whether the room shows the X-ray's blend and whether the beam's window and backdrop show yet. A finished or
/// torn-down beam holds the warm-up that is over. Evidence: the X-ray's instruction list runs eight setup calls, one per
/// update, before installing the beam's main step, and its blending step first runs together with the second call; the
/// X-ray special-state check steps the beam through exactly eight warm-up updates before its first widening step.
/// </remarks>
public readonly partial record struct XrayWarmUp
{
    /// <summary>The updates the warm-up lasts.</summary>
    internal const int Updates = 8;

    /// <summary>The warm-up's updates still to spend, from <see cref="Updates"/> down to zero.</summary>
    internal int UpdatesLeft { get; }
}
