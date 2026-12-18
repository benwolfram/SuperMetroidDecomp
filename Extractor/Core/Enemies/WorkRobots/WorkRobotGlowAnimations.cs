using SuperMetroid.Core.Animation;

namespace SuperMetroid.Core.Enemies.WorkRobots;

/// <summary>
/// The powered Work Robots' glow (#2380): its steps, each showing a place of the glow for its hold, which the room loops
/// while the glow runs. The way back passes the places between the ends again (#2393). A powered robot's setup starts the
/// glow on its last step for one update, so its first step shows on the next.
/// </summary>
internal static partial class WorkRobotGlowAnimations
{
    /// <summary>Every run's beats.</summary>
    internal static AnimationSegments<WorkRobotGlowSegment, WorkRobotGlowPlace, NoAnimationCue> Segments { get; } = new(
        new Dictionary<WorkRobotGlowSegment, AnimationBeat<WorkRobotGlowPlace, NoAnimationCue>[]>
    {
        [WorkRobotGlowSegment.Glowing] =
        [
            Show(WorkRobotGlowPlace.AtFirstEnd, WorkRobotGlowDefinitions.EndHold),
            Show(WorkRobotGlowPlace.NearFirstEnd, WorkRobotGlowDefinitions.PassingHold),
            Show(WorkRobotGlowPlace.NearFarEnd, WorkRobotGlowDefinitions.PassingHold),
            Show(WorkRobotGlowPlace.AtFarEnd, WorkRobotGlowDefinitions.EndHold),
            Show(WorkRobotGlowPlace.NearFarEnd, WorkRobotGlowDefinitions.PassingHold),
            Show(WorkRobotGlowPlace.NearFirstEnd, WorkRobotGlowDefinitions.PassingHold),
        ],
        [WorkRobotGlowSegment.Restarting] =
        [
            Show(WorkRobotGlowPlace.NearFirstEnd, WorkRobotGlowDefinitions.RestartHold),
        ],
    });

    /// <summary>The places the glow's steps show, in the order it shows them, from its first step.</summary>
    internal static IReadOnlyList<WorkRobotGlowPlace> Cycle { get; } =
        Segments.FramesShownBy(WorkRobotGlowSegment.Glowing);

    /// <summary>
    /// Each place the glow shows, once, in the order its cycle first shows them (#2393): the extractor writes one shade for
    /// each, named by the place (<see cref="Artwork.WorkRobotShades.Glow"/>).
    /// </summary>
    internal static IReadOnlyList<WorkRobotGlowPlace> Places { get; } = [.. Cycle.Distinct()];

    /// <summary>Shows <paramref name="place"/> for <paramref name="updates"/> updates.</summary>
    private static AnimationBeat<WorkRobotGlowPlace, NoAnimationCue> Show(WorkRobotGlowPlace place, int updates) =>
        new AnimationBeat<WorkRobotGlowPlace, NoAnimationCue>.Frame(place, updates);
}
