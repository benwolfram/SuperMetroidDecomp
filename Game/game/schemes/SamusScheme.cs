using Engine.Actors;
using Engine.Configuration;
using Engine.Input;
using Game.Data;
using Game.Settings;
using Rebirth.Shared;

namespace Game.Schemes;

/// <summary>
/// A control scheme of Samus's (#5254): its own answer to the inputs, and then what it settles of that answer in her
/// situation and with the player's configuration, into the commands she carries out. Every scheme play is in is one, the
/// game's own and a mod's alike, and a touch scheme's answer laid over it is settled with it. Samus settles nothing of the
/// controls: what a press does in the state she is in is the scheme's to say.
/// </summary>
/// <remarks>
/// It settles:
/// <list type="bullet">
/// <item>the manners a scheme gives (<see cref="Actions.Manners"/>): keeping to a diagonal, aiming as she runs, never walking
/// backwards, the touch screen's wall jump, and running unasked;</item>
/// <item>the player's AUTO RUN and MOONWALK, given as the commands <see cref="Actions.AutoRun"/> and <see cref="Actions.Moonwalk"/>
/// (#5253);</item>
/// <item>the items used at once, and the one in her hand;</item>
/// <item>standing still, and the way away from a wall held after the touch screen's wall jump (#4854);</item>
/// <item>rolling up (<see cref="GameAction.Morph"/>): a press of down where the cartridge has it curl her up, and the quick morph,
/// while the player has not given MORPH a button; and a press of MORPH, into the ball or out of it, from what she is doing (#5255).</item>
/// </list>
/// </remarks>
/// <param name="configuration">The player's configuration, which it settles AUTO RUN and MOONWALK by.</param>
/// <param name="mapping">The player's buttons for the schemes' inputs: whether MORPH has one.</param>
public abstract class SamusScheme(IConfiguration configuration, InputMapping mapping) : ControlScheme
{
    /// <summary>For how many played updates the touch controls' wall jump holds the way away from its wall: 300 ms (#4854).</summary>
    private const int HeldAwayUpdates = 18;

    /// <summary>The manners settled here, which are not among the commands.</summary>
    private static readonly GameAction[] Settled = [Actions.KeepAngle, Actions.AimRunning, Actions.NoMoonwalk, Actions.EasyWallJump];

    /// <summary>The way away from the wall the touch controls' wall jump launched her from, and the played updates left that it is held for her.</summary>
    private (Facing Away, int Updates) _heldAway;

    /// <inheritdoc/>
    /// <remarks>
    /// Using an item at once, or whatever is in her hand, is the shot, or for the X-ray scope the run it is looked through
    /// by. Keeping to a diagonal, up and down do no aiming (<see cref="KeepingAngle"/>). Standing still, on the ground, makes
    /// a way held a turn to face it, and a way held with up or down an aim that way. And the way away from a wall is held
    /// where it is held for her (<see cref="HeldAwayIn"/>). Asked once each played update, which counts that hold down.
    /// </remarks>
    public sealed override GameInput Settle(GameInput intents, SchemeSituation situation)
    {
        ArgumentNullException.ThrowIfNull(intents);
        ArgumentNullException.ThrowIfNull(situation);
        GameInput input = intents;
        ControlSettings controls = configuration.Get<ControlSettings>();
        bool runsUnasked = input.Answers(Actions.AutoRun) ? input.IsHeld(Actions.AutoRun) : controls.AutoRun && !situation.HeldToCartridge;
        bool moonwalks = controls.Moonwalk && !input.IsHeld(Actions.NoMoonwalk);
        bool wallJumps = input.IsHeld(Actions.EasyWallJump) && situation.SpinsTowardWall && !situation.HeldToCartridge;
        bool keepsAngle = input.IsHeld(Actions.KeepAngle), aimsRunning = input.IsHeld(Actions.AimRunning);
        foreach (GameAction manner in Settled.Append(Actions.AutoRun))
            input = input.Without(manner);
        input = input.With([.. runsUnasked ? new[] { Actions.AutoRun } : [], .. moonwalks ? new[] { Actions.Moonwalk } : [], .. wallJumps ? new[] { Actions.WallJump } : []], []);
        if (aimsRunning)
            input = AimingAsSheRuns(input, situation);
        if (keepsAngle)
            input = KeepingAngle(input, situation);
        foreach ((GameAction uses, string item) in Actions.ItemUses)
            input = Meaning(input, uses, UsedBy(item));
        input = Meaning(input, Actions.UseInHand, UsedBy(situation.InHand)).Without(Actions.UseInHand);
        bool morphs = (input.WasPressed(GameAction.Morph) && MorphFits(situation)) || (!MorphIsMapped && (RollsUp(input, situation) || QuickMorphs(input, situation)));
        input = input.Without(GameAction.Morph);
        if (morphs)
            input = input.With([], [GameAction.Morph]);
        return HeldAwayIn(input.IsHeld(Actions.StandStill) && StandsOnHerFeet(situation) ? StandingStill(input) : input, situation);
    }

    /// <summary>
    /// Whether a press of down rolls her up, as the cartridge has it: crouched, out of a wall jump, or aiming straight down in
    /// a jump, a fall or a spin, where she may crawl.
    /// </summary>
    private static bool RollsUp(GameInput input, SchemeSituation situation) =>
        input.WasPressed(GameAction.Down) && situation.MayCrawl && situation.State switch
        {
            CrouchingState or WallJumpingState => true,
            JumpingState or FallingState or SpinJumpingState => situation.Aim == Aim.Down,
            _ => false,
        };

    /// <summary>Whether the player has given the scheme's MORPH a button: then down rolls her up nowhere, and MORPH alone does (#5255). A scheme without MORPH has none.</summary>
    public bool MorphIsMapped => Has(GameAction.Morph.Name) && mapping.ButtonsOf(this, GameAction.Morph.Name).Count > 0;

    /// <summary>
    /// Whether a press of MORPH asks something of what she is doing: out of the ball, to a crouch; into it out of standing, a
    /// run, a crouch, a turn, a moonwalk, a stop at a wall, or any jump or fall, where she may crawl. Held to the cartridge's,
    /// whose CLASSIC has no MORPH, it asks nothing.
    /// </summary>
    private static bool MorphFits(SchemeSituation situation) =>
        !situation.HeldToCartridge && (situation.State is CrawlingState || (situation.MayCrawl && situation.State is StandingState or RunningState or CrouchingState
            or TurningState or MoonwalkingState or WallStoppedState or JumpingState or FallingState or SpinJumpingState or WallJumpingState));

    /// <summary>Whether the item cancel and down held together ask for the quick morph, where her rules have one (<see cref="SchemeSituation.QuickMorphs"/>).</summary>
    private static bool QuickMorphs(GameInput input, SchemeSituation situation) =>
        situation.QuickMorphs && input.IsHeld(Actions.ItemCancel) && input.IsHeld(GameAction.Down);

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
    /// crouch a runner. In the air they do nothing. A spin goes on, until a shot or up or down with no way across straightens it
    /// out on the diagonal. Doing anything else, as looking through the scope or hanging from the grapple beam, she is asked as ever.
    /// </summary>
    private static GameInput KeepingAngle(GameInput input, SchemeSituation situation)
    {
        if (situation.Form == Player.Crawling)
            return input.With([Actions.AngleUp, Actions.AngleDown], []);
        switch (situation.State)
        {
            case StandingState or TurningState or WallStoppedState:
                return PressedAlone(PressedAlone(input, GameAction.Up, counts: true), GameAction.Down, counts: situation.Aim == Aim.DiagonalDown);
            case RunningState:
                return PressedAlone(PressedAlone(input, GameAction.Up, counts: true), GameAction.Down, counts: !GoesAcross(input));
            case CrouchingState:
                return PressedAlone(PressedAlone(input, GameAction.Up, counts: situation.Aim == Aim.DiagonalUp), GameAction.Down, counts: situation.Aim == Aim.DiagonalDown);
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
    private static GameInput AimingAsSheRuns(GameInput input, SchemeSituation situation)
    {
        if (!input.IsHeld(GameAction.Down))
            return input;
        if (GoesAcross(input))
            return situation.State is StandingState or RunningState or TurningState ? input.Without(GameAction.Down).With([GameAction.Down], []) : input;
        return situation.State is RunningState && situation.Boosting ? input.With([], [GameAction.Down]) : input;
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

    /// <summary>What uses <paramref name="item"/> once it is in hand: the run for the X-ray scope, the shot for every other.</summary>
    private static GameAction UsedBy(string item) => item == Equipment.XrayScope ? Actions.Run : GameAction.Attack;

    /// <summary>Whether she is on the ground and on her feet, where she can stand still: not in the ball, nor in the air, nor in another's hands.</summary>
    private static bool StandsOnHerFeet(SchemeSituation situation) => situation.OnGround && situation.State is not CrawlingState && !situation.InAnothersHands;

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
    /// <paramref name="input"/> while the way away from a wall is held for her: launched away from one by the wall jump this
    /// scheme asked for, the way she then faces is held in place of whatever the player holds across for her next
    /// <see cref="HeldAwayUpdates"/> played updates (#4854), so that a hold toward the wall, which a thumb on the stick
    /// cannot let go of in time, does not steer her back into it. Asked once each played update, which counts the hold down.
    /// </summary>
    private GameInput HeldAwayIn(GameInput input, SchemeSituation situation)
    {
        if (situation.LaunchedAway is { } launched)
            _heldAway = (launched, HeldAwayUpdates);
        if (_heldAway.Updates <= 0)
            return input;
        _heldAway.Updates--;
        GameAction away = _heldAway.Away == Facing.Right ? GameAction.Right : GameAction.Left;
        return input.Without(GameAction.Left).Without(GameAction.Right).With([away], []);
    }
}
