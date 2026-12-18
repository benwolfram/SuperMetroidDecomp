namespace SuperMetroid.Core.Areas.Ceres;

/// <summary>
/// The written key of each <see cref="CeresElevatorArrivalPose"/> (#2520), written out so renaming a member never
/// changes a name the assets, an extracted document or a save spells it by.
/// </summary>
internal static partial class CeresElevatorArrivalPoseKeys
{
    /// <summary>Each CeresElevatorArrivalPose member's written key.</summary>
    internal static WrittenKeys<CeresElevatorArrivalPose> Written { get; } = new(new Dictionary<CeresElevatorArrivalPose, string>
    {
        [CeresElevatorArrivalPose.PadUnlit] = "PadUnlit",
        [CeresElevatorArrivalPose.PadLit] = "PadLit",
        [CeresElevatorArrivalPose.Platform] = "Platform",
    });

    /// <summary>The CeresElevatorArrivalPose members in the order the assets list them (#2567), written out beside the keys so reordering the members never reorders an extracted sheet or document.</summary>
    internal static IReadOnlyList<CeresElevatorArrivalPose> ListedOrder { get; } =
    [
        CeresElevatorArrivalPose.PadUnlit,
        CeresElevatorArrivalPose.PadLit,
        CeresElevatorArrivalPose.Platform,
    ];
}
