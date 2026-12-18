using SuperMetroid.Core.Animation;
using P = SuperMetroid.Core.Bosses.Kraid.KraidHeadSegment;

namespace SuperMetroid.Core.Bosses.Kraid;

/// <summary>
/// Kraid's head animations (#641, #1600), and what collision and growth read at each step of each animation. The head shows
/// a pose for its duration, cries between poses and holds at each animation's end; the head's hold on its pose
/// (<c>KraidEnemyState.HeadHold</c>) paces every advance. His fight and death start each animation on its opening pose, which the head enters without showing it, and his
/// growth resumes the roar on one of its poses so (#2399). Collision takes its mouth shapes from the step the head has just
/// passed (<c>KraidMouthTrailsHead</c>), growth chooses where the roar resumes by the step the head shows next.
/// </summary>
internal static partial class KraidHeadAnimations
{
    /// <summary>How long each of the attack roar's opening and closing poses lasts, in updates.</summary>
    private const int RoarPoseDuration = 10;

    /// <summary>How long the attack roar holds its wide-open pose, in updates.</summary>
    private const int RoarOpenDuration = 64;

    /// <summary>How long the eye glow shows the closed mouth before and after it opens, in updates.</summary>
    private const int EyeGlowClosedDuration = 5;

    /// <summary>How long the eye glow shows the mouth open one stage, in updates.</summary>
    private const int EyeGlowOpeningDuration = 10;

    /// <summary>How long each of the death cry's opening poses lasts, in updates.</summary>
    private const int DeathOpeningDuration = 25;

    /// <summary>How long the death cry shows the open mouth before it holds, in updates.</summary>
    private const int DeathOpenDuration = 64;

    /// <summary>Every head segment's beats: its poses for their durations and the cries between them.</summary>
    internal static AnimationSegments<KraidHeadSegment, KraidHeadFrame, KraidHeadCue> Segments { get; } = new(
        new Dictionary<KraidHeadSegment, AnimationBeat<KraidHeadFrame, KraidHeadCue>[]>
    {
        [P.Roar] =
        [
            Show(KraidHeadFrame.Closed, RoarPoseDuration),
            Show(KraidHeadFrame.Opening, RoarPoseDuration),
            Show(KraidHeadFrame.Wider, RoarPoseDuration),
            Cue(KraidHeadCue.Roar),
        ],
        [P.RoarOpenHold] =
        [
            Show(KraidHeadFrame.Open, RoarOpenDuration),
        ],
        [P.RoarClosing] =
        [
            Show(KraidHeadFrame.Wider, RoarPoseDuration),
            Show(KraidHeadFrame.Opening, RoarPoseDuration),
            Show(KraidHeadFrame.Closed, RoarPoseDuration),
        ],
        [P.EyeGlow] =
        [
            Show(KraidHeadFrame.Closed, EyeGlowClosedDuration),
            Show(KraidHeadFrame.Opening, EyeGlowOpeningDuration),
            Show(KraidHeadFrame.Closed, EyeGlowClosedDuration),
        ],
        [P.Death] =
        [
            Show(KraidHeadFrame.Closed, DeathOpeningDuration),
            Show(KraidHeadFrame.Opening, DeathOpeningDuration),
            Show(KraidHeadFrame.Wider, DeathOpeningDuration),
            Cue(KraidHeadCue.DyingCry),
            Show(KraidHeadFrame.Open, DeathOpenDuration),
        ],
    });

    /// <summary>Each head animation, by the segment it starts at: its segments played once each, then a hold on its last pose.</summary>
    internal static Dictionary<KraidHeadSegment, Animation<KraidHeadSegment>> StartingAt { get; } = new Dictionary<KraidHeadSegment, Animation<KraidHeadSegment>>
    {
        [P.Roar] = new([Segments.Whole(P.Roar), Segments.Whole(P.RoarOpenHold), Segments.Whole(P.RoarClosing)], AnimationEnd.Holds),
        [P.EyeGlow] = new([Segments.Whole(P.EyeGlow)], AnimationEnd.Holds),
        [P.Death] = new([Segments.Whole(P.Death)], AnimationEnd.Holds),
    };

    /// <summary>The animation that starts at <paramref name="segment"/>.</summary>
    internal static Animation<KraidHeadSegment> StartingWith(KraidHeadSegment segment) => StartingAt[segment];

    /// <summary>Shows <paramref name="frame"/> for <paramref name="duration"/> updates.</summary>
    private static AnimationBeat<KraidHeadFrame, KraidHeadCue> Show(KraidHeadFrame frame, int duration) =>
        new AnimationBeat<KraidHeadFrame, KraidHeadCue>.Frame(frame, duration);

    /// <summary>Announces <paramref name="cue"/>.</summary>
    private static AnimationBeat<KraidHeadFrame, KraidHeadCue> Cue(KraidHeadCue cue) =>
        new AnimationBeat<KraidHeadFrame, KraidHeadCue>.Event(cue);
}
