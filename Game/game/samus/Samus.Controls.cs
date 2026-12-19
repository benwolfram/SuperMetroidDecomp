using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Game.Data;
using Game.Settings;

namespace Game;

/// <summary>
/// Samus's part of how the player asks for things (#5088): what she settles of an intent that a control scheme could not,
/// which knows nothing of her, AUTO RUN (#4290), and the items chosen and used by more than the cartridge's item select
/// (#4295). Where play is held to the cartridge's (<see cref="CartridgePlay.Holds"/>) none of those does anything.
/// </summary>
public partial class Samus
{
    /// <summary>
    /// Whether the scheme has a button that readies ammunition (<see cref="Actions.ReadyAmmunition"/>), whether it is held, and
    /// which of the Missiles and the Super Missiles it has out when she is not in the ball.
    /// </summary>
    private bool _canReady, _readies;
    private string _missiles = Amounts.Missiles;

    /// <summary>What was in her hand before an item used at once, or ammunition readied, took its place, given back as that is let go.</summary>
    private string? _beforeUsed;

    /// <summary>Whether the scheme has her run unasked, or not; none where it says nothing of it, and the player's AUTO RUN does.</summary>
    private bool? _runsUnasked;

    /// <summary>Whether a shot out of a spin leaves the way she is asked to aim (<see cref="Actions.ShootAsAimed"/>).</summary>
    internal bool ShootsAsAimed { get; private set; }

    /// <summary>Whether the scheme has the way behind her always turn her (<see cref="Actions.NoMoonwalk"/>).</summary>
    private bool _neverMoonwalks;

    /// <summary>Whether she may walk backwards: the player's MOONWALK, unless the scheme never has her do it.</summary>
    internal bool MayMoonwalk => !_neverMoonwalks && PlayerSettings.Moonwalk.In(Room.Session.Settings);

    /// <summary>Whether a jump toward a wall jumps off it on this update, as a touch scheme asks with its jump (#4853).</summary>
    internal bool WallJumpsEasily { get; private set; }

    /// <summary>
    /// Whether the run action is held: as the player holds it, or always with AUTO RUN, which is a Game Boy Advance
    /// game's run, unless the scheme says when (<see cref="Actions.AutoRun"/>). The X-ray scope still goes by the run button itself.
    /// </summary>
    public override bool DashIsHeld => base.DashIsHeld || (_runsUnasked ?? CartridgePlay.Allows(Room.Session, PlayerSettings.AutoRun));

    /// <summary>For how many updates the touch controls' wall jump holds the way away from its wall for her: 300 ms (#4854).</summary>
    private const int HeldAwayUpdates = 18;

    /// <summary>The way away from the wall the touch controls' wall jump launched her from, and the played updates left that it is held for her.</summary>
    private (Facing Away, int Updates) _heldAway;

    /// <summary>
    /// Holds the way she now faces, away from the wall the touch controls' wall jump launched her from, for her next
    /// <see cref="HeldAwayUpdates"/> played updates (#4854): a hold toward the wall, which a thumb on the stick cannot let
    /// go of in time, does not steer her back into it, and the player has that long to choose the way on.
    /// </summary>
    internal void HoldAwayFromWall() => _heldAway = (Facing, HeldAwayUpdates);

    /// <summary>
    /// The input of a played update as she plays it, from what is wanted: what she settles is an intent her states know. Using
    /// an item at once, or whatever is in her hand, is the shot, or for the X-ray scope the run it is looked through by.
    /// Keeping to a diagonal, up and down do no aiming (<see cref="KeepingAngle"/>).
    /// Standing still, on the ground, makes a way held a turn to face it, and a way held with up or down an aim that way. And
    /// the way away from a wall is held where it is held for her (<see cref="HeldAwayIn"/>). With DOWN ROLLS UP off, a press of
    /// down that would roll her up is no press (<see cref="NotRollingUp"/>). Asked once each played update.
    /// </summary>
    internal GameInput Settles(GameInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        WallJumpsEasily = input.IsHeld(Actions.EasyWallJump);
        ShootsAsAimed = input.IsHeld(Actions.ShootAsAimed);
        _neverMoonwalks = input.IsHeld(Actions.NoMoonwalk);
        _runsUnasked = input.Answers(Actions.AutoRun) ? input.IsHeld(Actions.AutoRun) : null;
        (_canReady, _readies) = (input.Answers(Actions.ReadyAmmunition), input.IsHeld(Actions.ReadyAmmunition));
        bool keepsAngle = input.IsHeld(Actions.KeepAngle), aimsRunning = input.IsHeld(Actions.AimRunning);
        foreach (GameAction manner in Actions.Manners)
            input = input.Without(manner);
        if (aimsRunning)
            input = AimingAsSheRuns(input);
        if (keepsAngle)
            input = KeepingAngle(input);
        foreach ((GameAction uses, string item) in Actions.ItemUses)
            input = Meaning(input, uses, UsedBy(item));
        input = NotRollingUp(Meaning(input, Actions.UseInHand, UsedBy(Selected)).Without(Actions.UseInHand));
        return HeldAwayIn(input.IsHeld(Actions.StandStill) && StandsOnHerFeet ? StandingStill(input) : input);
    }

    /// <summary><paramref name="input"/> with <paramref name="means"/> held and pressed as <paramref name="intent"/> is.</summary>
    private static GameInput Meaning(GameInput input, GameAction intent, GameAction means)
    {
        bool held = input.IsHeld(intent), pressed = input.WasPressed(intent);
        return held || pressed ? input.With(held ? [means] : [], pressed ? [means] : []) : input;
    }

    /// <summary>
    /// <paramref name="input"/> as she keeps to the diagonal it asks for (<see cref="Actions.KeepAngle"/>), as Zero Mission and
    /// Fusion do with their one button for aiming: up and down are only the choosing of the diagonal, which is the scheme's, but
    /// for a press of the way she aims already. That one crouches her, curls her up or stands her up; with a way held it does not
    /// crouch a runner. In the air they do nothing. A spin goes on, until a shot or up or down with no way across straightens it out on the diagonal.
    /// Doing anything else, as looking through the scope or hanging from the grapple beam, she is asked as ever.
    /// </summary>
    private GameInput KeepingAngle(GameInput input)
    {
        if (Form == Crawling)
            return input.With([Actions.AngleUp, Actions.AngleDown], []);
        switch (State)
        {
            case StandingState or TurningState or WallStoppedState:
                return PressedAlone(PressedAlone(input, GameAction.Up, counts: true), GameAction.Down, counts: Aim == Aim.DiagonalDown);
            case RunningState:
                return PressedAlone(PressedAlone(input, GameAction.Up, counts: true), GameAction.Down, counts: !GoesAcross(input));
            case CrouchingState:
                return PressedAlone(PressedAlone(input, GameAction.Up, counts: Aim == Aim.DiagonalUp), GameAction.Down, counts: Aim == Aim.DiagonalDown);
            case JumpingState or FallingState or AirTurningState:
                return input.Without(GameAction.Up).Without(GameAction.Down);
            case SpinJumpingState or WallJumpingState:
                bool straightens = input.WasPressed(GameAction.Attack) || (!GoesAcross(input) && (input.IsHeld(GameAction.Up) || input.IsHeld(GameAction.Down)));
                input = input.Without(GameAction.Up).Without(GameAction.Down);
                return straightens ? input : input.Without(Actions.AngleUp).Without(Actions.AngleDown);
            default:
                return input;
        }
    }

    /// <summary>
    /// <paramref name="input"/> as she aims down and runs (<see cref="Actions.AimRunning"/>), as in Zero Mission and Fusion: down
    /// pressed with a way held is down held, and as a runner at full boost has the way let go, down held is down pressed.
    /// </summary>
    private GameInput AimingAsSheRuns(GameInput input)
    {
        if (!input.IsHeld(GameAction.Down))
            return input;
        if (GoesAcross(input))
            return State is StandingState or RunningState or TurningState ? input.Without(GameAction.Down).With([GameAction.Down], []) : input;
        return State is RunningState && IsBoosting ? input.With([], [GameAction.Down]) : input;
    }

    /// <summary>Whether <paramref name="input"/> has a way across held.</summary>
    private static bool GoesAcross(GameInput input) => input.IsHeld(GameAction.Left) || input.IsHeld(GameAction.Right);

    /// <summary><paramref name="input"/> with <paramref name="way"/> not held, and pressed only where a press of it <paramref name="counts"/>.</summary>
    private static GameInput PressedAlone(GameInput input, GameAction way, bool counts)
    {
        bool pressed = counts && input.WasPressed(way);
        input = input.Without(way);
        return pressed ? input.With([], [way]) : input;
    }

    /// <summary>
    /// What a press of <see cref="Actions.Morph"/> asks for: the ball, out of standing, a run, a crouch, a turn, a moonwalk, a
    /// stop at a wall, or any jump or fall, where she may curl up; and out of the ball, a crouch, which she takes where there is
    /// room for it. Null where it is not pressed, or asks nothing of what she is doing, or her input is locked from her state,
    /// or play is held to the cartridge's, whose CLASSIC has no MORPH.
    /// </summary>
    private PlayerState? MorphAsked(PlayerState current, GameInput input)
    {
        // Locked from her input, as a bomb's throw a knockback cut short leaves her, she is not asked for it.
        // Held to the cartridge's, play has no MORPH, whatever a scheme gives.
        if (!input.WasPressed(Actions.Morph) || IsInputLockedFromState || CartridgePlay.Holds(Room.Session))
            return null;
        if (current is CrawlingState)
            return LeaveLowForm();
        return MayCrawl && current is StandingState or RunningState or CrouchingState or TurningState or MoonwalkingState or WallStoppedState
            or JumpingState or FallingState or SpinJumpingState or WallJumpingState ? TakeLowForm() : null;
    }

    /// <summary>What uses <paramref name="item"/> once it is in hand: the run for the X-ray scope, the shot for every other.</summary>
    private static GameAction UsedBy(string item) => item == Equipment.XrayScope ? Actions.Run : GameAction.Attack;

    /// <summary>Whether she is on the ground and on her feet, where she can stand still: not in the ball, nor in the air, nor in another's hands.</summary>
    private bool StandsOnHerFeet => IsOnGround && State is not CrawlingState && !State.InAnothersHands;

    /// <summary>
    /// <paramref name="input"/> as DOWN ROLLS UP has it (<see cref="DownRollsUp"/>): turned off, a press of down where it
    /// would roll her up, in a crouch, out of a wall jump, or aiming straight down in the air, is no press, and down is still
    /// held for her aim. Those are all a press of down does there.
    /// </summary>
    private GameInput NotRollingUp(GameInput input) =>
        input.WasPressed(GameAction.Down) && (State is CrouchingState or WallJumpingState || (Aim == Aim.Down && State is JumpingState or FallingState or SpinJumpingState))
            && !DownRollsUp.Now(Room.Session)
            ? input.Without(GameAction.Down).With(input.IsHeld(GameAction.Down) ? [GameAction.Down] : [], [])
            : input;

    /// <summary><paramref name="input"/> with the ways held as she stands still: turning her, and aiming with up or down, and never walking her.</summary>
    private static GameInput StandingStill(GameInput input)
    {
        bool left = input.IsHeld(GameAction.Left), right = input.IsHeld(GameAction.Right);
        if (left != right)
        {
            input = Meaning(input, left ? GameAction.Left : GameAction.Right, left ? GameAction.FaceLeft : GameAction.FaceRight);
            if (input.IsHeld(GameAction.Up))
                input = Meaning(input, GameAction.Up, Actions.AngleUp).Without(GameAction.Up);
            else if (input.IsHeld(GameAction.Down))
                input = Meaning(input, GameAction.Down, Actions.AngleDown).Without(GameAction.Down);
        }

        return input.Without(GameAction.Left).Without(GameAction.Right);
    }

    /// <summary>
    /// The input of a played update as she plays it: while the way away from a wall is held for her
    /// (<see cref="HoldAwayFromWall"/>), that way is held in place of whatever the player holds across. Asked once each
    /// played update, which counts the hold down.
    /// </summary>
    private GameInput HeldAwayIn(GameInput input)
    {
        if (_heldAway.Updates <= 0)
            return input;
        _heldAway.Updates--;
        GameAction away = _heldAway.Away == Facing.Right ? GameAction.Right : GameAction.Left;
        return input.Without(GameAction.Left).Without(GameAction.Right).With([away], []);
    }

    /// <summary>What the HUD shows as selected: what is in her hand, or with nothing there, the missiles a button of the scheme's would ready.</summary>
    public string ShownSelected => Selected.Length == 0 && _canReady && CanSelect(_missiles) ? _missiles : Selected;

    /// <summary>The next thing she can select after <paramref name="from"/>, round the ring of them.</summary>
    private string NextOnRing(string from)
    {
        string[] ring = ["", .. HandItems.Keys];
        int at = Array.IndexOf(ring, from);
        do
        {
            at = (at + 1) % ring.Length;
        }
        while (!CanSelect(ring[at]));
        return ring[at];
    }

    /// <summary>The other of the two kinds of missiles.</summary>
    private string OtherMissiles => _missiles == Amounts.Missiles ? Amounts.SuperMissiles : Amounts.Missiles;

    /// <summary>
    /// Which missiles a button that readies ammunition has out: the next item is the other kind, an item chosen that is one of them
    /// is that one, and a kind she has none of gives way to the other for good, as in Zero Mission.
    /// </summary>
    private void ChooseMissiles()
    {
        if (ChosenItem() is Amounts.Missiles or Amounts.SuperMissiles)
            _missiles = ChosenItem()!;
        if ((Input.WasPressed(Actions.ItemSelect) || !CanSelect(_missiles)) && CanSelect(OtherMissiles))
            _missiles = OtherMissiles;
    }

    /// <summary>The ammunition readied now: in the ball the Power Bombs, otherwise her missiles; none where none is asked for, or she has none.</summary>
    private string? ReadiedAmmunition()
    {
        string ammunition = Form == Crawling ? Amounts.PowerBombs : _missiles;
        return _readies && CanSelect(ammunition) ? ammunition : null;
    }

    /// <summary>
    /// The next item, asked for with a full charge by a scheme that readies ammunition, puts the Power Bombs in her hand for the
    /// update, which lets loose the special attack of the one beam she carries, and keeps the charge for it: no choice of such a scheme's has them in
    /// her hand as she stands. Returns whether it did: not where she has no such attack, or no Power Bomb.
    /// </summary>
    private bool AsksSpecialAttack()
    {
        if (!Input.WasPressed(Actions.ItemSelect) || !Input.IsHeld(GameAction.Attack) || Form == Crawling || WeaponInHand() != Arsenal.Beam
            || Weapons.ChargedFor < Values.SpecialAttackUpdates || !CanSelect(Amounts.PowerBombs) || SpecialAttackBeam() is null)
            return false;
        _beforeUsed ??= Selected;
        Selected = Amounts.PowerBombs;
        return true;
    }

    /// <summary>
    /// The items used at once: one whose use is held, or ammunition readied, is in her hand, and as it is let go what was there
    /// before comes back. Returns whether what is in her hand changed.
    /// </summary>
    private bool UseItems()
    {
        if (CartridgePlay.Holds(Room.Session))
            return false;
        string before = Selected;
        if ((Actions.ItemUses.Where(use => Input.IsHeld(use.Action) && CanSelect(use.Item)).Select(use => use.Item).FirstOrDefault() ?? ReadiedAmmunition()) is { } held)
        {
            _beforeUsed ??= Selected;
            Selected = held;
        }
        else if (_beforeUsed is { } back)
        {
            Selected = CanSelect(back) ? back : "";
            _beforeUsed = null;
        }

        if (Selected == before)
            return false;
        _autoCancel = false;
        return true;
    }
}
