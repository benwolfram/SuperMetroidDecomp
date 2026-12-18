using SuperMetroid.Core.Animation;
using P = SuperMetroid.Core.Enemies.Animals.EscapeDachoraSegment;
using SuperMetroid.Core.Enemies.Artwork;

namespace SuperMetroid.Core.Enemies.Animals;

/// <summary>
/// The escaping Dachora's typed animations (#641, #1600). Each frame shows a <see cref="EnemyFrameId"/> and
/// each cue is a <see cref="EscapeDachoraCue"/> with the values it acts on. Around the shaft it runs its laps
/// left and then right (<see cref="LapsEachWay"/>), counting its laps; each lap's end is a cue its owner may take elsewhere (#2061, #2167).
/// </summary>
internal static partial class EscapeDachoraAnimations
{
    /// <summary>Every segment's beats.</summary>
    internal static AnimationSegments<EscapeDachoraSegment, EnemyFrameId, EscapeDachoraCue> Segments { get; } = new(
        new Dictionary<EscapeDachoraSegment, AnimationBeat<EnemyFrameId, EscapeDachoraCue>[]>
    {
        [P.RunningAroundLowTideLeft] =
        [
            .. Stride(DachoraStride.Left, 3, -LapStepPixels),
            Cue(new EscapeDachoraCue.LowTideLapEnds(Lap: HorizontalDirection.Left)),
            Cue(new EscapeDachoraCue.LapEnds(Lap: HorizontalDirection.Left)),
        ],
        [P.RunningAroundLowTideRight] =
        [
            .. Stride(DachoraStride.Right, 3, LapStepPixels),
            Cue(new EscapeDachoraCue.LowTideLapEnds(Lap: HorizontalDirection.Right)),
            Cue(new EscapeDachoraCue.LapEnds(Lap: HorizontalDirection.Right)),
        ],
        [P.RunningAroundHighTideLeft] =
        [
            .. Stride(DachoraStride.Left, 2, -LapStepPixels),
            Cue(new EscapeDachoraCue.LapEnds(Lap: HorizontalDirection.Left)),
        ],
        [P.RunningAroundHighTideRight] =
        [
            .. Stride(DachoraStride.Right, 2, LapStepPixels),
            Cue(new EscapeDachoraCue.LapEnds(Lap: HorizontalDirection.Right)),
        ],
        [P.RunningForEscape] =
        [
            Show(EnemyFrameId.DachoraRunningLeftFarLegBack, 30),
        ],
        [P.RunningForEscapeAccelerating] =
        [
            .. Stride(DachoraStride.Right, new DachoraStridePace(90, 5, 5, 4, 4, 4), LapStepPixels),
            .. Stride(DachoraStride.Right, new DachoraStridePace(3, 3, 3, 2, 2, 2), LapStepPixels),
        ],
        [P.RunningForEscapeMaximumSpeed] = Stride(DachoraStride.Right, 1, LapStepPixels),
    });

    /// <summary>The pixels the escaping Dachora steps with each pose of its stride, toward the way it runs.</summary>
    private const int LapStepPixels = 6;

    /// <summary>How many laps the escaping Dachora runs each way before it turns around.</summary>
    private const int LapsEachWay = 5;

    /// <summary>Its laps left then right at low tide, each lap counted, over and over (#2061).</summary>
    internal static Animation<P> RunningAroundLowTide { get; } =
        Animation<P>.Looping([Segments.Repeated(P.RunningAroundLowTideLeft, LapsEachWay), Segments.Repeated(P.RunningAroundLowTideRight, LapsEachWay)]);

    /// <summary>Its quicker laps left then right at high tide, each lap counted, over and over (#2061).</summary>
    internal static Animation<P> RunningAroundHighTide { get; } =
        Animation<P>.Looping([Segments.Repeated(P.RunningAroundHighTideLeft, LapsEachWay), Segments.Repeated(P.RunningAroundHighTideRight, LapsEachWay)]);

    /// <summary>The pause, the acceleration, then the sprint at full speed for good.</summary>
    internal static Animation<P> RunningForEscape { get; } = Animation<P>.LeadingInto(
        [Segments.Whole(P.RunningForEscape), Segments.Whole(P.RunningForEscapeAccelerating)], [Segments.Whole(P.RunningForEscapeMaximumSpeed)]);

    /// <summary>The acceleration, then the sprint at full speed for good.</summary>
    internal static Animation<P> RunningForEscapeAccelerating { get; } = Animation<P>.LeadingInto(
        [Segments.Whole(P.RunningForEscapeAccelerating)], [Segments.Whole(P.RunningForEscapeMaximumSpeed)]);

    /// <summary>
    /// One <paramref name="stride"/> (#2477), each pose shown for <paramref name="updates"/> updates and followed by a step of
    /// <paramref name="step"/> pixels.
    /// </summary>
    private static AnimationBeat<EnemyFrameId, EscapeDachoraCue>[] Stride(DachoraStride stride, int updates, int step) =>
        Stride(stride, new DachoraStridePace(updates, updates, updates, updates, updates, updates), step);

    /// <summary>
    /// One <paramref name="stride"/> whose pace changes from pose to pose (#2477): each pose shown for the updates
    /// <paramref name="pace"/> gives it and followed by a step of <paramref name="step"/> pixels.
    /// </summary>
    private static AnimationBeat<EnemyFrameId, EscapeDachoraCue>[] Stride(DachoraStride stride, DachoraStridePace pace, int step) =>
    [
        Show(stride.FarLegBack, pace.FarLegBack), Move(step), Show(stride.FarLegPassing, pace.FarLegPassing), Move(step),
        Show(stride.FarLegReaching, pace.FarLegReaching), Move(step), Show(stride.NearLegBack, pace.NearLegBack), Move(step),
        Show(stride.NearLegPassing, pace.NearLegPassing), Move(step), Show(stride.NearLegReaching, pace.NearLegReaching), Move(step),
    ];

    /// <summary>A step of <paramref name="step"/> pixels.</summary>
    private static AnimationBeat<EnemyFrameId, EscapeDachoraCue> Move(int step) => Cue(new EscapeDachoraCue.Move(Offset: step));

    /// <summary>Shows <paramref name="frame"/> for <paramref name="duration"/> updates.</summary>
    private static AnimationBeat<EnemyFrameId, EscapeDachoraCue> Show(EnemyFrameId frame, int duration) => new AnimationBeat<EnemyFrameId, EscapeDachoraCue>.Frame(frame, duration);

    /// <summary>Publishes <paramref name="cue"/>.</summary>
    private static AnimationBeat<EnemyFrameId, EscapeDachoraCue> Cue(EscapeDachoraCue cue) => new AnimationBeat<EnemyFrameId, EscapeDachoraCue>.Event(cue);
}
