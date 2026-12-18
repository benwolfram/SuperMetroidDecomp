namespace SuperMetroid.Core.Compatibility;

/// <summary>
/// The extending grapple rope's step keeps parts of the update before's step (#1752). Each update the rope's end moves
/// in <see cref="Substeps"/> equal substeps, probing for a block or enemy after each, and each substep on each axis is a
/// quarter of the rope's extension speed; but the game builds the quarter over the update before's step without clearing
/// it, so the substeps need not add up to the speed. On every axis the step's fraction gains a quarter of the part of the
/// update before's fraction finer than the speed's 256ths of a pixel. Along an axis the rope extends rightward or
/// downward, the step's whole pixels also gain a quarter of the update before's whole pixels counted in whole 256-pixel
/// lengths, and an odd fraction the update before sets the step back half the room's coordinate range, which carries the
/// end across the coordinate seam; along an axis it extends leftward or upward, the step keeps only the speed's own whole
/// pixels.
/// </summary>
/// <remarks>
/// A rule with no state: the step it builds is kept by the rope (<c>SamusGrappleState</c>), cleared when the beam is
/// fired, and handed back the next update. Consulted once an update while the beam extends, after the firing update's
/// enemy test and before its substeps move the end (<c>SamusGrappleMovement.StepFiring</c>). Evidence: the original
/// extension routine divides the speed's fraction and whole parts into the storage that held the update before's quarter
/// with partial stores, leaving the parts the speed does not reach; the grapple extension arithmetic check
/// (<c>GrappleExtensionArithmeticVerification</c>) compares the step for every speed over previous steps that cover each
/// kept part with the arithmetic it replaced.
/// </remarks>
public static partial class GrappleExtensionStepCarryover
{
    /// <summary>The substeps the extending rope moves and probes in each update, each by a quarter of its speed.</summary>
    public const int Substeps = 4;
}
