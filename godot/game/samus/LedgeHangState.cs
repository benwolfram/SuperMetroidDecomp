using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Game.Data;

namespace Game;

/// <summary>
/// Hanging from a ledge, under the ledge grab rule (<see cref="Rebirth.Values.SamusRulesData.LedgeGrab"/>), as AM2R's
/// grip and Fusion's have it: still, beside the wall, her arm cannon's rim on its corner and her legs swaying a pixel
/// ("ledge_hang", which the extractor makes of the grapple swing's pictures). Up held climbs onto it where there is room
/// on top for her. The jump is a jump up the wall, the way to it carrying her over the top. The way from the wall held
/// turns her to look back over her shoulder ("ledge_look_back"), and the jump then is a wall jump away from it. Down
/// pressed lets go; the wall gone from under her, she falls. The grab sounds as a landing does.
/// </summary>
public sealed class LedgeHangState : PlayerState, ISamusLook
{
    private readonly LedgeRules.Ledge _ledge;
    private bool _lookingBack;

    /// <summary>Hanging from <paramref name="ledge"/>, on the side she faces.</summary>
    public LedgeHangState(LedgeRules.Ledge ledge) => _ledge = ledge;

    /// <inheritdoc/>
    public string Look => _lookingBack ? LedgeRules.LookBackLook : LedgeRules.HangLook;

    /// <inheritdoc/>
    public override bool CanAttack => false;

    /// <summary>A knockback waits while she hangs, as it does while she holds a wall by the grapple.</summary>
    public override bool HoldsOffInterruptions => true;

    /// <summary>The standing body, tall as the picture she is shown in, taken where she is and hers at once: she is then put on the ledge.</summary>
    public override FormAsked? EntersIn(Player owner) => new FormAsked(owner.FormOr(Player.Standing), Unfitted: true, AtOnce: true);

    /// <inheritdoc/>
    public override void Enter(Player owner)
    {
        owner.LoseMomentum();
        owner.Velocity = PixelVelocity.Zero;
        owner.Aim = Aim.Forward;
        owner.Position = LedgeRules.HangAt(_ledge, owner.Facing);
        ((Samus)owner).CapViewAfterPlacing();
        owner.Room.Session.Sounds.Request(Sounds.Land, channel: "samus");
    }

    /// <inheritdoc/>
    public override PlayerState? Move(Player owner)
    {
        var samus = (Samus)owner;
        GameInput input = owner.Input;
        Facing toWall = owner.Facing;
        bool towardHeld = input.IsHeld(toWall == Facing.Right ? GameAction.Right : GameAction.Left);
        bool awayHeld = input.IsHeld(toWall == Facing.Right ? GameAction.Left : GameAction.Right);
        owner.Aim = Aim.Forward;

        // The way from the wall held alone turns her head to look back over her shoulder, ready to jump that way.
        _lookingBack = awayHeld && !towardHeld;

        if (!LedgeRules.Holds(_ledge, toWall, samus.IsFreeOfWalls) || input.WasPressed(GameAction.Down))
            return samus.LetGoOfLedge();

        if (input.IsHeld(GameAction.Up) && samus.LedgeClimbFor(_ledge, samus.BodyIn(owner.Form, LedgeRules.HangAt(_ledge, toWall))) is { } climb)
            return climb;

        if (owner.JumpPressed)
        {
            samus.NoteLedgeLetGo();
            owner.ComeToRest();
            samus.ForgetCharge();
            if (_lookingBack)
            {
                // Looking back, a wall jump away from the wall, as out of the grapple's hold on one.
                owner.Facing = toWall.Opposite();
                return new WallJumpingState();
            }

            // Otherwise a jump up the wall, facing it: the way to it held carries her over the top.
            return new JumpingState();
        }

        return null;
    }
}
