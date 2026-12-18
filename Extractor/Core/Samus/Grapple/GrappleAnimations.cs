using SuperMetroid.Core.Animation;
using E = SuperMetroid.Core.Samus.Artwork.GrappleEndpointFrame;
using R = SuperMetroid.Core.Samus.Artwork.GrappleRopePicture;

namespace SuperMetroid.Core.Samus.Grapple;

/// <summary>
/// The connected grapple beam's animations (#2388), played one beam draw at a time: the endpoint swells from a point to an
/// orb, opens into a ring and sparkles, over and over; the rope's travelling pattern steps every
/// <see cref="GrappleBeamDefinitions.Rendering.SegmentAnimationDelay"/> rope draws, the muzzle's segment showing the picture the animation stands on and each segment further along the rope
/// the one before its neighbour's.
/// </summary>
internal static partial class GrappleAnimations
{
    /// <summary>The endpoint's pictures, each with the beam draws it shows for.</summary>
    internal static AnimationSegments<GrappleEndpointSegment, E, NoAnimationCue> EndpointSegments { get; } = new(
        new Dictionary<GrappleEndpointSegment, AnimationBeat<E, NoAnimationCue>[]>
        {
            [GrappleEndpointSegment.Cycling] = [Show(E.Point, 6), Show(E.Orb, 6), Show(E.Ring, 6), Show(E.SparklingRing, 6)],
        });

    /// <summary>The picture the rope's muzzle segment shows at each step of the pattern, each with the rope draws it shows for.</summary>
    internal static AnimationSegments<GrappleRopeSegment, R, NoAnimationCue> RopeSegments { get; } = new(
        new Dictionary<GrappleRopeSegment, AnimationBeat<R, NoAnimationCue>[]>
        {
            [GrappleRopeSegment.Travelling] =
            [
                Show(R.ThreeQuarters, GrappleBeamDefinitions.Rendering.SegmentAnimationDelay),
                Show(R.Start, GrappleBeamDefinitions.Rendering.SegmentAnimationDelay),
                Show(R.Quarter, GrappleBeamDefinitions.Rendering.SegmentAnimationDelay),
                Show(R.Half, GrappleBeamDefinitions.Rendering.SegmentAnimationDelay),
            ],
        });

    /// <summary>Shows <paramref name="picture"/> for <paramref name="draws"/> draws.</summary>
    private static AnimationBeat<T, NoAnimationCue> Show<T>(T picture, int draws)
        where T : struct => new AnimationBeat<T, NoAnimationCue>.Frame(picture, draws);
}
