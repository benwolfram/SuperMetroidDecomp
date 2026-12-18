namespace SuperMetroid.Core.Animation;

/// <summary>Where an owner's reaction to an event continues its play (#1600): another animation, or the same, at a place.</summary>
/// <typeparam name="TSegment">The segment identity.</typeparam>
/// <param name="Animation">The animation the play continues in.</param>
/// <param name="Place">The place it continues at, with the plays its repeated phase has left there.</param>
internal readonly partial record struct AnimationContinuation<TSegment>(Animation<TSegment> Animation, AnimationPlace Place)
    where TSegment : struct
{
    /// <summary>
    /// Whether the play counts on the plays its repeated phase had left where the event raised it, rather than
    /// <see cref="Place"/>'s own (#2006).
    /// </summary>
    internal bool CountsOn { get; private init; }
}
