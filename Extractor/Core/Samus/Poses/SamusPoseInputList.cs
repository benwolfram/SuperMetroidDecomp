namespace SuperMetroid.Core.Samus.Poses;

/// <summary>
/// The input-transition lists Samus's poses select (#1929), each named for the poses it serves: poses that share their
/// transitions share a list.
/// </summary>
internal sealed partial class SamusPoseInputList
{
    /// <summary>The list's name, for diagnostics.</summary>
    private readonly string _name;

    /// <summary>A list named <paramref name="name"/>.</summary>
    /// <param name="name">The list's name, for diagnostics.</param>
    private SamusPoseInputList(string name) => _name = name;

    /// <summary>
    /// The list with no transitions, which every pose whose input does not change it selects: turns in the air and while
    /// crouching or falling, posture and morph transitions, the Grapple's poses, the shinespark, Crystal Flash, the X-ray
    /// scope, death, the drained poses, the glitch balls and their knockbacks.
    /// </summary>
    internal static SamusPoseInputList NoInputTransitions { get; } = new(nameof(NoInputTransitions));

    /// <summary>The input-transition list of both forward-facing poses, in the power suit and suited.</summary>
    internal static SamusPoseInputList ForwardFacing { get; } = new(nameof(ForwardFacing));

    /// <summary>The input-transition list of the right-facing standing poses and the landings, whatever their aim.</summary>
    internal static SamusPoseInputList StandingAndLandingRight { get; } = new(nameof(StandingAndLandingRight));

    /// <summary>The input-transition list of the left-facing standing poses and the landings, whatever their aim.</summary>
    internal static SamusPoseInputList StandingAndLandingLeft { get; } = new(nameof(StandingAndLandingLeft));

    /// <summary>The input-transition list of the right-facing running poses, whatever their aim.</summary>
    internal static SamusPoseInputList RunningRight { get; } = new(nameof(RunningRight));

    /// <summary>The input-transition list of the left-facing running poses, whatever their aim.</summary>
    internal static SamusPoseInputList RunningLeft { get; } = new(nameof(RunningLeft));

    /// <summary>The input-transition list of the right-facing jump transitions, whatever their aim.</summary>
    internal static SamusPoseInputList JumpTransitionRight { get; } = new(nameof(JumpTransitionRight));

    /// <summary>The input-transition list of the left-facing jump transitions, whatever their aim.</summary>
    internal static SamusPoseInputList JumpTransitionLeft { get; } = new(nameof(JumpTransitionLeft));

    /// <summary>The input-transition list of the right-facing neutral, forward, aimed-up and diagonal normal jumps.</summary>
    internal static SamusPoseInputList NormalJumpRight { get; } = new(nameof(NormalJumpRight));

    /// <summary>The input-transition list of the left-facing neutral, forward, aimed-up and diagonal normal jumps.</summary>
    internal static SamusPoseInputList NormalJumpLeft { get; } = new(nameof(NormalJumpLeft));

    /// <summary>The input-transition list of the damage boost left poses.</summary>
    internal static SamusPoseInputList DamageBoostLeft { get; } = new(nameof(DamageBoostLeft));

    /// <summary>The input-transition list of the damage boost right poses.</summary>
    internal static SamusPoseInputList DamageBoostRight { get; } = new(nameof(DamageBoostRight));

    /// <summary>The input-transition list of the spin jump right poses.</summary>
    internal static SamusPoseInputList SpinJumpRight { get; } = new(nameof(SpinJumpRight));

    /// <summary>The input-transition list of the spin jump left poses.</summary>
    internal static SamusPoseInputList SpinJumpLeft { get; } = new(nameof(SpinJumpLeft));

    /// <summary>The input-transition list of the space jump right poses.</summary>
    internal static SamusPoseInputList SpaceJumpRight { get; } = new(nameof(SpaceJumpRight));

    /// <summary>The input-transition list of the space jump left poses.</summary>
    internal static SamusPoseInputList SpaceJumpLeft { get; } = new(nameof(SpaceJumpLeft));

    /// <summary>The input-transition list of the screw attack right poses.</summary>
    internal static SamusPoseInputList ScrewAttackRight { get; } = new(nameof(ScrewAttackRight));

    /// <summary>The input-transition list of the screw attack left poses.</summary>
    internal static SamusPoseInputList ScrewAttackLeft { get; } = new(nameof(ScrewAttackLeft));

    /// <summary>The input-transition list of the right-facing morph ball on the ground, still or rolling.</summary>
    internal static SamusPoseInputList MorphBallRight { get; } = new(nameof(MorphBallRight));

    /// <summary>The input-transition list of the left-facing morph ball on the ground, still or rolling.</summary>
    internal static SamusPoseInputList MorphBallLeft { get; } = new(nameof(MorphBallLeft));

    /// <summary>The input-transition list of the crouching right poses.</summary>
    internal static SamusPoseInputList CrouchingRight { get; } = new(nameof(CrouchingRight));

    /// <summary>The input-transition list of the crouching left poses.</summary>
    internal static SamusPoseInputList CrouchingLeft { get; } = new(nameof(CrouchingLeft));

    /// <summary>The input-transition list of the falling right poses.</summary>
    internal static SamusPoseInputList FallingRight { get; } = new(nameof(FallingRight));

    /// <summary>The input-transition list of the falling left poses.</summary>
    internal static SamusPoseInputList FallingLeft { get; } = new(nameof(FallingLeft));

    /// <summary>The input-transition list of the morph ball falling right poses.</summary>
    internal static SamusPoseInputList MorphBallFallingRight { get; } = new(nameof(MorphBallFallingRight));

    /// <summary>The input-transition list of the morph ball falling left poses.</summary>
    internal static SamusPoseInputList MorphBallFallingLeft { get; } = new(nameof(MorphBallFallingLeft));

    /// <summary>The input-transition list of the left-facing moonwalk poses, whatever their aim.</summary>
    internal static SamusPoseInputList MoonwalkLeft { get; } = new(nameof(MoonwalkLeft));

    /// <summary>The input-transition list of the right-facing moonwalk poses, whatever their aim.</summary>
    internal static SamusPoseInputList MoonwalkRight { get; } = new(nameof(MoonwalkRight));

    /// <summary>The input-transition list of the knockback right poses.</summary>
    internal static SamusPoseInputList KnockbackRight { get; } = new(nameof(KnockbackRight));

    /// <summary>The input-transition list of the knockback left poses.</summary>
    internal static SamusPoseInputList KnockbackLeft { get; } = new(nameof(KnockbackLeft));

    /// <summary>The input-transition list of the right-facing spring ball on the ground, still or moving.</summary>
    internal static SamusPoseInputList SpringBallGroundRight { get; } = new(nameof(SpringBallGroundRight));

    /// <summary>The input-transition list of the left-facing spring ball on the ground, still or moving.</summary>
    internal static SamusPoseInputList SpringBallGroundLeft { get; } = new(nameof(SpringBallGroundLeft));

    /// <summary>The input-transition list of the spring ball falling right poses.</summary>
    internal static SamusPoseInputList SpringBallFallingRight { get; } = new(nameof(SpringBallFallingRight));

    /// <summary>The input-transition list of the spring ball falling left poses.</summary>
    internal static SamusPoseInputList SpringBallFallingLeft { get; } = new(nameof(SpringBallFallingLeft));

    /// <summary>The input-transition list of the spring ball jump right poses.</summary>
    internal static SamusPoseInputList SpringBallJumpRight { get; } = new(nameof(SpringBallJumpRight));

    /// <summary>The input-transition list of the spring ball jump left poses.</summary>
    internal static SamusPoseInputList SpringBallJumpLeft { get; } = new(nameof(SpringBallJumpLeft));

    /// <summary>The input-transition list of the wall jump right poses.</summary>
    internal static SamusPoseInputList WallJumpRight { get; } = new(nameof(WallJumpRight));

    /// <summary>The input-transition list of the wall jump left poses.</summary>
    internal static SamusPoseInputList WallJumpLeft { get; } = new(nameof(WallJumpLeft));

    /// <summary>The input-transition list of the ran into wall right poses.</summary>
    internal static SamusPoseInputList RanIntoWallRight { get; } = new(nameof(RanIntoWallRight));

    /// <summary>The input-transition list of the ran into wall left poses.</summary>
    internal static SamusPoseInputList RanIntoWallLeft { get; } = new(nameof(RanIntoWallLeft));

    /// <summary>The input-transition list of the normal jump gun extended right poses.</summary>
    internal static SamusPoseInputList NormalJumpGunExtendedRight { get; } = new(nameof(NormalJumpGunExtendedRight));

    /// <summary>The input-transition list of the normal jump gun extended left poses.</summary>
    internal static SamusPoseInputList NormalJumpGunExtendedLeft { get; } = new(nameof(NormalJumpGunExtendedLeft));

    /// <summary>The input-transition list of the normal jump aim down right poses.</summary>
    internal static SamusPoseInputList NormalJumpAimDownRight { get; } = new(nameof(NormalJumpAimDownRight));

    /// <summary>The input-transition list of the normal jump aim down left poses.</summary>
    internal static SamusPoseInputList NormalJumpAimDownLeft { get; } = new(nameof(NormalJumpAimDownLeft));

    /// <summary>The input-transition list of the unmorphing transition right poses.</summary>
    internal static SamusPoseInputList UnmorphingTransitionRight { get; } = new(nameof(UnmorphingTransitionRight));

    /// <summary>The input-transition list of the unmorphing transition left poses.</summary>
    internal static SamusPoseInputList UnmorphingTransitionLeft { get; } = new(nameof(UnmorphingTransitionLeft));

    /// <summary>The input-transition list of the turning right to left poses.</summary>
    internal static SamusPoseInputList TurningRightToLeft { get; } = new(nameof(TurningRightToLeft));

    /// <summary>The input-transition list of the turning left to right poses.</summary>
    internal static SamusPoseInputList TurningLeftToRight { get; } = new(nameof(TurningLeftToRight));

    /// <summary>The input-transition list of the turning right to left aim up poses.</summary>
    internal static SamusPoseInputList TurningRightToLeftAimUp { get; } = new(nameof(TurningRightToLeftAimUp));

    /// <summary>The input-transition list of the turning left to right aim up poses.</summary>
    internal static SamusPoseInputList TurningLeftToRightAimUp { get; } = new(nameof(TurningLeftToRightAimUp));

    /// <summary>The input-transition list of the turning right to left aim diagonal down poses.</summary>
    internal static SamusPoseInputList TurningRightToLeftAimDiagonalDown { get; } = new(nameof(TurningRightToLeftAimDiagonalDown));

    /// <summary>The input-transition list of the turning left to right aim diagonal down poses.</summary>
    internal static SamusPoseInputList TurningLeftToRightAimDiagonalDown { get; } = new(nameof(TurningLeftToRightAimDiagonalDown));

    /// <summary>The input-transition list of the shinespark windup right poses.</summary>
    internal static SamusPoseInputList ShinesparkWindupRight { get; } = new(nameof(ShinesparkWindupRight));

    /// <summary>The input-transition list of the shinespark windup left poses.</summary>
    internal static SamusPoseInputList ShinesparkWindupLeft { get; } = new(nameof(ShinesparkWindupLeft));

    /// <summary>The input-transition list of the falling aim down right poses.</summary>
    internal static SamusPoseInputList FallingAimDownRight { get; } = new(nameof(FallingAimDownRight));

    /// <summary>The input-transition list of the falling aim down left poses.</summary>
    internal static SamusPoseInputList FallingAimDownLeft { get; } = new(nameof(FallingAimDownLeft));

    /// <summary>The input-transition list of the left-facing ball pose Draygon holds Samus in.</summary>
    internal static SamusPoseInputList DraygonHeldBallLeft { get; } = new(nameof(DraygonHeldBallLeft));

    /// <summary>The input-transition list of every left-facing pose Draygon's grab holds Samus in.</summary>
    internal static SamusPoseInputList DraygonGrabbedLeft { get; } = new(nameof(DraygonGrabbedLeft));

    /// <summary>The input-transition list of every right-facing pose Draygon's grab holds Samus in.</summary>
    internal static SamusPoseInputList DraygonGrabbedRight { get; } = new(nameof(DraygonGrabbedRight));

    /// <summary>The input-transition list of the moving right gun extended poses.</summary>
    internal static SamusPoseInputList MovingRightGunExtended { get; } = new(nameof(MovingRightGunExtended));

    /// <summary>The input-transition list of the moving left gun extended poses.</summary>
    internal static SamusPoseInputList MovingLeftGunExtended { get; } = new(nameof(MovingLeftGunExtended));

    /// <summary>The input-transition list of the falling gun extended right poses.</summary>
    internal static SamusPoseInputList FallingGunExtendedRight { get; } = new(nameof(FallingGunExtendedRight));

    /// <summary>The input-transition list of the falling gun extended left poses.</summary>
    internal static SamusPoseInputList FallingGunExtendedLeft { get; } = new(nameof(FallingGunExtendedLeft));

    /// <summary>The input-transition list of the moonwalk turn jump left poses.</summary>
    internal static SamusPoseInputList MoonwalkTurnToSpinJumpLeft { get; } = new(nameof(MoonwalkTurnToSpinJumpLeft));

    /// <summary>The input-transition list of the moonwalk turn jump right poses.</summary>
    internal static SamusPoseInputList MoonwalkTurnToSpinJumpRight { get; } = new(nameof(MoonwalkTurnToSpinJumpRight));

    /// <summary>The input-transition list of the moonwalk turn jump aim up left poses.</summary>
    internal static SamusPoseInputList MoonwalkTurnToSpinJumpAimUpLeft { get; } = new(nameof(MoonwalkTurnToSpinJumpAimUpLeft));

    /// <summary>The input-transition list of the moonwalk turn jump aim up right poses.</summary>
    internal static SamusPoseInputList MoonwalkTurnToSpinJumpAimUpRight { get; } = new(nameof(MoonwalkTurnToSpinJumpAimUpRight));

    /// <summary>The input-transition list of the moonwalk turn jump aim down left poses.</summary>
    internal static SamusPoseInputList MoonwalkTurnToSpinJumpAimDownLeft { get; } = new(nameof(MoonwalkTurnToSpinJumpAimDownLeft));

    /// <summary>The input-transition list of the moonwalk turn jump aim down right poses.</summary>
    internal static SamusPoseInputList MoonwalkTurnToSpinJumpAimDownRight { get; } = new(nameof(MoonwalkTurnToSpinJumpAimDownRight));

    /// <summary>Names the list.</summary>
    public override string ToString() => _name;
}
