using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Engine.World;
using Game.Data;

namespace Game;

/// <summary>
/// Looking through the X-ray scope: taken up with the scope selected, while the run action is held she stands, or
/// crouches, still; up and down swing the scope's cone, and what the cone passes over is shown for what it is. Everything else
/// in the room waits. The way behind her held turns her round in it, as she turns standing or crouched, and the cone
/// keeps its swing the other way.
/// </summary>
public sealed class XrayState : PlayerState, IUntouchable, ISamusLook
{
    /// <inheritdoc/>
    public string Look { get; private set; } = "xray_standing_level";

    /// <summary>The names of the ways she holds her head as the scope swings, from looking up to looking down.</summary>
    private static readonly string[] Bands = ["up", "raised", "level", "lowered", "down"];

    private string _stance = "xray_standing";

    /// <summary>
    /// Whether she is let go with the scope's beam left on its course: a refill from the reserves that covered the
    /// scope gives her back to herself, not to the scope, as the cartridge's does, and the beam goes on.
    /// </summary>
    private bool _beamGoesOn;

    /// <summary>What is left of a turn she makes in the scope, counted by its pictures; over while she is not turning.</summary>
    private PictureCount _turn;

    /// <summary>
    /// Whether she is turning round in the scope. The cartridge turns her in its turning poses, which are no kind of
    /// standing or crouching, so an update that ends in the turn does not count as one she rested on.
    /// </summary>
    public bool IsTurning => _turn.IsRunning;

    /// <inheritdoc/>
    public override bool CanAttack => false;

    /// <inheritdoc/>
    public override bool InControl => false;

    /// <summary>The scope holds time still, and the pause with it.</summary>
    public override bool LetsPause => false;

    /// <summary>Time stands still for everything but her: the enemies, every shot and pickup, and the room itself wait.</summary>
    public override Stopped Stops => Stopped.Enemies | Stopped.Projectiles | Stopped.Room;

    /// <summary>
    /// Time stands still from the update the scope is taken up on: the cartridge freezes it in her input, as the
    /// scope is set up, so the enemies' pass of that same update already waits.
    /// </summary>
    public override Stopped StopsAsItIsAsked => Stops;

    /// <summary>
    /// She is not moved on the update the scope is taken up on either: with time frozen in her input, the cartridge
    /// makes none of that update's movement, and a run the scope is taken up out of does not take its step.
    /// </summary>
    public override bool TakesPlayerUnmoved => true;

    /// <summary>
    /// The update after the last of its closing lets go as it begins, so she is in her own hands and time runs for
    /// the whole of it: the cartridge's scope ends at the start of her input on that update. Let go in the midst of a
    /// turn, she is left standing, the way the turn took her, whatever her stance in the scope: the cartridge's
    /// teardown gives a turn's pose its standing pose outright, her feet where they were and no room felt for her, so
    /// from a crouch she stands as much higher, into whatever is above her (the X-ray climb).
    /// </summary>
    public override PlayerState? AsUpdateBegins(Player owner)
    {
        if (((Samus)owner).Xray is not { HasClosed: true })
            return null;
        if (!_turn.IsRunning)
            return AtRest(owner);
        owner.TakeFormOutright(Player.Standing, feetKept: true, atOnce: true);
        return new StandingState();
    }

    /// <summary>
    /// The room's opening of that update still waits: the cartridge moves the room's liquid before her input, with
    /// time still frozen, so lava or acid neither moves nor stirs the random number until the update after.
    /// </summary>
    public override bool HoldsOpeningAsItGivesWay => true;

    /// <inheritdoc/>
    public override void Enter(Player owner)
    {
        var samus = (Samus)owner;
        // The scope gives her input back, which a crystal flash cut short had locked.
        owner.UnlockInputToState();
        _stance = owner.Form == Player.Crouching ? "xray_crouching" : "xray_standing";
        _beamGoesOn = false;
        if (_underOpenBeam)
        {
            // Its turn begins at once, as the cartridge's frozen time puts her in the turn's pose as it reads her input.
            Look = LookAt(samus, samus.Xray?.Swing ?? 0);
            Turn(samus);
            return;
        }

        owner.StopAcross();
        Look = LookAt(samus, 0);
        samus.Xray?.Open(samus);
        // The X-ray's colouring of her ends a stored shine, as it ends a crystal flash's.
        samus.SpendShine();
        owner.Room.Session.Sounds.Request(Sounds.Xray, channel: "samus");
    }

    /// <inheritdoc/>
    public override PlayerState? Move(Player owner)
    {
        var samus = (Samus)owner;
        if (!owner.IsOnGround)
            return AtRest(owner);

        Turn(samus);

        // The beam's own course was stepped as her update began (SamusXray.StepBeam): while it warms up the run
        // action is not looked at, so a scope taken up is held at least that long; once the run is let go only
        // letting go ends it, choosing another item meanwhile does not, and closing she and the room are held its
        // updates more, and the update after them lets go. Only a beam looked along swings.
        if (samus.Xray is not { IsLooking: true })
            return null;

        // Up wins when up and down are both held.
        int swing = owner.Input.IsHeld(GameAction.Up) ? -1 : owner.Input.IsHeld(GameAction.Down) ? 1 : 0;
        samus.Xray?.Look(samus, swing);
        if (!_turn.IsRunning)
            Look = LookAt(samus, samus.Xray?.Swing ?? 0);
        return null;
    }

    /// <summary>
    /// Plays the turn she may make in the scope, for as long as time is held still in it, as the cartridge plays it in
    /// her input: the way behind her held turns her at once, and the turn's pictures count on as the update ends, so
    /// that on the update its last picture is on its last count she is back in the scope's own look.
    /// </summary>
    private void Turn(Samus samus)
    {
        if (_turn.IsRunning)
        {
            if (_turn.IsOnLastUpdate)
            {
                _turn = PictureCount.Over;
                Look = LookAt(samus, samus.Xray?.Swing ?? 0);
            }
            else
            {
                _turn = _turn.Stepped(samus);
            }

            return;
        }

        if (!samus.Input.IsHeld(samus.Facing == Facing.Right ? GameAction.Left : GameAction.Right))
            return;
        samus.Facing = samus.Facing.Opposite();
        _turn = PictureCount.Begin(samus, samus.Values.TurnPictures).Stepped(samus);
        Look = _stance == "xray_crouching" ? "crouching" : "turning";
    }

    /// <summary>
    /// Whether the scope's state was taken under its beam already open, holding time still about her own control
    /// (<see cref="UnderItsOpenBeam"/>): the beam is not opened afresh, and her speeds are left as they are.
    /// </summary>
    private bool _underOpenBeam;

    /// <summary>
    /// The scope's state taken under its beam already open, holding time still about her own control (X-Mode), as the
    /// cartridge's frozen time turns her into the scope from a crouch or a wall: its turn begins as it is entered, by
    /// the way behind her held, and the scope is neither set up again nor heard.
    /// </summary>
    internal static XrayState UnderItsOpenBeam() => new() { _underOpenBeam = true };

    /// <summary>The state she is left in as the scope lets go: crouched if she crouched, else at rest.</summary>
    internal static PlayerState AtRest(Player owner) => owner.Form == Player.Crouching ? new CrouchingState() : owner.StateAtRest();

    /// <summary>Lets her go with the beam left on its course, as a refill from the reserves that covered the scope ends.</summary>
    internal void LeaveBeamOn() => _beamGoesOn = true;

    /// <summary>
    /// Her look with the scope swung so far from level: her head is held one of five ways, changing where the scope's
    /// angle from straight up passes each of the angles her data gives.
    /// </summary>
    private string LookAt(Samus samus, int swing)
    {
        int fromUp = 64 + swing;
        int band = samus.Values.XrayAimBands.Count(from => fromUp >= from);
        if (band >= Bands.Length)
            throw new InvalidOperationException("Samus's data gives the X-ray scope more angles at which her look changes than she has looks.");
        return $"{_stance}_{Bands[band]}";
    }

    /// <inheritdoc/>
    public override void Exit(Player owner)
    {
        var samus = (Samus)owner;
        if (!_beamGoesOn)
            samus.Xray?.Finish(samus);
    }
}
