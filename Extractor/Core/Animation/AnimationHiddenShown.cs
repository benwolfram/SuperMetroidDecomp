namespace SuperMetroid.Core.Animation;

/// <summary>
/// The play reached a beat of <paramref name="Segment"/> that shows nothing for <paramref name="Duration"/> updates (#2558):
/// an outcome only a family whose animations hide comes to (#2553).
/// </summary>
/// <typeparam name="TSegment">The segment identity.</typeparam>
/// <typeparam name="TFrame">The frame identity.</typeparam>
/// <param name="Duration">The updates the owner stays hidden.</param>
internal sealed partial record AnimationHiddenShown<TSegment, TFrame>(int Duration)
    : IHidingAnimationShown<TSegment, TFrame>, IUnpausedHidingAnimationShown<TSegment, TFrame>
    where TSegment : struct
    where TFrame : struct
{
}
