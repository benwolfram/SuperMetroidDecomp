using Engine.Actors.Components;

namespace Engine.Actors;

/// <summary>
/// One of the things the player can be doing. The engine provides the standard ones; a game adds its own.
/// </summary>
/// <remarks>
/// An update of a state has a set order. First the player's input is asked what it wants of the state as the last
/// update left it (<see cref="Asked"/>). Then the player moves as the state they are still in (<see cref="Move"/>),
/// and settles where that leaves them. Only then does a change take effect, and by this rank: the state's own end
/// (<see cref="Ended"/>); something that interrupts the player (<see cref="Player.Interrupt"/>), which stays waiting
/// when the state's end comes first or the state holds it off; what the movement itself met; what the input asked for, which when it is to
/// carry on is told to the state (<see cref="CarriedOn"/>); and last, when the input asked for nothing, what the state
/// does unasked (<see cref="Unasked"/>). A state entered this way sets itself up as the update ends and first moves on
/// the next.
/// </remarks>
public abstract class PlayerState : State<Player>
{
    /// <summary>The name of the move values the player stands by.</summary>
    public const string StandingMoves = "standing";

    /// <summary>The name of the move values the player runs by.</summary>
    public const string RunningMoves = "running";

    /// <summary>The name of the move values the player turns around on the ground by.</summary>
    public const string TurningMoves = "turning";

    /// <summary>The name of the move values the player crouches by.</summary>
    public const string CrouchingMoves = "crouching";

    /// <summary>The name of the move values the player steers a jump by.</summary>
    public const string JumpingMoves = "jumping";

    /// <summary>The name of the move values the player steers a fall by.</summary>
    public const string FallingMoves = "falling";

    /// <summary>The name of the move values the player steers a wall jump by.</summary>
    public const string WallJumpingMoves = "wall_jumping";

    /// <summary>The name of the move values the low form moves along the ground by.</summary>
    public const string CrawlingMoves = "crawling";

    /// <summary>The name of the move values the low form steers through the air by.</summary>
    public const string CrawlingInAirMoves = "crawling_in_air";

    /// <summary>The name of the move values the low form steers a jump of its own by.</summary>
    public const string CrawlingJumpingMoves = "crawling_jumping";

    /// <summary>The name of the move values the player is thrown by when knocked back.</summary>
    public const string KnockedBackMoves = "knocked_back";

    /// <summary>The name of the move values a throw carries the player by through a change of posture.</summary>
    public const string ChangingPostureMoves = "changing_posture";

    /// <summary>Whether a landing out of this state is one that may hold <paramref name="owner"/> still (<see cref="PlayerDecisions.LandingHoldsStill"/>): a spin's, or one aiming level.</summary>
    public virtual bool MayLandStill(Player owner) => false;

    /// <summary>Whether the player can use weapons in this state.</summary>
    public virtual bool CanAttack => true;

    /// <summary>
    /// Whether a shot the player's weapons would launch in this state leaves at all. Where it does not, the weapons
    /// run all the same: a held attack counts its charge, the wait between shots counts down, and only the shot is
    /// refused, at no cost. Every state launches unless it says otherwise.
    /// </summary>
    public virtual bool LaunchesShots => true;

    /// <summary>Whether the player is in control of themselves in this state.</summary>
    public virtual bool InControl => true;

    /// <summary>
    /// Whether the pause may be asked for while the player is in this state. It may be in a state they are not in
    /// control in, as while a hit throws them back; a state in which play is in other hands says it may not.
    /// </summary>
    public virtual bool LetsPause => true;

    /// <summary>
    /// How the view follows the player slowly in this state, when it does: by so many pixels an update toward keeping
    /// them within a part of the view, with the speeds of its ordinary following left as they were. Null for a state
    /// the view follows in the ordinary way, as nearly all are.
    /// </summary>
    public virtual SlowFollowing? ViewFollowsSlowly(Player owner) => null;

    /// <summary>
    /// How this state reads left and right held together (<see cref="Player.Intent"/>): 1 as rightward, -1 as
    /// leftward, 0 as neither. A state reads them as neither unless it says otherwise; most of those the player moves
    /// in read them as one way, the way ahead or the way behind, and so go on or turn.
    /// </summary>
    public virtual int ReadsBothAcross(Player owner) => 0;

    /// <summary>
    /// Whether this state passes over the way behind the player held by itself (<see cref="Player.Intent"/>): the
    /// player then steers neither way. No state does unless it says so.
    /// </summary>
    public virtual bool PassesOverBehind(Player owner) => false;

    /// <summary>The way the player faces, as a way across: 1 rightward, -1 leftward.</summary>
    protected static int Forward(Player owner) => owner.Facing == Rebirth.Shared.Facing.Right ? 1 : -1;

    /// <summary>
    /// The form the player is in for this state, taken as the state is entered; null for a state that takes them in
    /// the form they have. The player fits the form before anything of the state is entered
    /// (<see cref="Player.FitForm"/>): where it fits they are put where the fitting leaves them and the state is
    /// entered; where it does not they stay in the state they were in, and nothing of this one happens; and where the
    /// fitting answers with another form they are put in the state that goes with that form instead. A state may ask
    /// for its form unfitted (<see cref="FormAsked.Unfitted"/>): the player takes it where they are, whatever is
    /// around them.
    /// </summary>
    public virtual FormAsked? EntersIn(Player owner) => null;

    /// <summary>
    /// Whether the player is in another's hands in this state: held, at a station or dying. A move
    /// of their own that takes them out of control, as a knockback does, is not that. What a game runs only while
    /// the player plays, as a countdown, reads it.
    /// </summary>
    public virtual bool InAnothersHands => false;

    /// <summary>
    /// Whether what the room's blocks and what carries the player gave them to move by on this update moves them in
    /// this state where its own move took none of it. It does unless the state says not: one whose player has no
    /// movement of their own at all, and stays exactly where they are whatever is under or around them.
    /// </summary>
    public virtual bool MovedFromOutside => true;

    /// <summary>
    /// Whether the liquid the player's feet are in harms them in this state. It does unless the state says not: one
    /// that holds them as they are, with nothing of theirs playing, as the cartridge's liquid acts on Samus as part
    /// of her own pictures' turn.
    /// </summary>
    public virtual bool HarmedByLiquid => true;

    /// <summary>
    /// Whether the ongoing damage that reaches the player in this state is held, not taken: it gathers, and the first
    /// update in a state that does not hold it takes all of it at once. None of the engine's states holds it; a game's
    /// may, as this game's elevator ride does, the cartridge's ride leaving out the handler that takes her periodic
    /// damage while the room's heat goes on adding to it.
    /// </summary>
    public virtual bool HoldsOngoingDamage => false;

    /// <summary>
    /// What of the player the room's triggers are tried against after this state has moved: their body, unless the
    /// state says otherwise; nothing for a state in which the player meets no trigger.
    /// </summary>
    public virtual Shared.PixelRect? TriggerReach(Player owner) => owner.BodyRect;

    /// <summary>
    /// Whether the player enters a room's exit by coming to overlap it in this state. One that does not is taken
    /// through an exit only by whoever moves them (<see cref="World.Room.EnterExit"/>).
    /// </summary>
    public virtual bool MeetsExits => true;

    /// <summary>
    /// What of the room waits while the player is in this state: nothing, unless the state says otherwise, as one in
    /// which time stands still for everything but the player does. Play asks as each update begins.
    /// </summary>
    public virtual World.Stopped Stops => World.Stopped.Nothing;

    /// <summary>
    /// What of the room waits from the moment the input asks for this state, on the update that asks and before the
    /// state is entered: nothing, unless the state says otherwise. What was played before the player was asked on
    /// that update has been played; what comes after, the player's shots and the enemies first, waits. For a state
    /// whose hold on time begins as it is asked for and not an update later.
    /// </summary>
    public virtual World.Stopped StopsAsItIsAsked => World.Stopped.Nothing;

    /// <summary>
    /// Whether the room's opening still waits on the update this state gives way as it begins
    /// (<see cref="AsUpdateBegins"/>): the liquid's move and what else opens the room's update. False unless the
    /// state says so, and the update is then played whole. For a state whose hold on the room is let go where the
    /// player's input is read, which the room's opening comes before.
    /// </summary>
    public virtual bool HoldsOpeningAsItGivesWay => false;

    /// <summary>
    /// What the state does as an update of play begins, before anything of the update is decided: whether a pause
    /// that was asked for comes, what the update holds still. It returns the state the player is in for the update:
    /// null to stay in this one, or another, in which the whole update is then played. For a state that holds the
    /// room still for a count of its own and gives way on the update its count ends, which is then played whole.
    /// </summary>
    public virtual PlayerState? AsUpdateBegins(Player owner) => null;

    /// <summary>
    /// Whether an interruption has to wait while the player is in this state: it stays waiting, growing older, until
    /// a state that does not hold it off has moved.
    /// </summary>
    public virtual bool HoldsOffInterruptions => false;

    /// <summary>
    /// Whether this state, waiting to interrupt the player who has just moved as <paramref name="from"/>, waits out
    /// what they are doing there for another update: it stays waiting, as one held off does
    /// (<see cref="HoldsOffInterruptions"/>), once it still interrupts (<see cref="StillInterrupts"/>). A game's
    /// interruption that is taken only once what the player is doing is over says so here.
    /// </summary>
    /// <param name="owner">The player it would interrupt, still in the state they have just moved as.</param>
    /// <param name="from">The state the player has just moved as.</param>
    public virtual bool WaitsOut(Player owner, PlayerState from) => false;

    /// <summary>
    /// Asked of a state about to interrupt the player after it has waited <paramref name="waited"/> updates for
    /// states that held it off: whether it still does. A state whose time was running while it waited shortens
    /// itself here, and one that gives way to the player's input turns itself down by what that input asked.
    /// </summary>
    /// <param name="owner">The player it would interrupt, still in the state they have just moved as.</param>
    /// <param name="waited">How many updates it has waited.</param>
    /// <param name="asked">
    /// What this update's input asked of the state the player moved as: another state, that state itself to carry
    /// on in it, or null when it asked for nothing.
    /// </param>
    public virtual bool StillInterrupts(Player owner, int waited, PlayerState? asked) => true;

    /// <summary>
    /// Whether the state's movement goes on moving the player once they have begun to die, for as long as the game
    /// playing the death lets it (<see cref="DyingState"/>): a movement that is not their pose's own, which their
    /// dying does not take from them. The state is then kept beneath the dying one, not left, and only its
    /// <see cref="Move"/> is played. It does not, unless the state says otherwise.
    /// </summary>
    public virtual bool MovesOnWhileDying => false;

    /// <summary>
    /// Whether the state moves the player in the first part of the update, before the room's enemies act, and not in
    /// the second: its <see cref="Move"/> is then played as the first part begins, once the game's player has done
    /// what it does before its state and before the weapons, with this update's input, and what it answers takes
    /// effect where any move's answer does, in the second part. A state the player is put in later in an update than
    /// that does not move them on that update. It does not, unless the state says otherwise.
    /// </summary>
    public virtual bool MovesBeforeEnemies => false;

    /// <summary>
    /// Whether the state gives way to <paramref name="asked"/>, the other state this update's input asks for, before
    /// the update's movement: the player is then in that state from the first part of the update, before the room's
    /// enemies act, and moves as it. It does not, unless the state says otherwise: a state asked to give way is
    /// otherwise left once it has moved the player.
    /// </summary>
    public virtual bool GivesWayBeforeMoving(Player owner, PlayerState asked) => false;

    /// <summary>
    /// Whether, on the update the input asks for this state, the player is taken as they stand: the state they are
    /// in does not move them on that update, and this one is entered as the update ends as any state asked for is.
    /// It is not so unless the state says otherwise: a state asked for is entered once the player has moved as the
    /// state they are in.
    /// </summary>
    public virtual bool TakesPlayerUnmoved => false;

    /// <summary>
    /// Whether the player is held still in this state, by whatever holds them: a throw carrying them moves them no
    /// further, though its time runs on (<see cref="Throw.CountHeld"/>).
    /// </summary>
    public virtual bool HoldsStill => false;

    /// <summary>
    /// Whether the state, asked for from outside (<see cref="Player.Interrupt"/>) and not entered because the form
    /// it is entered in did not fit, goes on waiting to interrupt: it is tried again each time the player has next
    /// moved, asked each time whether it still interrupts (<see cref="StillInterrupts"/>), until it is entered, says
    /// it interrupts no longer, or another interruption takes its place. It does not, unless the state says
    /// otherwise; one that does is entered only from outside.
    /// </summary>
    public virtual bool WaitsWhenItDoesNotFit => false;

    /// <summary>
    /// What the player's input asks of this state, decided before the player moves: another state to change to once
    /// this update's movement is done; this state, to carry on in it; or null when the input asks for nothing, which
    /// leaves the state to do what it does unasked. A state the player does not control carries on.
    /// </summary>
    public virtual PlayerState? Asked(Player owner) => this;

    /// <summary>
    /// Moves the player for one update as this state. Returns the state the movement itself brings about, a landing or
    /// a floor walked off, which outranks what the input asked for; this state itself where what the movement met
    /// leaves the player as they are, as a ceiling met in the air does; or null when it brings about none.
    /// </summary>
    public abstract PlayerState? Move(Player owner);

    /// <summary>
    /// The state that follows this one because its own time is up, whatever was met or asked for; null while it lasts.
    /// Called after the player has moved.
    /// </summary>
    public virtual PlayerState? Ended(Player owner) => null;

    /// <summary>
    /// Called when the input asked the state to carry on and nothing else changed it, after the player has moved: what
    /// of the input's asking takes effect within the state, as a change of stance does. Returns the state the player
    /// goes on into where that takes them out of this one, as a form the stance asks for that the fitting answers with
    /// another puts them in that form's state; null to stay.
    /// </summary>
    public virtual PlayerState? CarriedOn(Player owner) => null;

    /// <summary>
    /// Whether this state's own end gives way to <paramref name="asked"/>, another state the input asked for on the
    /// update it ends. A state's end outranks the input unless the state says otherwise here.
    /// </summary>
    public virtual bool EndGivesWayTo(PlayerState asked) => false;

    /// <summary>
    /// What the state does on an update whose input asked for nothing, when nothing else changed it: the state to
    /// change to, or null to carry on. Called after the player has moved.
    /// </summary>
    public virtual PlayerState? Unasked(Player owner) => null;

    /// <summary>
    /// Called as a throw takes the player in this state (<see cref="Throw"/>): what the state kept of its own
    /// movement that a throw ends, it lets go of here.
    /// </summary>
    public virtual void OnThrown(Player owner)
    {
    }

    /// <summary>
    /// The name of the move values a throw carries the player by while they are in this state; null for those the
    /// throw began with. A state the player comes to in the middle of a throw, with a pace across of its own, names
    /// it here.
    /// </summary>
    public virtual string? MovesWhenThrown => null;

    /// <summary>
    /// Passes an update of the state while a throw, or what else of a game's, moves the player in its place
    /// (<see cref="Player.MovedInsteadBy"/>): a state that lasts a length of time of its own goes on counting it here.
    /// </summary>
    public virtual void WhileMovedInItsPlace(Player owner)
    {
    }

    /// <summary>
    /// Called as a throw that moved the player in this state runs out, leaving them falling from rest
    /// (<see cref="Player.FallFromRest"/>) in it: a state that goes by whether the player is in the air takes the fall
    /// up here.
    /// </summary>
    public virtual void OnThrowOver(Player owner)
    {
    }

    /// <summary>Has <paramref name="instead"/> move the player in this state's place, the state's own time going on.</summary>
    private PlayerState? MoveInstead(Player owner, IMovesInStead instead)
    {
        WhileMovedInItsPlace(owner);
        return instead.Move(owner, this);
    }

    /// <summary>Holds the player where they are in this state's place, the state's own time going on (<see cref="Player.HoldsOwnMovement"/>).</summary>
    private PlayerState? HeldInItsPlace(Player owner)
    {
        WhileMovedInItsPlace(owner);
        return null;
    }

    /// <summary>Plays one update in the order every state keeps.</summary>
    public sealed override State<Player> Step(Player owner)
    {
        PlayerState? asked = owner.TakeAsked(this);

        // A throw carries the player in place of the state's own movement for as long as it lasts, and what else of a
        // game's moves them in its place does so while the game has it.
        // A state that moves the player before the enemies act has moved them already, or was entered too late to.
        // A state asked for that takes the player as they stand has them unmoved on this update.
        // A player whose game holds their own movement still is not moved by it, the state's own time going on as
        // under a throw; a throw still carries them.
        bool unmoved = asked is { TakesPlayerUnmoved: true } && !ReferenceEquals(asked, this);
        PlayerState? met = owner.Thrown is { } thrown ? (HoldsStill ? thrown.CountHeld() : thrown.Carry(owner, this))
            : unmoved ? null
            : owner.HoldsOwnMovement ? HeldInItsPlace(owner)
            : owner.MovedInsteadBy is { } instead ? MoveInstead(owner, instead)
            : MovesBeforeEnemies ? owner.TakeEarlyMove(this)
            : Move(owner);
        owner.SettleAfterMoving();

        // Something that put the player into another state while they moved has already had its way.
        if (!ReferenceEquals(owner.State, this))
            return owner.State;

        PlayerState? ended = Ended(owner);
        bool givesWay = asked is not null && !ReferenceEquals(asked, this) && EndGivesWayTo(asked);
        // An interruption waiting is left waiting.
        if (ended is not null && !givesWay)
            return ended;

        // Something of the game's that keeps the player as they are on this update outranks what their movement met
        // and what their input asked: they stay in the state they are in, and an interruption waiting is left waiting.
        // A landing met is not taken, and gives no jump.
        if (owner.StaysInStateThisUpdate)
        {
            owner.LeaveLandingsJumpUntaken();
            return this;
        }

        // An interruption outranks what the movement met: a landing met is then not taken, and its rest across
        // with it.
        if (owner.TakeInterruption(this, asked) is { } interrupting)
        {
            owner.LeaveLandingUntaken();
            return interrupting;
        }

        if (met is not null)
            return met;
        // A state kept because the input was locked from it carries nothing on: it was asked nothing.
        PlayerState? carriedInto = ReferenceEquals(asked, this) && !owner.IsInputLockedFromState ? CarriedOn(owner) : null;
        return owner.EnteringFrom(this, carriedInto ?? (asked is null ? Unasked(owner) : asked) ?? this, unasked: asked is null);
    }
}
