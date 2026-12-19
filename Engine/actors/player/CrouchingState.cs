using Engine.Input;
using Engine.Shared;

namespace Engine.Actors;

/// <summary>
/// Crouched on the ground: shorter, and keeping no speed across. Down again takes the low form, unless the game says it
/// does not (<see cref="Player.DownFromCrouchCurls"/>); up stands; a press of
/// the direction behind turns the player round, still crouched; the direction ahead held stands them at once. A
/// stand asked for where there is no room to stand is refused, and the player stays as they are: it was asked all
/// the same, so nothing else is asked that update and their momentum is not ended.
/// </summary>
public sealed class CrouchingState : PlayerState
{
    /// <summary>A throw that goes on carrying the player once they crouch carries them by the move values they crouch by.</summary>
    public override string? MovesWhenThrown => CrouchingMoves;

    /// <summary>Whether the crouch's form is taken where the player is, with no feeling for room.</summary>
    private readonly bool _takenWhereTheyAre;

    /// <summary>Crouched.</summary>
    /// <param name="takenWhereTheyAre">
    /// Whether the crouch's body is taken where the player is, about its middle and into whatever is there
    /// (<see cref="FormAsked.Unfitted"/>), as something of the game's that sets them crouching outright asks.
    /// </param>
    public CrouchingState(bool takenWhereTheyAre = false) => _takenWhereTheyAre = takenWhereTheyAre;

    /// <inheritdoc/>
    public override FormAsked? EntersIn(Player owner) => new FormAsked(Player.Crouching, Unfitted: _takenWhereTheyAre);

    /// <inheritdoc/>
    public override PlayerState? Asked(Player owner)
    {
        GameInput input = owner.Input;
        bool up = input.WasPressed(GameAction.Up);
        RefusedTaller = false;

        // A turn is made aiming as the player aimed before it: what is held with the way behind aims nothing. Asked to
        // face the way behind without moving (#4814), the player turns crouched, as for that way pressed.
        if (!up && (input.WasPressed(owner.Facing == Facing.Right ? GameAction.Left : GameAction.Right)
            || (owner.AsksToFaceBehind && input.WasPressed(owner.Facing == Facing.Right ? GameAction.FaceLeft : GameAction.FaceRight))))
            return new TurningState(crouched: true);
        owner.AimFromInput();
        if (up)
            return owner.CanTakeForm(Player.Standing) ? owner.StandUp() : PlainCrouch(owner);
        if (owner.MayCrawl && input.WasPressed(GameAction.Down) && owner.DownFromCrouchCurls)
            return owner.TakeLowForm();
        if (owner.JumpPressed)
            return owner.CanTakeForm(owner.FormOr(Player.Jumping), aroundMiddle: true) ? new JumpingState() : PlainCrouch(owner);
        if (input.IsHeld(owner.Facing == Facing.Right ? GameAction.Right : GameAction.Left))
            return owner.CanTakeForm(Player.Standing) ? new StandingState() : PlainCrouch(owner);
        return owner.Aim == Aim.Forward ? null : this;
    }

    /// <summary>
    /// What a taller form asked for that has no room leaves: the plain crouch. The player stays crouched with their
    /// aim level for the update, whatever aim the input asked for, as the cartridge picks the taller pose and falls
    /// back to its plain crouching pose.
    /// </summary>
    private PlayerState PlainCrouch(Player owner)
    {
        owner.Aim = Aim.Forward;
        RefusedTaller = true;
        return this;
    }

    /// <summary>
    /// Whether the input last asked of the crouch asked for a taller form, a stand or a jump, that had no room: the
    /// player stayed crouched, and was asked for another posture all the same.
    /// </summary>
    public bool RefusedTaller { get; private set; }

    /// <inheritdoc/>
    public override void Enter(Player owner) => RefusedTaller = false;

    /// <inheritdoc/>
    public override PlayerState? Move(Player owner)
    {
        // A crouch keeps no speed across: a dash still carries the player this update, and is then spent. Their
        // momentum is left for the input to end.
        owner.ComeToRest();
        owner.MoveAcross();
        bool grounded = owner.PressToGround();
        owner.ClearSpeedAcross();
        if (grounded)
            return null;

        // With the ground gone the fall is what the movement met, and it outranks what the input asked whether or
        // not there is room to fall in: where the falling body does not fit, the player stays crouched as they
        // are, and what was asked of them on this update is not taken. The fitting that found no room was made all the
        // same, and leaves them the part of a pixel its tries left them, as the cartridge's tries of the falling pose do.
        string falling = owner.FormOr(Player.Falling);
        if (owner.CanTakeForm(falling, aroundMiddle: true))
            return new FallingState(offFloor: true);
        owner.TrySetForm(falling, aroundMiddle: true);
        return this;
    }

    /// <summary>With nothing asked, the momentum a crouch was still holding ends.</summary>
    public override PlayerState? Unasked(Player owner)
    {
        owner.Steering = Steering.Steered;
        owner.EndMomentum();
        return null;
    }

    /// <summary>Left and right held together are read as the way ahead, which stands the player up.</summary>
    public override int ReadsBothAcross(Player owner) => Forward(owner);
}
