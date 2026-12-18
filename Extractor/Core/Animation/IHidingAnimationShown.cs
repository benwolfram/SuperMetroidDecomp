namespace SuperMetroid.Core.Animation;

/// <summary>What a play of a family whose animations may pause and hide comes to (#2553): any outcome, or a hidden stretch.</summary>
/// <typeparam name="TSegment">The segment identity.</typeparam>
/// <typeparam name="TFrame">The frame identity.</typeparam>
internal interface IHidingAnimationShown<TSegment, TFrame>
    where TSegment : struct
    where TFrame : struct
{
}
