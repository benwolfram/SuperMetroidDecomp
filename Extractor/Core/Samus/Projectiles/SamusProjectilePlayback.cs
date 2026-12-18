using SuperMetroid.Core.Animation;
using SuperMetroid.Core.Samus.Artwork;

namespace SuperMetroid.Core.Samus.Projectiles;

/// <summary>
/// Plays the Samus projectiles' typed animations (#1301, #1600, #2458) through the shared animation player, as the game's
/// projectile animation plays them: each frame shows for its duration, a still picture is kept for good (#2347), and an
/// animation that ends deletes the projectile.
/// </summary>
internal static partial class SamusProjectilePlayback
{
    /// <summary>
    /// The hitbox a freshly selected animation declares through its first step, as the setups' reads of the animation's
    /// radii see it; a projectile with no animation (the safe left-facing Murder Beam) reads zero.
    /// </summary>
    internal static Extent16<RoomPixels> InitialRadius(SamusProjectileSegment? segment) =>
        segment is { } selected ? OpeningRadii[selected] : Extent16<RoomPixels>.Zero;

    /// <summary>
    /// The hitbox each animation declares through its first step, read once from every animation as they are built, so an
    /// animation that does not open with a frame fails there and no selection checks again (#2553).
    /// </summary>
    private static Dictionary<SamusProjectileSegment, Extent16<RoomPixels>> OpeningRadii { get; } =
        SamusProjectileAnimations.StartingAt.ToDictionary(entry => entry.Key, entry => OpeningRadius(entry.Value));

    /// <summary>The hitbox <paramref name="animation"/> declares through its first step.</summary>
    /// <exception cref="InvalidDataException">The animation does not open with a frame.</exception>
    private static Extent16<RoomPixels> OpeningRadius(Animation<SamusProjectileSegment> animation)
    {
        AnimationPhase<SamusProjectileSegment> first = animation.Phases[0];
        // Every projectile animation opens with a frame.
        return SamusProjectileFrameDefinitions.Radius(SamusProjectileAnimations.Segments.FrameShownAt(first.Segment, first.FirstBeat));
    }
}
