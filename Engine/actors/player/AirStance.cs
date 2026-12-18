using Engine.Collision;
using Engine.Input;
using Engine.Shared;

namespace Engine.Actors;

/// <summary>
/// A stance the player holds in the air: where the weapon points, and, aiming level, how the arm is held. With it
/// goes what the states of the air share, the engine's and a game's own: the stance the input asks for, the form of
/// the body, and the fall that ends in a landing.
/// </summary>
/// <param name="Aim">Where the weapon points.</param>
/// <param name="Arm">How the arm is held; at rest unless the aim is level.</param>
public readonly record struct AirStance(Aim Aim, AirArm Arm)
{
    /// <summary>The stance of an aim with the arm at rest.</summary>
    public AirStance(Aim aim)
        : this(aim, AirArm.AtRest)
    {
    }

    /// <summary>
    /// The stance the input asks for in the air: where the weapon points, and, aiming level, whether the player
    /// steers the way they face (where that makes a stance of its own) or holds the attack.
    /// </summary>
    public static AirStance Of(Player owner, bool forwardCounts)
    {
        if (owner.Aim != Aim.Forward)
            return new AirStance(owner.Aim);
        bool forward = owner.Intent != 0 && (owner.Intent > 0) == (owner.Facing == Facing.Right);
        return new AirStance(Aim.Forward, forwardCounts && forward ? AirArm.Forward : owner.Input.IsHeld(GameAction.Attack) ? AirArm.Out : AirArm.AtRest);
    }

    /// <summary>
    /// The stance held next when <paramref name="asked"/> is what the input asks for: a stance with the arm held out
    /// keeps itself where the input asks only for the arm at rest, so that letting the attack go does not lower the
    /// arm; any other stance asked for is taken.
    /// </summary>
    public AirStance Kept(AirStance asked) =>
        this is { Aim: Aim.Forward, Arm: AirArm.Out } && asked is { Aim: Aim.Forward, Arm: AirArm.AtRest } ? this : asked;

    /// <summary>
    /// The form of a player in the air: the form for aiming straight down while they do, where the game gives one,
    /// and otherwise the form named <paramref name="airForm"/>, or the upright form where the game gives none of that
    /// name.
    /// </summary>
    public static string FormFor(Player owner, string airForm) =>
        owner.Aim == Aim.Down && owner.HasForm(Player.AimingDown) ? Player.AimingDown : owner.FormOr(airForm);

    /// <summary>
    /// Whether the input asks nothing of a player in the air: no direction, no aim, no attack, and, where it counts,
    /// no jump.
    /// </summary>
    public static bool AsksNothing(Player owner, bool jumpCounts)
    {
        GameInput input = owner.Input;
        bool direction = input.IsHeld(GameAction.Left) || input.IsHeld(GameAction.Right);
        return !direction && !owner.AimIsHeld && !input.IsHeld(GameAction.Attack) && !(jumpCounts && input.IsHeld(GameAction.Jump));
    }

    /// <summary>
    /// Moves the player down under gravity and lands them when a fall is stopped by ground: their speed across comes
    /// to rest, they are steered, a held jump may count as pressed afresh, and they stand (or, where the player keeps
    /// their speed through a landing out of that state, <see cref="Player.KeepsSpeedLanding"/>, run on at it), settling for as long as a
    /// landing out of <paramref name="from"/>, the state they are in, takes (<see cref="StandingState.Landed"/>).
    /// A rise a ceiling stops is over, and the answer is <paramref name="from"/> itself: the player goes on as they
    /// are, whatever the input asked of them on that update.
    /// </summary>
    public static PlayerState? FallAndLand(Player owner, PlayerState from)
    {
        bool falling = owner.GoesDownUnderGravity;
        MoveResult down = owner.MoveDownUnderGravity(keepsSpeedWhenStopped: true);

        // A body whose moves are tried only where they end has landed only when ground stopped its move: it may come
        // to lie on the ground an update before that. A fall whose move leaves the feet in what holds them up is
        // stopped there (Player.MoveDownUnderGravity).
        bool landed = down.Blocked || (owner.BodyMoves.Tries == WayTried.EveryPixel && owner.IsOnGround);
        if (falling && landed)
        {
            // A landing the player keeps their speed across through runs on at it, with no landing of its own.
            if (!owner.Velocity.X.IsZero && owner.KeepsSpeedLanding(from))
            {
                owner.Land(owner.Velocity.Y, keepsSpeedAcross: true);
                return new RunningState();
            }

            return StandingState.Landed(owner, from);
        }

        if (!down.Blocked)
            return null;

        // A ceiling ends a rise, and meeting it outranks what the input asked on this update.
        owner.FallFromRest();
        return from;
    }
}
