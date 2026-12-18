using SuperMetroid.Core.Earthquakes;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Rooms.RoomObjects;

namespace SuperMetroid.Core.Bosses.MotherBrain;

/// <summary>
/// How the tubes about Mother Brain's tank collapse in her fake death (#2216): the free enemy projectiles the collapse
/// waits for, the waits between its steps, the blocks each step clears, where the ceiling tubes start falling, how the
/// tubes fall, and how the main tube carries her head down and lands her.
/// </summary>
internal static partial class MotherBrainTubeCollapseDefinitions
{
    /// <summary>The updates the collapse waits after clearing a tube's blocks before the next tube falls, the last being the update it falls on.</summary>
    internal const int StepWaitUpdates = 33;

    /// <summary>
    /// The updates the collapse waits after clearing the last side tube's blocks before the main tube falls, the last being
    /// the update it falls on.
    /// </summary>
    internal const int MainTubeWaitUpdates = 3;

    /// <summary>
    /// The tubes the collapse drops, in the order they fall (#2258): what falls, the blocks clearing its place leaves, and
    /// the wait after the clear before the next tube falls; the main tube falls last and waits for none.
    /// </summary>
    internal static IReadOnlyList<MotherBrainTubeDrop> Drops { get; } =
    [
        new MotherBrainBottomTubeDrop(MotherBrainTubePiece.BottomLeft,
            new(new(5, 9), MotherBrainRoomMutation.ClearBottomLeftTube), StepWaitUpdates) { WaitsForFreeProjectiles = true },
        new MotherBrainTopTubeDrop(RoomEnemyProjectileKind.MotherBrainTopRightTube, MotherBrainTopTubeSegment.TopRight, new(152, 47),
            new(new(9, 2), MotherBrainRoomMutation.ClearCeilingBlock), StepWaitUpdates),
        new MotherBrainTopTubeDrop(RoomEnemyProjectileKind.MotherBrainTopLeftTube, MotherBrainTopTubeSegment.TopLeft, new(104, 47),
            new(new(6, 2), MotherBrainRoomMutation.ClearCeilingBlock), StepWaitUpdates),
        new MotherBrainBottomTubeDrop(MotherBrainTubePiece.BottomRight,
            new(new(10, 9), MotherBrainRoomMutation.ClearBottomRightTube), StepWaitUpdates),
        new MotherBrainBottomTubeDrop(MotherBrainTubePiece.BottomMiddleLeft,
            new(new(6, 10), MotherBrainRoomMutation.ClearBottomMiddleSideTube), StepWaitUpdates),
        new MotherBrainTopTubeDrop(RoomEnemyProjectileKind.MotherBrainTopMiddleLeftTube, MotherBrainTopTubeSegment.TopMiddleLeft, new(120, 59),
            new(new(7, 2), MotherBrainRoomMutation.ClearCeilingTube), StepWaitUpdates),
        new MotherBrainTopTubeDrop(RoomEnemyProjectileKind.MotherBrainTopMiddleRightTube, MotherBrainTopTubeSegment.TopMiddleRight, new(136, 59),
            new(new(8, 2), MotherBrainRoomMutation.ClearCeilingTube), StepWaitUpdates),
        new MotherBrainBottomTubeDrop(MotherBrainTubePiece.BottomMiddleRight,
            new(new(9, 10), MotherBrainRoomMutation.ClearBottomMiddleSideTube), MainTubeWaitUpdates),
        new MotherBrainMainTubeDrop(new(new(7, 7), MotherBrainRoomMutation.ClearBottomMiddleTubes)),
    ];

    /// <summary>The gravity a falling tube gains each update.</summary>
    internal static readonly SignedEightEight TubeGravity = SignedEightEight.FromPixelFraction(3, 128);

    /// <summary>The floor a falling ceiling tube smokes and is removed at.</summary>
    internal const int CeilingTubeFloorY = 208;

    /// <summary>
    /// Where the explosions about her tank burst as she fakes her death, in the order they burst (#2315), starting again
    /// after the last.
    /// </summary>
    internal static IReadOnlyList<Position16<RoomPixels>> FakeDeathExplosionPositions { get; } =
    [
        new(120, 206),
        new(138, 72),
        new(124, 170),
        new(120, 52),
        new(138, 146),
        new(124, 90),
        new(120, 132),
        new(136, 116),
    ];

    /// <summary>The ceiling block her fake death's flash clears above her tank.</summary>
    internal static readonly RoomObjectSpawnRequest<MotherBrainRoomMutation> CeilingBlock =
        new(new(14, 2), MotherBrainRoomMutation.ClearCeilingBlock);
}
