using Engine.Actors;
using Engine.Shared;

namespace Game;

/// <summary>
/// Climbing up from a ledge onto it, under the ledge grab rule (<see cref="Rebirth.Values.SamusRulesData.LedgeGrab"/>):
/// out of reach of input and of knockbacks, she pulls up in the hang's picture, clambers over with her knees tucked and
/// her arm cannon out, rising along the wall's face onto the top, then crouches there and rises to stand
/// (<see cref="LedgeRules.ClimbAt"/>). Where only a crouch fits on top she stays crouched; where only the ball does, she
/// curls into it as she clears the top, as AM2R's climb into a low gap does. The form she ends in is chosen, and its
/// room found free, before the climb begins (<see cref="Samus.LedgeClimbFor"/>).
/// </summary>
public sealed class LedgeClimbState : PlayerState, ISamusLook
{
    private readonly string _endsIn;
    private readonly PixelPosition _to;
    private readonly LedgeRules.Ledge _ledge;
    private Facing _side;
    private int _update;

    /// <summary>A climb onto <paramref name="ledge"/>, to <paramref name="to"/>, her middle on top, ending in <paramref name="endsIn"/>.</summary>
    public LedgeClimbState(string endsIn, PixelPosition to, LedgeRules.Ledge ledge) => (_endsIn, _to, _ledge) = (endsIn, to, ledge);

    /// <inheritdoc/>
    public string Look => LedgeRules.ClimbLookName;

    /// <inheritdoc/>
    public override bool CanAttack => false;

    /// <inheritdoc/>
    public override bool HoldsOffInterruptions => true;

    /// <summary>The crouch's body, or the ball's where she ends in it, taken where she is: the climb carries it through room already found free.</summary>
    public override FormAsked? EntersIn(Player owner) =>
        new FormAsked(_endsIn == Player.Crawling ? Player.Crawling : owner.FormOr(Player.Crouching), Unfitted: true, AtOnce: true);

    /// <inheritdoc/>
    public override void Enter(Player owner)
    {
        owner.Velocity = PixelVelocity.Zero;
        owner.Aim = Aim.Forward;
        _side = owner.Facing;
    }

    /// <inheritdoc/>
    public override PlayerState? Move(Player owner)
    {
        _update++;
        owner.Aim = Aim.Forward;
        if (_update < LedgeRules.ClimbUpdatesFor(_endsIn))
        {
            owner.Position = LedgeRules.ClimbAt(_ledge, _side, _update);
            return null;
        }

        // On top: her feet on the lip, in the form chosen for the room there.
        owner.TakeFormOutright(_endsIn, atOnce: true);
        owner.Position = _to;
        owner.Land(Pixels.Zero);
        return _endsIn switch
        {
            Player.Crawling => new CrawlingState(),
            Player.Crouching => new CrouchingState(takenWhereTheyAre: true),
            _ => new StandingState(takenWhereTheyAre: true),
        };
    }
}
