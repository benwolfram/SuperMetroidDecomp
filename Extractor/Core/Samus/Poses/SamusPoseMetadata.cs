using System.Collections.Frozen;
using SuperMetroid.Core.Input;
using SuperMetroid.Core.Samus.Movement;
using SuperMetroid.Core.Samus.Projectiles;
using SuperMetroid.Core.Progression;

namespace SuperMetroid.Core.Samus.Poses;

/// <summary>Reads of Samus's pose definitions (<see cref="SamusPoseDefinitions"/>): collision radii, facing and movement, and the per-pose facts her movement consults, including the bomb-jump direction publication.</summary>
internal static partial class SamusPoseMetadata
{
    /// <summary>Reads a prospective pose's radius without publishing it to live collision state.</summary>
    /// <exception cref="InvalidOperationException">The pose is undefined.</exception>
    public static int ReadPoseYRadius(SamusPoseId pose) => SamusPoseTraits.Of(pose).VerticalRadius;

    /// <summary>The way an arbitrary current or prospective pose faces.</summary>
    public static SamusFacingDirection ReadFacingDirection(SamusPoseId pose) => SamusPoseTraits.Of(pose).Facing;

    /// <summary>Left-facing query for an arbitrary pose without mutating live state.</summary>
    public static bool IsFacingLeft(SamusPoseId pose) =>
        ReadFacingDirection(pose) == SamusFacingDirection.Left;

    /// <summary>Whether <paramref name="pose"/>'s definition moves as <paramref name="movement"/>.</summary>
    /// <exception cref="InvalidOperationException">The pose is undefined.</exception>
    private static bool Moves(SamusPoseId pose, SamusMovementType movement) => ReadMovementType(pose) == movement;

    /// <summary>
    /// Reads a prospective pose's movement type without mutating Samus.
    /// An undefined pose fails here, before it can be mistaken for a valid gameplay state downstream.
    /// </summary>
    public static SamusMovementType ReadMovementType(SamusPoseId pose) => SamusPoseTraits.Of(pose).Movement;

    /// <summary>What a current or prospective pose does with Samus's arm cannon.</summary>
    public static SamusPoseAim ReadAim(SamusPoseId pose) => SamusPoseTraits.Of(pose).Aim;

    /// <summary>True for the four drained crouching and standing bodies that Mother Brain's attack puts her in.</summary>
    public static bool IsDrainedPose(SamusPoseId pose) => SamusPoseTraits.IsIn(pose, SamusPoseFamily.Drained);

    /// <summary>
    /// True for the stable spin-jumping bodies, those that move as <see cref="SamusMovementType.SpinJumping"/>: the
    /// ordinary spin, Space Jump and Screw Attack facing either way. The input transitions use the ordinary spin jump as
    /// generic outputs; the spin-jump setup can then substitute Space Jump or Screw Attack without changing the movement
    /// step.
    /// </summary>
    public static bool IsSpinJumpPose(SamusPoseId pose) => Moves(pose, SamusMovementType.SpinJumping);

    /// <summary>True only for the two Screw Attack animation poses.</summary>
    public static bool IsScrewAttackPose(SamusPoseId pose) => SamusPoseTraits.IsIn(pose, SamusPoseFamily.ScrewAttack);

    /// <summary>True only for the two Space Jump animation poses.</summary>
    public static bool IsSpaceJumpPose(SamusPoseId pose) => SamusPoseTraits.IsIn(pose, SamusPoseFamily.SpaceJump);

    /// <summary>True for the four morph entry/exit poses handled by the posture-transition movement type.</summary>
    public static bool IsMorphTransitionPose(SamusPoseId pose) => SamusPoseTraits.IsIn(pose, SamusPoseFamily.MorphTransition);
}
