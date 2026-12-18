using Engine.Collision;
using Engine.Shared;

namespace Engine.Actors;

/// <summary>
/// Passing from one posture to another: crouching down, standing up, taking the low form or leaving it, where the
/// game gives the change a length. The body takes its new form at once. For as long as the change lasts the input is
/// not asked and the player moves across only as far as a dash carries them. Through a change between crouching and
/// standing they can attack, aiming as they did when it began; through one into or out of the low form they cannot.
/// A change into or out of the low form made in the air goes on falling, unless the player is adrift, who is pressed
/// down as one on the ground is. Then the state it leads to follows.
/// </summary>
public sealed class ChangingPostureState : PlayerState
{
    private readonly string _form;
    private readonly bool _fallsInAir;
    private readonly bool _attacks;
    private readonly IReadOnlyList<int> _pictures;
    private PictureCount _left;

    /// <summary>A change of posture.</summary>
    /// <param name="form">The form the body takes as the change begins.</param>
    /// <param name="then">The state the change leads to.</param>
    /// <param name="pictures">
    /// How many updates each of the change's pictures is held, at least one picture: the change lasts as long as they
    /// do, counted from its entering, once its form is fitted, the first held by the medium at that form's lowest row.
    /// </param>
    /// <param name="fallsInAir">Whether a change made in the air goes on rising and falling; otherwise the player hangs for its length.</param>
    /// <param name="attacks">Whether the player can attack for as long as the change lasts.</param>
    public ChangingPostureState(string form, PlayerState then, IReadOnlyList<int> pictures, bool fallsInAir, bool attacks)
    {
        ArgumentNullException.ThrowIfNull(then);
        ArgumentNullException.ThrowIfNull(pictures);
        ArgumentOutOfRangeException.ThrowIfZero(pictures.Count);
        (_form, Then, _pictures, _fallsInAir, _attacks) = (form, then, pictures, fallsInAir, attacks);
    }

    /// <summary>The state the change leads to.</summary>
    public PlayerState Then { get; }

    /// <inheritdoc/>
    public override bool CanAttack => _attacks;

    /// <inheritdoc/>
    public override bool HoldsOffInterruptions => true;

    /// <summary>
    /// A change into a taller form is fitted as the state is entered, where the update's movement has left the
    /// player: with no room for it there the change is not begun, and they stay as they are. A smaller form is taken
    /// as the state is entered.
    /// </summary>
    public override FormAsked? EntersIn(Player owner) =>
        _form != Player.Crawling && owner.HalfHeightOf(_form) > owner.HalfHeight ? new FormAsked(_form) : null;

    /// <summary>
    /// Whether the player is in the air through the change: rising or falling as it began, until ground stops a fall
    /// of theirs. One begun on the ground, or come down onto it, presses them to the ground on every update after,
    /// ground or none: it does not notice the ground gone from under them, and they go down by the press alone,
    /// adrift.
    /// </summary>
    private bool _inAir;

    /// <summary>
    /// Takes the change's form, and begins the count of its pictures where that form then lies: a taller form fitted
    /// about the middle in the air and by the feet on the ground, a smaller one by the feet, the low form dropped.
    /// </summary>
    public override void Enter(Player owner)
    {
        TakeForm(owner);
        _left = PictureCount.Begin(owner, _pictures, inForm: _form);
    }

    private void TakeForm(Player owner)
    {
        // Whether they are on the ground is asked of the form they are in: a taller one has been fitted already, and
        // they stand where it stands, in a body that is still the smaller one's.
        _inAir = _fallsInAir && !owner.IsAdrift && (owner.IsRising || !owner.Velocity.Y.IsZero || !owner.IsOnGroundInForm);

        // A smaller body is the player's at once, as they shrink into it; a taller one is theirs from their next
        // update, so that what meets them meanwhile meets the body they had.
        // A change of posture comes once the update's movement is made and is no move of the player's: once the form
        // is theirs the view takes them to have stood where it leaves them, whether or not the change moved their
        // middle, and follows nothing of this update's way down.
        if (_form != Player.Crawling && owner.HalfHeightOf(_form) >= owner.HalfHeight)
        {
            if (!owner.TrySetForm(_form))
                return;
            owner.Room.Session.Camera.TakePlayerToHaveStoodAtY(owner.Position.Y.Whole);
            return;
        }

        // A smaller body is taken as the cartridge takes a crouch or the ball: it shrinks about its middle, and the
        // middle then drops by as much as the body it shrinks from stands taller (the low form's from a crouch,
        // wherever the player is), or as far as there is room, so feet left in sloped ground by the update's press
        // come up to its surface. The drop is the smaller body's own: tried with the body they had it would be
        // stopped by the floor they stand on. Only the room itself stops it: something solid under them that is no
        // part of the room does not. How the room is felt for is the game's player's (Player.DropIntoSmallerForm).
        int drop = _form == Player.Crawling
            ? owner.HalfHeightOf(Player.Crouching) - owner.HalfHeightOf(Player.Crawling)
            : owner.HalfHeight - owner.HalfHeightOf(_form);
        owner.TrySetForm(_form, aroundMiddle: true, atOnce: true);
        owner.DropIntoSmallerForm(drop);

        // The view takes them to have stood where the drop leaves them.
        owner.Room.Session.Camera.TakePlayerToHaveStoodAtY(owner.Position.Y.Whole);
    }

    /// <inheritdoc/>
    public override PlayerState? Move(Player owner)
    {
        owner.MoveAcross(byDashAlone: true);
        if (_inAir)
        {
            // A rise stopped by a ceiling keeps its speed for gravity to wear away; a fall stopped by ground is over,
            // and the player is on the ground from then on. They are left with no way up or down at all, not about
            // to fall, as the cartridge leaves a change that lands: so the state the change leads to takes them as
            // on the ground whether or not ground is found a pixel under them, which on a slope it may not be.
            owner.TurnAtTop();
            bool falling = owner.GoesDownUnderGravity;
            MoveResult down = owner.MoveDownUnderGravity(keepsSpeedWhenStopped: true);
            if (falling && down.Blocked)
            {
                owner.Drift();
                _inAir = false;
            }
        }
        else if (!owner.PressToGround() && !owner.IsAdrift)
        {
            // Pressed down with the ground gone they are in the air neither rising nor falling: adrift, and the state
            // the change leads to takes them as it takes anyone adrift. One adrift already keeps the speed up or down
            // they had, as the cartridge's change leaves it alone: what they are changed into goes on with it.
            owner.Drift();
        }

        _left = _left.Stepped(owner);
        return null;
    }

    /// <summary>A change of posture begun by a player being thrown goes on while the throw moves them.</summary>
    public override void WhileMovedInItsPlace(Player owner) => _left = _left.Stepped(owner);

    /// <summary>
    /// A change that falls in the air goes on in the air once a throw that moved the player through it runs out: the
    /// throw leaves them falling from rest, and the cartridge's change then moves them by gravity until ground stops
    /// the fall, as it does a change begun falling.
    /// </summary>
    public override void OnThrowOver(Player owner) => _inAir = _fallsInAir;

    /// <summary>A throw that goes on through a change of posture carries the player by the change's own move values.</summary>
    public override string? MovesWhenThrown => ChangingPostureMoves;

    /// <inheritdoc/>
    public override PlayerState? Ended(Player owner) => _left.IsRunning ? null : Then;
}
