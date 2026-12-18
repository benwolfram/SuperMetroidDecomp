using static SuperMetroid.Core.Samus.Poses.SamusAnimationSegmentName;

namespace SuperMetroid.Core.Samus.Poses;

/// <summary>
/// The named frames of Samus's animations that her movement, sounds and colours read (#2048). A reader compares the frame
/// Samus's animation is on with one of these as the game compares them, whatever animation she animates by
/// (<c>SamusState.AnimationHasReached</c>, <c>SamusState.AnimationIsOn</c>).
/// </summary>
internal static partial class SamusAnimationFrames
{
    /// <summary>The Space Jump spin's first frame, on whose last tick the underwater Space Jump sound plays.</summary>
    internal static SamusAnimationPlace SpaceJumpSpinStart { get; } = SamusAnimationDelayDefinitions.SpaceJumpAnimation.Place(SamusAnimationPlaceName.SpaceJumpSpinStart, SpinStart, 0);

    /// <summary>The Space Jump spin's ninth frame, on whose last tick the underwater Space Jump sound plays again.</summary>
    internal static SamusAnimationPlace SpaceJumpSpinMiddle { get; } = SamusAnimationDelayDefinitions.SpaceJumpAnimation.Place(SamusAnimationPlaceName.SpaceJumpSpinMiddle, Spin, 7);

    /// <summary>The fast fall's first frame as a place in the fall's animation, below which the movement starts the fast fall.</summary>
    internal static SamusAnimationPlace FastFallStart { get; } = SamusAnimationDelayDefinitions.FallingAnimation.Place(SamusAnimationPlaceName.FastFallStart, SamusAnimationSegmentName.FastFall, 0);
}
