using Engine.Actors;
using Engine.Collision;
using Engine.Input;
using Engine.Shared;
using Game.Data;

namespace Game;

/// <summary>
/// A bomb jump: one of her own bombs going off against her throws her upward, and to one side when the bomb was off
/// to the other. The morph ball is thrown as it is; upright, she is thrown in the pose of a jump with her arm level,
/// facing as she did; thrown back by a hurt, she is thrown in the knockback's pose once it has run out. Its first
/// update only sets the rise. Then she rises out of her control: thrown to a side she
/// takes up whatever speed across she had and gains by the throw's own move values; a wall stops that speed and not
/// the rise. The throw is over at the top of the rise, the update after gravity has slowed it past rest, or at a
/// ceiling, and she is her own again: the ball, or in the jump she was thrown in. Ended by a ceiling she is still
/// rising, at the speed the throw had. Near the top her input is asked again, and input that asks her for another
/// pose ends the throw too: nothing moves her on that update, and from the next she is what it asked for.
/// </summary>
public sealed class BombJumpingState : PlayerState, ISamusLook
{
    /// <summary>The pose a bomb throws her in.</summary>
    public enum ThrowPose
    {
        /// <summary>The morph ball, as it is.</summary>
        Ball,

        /// <summary>A jump's, her arm level: upright, from what takes an upright throw (<see cref="Samus.TakesUprightBombJump"/>).</summary>
        Jump,

        /// <summary>
        /// The knockback's, kept: thrown back by a hurt, she is thrown as the knockback leaves her, as the cartridge's
        /// bomb jump keeps its knockback pose.
        /// </summary>
        Hurt,
    }

    /// <summary>The name of the move values a bomb jump thrown to one side goes by.</summary>
    public const string Moves = "bomb_jumping";

    /// <summary>The name, in each medium's speeds, of the upward speed a bomb jump starts with.</summary>
    public const string Speed = "bomb_jump";

    /// <summary>The way the ball is thrown across: -1 left, 1 right, 0 straight up.</summary>
    private readonly int _across;

    /// <summary>Whether the throw has yet to set the ball rising.</summary>
    private bool _starting = true;

    /// <summary>Whether this update's move set the rise, and so moved her nowhere.</summary>
    private bool _setRise;

    /// <summary>
    /// The update that sets the rise moves her not at all, not even by what the room's blocks gave her, as the
    /// cartridge's bomb jump setup moves her no pixels: a pull of sand she stands in waits for the rise. Nor does the
    /// one on which her input ends the throw, which moves her nowhere.
    /// </summary>
    public override bool MovedFromOutside => !_setRise && !_endedByInput;

    /// <summary>
    /// Whether her input is asked again: from the update after the one on which her rise, as it stood before that
    /// update's move, was slower than a pixel an update, and once the throw is over.
    /// </summary>
    private bool _inputBack;

    /// <summary>
    /// Left before her input was given back, for something that interrupts the throw, she stays locked from her input
    /// (<see cref="Player.LockInputFromState"/>) until something gives it back: the cartridge's bomb jump takes her
    /// input handler as it begins, and a knockback that cuts it short leaves it so until the knockback's end.
    /// </summary>
    public override void Exit(Player owner)
    {
        if (!_inputBack)
            owner.LockInputFromState();
    }

    /// <summary>Whether this update's input has ended the throw: its move moves her nowhere.</summary>
    private bool _endedByInput;

    /// <summary>
    /// Whether this update's input asked nothing of the ball: it takes its pose's own pose for no input once the throw
    /// has moved it, as the cartridge sets a pose after the update's movement. In the ground's pose it comes to rest
    /// across; in the air's it does what the low form does there when asked nothing, whose change of steering slows
    /// the throw's speed across from the next update.
    /// </summary>
    private bool _unasked;

    /// <summary>
    /// Whether, thrown upright, she was asked nothing on this update, and whether she had speed across as it began:
    /// the jump pose's own pose for no input then takes her speed as the cartridge's does once she has moved.
    /// </summary>
    private bool _uprightUnasked, _hadSpeedAcross;

    /// <summary>
    /// Whether, thrown in the knockback's pose, she was asked nothing on this update: that pose's own pose for no input
    /// is itself, and once she has moved she is steered again and her momentum ends, as the cartridge's does.
    /// </summary>
    private bool _hurtUnasked;

    /// <summary>
    /// Whether the throw in the knockback's pose is over and she is still in that pose: on this update she is set down
    /// as a knockback that has run out sets her down (<see cref="KnockedBackState.MoveOnceOver"/>).
    /// </summary>
    private bool _settingDown;

    /// <summary>Whether the input that ended the throw asked something of the ball within the low form, which the ball then does.</summary>
    private bool _ballCarriesOn;

    /// <summary>
    /// A bomb jump throwing her the given way across, in <paramref name="pose"/>. <paramref name="ballWasAirborne"/>
    /// says the ball was moving as one in the air when it was thrown, which it goes on counting as: the cartridge
    /// throws the ball in the pose it had.
    /// </summary>
    /// <param name="ball">The low form the ball was in as it was thrown, which it goes back into where the top of its rise or a ceiling ends the throw of a ball thrown from the ground.</param>
    public BombJumpingState(int across, ThrowPose pose = ThrowPose.Ball, bool ballWasAirborne = false, CrawlingState? ball = null) =>
        (_across, Pose, MovesAsAirborne, Ball) = (Math.Sign(across), pose, pose == ThrowPose.Jump || ballWasAirborne, ball);

    /// <summary>The low form the ball was in as it was thrown; none for a throw of her upright.</summary>
    public CrawlingState? Ball { get; }

    /// <summary>
    /// Whether she is thrown upright out of the front view, which faces neither way: the throw's jump faces left only out
    /// of a pose that faces left, as the cartridge's does, so out of the front view she is thrown facing right.
    /// </summary>
    public bool OutOfTheFrontView { get; init; }

    /// <summary>The pose she is thrown in.</summary>
    public ThrowPose Pose { get; }

    /// <summary>Whether she is thrown upright, in a jump's pose.</summary>
    private bool Upright => Pose == ThrowPose.Jump;

    /// <summary>
    /// Whether she counts as moving through the air while thrown (<see cref="Samus.MovesAsAirborne"/>): upright she
    /// does, being in a jump's pose; in the knockback's pose she does not, as a knockback does not; the ball does if it
    /// did when it was thrown, so that a ball thrown from the
    /// ground counts as on it all the way up, unless an update of its rise begins with it exactly at rest: the
    /// cartridge moves a speed that is not upward as a fall, a fall of nothing there, which finds no ground under
    /// the ground's pose the ball kept and puts it in the air's.
    /// </summary>
    public bool MovesAsAirborne { get; private set; }

    /// <inheritdoc/>
    public string Look => Pose switch
    {
        ThrowPose.Jump => "jumping",
        ThrowPose.Hurt => "knocked_back",
        _ => "morph_ball",
    };

    /// <summary>
    /// An upright throw whose jump's body did not fit stays asked for, as the cartridge keeps the bomb's request until
    /// her pose handling takes it or turns it down: it is tried again each update, crouched under a low ceiling too,
    /// and is thrown late once the body fits.
    /// </summary>
    public override bool WaitsWhenItDoesNotFit => Upright;

    /// <summary>
    /// Each time it is tried, an upright throw is turned down for good if what she is doing by then refuses a bomb's
    /// throw, as a jump or a turn does (<see cref="Samus.TakesUprightBombJump"/>), or if, having waited, that update's
    /// input asks her for another pose (<see cref="Samus.AsksAnotherPose"/>): the cartridge drops a bomb's request
    /// already waiting as her input names a pose that is not the one she is in, and that pose is hers. A bomb's blast
    /// comes after her input is read, so a throw asked on the update her input asks another pose outranks that pose,
    /// as the cartridge's bomb jump does the pose her input named. The ball's is never turned down.
    /// </summary>
    public override bool StillInterrupts(Player owner, int waited, PlayerState? asked) => Pose switch
    {
        ThrowPose.Jump => owner is Samus { TakesUprightBombJump: true } samus && (waited == 0 || !samus.AsksAnotherPose(asked)),
        ThrowPose.Hurt => owner is Samus { State: KnockedBackState } samus && (waited == 0 || !samus.AsksAnotherPose(asked)),
        _ => true,
    };

    /// <summary>
    /// A throw in the knockback's pose waits out the knockback: while its throw still carries her, on the update it
    /// runs out too, it stays asked for, and it is taken as she is set down after it, ahead of the stand or the fall
    /// that meets, as the cartridge's bomb request waits behind the knockback's in its hit handling and is taken once
    /// that is over. The same updates' input may still turn it down (<see cref="StillInterrupts"/>).
    /// </summary>
    public override bool WaitsOut(Player owner, PlayerState from) =>
        Pose == ThrowPose.Hurt && from is KnockedBackState && (owner.Thrown is not null || owner.ThrowRanOut);

    /// <summary>
    /// Upright she is thrown in the jump's body, fitted as the cartridge fits a larger pose: with no room for it she
    /// is not thrown, and with none above or below she is put in the crouch. The body is hers at once, as the
    /// cartridge sets the size of the jump pose it throws her in as it puts her in it. The ball, and she in the
    /// knockback's pose, are thrown as they are.
    /// </summary>
    public override FormAsked? EntersIn(Player owner) =>
        Upright ? new FormAsked(owner.FormOr(Player.Jumping), AroundMiddle: true, AtOnce: true) : null;

    /// <inheritdoc/>
    public override void Enter(Player owner)
    {
        // The throw gives her input back, which a crystal flash cut short had locked.
        owner.UnlockInputToState();

        // The ball's landing on this update is not taken: the cartridge's bomb jump outranks the landing pose, and the
        // ball goes on as it was in the air.
        Ball?.TakeBackLanding();

        // Thrown upright, she is put in a jump's pose, whose setup steers her afresh: unsteered while a dash still
        // carries her, so that the throw slows her speed across where it would otherwise gain. The ball and the
        // knockback's pose are kept as they are, with no setup.
        if (!Upright)
            return;
        if (OutOfTheFrontView)
            owner.Facing = Facing.Right;
        owner.Aim = Aim.Forward;
        owner.SteerAfresh();
    }

    /// <summary>
    /// Once her input is asked again, input that asks her for another pose than the one she is thrown in ends the
    /// throw, as the cartridge drops a bomb's throw when her input names a pose that is not hers: the throw's move
    /// on that update then finds no throw and moves her nowhere (<see cref="Move"/>), and she is what was asked for.
    /// Until her input is asked again nothing ends it so.
    /// </summary>
    public override PlayerState? Asked(Player owner)
    {
        (_endedByInput, _ballCarriesOn, _unasked, _setRise, _uprightUnasked, _hurtUnasked) = (false, false, false, false, false, false);
        if (!_inputBack || _settingDown)
            return this;
        PlayerState? asked = Pose switch
        {
            ThrowPose.Jump => AskedUpright(owner),
            ThrowPose.Hurt => AskedInHurtPose(owner),
            _ => AskedOfBall(owner),
        };
        _endedByInput = asked is not null;
        return asked ?? this;
    }

    /// <summary>
    /// Thrown upright, she keeps the throw's pose only with the way behind her, up, down and both angle buttons let
    /// go, and either the way she faces held or neither the jump nor the attack: as the cartridge's jump pose with
    /// the arm level keeps itself. Anything else asks for what that jump pose names for it: the turn in the air, where
    /// the input asks the jump for one, and otherwise the jump she was thrown in; null where the pose is kept.
    /// </summary>
    private PlayerState? AskedUpright(Player owner)
    {
        GameInput input = owner.Input;
        bool facesRight = owner.Facing == Facing.Right;
        bool ahead = input.IsHeld(facesRight ? GameAction.Right : GameAction.Left);
        bool behind = input.IsHeld(facesRight ? GameAction.Left : GameAction.Right);
        bool aims = input.IsHeld(GameAction.Up) || input.IsHeld(GameAction.Down) || input.IsHeld(Actions.AngleUp) || input.IsHeld(Actions.AngleDown);
        bool keeps = !behind && !aims && (ahead || (!input.IsHeld(GameAction.Jump) && !input.IsHeld(GameAction.Attack)));
        if (keeps)
        {
            // Kept with the way ahead held, the jump pose keeps itself; kept with nothing that it reads, it takes its
            // pose for no input, as Move does with her speed once she has moved.
            (_uprightUnasked, _hadSpeedAcross) = (!ahead, !owner.Velocity.X.IsZero);
            return null;
        }

        // A turn is made aiming as she aimed before it, as a jump's is.
        if (AirTurningState.IsAskedFor(owner))
            return new AirTurningState(fromJump: true);

        // She is the jump the input asks for, aiming as it asks, as the cartridge's jump pose is the one it names.
        owner.AimFromInput();
        return Thrown(poseKept: false);
    }

    /// <summary>
    /// Thrown in the knockback's pose, she is asked as that pose is: the jump and the way behind her held carry her
    /// off in a damage boost, the knockback long over, as the cartridge's knockback pose names the boost's; anything
    /// else keeps the pose. Null where the pose is kept.
    /// </summary>
    private PlayerState? AskedInHurtPose(Player owner)
    {
        GameInput input = owner.Input;
        bool behind = input.IsHeld(owner.Facing == Facing.Right ? GameAction.Left : GameAction.Right);
        if (behind && input.IsHeld(GameAction.Jump))
            return new DamageBoostState(owner.Facing.Opposite(), knockbackLeft: 0);
        _hurtUnasked = true;
        return null;
    }

    /// <summary>
    /// The ball is asked as the low form it was thrown in is, in the pose it was thrown in: leaving the low form,
    /// a turn, a jump of its own, or a roll begun from rest in the ground's pose is another pose, and going on the
    /// way it goes is not. What is asked within the low form the ball does as the throw ends (<see cref="Move"/>).
    /// A ball thrown in the air is then a ball in the air; one thrown in the ground's pose goes back into the low
    /// form it was in, off the ground as where the top of the rise ends its throw, unless it jumps. Null where
    /// nothing asks for another pose.
    /// </summary>
    private PlayerState? AskedOfBall(Player owner)
    {
        if (Ball is not { } ball)
            return null;

        // Asked nothing, the throw goes on and the ball takes its pose's own pose for no input, as the cartridge's
        // does, once the throw has moved it on this update (Move).
        if (ball.Asked(owner) is not { } asked)
        {
            _unasked = true;
            return null;
        }

        if (!ReferenceEquals(asked, ball))
            return asked;
        if (!ball.AskedAChange)
            return null;
        _ballCarriesOn = true;
        if (MovesAsAirborne)
            return Thrown(poseKept: false);
        // Let go while it still rises, the ball of the ground's pose goes on rising under gravity, as the
        // cartridge's moves one with a speed up.
        if (!(owner.MayJumpWhileCrawling && owner.JumpPressed))
            ball.ComeBackRising();
        return ball;
    }

    /// <summary>
    /// What she is once the throw is over: the jump she was thrown in, falling, or the ball, in the air where the
    /// throw carried it as one in the air, whatever lies under it. A throw her movement ends leaves her in the pose
    /// she was thrown in, so the jump goes on steered or unsteered as the throw had her
    /// (<paramref name="poseKept"/>), as the cartridge's jump pose keeps its acceleration mode with no setup of its
    /// own; one her input ends puts her in the pose it asks for, whose setup steers her afresh. In the knockback's
    /// pose she stays as she is, to be set down on her next update.
    /// </summary>
    private PlayerState Thrown(bool poseKept)
    {
        _inputBack = true;
        switch (Pose)
        {
            case ThrowPose.Jump:
                return new JumpingState(keepsSpeed: true, keepsSteering: poseKept);
            case ThrowPose.Hurt:
                _settingDown = true;
                return this;
            default:
                return new CrawlingState(inAir: MovesAsAirborne);
        }
    }

    /// <inheritdoc/>
    public override PlayerState? Move(Player owner)
    {
        if (_settingDown)
            return KnockedBackState.MoveOnceOver(owner);

        if (_endedByInput)
        {
            // Her input ended the throw as it was read: nothing moves her on this update, across or up, and her
            // rise is not slowed. What it asked of the ball within the low form, the ball now does.
            if (_ballCarriesOn)
                Ball?.CarriedOn(owner);
            return null;
        }

        if (_starting)
        {
            // The start sets the rise and moves the ball nowhere.
            owner.Rise(owner.Medium.Speed(Speed));
            (_starting, _setRise) = (false, true);
            return null;
        }

        if (_across != 0)
        {
            Facing toward = _across > 0 ? Facing.Right : Facing.Left;
            owner.Steer(owner.Moves(Moves));
            owner.Velocity = owner.Velocity.WithX(toward.Toward(owner.Velocity.X.Abs()));
            owner.MoveAcross();
        }

        // Asked nothing, the ball answers once the throw has moved it (AnswerNothingAsked), unless a ceiling met ends
        // the throw: the meeting outranks the answer, as the cartridge's pose taken from a collision does its pose for
        // no input.
        (bool answers, bool answersInAir) = (_unasked, MovesAsAirborne);

        // Thrown upright and asked nothing, the jump pose's own pose for no input takes her speed once she has moved,
        // as the cartridge's does: with speed across as the update began she goes on unsteered, slowing, her dash
        // added into her speed; with none she is steered. Her momentum ends either way.
        if (_uprightUnasked)
        {
            if (_hadSpeedAcross)
            {
                owner.FoldDash();
                owner.Steering = Steering.Unsteered;
            }
            else
            {
                owner.Steering = Steering.Steered;
            }

            owner.EndMomentum();
        }

        // In the knockback's pose and asked nothing, she is steered again once she has moved, and her momentum ends.
        if (_hurtUnasked)
        {
            owner.Steering = Steering.Steered;
            owner.EndMomentum();
        }

        // At the top the rise becomes a fall from rest and the throw is over before the ball moves; thrown to a side,
        // it goes on unsteered.
        if (owner.TurnAtTop())
        {
            if (answers)
                AnswerNothingAsked(owner, answersInAir);
            if (_across != 0)
                owner.Steering = Steering.Unsteered;
            return RiseEnded(owner);
        }

        // Her input is asked again from the next update once her rise, before this update's move, is slower than a
        // pixel an update.
        if (owner.IsRising && owner.Velocity.Y.Abs().Whole == 0)
            _inputBack = true;
        if (!owner.IsRising)
        {
            if (answers)
                AnswerNothingAsked(owner, answersInAir);
            ((Samus)owner).WithdrawBombThrow();
            return Thrown(poseKept: true);
        }

        // A rise exactly at rest as its move begins is moved as a fall of nothing: the ball is in the air from here,
        // and the throw's end leaves it as any ball in the air, with no update of the ground's to come.
        if (Pose == ThrowPose.Ball && owner.Velocity.Y.IsZero)
            MovesAsAirborne = true;

        // A ceiling ends the throw and not the rise: she is her own again still rising at the speed it had, and
        // meets the ceiling once more on her next update, which is what sets her falling from rest. The ball thrown in
        // the air is the exception: the cartridge's ball in the air stops its speed up at the ceiling on the update it
        // meets it, so it falls from rest at once.
        MoveResult up = owner.MoveDownUnderGravity(keepsSpeedWhenStopped: true);
        if (!up.Blocked)
        {
            if (answers)
                AnswerNothingAsked(owner, answersInAir);
            return null;
        }

        if (Pose == ThrowPose.Ball && MovesAsAirborne)
            owner.FallFromRest();
        return RiseEnded(owner);
    }

    /// <summary>
    /// The ball's answer to its input asking nothing, once the throw has moved it: in the ground's pose it comes to rest
    /// across; in the air's it does what the low form does there when asked nothing, whose change of steering slows
    /// the throw's speed across from the next update. The pose is the one it had as the update began.
    /// </summary>
    private void AnswerNothingAsked(Player owner, bool inAir)
    {
        if (inAir)
            Ball!.Unasked(owner);
        else
            Ball!.ComeToRestAcross(owner);
    }

    /// <summary>
    /// What she is once the top of the rise or a ceiling has ended the throw. The ball thrown from the ground has
    /// kept the ground's pose it was thrown in, rolling if it rolled, so its next update is the ground's: it rolls
    /// on by the ground's values, is not pressed down, and only then falls from rest in the air. So it goes back
    /// into the low form it was in, off the ground. Anything else is what any throw's end leaves. A throw a bomb
    /// asked for on this update, before she moved, is lost with the throw's end (<see cref="Samus.WithdrawBombThrow"/>).
    /// </summary>
    private PlayerState RiseEnded(Player owner)
    {
        _inputBack = true;
        ((Samus)owner).WithdrawBombThrow();
        if (!MovesAsAirborne && Ball is { } ball)
        {
            ball.ComeBackOffGround();
            return ball;
        }

        return Thrown(poseKept: true);
    }
}
