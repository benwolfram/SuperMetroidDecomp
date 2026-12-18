using Engine.Input;
using Engine.Shared;

namespace Engine.Actors;

/// <summary>
/// Standing upright on the ground. Standing keeps none of the player's speed across: on each update a dash's speed
/// alone still carries them, and then everything across is at rest.
/// </summary>
public sealed class StandingState : PlayerState
{
    /// <summary>A throw that goes on carrying the player once they stand carries them by the move values they stand by.</summary>
    public override string? MovesWhenThrown => StandingMoves;

    /// <summary>What is left of the player's settling from a landing, counted by its pictures.</summary>
    private PictureCount _settling;

    /// <summary>Whether the standing form is taken where the player is, with no feeling for room.</summary>
    private readonly bool _takenWhereTheyAre;

    /// <summary>Standing.</summary>
    /// <param name="settling">
    /// The count of the player's settling, having just landed, begun: when they have stood as long as it runs, a
    /// jump already held may once more count as pressed afresh. A player who did not land gives none.
    /// </param>
    /// <param name="takenWhereTheyAre">
    /// Whether the standing body is taken where the player is, about its middle and into whatever is there
    /// (<see cref="FormAsked.Unfitted"/>), as something of the game's that stands them outright asks.
    /// </param>
    public StandingState(PictureCount settling = default, bool takenWhereTheyAre = false) =>
        (_settling, _takenWhereTheyAre) = (settling, takenWhereTheyAre);

    /// <summary>
    /// Lands the player on their feet out of <paramref name="from"/>, the state they came down in, and stands them
    /// settling for as long as a landing out of it takes (<see cref="Player.SettlingPicturesAfter"/>). Where the
    /// player holds still landing out of it (<see cref="PlayerDecisions.LandingHoldsStill"/>), their speed across is not brought
    /// to rest, and they hold still while they settle.
    /// </summary>
    public static StandingState Landed(Player owner, PlayerState from)
    {
        bool still = owner.Decides(PlayerDecisions.LandingHoldsStill) && from.MayLandStill(owner);
        owner.Land(owner.Velocity.Y, keepsSpeedAcross: still);
        return new StandingState(PictureCount.Begin(owner, owner.SettlingPicturesAfter(from))) { _holdsStill = still };
    }

    /// <summary>
    /// Whether the player holds still while they settle: they neither move nor are pressed to the ground, and keep
    /// their speed across, their dash and their momentum (<see cref="PlayerDecisions.LandingHoldsStill"/>).
    /// </summary>
    private bool _holdsStill;

    /// <summary>Whether the player is still settling from a landing.</summary>
    public bool IsSettling => _settling.IsRunning;

    /// <summary>Whether the player was still settling from a landing through this state's latest move.</summary>
    public bool MovedSettling { get; private set; }

    /// <summary>
    /// Whether the landing's own end falls on this update: its last picture's time is up as the state next moves. On
    /// that update the end outranks what the input asks of the player's stance, which waits an update; only a jump
    /// takes its place.
    /// </summary>
    public bool LandingEndsNow => _settling.IsOnLastUpdate;

    /// <summary>Whether an aim taken up on this update ends the settling once the state has moved.</summary>
    private bool _aimEndsSettling;

    /// <summary>Whether the landing's own end fell on this state's latest move.</summary>
    private bool _landingEnded;

    /// <summary>The aim the player stood with as this update's input was asked, before it asked for another.</summary>
    private Aim _aimAsTheyStood;

    /// <summary>
    /// The landing's own end outranks what would interrupt the player on the update it falls, as it outranks what
    /// the input asks: a throw or a knockback given them then waits an update.
    /// </summary>
    public override bool HoldsOffInterruptions => _landingEnded;

    /// <inheritdoc/>
    public override FormAsked? EntersIn(Player owner) => new FormAsked(Player.Standing, Unfitted: _takenWhereTheyAre);

    /// <inheritdoc/>
    public override PlayerState? Asked(Player owner)
    {
        // On the update the landing's own end falls, that end outranks what the input asks: the player ends standing
        // as they landed, a change held takes effect on the update after, and a press of anything but the jump is lost.
        if (LandingEndsNow && !owner.JumpPressed)
            return null;

        _aimAsTheyStood = owner.Aim;
        owner.AimFromInput();

        // An aim taken up while settling ends the landing: the player stands aiming, and the landing's own end, with
        // what it gives, never comes. It ends once this update's move is made, through which they are settling still.
        if (_settling.IsRunning && owner.Aim != Aim.Forward)
            _aimEndsSettling = true;
        if (owner.JumpPressed)
            return new JumpingState();
        if (owner.Values.CanCrouch && owner.Input.WasPressed(GameAction.Down))
            return owner.Crouch();
        if (owner.Intent == 0)
        {
            // Asked to face the way behind without moving (#4814), the player turns as for a press of that way let go:
            // the turn ends standing.
            if (owner.AsksToFaceBehind)
            {
                if (owner.Values.TurnPictures.Length > 0)
                    return new TurningState();
                owner.TurnAround();
                return this;
            }

            return owner.Aim == Aim.Forward ? null : this;
        }
        if ((owner.Intent > 0) == (owner.Facing == Rebirth.Shared.Facing.Right))
            return new RunningState();
        if (owner.Values.TurnPictures.Length > 0)
            return new TurningState();

        // A player who turns at once is already running the other way.
        owner.TurnAround();
        return new RunningState();
    }

    /// <inheritdoc/>
    public override PlayerState? Move(Player owner)
    {
        // Holding still while settling, nothing of standing's movement is made, and nothing of it ends: the landing's
        // own count goes on.
        if (_holdsStill && _settling.IsRunning && !_aimEndsSettling)
        {
            MovedSettling = true;
            _landingEnded = false;
            _settling = _settling.Stepped(owner);
            if (_settling.IsOver)
            {
                owner.ArmJumpBuffer();
                _landingEnded = true;
            }

            return null;
        }

        owner.ComeToRest();
        owner.MoveAcross();
        bool grounded = owner.PressToGround();
        owner.StopAcross();
        MovedSettling = _settling.IsRunning;
        _landingEnded = false;
        if (_aimEndsSettling)
        {
            (_settling, _aimEndsSettling) = (PictureCount.Over, false);
        }
        else if (_settling.IsRunning)
        {
            _settling = _settling.Stepped(owner);
            if (_settling.IsOver)
            {
                owner.ArmJumpBuffer();
                _landingEnded = true;
            }
        }

        if (grounded)
            return null;

        // Walked off the floor, they fall as they stood: what the input asked of them on this update is not taken,
        // the aim it asked for with the rest, as the cartridge's walk off a floor outranks the input's change of pose.
        owner.Aim = _aimAsTheyStood;
        return new FallingState(offFloor: true);
    }

    /// <summary>Left and right held together are read as the way behind: the player turns, and turns again once turned.</summary>
    public override int ReadsBothAcross(Player owner) => -Forward(owner);
}
