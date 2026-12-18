using System.Collections.Frozen;
using static SuperMetroid.Core.Samus.Poses.SamusPoseId;
using static SuperMetroid.Core.Samus.Projectiles.SamusProjectileDirection;
using SuperMetroid.Core.Samus.Poses;
using SuperMetroid.Core.Samus.Projectiles;

namespace SuperMetroid.Core.Samus.Grapple;

/// <summary>Grapple connection, cancellation and dropped-pose mechanics, not visual assets.</summary>
internal static partial class GrappleConnectionDefinitions
{
    /// <summary>The turn a stop's reflection mirrors it about: its reflected angle is this turn less its own, one whole step.</summary>
    internal static readonly RotationAngle ReflectionTurn = RotationAngle.FromSteps(1);

    /// <summary>
    /// The grapple's four authored collision stops. Each has a left/right reflection on the other side, and a swing
    /// compares the eight exact angles: the angle reflects as <see cref="ReflectionTurn"/> less the stop's own, X negates
    /// and the pose swaps facing; Y and the phase are shared.
    /// </summary>
    internal static readonly SpecialConnection[] AuthoredStops =
    [
        new(RotationAngle.FromStepFraction(429, 2), GrappleCrouchingDownRightPose, new(-30, -24), GrapplePhase.ConnectedLocked),
        new(RotationAngle.FromStepFraction(359, 2), GrappleCrouchingDownRightPose, new(-28, -8), GrapplePhase.ConnectedLocked),
        new(RotationAngle.FromStepFraction(213, 2), GrappleWallContactRightPose, new(24, 16), GrapplePhase.WallGrab),
        new(RotationAngle.FromStepFraction(231, 2), GrappleWallContactLeftPose, new(-8, 16), GrapplePhase.WallGrab),
    ];

    /// <summary>One rope angle at which the swing stops, with the pose and place Samus stops in.</summary>
    /// <param name="Angle">The rope angle that triggers the stop.</param>
    /// <param name="Pose">Samus's pose at the stop.</param>
    /// <param name="SamusOffset">Samus's room-pixel position relative to the grapple anchor.</param>
    /// <param name="Phase">The phase the stop holds the grapple in: locked in place, or grabbing the wall (#2553).</param>
    internal readonly partial record struct SpecialConnection(RotationAngle Angle, SamusPoseId Pose, Offset16<RoomPixels> SamusOffset, GrapplePhase Phase);
}
