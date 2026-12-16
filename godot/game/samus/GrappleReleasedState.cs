using Engine.Actors;
using Engine.Collision;
using Engine.Shared;
using Game.Data;

namespace Game;

/// <summary>
/// Her flight after letting go of a swing on the grapple beam, as the cartridge flies her: it is not a jump. It
/// begins on the update the swing lets go, with the speeds the swing gave her, and moves her on that update too. Her
/// speed across only slows, by the release's own move values, whatever is held; her speed up wears away under
/// gravity. It is over, and she is in an ordinary jump from the next update, once her rise has passed its top, on
/// any update she moves down, or at a ceiling, and at once when she fires her grapple's line again. A flight over on
/// the update it begins leaves her where she is on the next, and she is in the jump from the one after. On the update
/// it begins she is still shown as she swung, and the view still follows her as it followed the swing's last
/// update: slowly, if the swing was turning fast. A knockback waits through its first two updates, as it waits
/// through the swing, and through those two her body is still the swing's.
/// </summary>
public sealed class GrappleReleasedState : PlayerState, ISamusLook
{
    /// <summary>The name of the move values the flight slows by, the same in every medium.</summary>
    public const string Moves = "grapple_release";

    private readonly string _swingLook;
    private readonly SlowFollowing? _swingView;
    private int _updates;

    /// <summary>Whether the flight was over on the update it began.</summary>
    private bool _overAtOnce;

    /// <summary>
    /// With the rule (<see cref="Rebirth.Values.SamusRulesData.GrappleLetsGoSpinning"/>), the spin the flight is shown in
    /// from its second update and goes on in once it is over ($9B:CB97, poses 19 and 1A): she lets go of a swing into a
    /// spin jump. Null on the cartridge, which lets her go into a jump.
    /// </summary>
    private string? _spin;

    /// <inheritdoc/>
    public override void Enter(Player owner) =>
        _spin = owner.Decides(Decisions.GrappleLetsGoSpinning) ? SpinJumpingState.LookFor(owner) : null;

    /// <summary>The body she flies in from the flight's second update: a spin's under Redux, else a jump's.</summary>
    private string FlightForm(Player owner) => owner.FormOr(_spin is null ? Player.Jumping : Samus.Spinning);

    /// <summary>What she is in once the flight is over: a spin on the path she flew under Redux, else a jump that only takes her moving.</summary>
    private PlayerState Released() => _spin is null
        ? new JumpingState(keepsSpeed: true, keepsSteering: true)
        : new SpinJumpingState(SpinJumpingState.Start.Respin);

    /// <summary>
    /// A flight out of a swing that was shown as <paramref name="swingLook"/> and whose view followed her as
    /// <paramref name="swingView"/> says on its last update; null for a view that followed her as any does.
    /// </summary>
    public GrappleReleasedState(string swingLook, SlowFollowing? swingView)
    {
        ArgumentException.ThrowIfNullOrEmpty(swingLook);
        (_swingLook, _swingView) = (swingLook, swingView);
    }

    /// <summary>The swing's way of following on the update the flight begins, as the cartridge goes on by what the swing last set until its line is put away.</summary>
    public override SlowFollowing? ViewFollowsSlowly(Player owner) => _updates <= 1 ? _swingView : null;

    /// <summary>The swing's look on the update the flight begins, and a jump's from the next, or under Redux a spin's.</summary>
    public string Look => _updates <= 1 ? _swingLook : _spin ?? "jumping";

    /// <inheritdoc/>
    public override bool CanAttack => false;

    /// <summary>
    /// A knockback waits through the flight's first two updates. The cartridge looks for one before it changes her
    /// pose, and through those two that look still finds the swing's pose, which takes none: the jump's pose is
    /// hers only once the second has been looked at.
    /// </summary>
    public override bool HoldsOffInterruptions => _updates <= 2;

    /// <summary>
    /// The flight begins in the swing's body, the one she has. The jump's is hers once the flight's second update
    /// has moved her, taken with no feeling for room, as the cartridge sets its release pose, a jump's, outright
    /// where it changes her pose on the update after the swing let go: what meets her until then meets the swing's
    /// body. A flight that is over sooner takes the jump's body as it ends.
    /// </summary>
    public override FormAsked? EntersIn(Player owner) => null;

    /// <summary>
    /// She aims as her input says from the second update after the flight began: by then the cartridge has put
    /// her in a jump's pose, which takes its aim from her input as any jump's does, so a line fired out of the
    /// flight goes the way she aims.
    /// </summary>
    public override PlayerState? Asked(Player owner)
    {
        if (_updates >= 2)
            owner.AimFromInput();
        return this;
    }

    /// <inheritdoc/>
    public override PlayerState? Move(Player owner)
    {
        _updates++;

        // A flight over on its first update hands her to her pose's own movement while that pose is still the swing's,
        // as the cartridge's jump pose is only hers by the end of this update: and the swing's moves her not at all.
        if (_overAtOnce)
        {
            owner.TakeFormOutright(FlightForm(owner), atOnce: true);
            return Released();
        }

        bool over = Fly(owner);
        if (over && _updates == 1)
        {
            _overAtOnce = true;
            return null;
        }

        if (over || _updates >= 2)
            owner.TakeFormOutright(FlightForm(owner), atOnce: true);

        // The jump that takes over only takes her moving: her speed across goes on carried, unsteered, as the
        // cartridge leaves it when it hands her movement back to the pose she is already in.
        return over ? Released() : null;
    }

    /// <summary>
    /// Moves her through one update of the flight, and says whether it is over: a rise gravity has slowed past rest
    /// becomes a fall from rest, and the flight is over, though this update of it is still played; her speed across
    /// always slows, and slowed past rest it is at rest; and only a free move upward keeps the flight for another update.
    /// </summary>
    internal static bool Fly(Player owner)
    {
        bool over = owner.TurnAtTop();
        owner.Steering = Steering.Unsteered;
        owner.Steer(owner.Moves(Moves));
        owner.MoveAcross();
        bool rising = owner.IsRising;
        MoveResult moved = owner.MoveDownUnderGravity();
        return over || !rising || moved.Blocked;
    }

    /// <summary>
    /// A jump her input asks for in its place, as a line fired out of the flight does, has her at once: she moves
    /// as that jump on the update it is asked.
    /// </summary>
    public override bool GivesWayBeforeMoving(Player owner, PlayerState asked) => asked is JumpingState;
}
