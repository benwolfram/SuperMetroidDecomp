using SuperMetroid.Core.Animation;
using static SuperMetroid.Core.DefinitionRun;
using K = SuperMetroid.Core.Bosses.Kraid.KraidPartCue;
using P = SuperMetroid.Core.Bosses.Kraid.KraidPartSegment;
using F = SuperMetroid.Core.Enemies.Artwork.EnemyFrameId;
using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Enemies.Artwork;

namespace SuperMetroid.Core.Bosses.Kraid;

/// <summary>
/// Kraid's typed part animations (#641, #1600, #1885): each foot, arm, lint and fingernail segment's beats, each beat naming
/// the pose it shows (#2210): an extracted picture, the foot's step from where its walk first shows that picture, and the
/// depth of the parts Kraid shows while he rises; and the animation starting at each, which plays its segments whole. A
/// pose the foot shows again straight after itself is one beat of both durations (#2296). The arm's normal swing marks
/// its start and its last frame, and
/// each walk its last frame and the backward walk each lap's start (#2301): the moments Kraid's lunges and walks wait on.
/// </summary>
internal static partial class KraidAnimations
{
    /// <summary>Every foot, arm, lint and fingernail segment's beats.</summary>
    internal static AnimationSegments<KraidPartSegment, KraidPartPose, KraidPartCue> Segments { get; } = new(
        new Dictionary<KraidPartSegment, AnimationBeat<KraidPartPose, KraidPartCue>[]>
    {
        [P.FootInitial] =
        [
            HoldSunk(F.KraidFootPlanted),
        ],
        [P.FootNeutral] =
        [
            Hold(F.KraidFootPlanted),
        ],
        [P.FootWalkingForward] =
        [
            .. ForwardStep(WalkStepDurations),
            Cue(K.StepLeft),
            Step(F.KraidFootPlanted, new(-6, 0), 1),
            Mark(K.WalkReachesEnd),
            Show(F.KraidFootPlanted, 1),
        ],
        [P.FootLungeForward] =
        [
            .. ForwardStep(LungeStepDurations),
            Step(F.KraidFootPlanted, new(-6, 0), 1),
            Cue(K.StepLeft),
            Mark(K.WalkReachesEnd),
            Show(F.KraidFootPlanted, 1),
        ],
        [P.FootWalkingBackward] =
        [
            Mark(K.WalkPlaysOn),
            Cue(K.StepRight),
            Show(F.KraidFootPlanted, 4),
            Cue(K.StepRight),
            Step(F.KraidFootPlanted, new(-4, 0), 1),
            Cue(K.StepRight),
            Step(F.KraidFootLifting, new(2, 5), 1),
            Cue(K.StepRight),
            Step(F.KraidFootLifting, new(0, 5), 1),
            Cue(K.StepRight),
            Step(F.KraidFootLifting, new(-2, 5), 1),
            Cue(K.StepRight),
            Step(F.KraidFootLifting, new(-4, 5), 1),
            Cue(K.StepRight),
            Step(F.KraidFootLifting, new(-6, 5), 1),
            Cue(K.RaiseBody),
            Cue(K.StepRight),
            Step(F.KraidFootLifting, new(-8, 5), 1),
            Cue(K.RaiseBody),
            Cue(K.StepRight),
            Step(F.KraidFootLifting, new(-10, 5), 1),
            Cue(K.RaiseBody),
            Cue(K.StepRight),
            Step(F.KraidFootLifting, new(-12, 5), 1),
            Cue(K.RaiseBody),
            Cue(K.StepRight),
            Step(F.KraidFootRaised, new(-4, 11), 1),
            Cue(K.LowerBodyAndShake),
            Cue(K.StepRight),
            Step(F.KraidFootRaised, new(-6, 11), 1),
            Cue(K.LowerBodyAndShake),
            Cue(K.StepRight),
            Step(F.KraidFootReaching, new(4, 0), 1),
            Cue(K.LowerBodyAndShake),
            Cue(K.StepRight),
            Step(F.KraidFootReaching, new(2, 0), 1),
            Cue(K.LowerBodyAndShake),
            Cue(K.StepSound),
            Show(F.KraidFootReaching, 1),
            Step(F.KraidFootSwinging, new(-12, 12), 20),
            Step(F.KraidFootSwinging, new(-10, 10), 4),
            Step(F.KraidFootSwinging, new(-8, 8), 4),
            Step(F.KraidFootSwinging, new(-6, 6), 4),
            Step(F.KraidFootSwinging, new(-4, 4), 4),
            Step(F.KraidFootSwinging, new(-2, 2), 4),
            Show(F.KraidFootSwinging, 4),
            Show(F.KraidFootRaised, 4),
            Step(F.KraidFootLifting, new(-8, -4), 4),
            Step(F.KraidFootLifting, new(-6, -3), 1),
            Step(F.KraidFootLifting, new(-4, -2), 1),
            Step(F.KraidFootLifting, new(-2, -1), 1),
            Show(F.KraidFootLifting, 1),
            Step(F.KraidFootPlanted, new(-8, -4), 1),
            Step(F.KraidFootPlanted, new(-6, -3), 1),
            Step(F.KraidFootPlanted, new(-4, -2), 1),
            Mark(K.WalkReachesEnd),
            Step(F.KraidFootPlanted, new(-2, -1), 1),
        ],
        [P.ArmNormal] =
        [
            Mark(K.ArmSwingBegins),
            .. ArmSwing(6, null),
            Mark(K.ArmReachesPause),
            Show(F.KraidArmRaisedClawOpen, 6),
        ],
        [P.ArmNormalPause] =
        [
            Show(F.KraidArmRaisedClawClosed, 32),
            Cue(K.SlowArmBelowHalfHealth),
        ],
        [P.ArmSlow] =
        [
            .. ArmSwing(8, null),
            Show(F.KraidArmRaisedClawOpen, 8),
            Show(F.KraidArmRaisedClawClosed, 48),
            Cue(K.SlowArmBelowHalfHealth),
        ],
        [P.ArmRisingOrSinking] =
        [
            .. ArmSwing(6, ActorDepth.BehindFrontParts),
            Sunk(F.KraidArmRaisedClawOpen, 6),
            Sunk(F.KraidArmRaisedClawClosed, 32),
        ],
        [P.ArmDyingOrPreparingToLunge] =
        [
            Show(F.KraidArmRaisedClawClosed, 6),
            Show(F.KraidArmDroopingDiagonal, 6),
            Hold(F.KraidArmOutstretched),
        ],
        [P.LintInitial] =
        [
            Hold(F.KraidLintBudding),
        ],
        [P.LintPostGrowth] =
        [
            Hold(F.KraidLintGrown),
        ],
        [P.NailLoop] =
        [
            Show(F.KraidNailTurned0, 3),
            Show(F.KraidNailTurned45, 3),
            Show(F.KraidNailTurned90, 3),
            Show(F.KraidNailTurned135, 3),
            Show(F.KraidNailTurned180, 3),
            Show(F.KraidNailTurned225, 3),
            Show(F.KraidNailTurned270, 3),
            Show(F.KraidNailTurned315, 3),
        ],
    });

    /// <summary>The animation that starts at each segment an owner can start or restart at.</summary>
    internal static Dictionary<KraidPartSegment, Animation<KraidPartSegment>> StartingAt { get; } = new Dictionary<KraidPartSegment, Animation<KraidPartSegment>>
    {
        [P.FootInitial] = new([Segments.Whole(P.FootInitial)], AnimationEnd.Holds),
        [P.FootNeutral] = new([Segments.Whole(P.FootNeutral)], AnimationEnd.Holds),
        [P.FootWalkingForward] = new([Segments.Whole(P.FootWalkingForward)], AnimationEnd.Holds),
        [P.FootLungeForward] = new([Segments.Whole(P.FootLungeForward)], AnimationEnd.Holds),
        [P.FootWalkingBackward] = Animation<KraidPartSegment>.Looping([Segments.Whole(P.FootWalkingBackward)]),
        [P.ArmNormal] = Animation<KraidPartSegment>.Looping([Segments.Whole(P.ArmNormal), Segments.Whole(P.ArmNormalPause)]),
        [P.ArmNormalPause] = Animation<KraidPartSegment>.Looping([Segments.Whole(P.ArmNormalPause), Segments.Whole(P.ArmNormal)]),
        [P.ArmSlow] = Animation<KraidPartSegment>.Looping([Segments.Whole(P.ArmSlow)]),
        [P.ArmRisingOrSinking] = Animation<KraidPartSegment>.Looping([Segments.Whole(P.ArmRisingOrSinking)]),
        [P.ArmDyingOrPreparingToLunge] = new([Segments.Whole(P.ArmDyingOrPreparingToLunge)], AnimationEnd.Holds),
        [P.LintInitial] = new([Segments.Whole(P.LintInitial)], AnimationEnd.Holds),
        [P.LintPostGrowth] = new([Segments.Whole(P.LintPostGrowth)], AnimationEnd.Holds),
        [P.NailLoop] = Animation<KraidPartSegment>.Looping([Segments.Whole(P.NailLoop)]),
    };

    /// <summary>The animation that starts at <paramref name="segment"/>.</summary>
    internal static Animation<KraidPartSegment> StartingWith(KraidPartSegment segment) => StartingAt[segment];

    /// <summary>
    /// The arm's swing from raised to its lowered hook and back (#2557), its pictures listed once: the normal, slow and sunk
    /// swings each show them at their own duration and depth.
    /// </summary>
    private static AnimationBeat<KraidPartPose, KraidPartCue>[] ArmSwing(int duration, ActorDepth? depth) =>
    [
        Pose(F.KraidArmRaisedClawClosed, duration, depth),
        Pose(F.KraidArmRaisedClawOpen, duration, depth),
        Pose(F.KraidArmLoweringClawHooked, duration, depth),
        Pose(F.KraidArmLevelClawHooked, duration, depth),
        Pose(F.KraidArmLevelClawHangingDown, duration, depth),
        Pose(F.KraidArmLevelClawCurlingUnder, duration, depth),
        Pose(F.KraidArmLevelClawTucked, duration, depth),
        Pose(F.KraidArmLevelClawTuckedTight, duration, depth),
        Pose(F.KraidArmLevelClawFolded, duration, depth),
        Pose(F.KraidArmLevelClawFoldedFlat, duration, depth),
        Pose(F.KraidArmLevelClawTuckedTight, duration, depth),
        Pose(F.KraidArmLevelClawTucked, duration, depth),
        Pose(F.KraidArmLevelClawCurlingUnder, duration, depth),
        Pose(F.KraidArmLevelClawHangingDown, duration, depth),
        Pose(F.KraidArmLevelClawHooked, duration, depth),
        Pose(F.KraidArmLoweringClawHooked, duration, depth),
    ];

    /// <summary>Shows <paramref name="picture"/> at <paramref name="depth"/>, where none is the part's own, for <paramref name="duration"/> updates.</summary>
    private static AnimationBeat<KraidPartPose, KraidPartCue> Pose(EnemyFrameId picture, int duration, ActorDepth? depth) =>
        new AnimationBeat<KraidPartPose, KraidPartCue>.Frame(new KraidPartPose(picture) { Depth = depth }, duration);

    /// <summary>The durations of the foot's forward step as he walks, beat by beat (#2557).</summary>
    private static int[] WalkStepDurations => [.. Repeated(4, 11), 3, .. Repeated(1, 5), 16, 1, .. Repeated(4, 3), .. Repeated(1, 9)];

    /// <summary>The durations of the foot's forward step as he lunges, beat by beat (#2557).</summary>
    private static int[] LungeStepDurations => [.. Repeated(1, 17), 4, 1, .. Repeated(2, 3), .. Repeated(1, 9)];

    /// <summary>
    /// The foot's forward step (#2557): its poses, placements and cues in order, each beat lasting the duration
    /// <paramref name="durations"/> gives it, the walk's or the lunge's.
    /// </summary>
    private static AnimationBeat<KraidPartPose, KraidPartCue>[] ForwardStep(int[] durations) =>
    [
        Show(F.KraidFootPlanted, durations[0]),
        Step(F.KraidFootPlanted, new(-2, -1), durations[1]),
        Step(F.KraidFootPlanted, new(-4, -2), durations[2]),
        Step(F.KraidFootPlanted, new(-6, -3), durations[3]),
        Step(F.KraidFootPlanted, new(-8, -4), durations[4]),
        Show(F.KraidFootLifting, durations[5]),
        Step(F.KraidFootLifting, new(-2, -1), durations[6]),
        Step(F.KraidFootLifting, new(-4, -2), durations[7]),
        Step(F.KraidFootLifting, new(-6, -3), durations[8]),
        Step(F.KraidFootLifting, new(-8, -4), durations[9]),
        Show(F.KraidFootRaised, durations[10]),
        Show(F.KraidFootSwinging, durations[11]),
        Step(F.KraidFootSwinging, new(-2, 2), durations[12]),
        Step(F.KraidFootSwinging, new(-4, 4), durations[13]),
        Step(F.KraidFootSwinging, new(-6, 6), durations[14]),
        Step(F.KraidFootSwinging, new(-8, 8), durations[15]),
        Step(F.KraidFootSwinging, new(-10, 10), durations[16]),
        Step(F.KraidFootSwinging, new(-12, 12), durations[17]),
        Cue(K.RaiseBody),
        Cue(K.StepLeft),
        Show(F.KraidFootReaching, durations[18]),
        Cue(K.RaiseBody),
        Cue(K.StepLeft),
        Step(F.KraidFootReaching, new(2, 0), durations[19]),
        Cue(K.RaiseBody),
        Cue(K.StepLeft),
        Step(F.KraidFootReaching, new(2, 0), durations[20]),
        Cue(K.RaiseBody),
        Cue(K.StepLeft),
        Step(F.KraidFootRaised, new(-6, 11), durations[21]),
        Cue(K.LowerBodyAndShake),
        Cue(K.StepLeft),
        Step(F.KraidFootRaised, new(-4, 11), durations[22]),
        Cue(K.LowerBodyAndShake),
        Cue(K.StepLeft),
        Step(F.KraidFootLifting, new(-12, 5), durations[23]),
        Cue(K.LowerBodyAndShake),
        Cue(K.StepLeft),
        Step(F.KraidFootLifting, new(-10, 5), durations[24]),
        Cue(K.LowerBodyAndShake),
        Cue(K.StepLeft),
        Cue(K.StepSound),
        Step(F.KraidFootLifting, new(-8, 5), durations[25]),
        Cue(K.StepLeft),
        Step(F.KraidFootLifting, new(-6, 5), durations[26]),
        Cue(K.StepLeft),
        Step(F.KraidFootLifting, new(-4, 5), durations[27]),
        Cue(K.StepLeft),
        Step(F.KraidFootLifting, new(-2, 5), durations[28]),
        Cue(K.StepLeft),
        Step(F.KraidFootLifting, new(0, 5), durations[29]),
        Cue(K.StepLeft),
        Step(F.KraidFootLifting, new(2, 5), durations[30]),
    ];

    /// <summary>Shows <paramref name="picture"/> where the part stands for <paramref name="duration"/> updates.</summary>
    private static AnimationBeat<KraidPartPose, KraidPartCue> Show(EnemyFrameId picture, int duration) =>
        new AnimationBeat<KraidPartPose, KraidPartCue>.Frame(new KraidPartPose(picture), duration);

    /// <summary>
    /// Shows the foot's <paramref name="picture"/> moved by <paramref name="step"/> from where its walk first shows it, its
    /// collision moved with it, for <paramref name="duration"/> updates.
    /// </summary>
    private static AnimationBeat<KraidPartPose, KraidPartCue> Step(EnemyFrameId picture, Offset16<RoomPixels> step, int duration) =>
        new AnimationBeat<KraidPartPose, KraidPartCue>.Frame(new KraidPartPose(picture) { Placement = step }, duration);

    /// <summary>
    /// Shows <paramref name="picture"/> behind the room's front tiles, as Kraid shows his arm while he rises or sinks, for
    /// <paramref name="duration"/> updates.
    /// </summary>
    private static AnimationBeat<KraidPartPose, KraidPartCue> Sunk(EnemyFrameId picture, int duration) =>
        new AnimationBeat<KraidPartPose, KraidPartCue>.Frame(new KraidPartPose(picture) { Depth = ActorDepth.BehindFrontParts }, duration);

    /// <summary>
    /// Shows <paramref name="picture"/> for good (#1627, #2213): the part rests on it until its owner starts another animation.
    /// The feet's standing poses, the belly lints' poses and the arm's last lunge-ready pose are held: nothing waits on a
    /// part's frame running out or showing anew, and every lunge and the death start the arm's next animation long before
    /// any frame duration could run out.
    /// </summary>
    private static AnimationBeat<KraidPartPose, KraidPartCue> Hold(EnemyFrameId picture) =>
        new AnimationBeat<KraidPartPose, KraidPartCue>.HeldFrame(new KraidPartPose(picture));

    /// <summary>Holds <paramref name="picture"/> behind the room's front tiles, as Kraid shows his foot before his rise ends.</summary>
    private static AnimationBeat<KraidPartPose, KraidPartCue> HoldSunk(EnemyFrameId picture) =>
        new AnimationBeat<KraidPartPose, KraidPartCue>.HeldFrame(new KraidPartPose(picture) { Depth = ActorDepth.BehindFrontParts });

    /// <summary>Publishes <paramref name="cue"/>.</summary>
    private static AnimationBeat<KraidPartPose, KraidPartCue> Cue(KraidPartCue cue) =>
        new AnimationBeat<KraidPartPose, KraidPartCue>.Event(cue);

    /// <summary>Marks the moment <paramref name="moment"/> names (#2301), which the part's state notes and which plays nothing.</summary>
    private static AnimationBeat<KraidPartPose, KraidPartCue> Mark(KraidPartCue moment) =>
        new AnimationBeat<KraidPartPose, KraidPartCue>.Marker(moment);
}