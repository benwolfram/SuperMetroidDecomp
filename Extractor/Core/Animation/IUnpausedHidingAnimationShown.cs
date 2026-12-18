namespace SuperMetroid.Core.Animation;

/// <summary>What a play of a family whose animations never pause but may hide comes to (#2553): an outcome that is no pause, or a hidden stretch.</summary>
/// <typeparam name="TSegment">The segment identity.</typeparam>
/// <typeparam name="TFrame">The frame identity.</typeparam>
internal interface IUnpausedHidingAnimationShown<TSegment, TFrame>
    where TSegment : struct
    where TFrame : struct
{
}
