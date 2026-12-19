using Engine.Input;
using Engine.Shared;

namespace Engine.Actors;

/// <summary>
/// A jump, from its start until the player lands: it keeps the jump's own move values through its rise and its fall.
/// A jump from the ground may first gather itself, moving nothing. Letting go of the jump while rising cuts the rise
/// short; steering against the way the player faces turns them in the air.
/// </summary>
/// <remarks>
/// A jump holds a stance from its start. A jump from the ground starts in the stance of the aim the player has as it
/// begins, their arm at rest, and holds it for as long as it gathers itself, the input asked nothing; as the gathering
/// ends the game's player is told (<see cref="Player.JumpGathered"/>). A throw that carries the player meanwhile moves
/// them in the jump's place, and the gathering goes on counting and ends as it would. A jump that carries on from something else
/// starts in the stance it is given, or failing that the one the input asks for as it begins. A change of stance takes
/// effect when the body can take the form of the new one, and the jump then says so for that update
/// (<see cref="TookUpStance"/>).
/// </remarks>
public sealed class JumpingState : PlayerState
{
    /// <inheritdoc/>
    public override bool MayLandStill(Player owner) => Stance.Aim == Aim.Forward && Stance.Arm != AirArm.AtRest;

    /// <summary>A throw that goes on carrying the player in this state carries them by the move values the state itself steers by.</summary>
    public override string? MovesWhenThrown => JumpingMoves;

    /// <summary>Whether the jump keeps the upward speed the player already has, as one carried on from a wall jump does.</summary>
    private readonly bool _keepsSpeed;

    /// <summary>The updates left in which a jump from the ground gathers itself, and whether the gathering ended on this update.</summary>
    private PictureCount _gathering;
    private bool _gathered;

    /// <summary>Whether the player had any speed of their own across as this update's input was asked.</summary>
    private bool _hadSpeed;

    /// <summary>Whether its input asked nothing of it on this update (<see cref="Asked"/> answered nothing).</summary>
    private bool _askedNothing;

    /// <summary>The stance the player holds in this jump, once it has one, and the one this update's input asks for.</summary>
    private AirStance? _stance;
    private AirStance _stanceAsked;

    /// <summary>A jump from the ground.</summary>
    public JumpingState()
    {
    }

    /// <summary>Whether the jump begins with the steering the player has, and does not set it afresh.</summary>
    private readonly bool _keepsSteering;

    /// <summary>
    /// A jump that carries on with the upward speed the player already has, in the stance the input asks for as it
    /// begins. One that <paramref name="keepsSteering"/> also goes on steered or unsteered as the player was, where
    /// any other sets the steering afresh as it takes up its stance: for a jump that only takes over the moving of a
    /// player already shown jumping, whose speed across was being carried.
    /// </summary>
    public JumpingState(bool keepsSpeed, bool keepsSteering = false) => (_keepsSpeed, _keepsSteering) = (keepsSpeed, keepsSteering);

    /// <summary>A jump that carries on with the upward speed the player already has, in <paramref name="stance"/>.</summary>
    public JumpingState(AirStance stance)
    {
        _keepsSpeed = true;
        _stance = stance;
    }

    /// <summary>Whether this is a jump from the ground.</summary>
    public bool FromGround => !_keepsSpeed;

    /// <summary>The stance the player holds in this jump.</summary>
    /// <exception cref="InvalidOperationException">The jump was given no stance and has not begun.</exception>
    public AirStance Stance => _stance ?? throw new InvalidOperationException("The jump has no stance before it begins.");

    /// <summary>
    /// The stance this update's input asks of the jump, which it takes up once it has moved if the body has room. As
    /// a gathering ends by its own count it is the stance the jump gathered in; ended early by what is held, it is
    /// the stance that was held for.
    /// </summary>
    public AirStance StanceAsked => _stanceAsked;

    /// <summary>How the arm is held in the stance the jump is in: at rest before it has one.</summary>
    public AirArm Arm => _stance?.Arm ?? AirArm.AtRest;

    /// <summary>Whether the player took up another stance within the jump on this update.</summary>
    public bool TookUpStance { get; private set; }

    /// <summary>
    /// Whether the jump is on an update of its gathering before the last: what is held on those can end the
    /// gathering, and a game whose player listens for more there says so as it is asked (<see cref="Player.ChooseState"/>).
    /// </summary>
    public bool GatheringListens => _gathering.IsRunning && !_gathering.IsOnLastUpdate;

    /// <summary>
    /// A jump from the ground is entered in the jump's full form; one that carries on, in the form of the aim its
    /// stance has, or the player's own aim when it was given no stance.
    /// </summary>
    public override FormAsked? EntersIn(Player owner)
    {
        if (!_keepsSpeed)
            return new FormAsked(owner.FormOr(Player.Jumping), AroundMiddle: true);
        Aim aim = _stance is { } given ? given.Aim : owner.Aim;
        string form = aim == Aim.Down && owner.HasForm(Player.AimingDown) ? Player.AimingDown : owner.FormOr(Player.Jumping);
        return new FormAsked(form, AroundMiddle: true);
    }

    /// <inheritdoc/>
    public override void Enter(Player owner)
    {
        if (_keepsSpeed)
        {
            if (_stance is { } given)
                owner.Aim = given.Aim;
            else
                _stance = AirStance.Of(owner, forwardCounts: true);
            _stanceAsked = Stance;
            if (!_keepsSteering)
                owner.SteerAfresh();
            return;
        }

        _stance = new AirStance(owner.Aim);
        _stanceAsked = Stance;
        owner.Rise(owner.LaunchSpeed(offWall: false, AirStance.FormFor(owner, Player.Jumping)));
        _gathering = PictureCount.Begin(owner, owner.Values.JumpStartPictures);
    }

    /// <inheritdoc/>
    public override PlayerState? Asked(Player owner)
    {
        TookUpStance = false;
        _hadSpeed = !owner.Velocity.X.IsZero;
        _askedNothing = false;

        // A jump that is gathering itself holds the stance it began in. Where the gathering is longer than an update,
        // as in a liquid, what is held on its updates before the last can end it: the jump with the way behind turns
        // the player in the air; the jump with an aim or the way ahead, or the attack, ends the gathering there. The
        // jump is in its new stance as that update ends and rises from the next: the update itself is still moved
        // as the gathering moves, which is not at all.
        if (_gathering.IsRunning)
        {
            GameInput input = owner.Input;
            bool right = owner.Facing == Facing.Right;
            bool jump = input.IsHeld(GameAction.Jump);
            bool ahead = input.IsHeld(right ? GameAction.Right : GameAction.Left), behind = input.IsHeld(right ? GameAction.Left : GameAction.Right);
            bool listens = GatheringListens && !owner.Decides(PlayerDecisions.JumpGathersUnheard);
            if (listens && jump && behind)
                return new AirTurningState(fromJump: true);
            if (!listens || !((jump && (owner.AimIsHeld || ahead)) || input.IsHeld(GameAction.Attack)))
            {
                // It holds its stance; what of its speed a throw carrying it answers goes by whether the input asked
                // anything of the jump at all (WhileMovedInItsPlace).
                _stanceAsked = Stance;
                _askedNothing = AirStance.AsksNothing(owner, jumpCounts: Stance.Arm != AirArm.Out);
                return this;
            }

            _gathering = PictureCount.Over;
            owner.SteerAfresh();
            (_gathered, _endedByInput) = (true, true);
        }

        // Aiming straight down, the down direction pressed afresh takes the low form in the air, where the player may
        // take it, before anything else the input asks, unless the game says down does not (Player.DownCurls).
        if (Stance.Aim == Aim.Down && owner.MayCrawl && owner.Input.WasPressed(GameAction.Down) && owner.DownCurls)
            return owner.TakeLowForm();

        // A turn is made aiming as the player aimed before it: what is held with the way behind aims nothing.
        if (AirTurningState.IsAskedFor(owner))
            return new AirTurningState(fromJump: true);

        // A jump aimed straight down keeps that aim with the jump alone held, where every other stance takes the jump
        // held as asking for the arm at rest: the jump goes on as it is.
        if (Stance.Aim == Aim.Down && owner.Input.IsHeld(GameAction.Jump) && AirStance.AsksNothing(owner, jumpCounts: false))
        {
            _stanceAsked = Stance;
            return this;
        }

        owner.AimFromInput();
        _stanceAsked = Stance.Kept(AirStance.Of(owner, forwardCounts: true));

        // The jump held asks for the jump to go on in every stance but the arm held out, which only the attack, an
        // aim or a direction keeps asked: with the jump alone held it is asked nothing.
        _askedNothing = AirStance.AsksNothing(owner, jumpCounts: Stance.Arm != AirArm.Out);
        return _askedNothing ? null : this;
    }

    /// <summary>
    /// Whether this update's movement was the jump's gathering. A gathering is not interrupted, its last update
    /// included: what would interrupt the player waits for the jump to have risen once.
    /// </summary>
    private bool _movedGathering;

    /// <inheritdoc/>
    public override bool HoldsOffInterruptions => _movedGathering;

    /// <summary>Whether what was held ended the gathering on this update, whose movement is still the gathering's.</summary>
    private bool _endedByInput;

    /// <inheritdoc/>
    public override PlayerState? Move(Player owner)
    {
        owner.StepDash(building: false);
        bool endedByInput = _endedByInput;
        _endedByInput = false;
        _movedGathering = _gathering.IsRunning || endedByInput;
        if (endedByInput)
        {
            // Ended by what is held, the gathering has still this update's movement: a dash carries her, and what
            // she is given up or down, nothing else. A landing that move meets takes the place of the pose what was
            // held asked for, as the cartridge's landing is written over the pose the input chose: the gathering
            // gives nothing.
            owner.MoveAcross(byDashAlone: true);
            PlayerState? landed = MoveGatheringByGiven(owner);
            if (landed is not null)
                _gathered = false;
            return landed;
        }

        if (_gathering.IsRunning)
        {
            // Gathering, the player moves nothing of their own: a dash still carries them across, and what they are
            // given to move by up or down moves them, a pixel further downward, their speed of the jump kept.
            owner.Steering = Steering.Steered;
            owner.MoveAcross(byDashAlone: true);
            PlayerState? met = MoveGatheringByGiven(owner);
            CountGathering(owner);
            return met;
        }

        CutShort(owner);
        owner.SteerAndMoveInAir(owner.Moves(JumpingMoves));
        return AirStance.FallAndLand(owner, this);
    }

    /// <summary>
    /// Moves the gathering player by what they are given up or down, and answers what that move meets, as the
    /// cartridge's jump transition pose acts on that move alone: stopped going down they land, as from any fall;
    /// stopped going up, a ceiling keeps them as they are, outranking what the input asked on this update. Null when it
    /// met nothing.
    /// </summary>
    private PlayerState? MoveGatheringByGiven(Player owner)
    {
        if (owner.MoveByGiven(out bool downward) is not { Blocked: true })
            return null;
        if (!downward)
            return this;
        return StandingState.Landed(owner, this);
    }

    /// <summary>
    /// A throw carries the player in place of the jump's own movement, and its gathering goes on counting. Its input
    /// having asked nothing of it, the jump answers that of its speed across once the throw has moved it, on every
    /// update of the throw but its last (<see cref="AnswerSpeedOfNothingAsked"/>): the cartridge's pose answers its
    /// input's asking nothing after the movement, under a knockback too, and not on the update the knockback ends.
    /// </summary>
    public override void WhileMovedInItsPlace(Player owner)
    {
        if (_gathering.IsRunning)
            CountGathering(owner);
        if (_askedNothing && owner.Thrown is { UpdatesLeft: > 1 })
            AnswerSpeedOfNothingAsked(owner);
    }

    /// <summary>Counts one update of the gathering, and has it over once its pictures have been held.</summary>
    private void CountGathering(Player owner)
    {
        _gathering = _gathering.Stepped(owner);
        if (!_gathering.IsOver)
            return;
        owner.SteerAfresh();
        _gathered = true;
    }

    /// <summary>As the gathering ends the game's player is told, and may be in another state instead of rising.</summary>
    public override PlayerState? Ended(Player owner)
    {
        if (!_gathered)
            return null;
        _gathered = false;
        return owner.AfterGathering(this);
    }

    /// <summary>
    /// The body takes the form of the stance asked for, where it fits; a new stance is taken up only when it does, and
    /// sets the steering afresh. Where it does not fit the aim goes back to the stance's own, unless the fitting answers
    /// with another form, whose state the player is put in (<see cref="Player.TakeFormOrItsAnswer"/>).
    /// </summary>
    public override PlayerState? CarriedOn(Player owner)
    {
        // A form the fitting answers with another, as a taller one blocked above and below is answered with the crouch,
        // puts the player in that form's state.
        string form = AirStance.FormFor(owner, Player.Jumping);
        if (owner.TakeFormOrItsAnswer(form, aroundMiddle: true) is { } answered)
            return answered;
        bool fits = owner.Form == form;
        if (!fits)
        {
            // With no room for the form of the stance asked for, the player keeps the stance they have, and its aim.
            owner.Aim = Stance.Aim;
            return null;
        }

        if (_stanceAsked == Stance)
            return null;
        owner.SteerAfresh();
        _stance = _stanceAsked;
        TookUpStance = true;
        return null;
    }

    /// <summary>
    /// With nothing at all held, or with the jump alone held by a jumper whose arm is held out, a jumper who still has
    /// speed across becomes unsteered: the dash is added into that speed and lost, and the momentum ends. One with no
    /// speed left is steered. A jumper who had speed as the update began, before it moved them, stays in the stance
    /// they have, whatever its aim, as the cartridge asks the speed as it looks up the pose the input chooses: so a
    /// speed the update's move brought to rest keeps the stance too. One who had none, if it aims up, or diagonally
    /// either way, lets its aim go for the stance of steering the way the player faces, so that the same aim asked
    /// again is a stance taken up anew; one aiming straight down, or with the arm held out, stays as it is.
    /// </summary>
    public override PlayerState? Unasked(Player owner)
    {
        if (!_hadSpeed && _stance is { Aim: Aim.Up or Aim.DiagonalUp or Aim.DiagonalDown })
        {
            owner.Aim = Aim.Forward;
            _stance = new AirStance(Aim.Forward, AirArm.Forward);
            owner.TrySetForm(AirStance.FormFor(owner, Player.Jumping), aroundMiddle: true);
        }

        AnswerSpeedOfNothingAsked(owner);
        return null;
    }

    /// <summary>
    /// What a jump whose input asked nothing does with its speed across: one who had speed as the update began, and
    /// has it still, becomes unsteered, the dash added into that speed and lost; one with none is steered; and the
    /// momentum ends.
    /// </summary>
    private void AnswerSpeedOfNothingAsked(Player owner)
    {
        if (_hadSpeed && !owner.Velocity.X.IsZero)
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

    /// <summary>
    /// Ends a rise at its top, the update after gravity has slowed it past rest, and cuts a rising jump short once the
    /// jump action is no longer held: to the cut speed, or, where that is none, to a fall from rest.
    /// </summary>
    public static void CutShort(Player owner)
    {
        if (!owner.IsRising)
            return;
        if (owner.TurnAtTop() || owner.Input.IsHeld(GameAction.Jump))
            return;
        Pixels cut = -Pixels.FromNumber(owner.Values.JumpCutSpeed);
        if (cut.IsZero)
            owner.FallFromRest();
        else if (owner.Velocity.Y < cut)
            owner.Velocity = owner.Velocity.WithY(cut);
    }

    /// <summary>
    /// Left and right held together are read as the way behind, and the player turns in the air; unless they aim as
    /// well, by up or down, or by an aiming action of the game's own with the jump still held, which reads them as the
    /// way ahead: the player aims on a slant the way they face.
    /// </summary>
    public override int ReadsBothAcross(Player owner)
    {
        GameInput input = owner.Input;
        bool upOrDown = input.IsHeld(GameAction.Up) || input.IsHeld(GameAction.Down);
        return upOrDown || (owner.AimIsHeld && input.IsHeld(GameAction.Jump)) ? Forward(owner) : -Forward(owner);
    }
}
