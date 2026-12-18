using Engine.Actors;
using Engine.Input;
using Engine.Shared;
using Game.Data;

namespace Game;

/// <summary>
/// Swinging on the grapple beam in her swinging pose: she is nothing but the end of the line, which the line's swing
/// puts where it turns to (<see cref="GrappleSwing"/>); nothing moves her body through the room.
/// Letting go of the attack, or losing what the line held, lets go: hanging still and straight down she drops,
/// standing, on the update after, and otherwise she flies off at twice the swing's speed along the line's own
/// direction, facing the way it turned. Stopped by her hand at one of the exact angles the swing's data names, she is
/// left in that angle's pose: held crouched, or against a wall.
/// </summary>
public sealed class GrapplingState : PlayerState, ISamusLook
{
    /// <summary>
    /// While the swing turns fast, either way, the view follows her three pixels an update toward keeping her between
    /// 96 and 160 across it and 112 and 144 down it, as the cartridge's does.
    /// </summary>
    internal static readonly SlowFollowing FastSwingView = new(3, new PixelRect(96, 112, 64, 32));

    private GrappleSwing? _swing;

    /// <summary>Whether she let go hanging still and straight down, to be dropped on the next update.</summary>
    private bool _dropping;

    /// <inheritdoc/>
    public override SlowFollowing? ViewFollowsSlowly(Player owner) => _swing is { TurnsFast: true } ? FastSwingView : null;

    /// <inheritdoc/>
    public string Look
    {
        get
        {
            // She is shown one of so many ways by the way the line runs: the way nearest the whole step its angle lies
            // in, counted round from straight up, the same number facing either way.
            int ways = _swing?.Rules.BodyLeft.Count ?? 32;
            return $"grappling_{_swing?.Way(ways) ?? 0}";
        }
    }

    /// <summary>Where the line ends by her as she swings, which her body hangs from: none before she is first placed.</summary>
    public PixelPosition? RopeStart => _swing?.RopeStart;

    /// <inheritdoc/>
    public override bool CanAttack => false;

    /// <summary>The movement is not her pose's own: it goes on moving her through her death's last pass of play, as the cartridge's does.</summary>
    public override bool MovesOnWhileDying => true;

    /// <summary>A knockback waits while she is in this state, as the cartridge refuses it here and tries again each update of its time.</summary>
    public override bool HoldsOffInterruptions => true;

    /// <summary>
    /// The swing's own body, taken with no feeling for room and hers at once, as the cartridge sets the swinging pose
    /// and its size outright as the line takes hold: she is then put at the line's end.
    /// </summary>
    public override FormAsked? EntersIn(Player owner) => new FormAsked(Samus.Swinging, Unfitted: true, AtOnce: true);

    /// <inheritdoc/>
    public override void Enter(Player owner)
    {
        var samus = (Samus)owner;
        SamusGrapple grapple = samus.Grapple ?? throw new InvalidOperationException("Samus is swinging with no grapple beam.");
        _swing = grapple.Swinging ?? throw new InvalidOperationException("Samus is swinging on a line that does not swing.");
        _swing.TakeHer(samus, grapple);
    }

    /// <summary>The swing is hers before the enemies act, as the cartridge plays the grapple's whole step in her input's part of the update.</summary>
    public override bool MovesBeforeEnemies => true;

    /// <inheritdoc/>
    public override PlayerState? Move(Player owner)
    {
        var samus = (Samus)owner;
        SamusGrapple? grapple = samus.Grapple;
        GrappleSwing swing = _swing ?? throw new InvalidOperationException("Samus swings before her swing was begun.");

        // Dropped on the update before, she is let go on this one: her speeds cleared and standing, whatever she aims
        // and in the air too, as the cartridge drops a swing into its standing pose. Nothing of her moves meanwhile.
        if (_dropping)
        {
            // Here her rise is over with her speeds. (The cartridge's drop keeps which way she was going into its
            // standing pose; what its standing then makes of that was not read, so it is not carried.)
            owner.Velocity = PixelVelocity.Zero;
            owner.FallFromRest();
            return new StandingState();
        }

        if (grapple is null || !SamusGrapple.HoldsOn(samus, grapple))
        {
            // The line itself ends on the update after this one, as the cartridge's teardown does. The drop, too, is
            // done on the update after: on this one she stays where the swing last put her.
            grapple?.LetGoOfSwing();
            if (swing.HangsStill)
            {
                _dropping = true;
                return null;
            }

            // The way the line ran as she let go is the way she is still shown on this update. Her flight moves her on
            // this same update, and goes on to the next whatever that move made of it.
            GrappleReleasedState flight = FlyOff(owner, swing, Look, ViewFollowsSlowly(owner));
            flight.Move(owner);
            return flight;
        }

        return swing.Step(samus, grapple) is { } stop ? StopAt(owner, grapple, swing, stop) : null;
    }

    /// <summary>
    /// Leaves her in the pose of a stop her hand came to on the swing, at its place from what holds the line: held
    /// crouched aiming diagonally down, or against a wall. The line swings her no more.
    /// </summary>
    internal static PlayerState StopAt(Player owner, SamusGrapple grapple, GrappleSwing swing, GrappleSwingRules.Stop stop)
    {
        grapple.EndSwing();
        owner.Facing = stop.FacesLeft ? Facing.Left : Facing.Right;
        PixelPosition at = swing.PlaceOf(stop);
        return stop.GrabsWall ? new GrappleWallGrabState(at) : new GrappleLockedState(crouched: true, at, Aim.DiagonalDown);
    }

    /// <summary>
    /// She flies off a swing she let go of (<see cref="GrappleSwing.Release"/>), aiming ahead: the flight is its own
    /// movement (<see cref="GrappleReleasedState"/>), shown as <paramref name="look"/> on its first update.
    /// </summary>
    internal static GrappleReleasedState FlyOff(Player owner, GrappleSwing swing, string look, SlowFollowing? view)
    {
        (PixelVelocity velocity, Facing facing) = swing.Release();
        owner.Facing = facing;
        owner.Aim = Aim.Forward;
        owner.Velocity = velocity;
        return new GrappleReleasedState(look, view);
    }
}
