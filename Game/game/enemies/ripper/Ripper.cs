using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Ripper: it flies straight across at a steady speed and turns back at walls. The plain Ripper, the Jet Ripper and
/// the Grapple Ripper are all this scene with their own data files. One placed with patrol bounds turns back at them
/// too, and one whose data says so can be latched onto by the grapple beam, which holds it still and flashing.
/// </summary>
/// <remarks>Its timelines are "left" and "right", and "frozen_left" and "frozen_right" where it has them.</remarks>
public partial class Ripper : Enemy, ILatchable
{
    /// <inheritdoc/>
    public override RipperValues Values => (RipperValues)base.Values;

    /// <inheritdoc/>
    protected override RipperValues NewValues() => new();

    /// <summary>How far it flies each update, as a number of pixels.</summary>
    [Export]
    public double Speed { get; set; } = 0.5;

    /// <summary>The column left of which it turns back; with <see cref="PatrolRight"/> both zero, it has no bounds.</summary>
    [Export]
    public int PatrolLeft { get; set; }

    /// <summary>The column at or right of which it turns back.</summary>
    [Export]
    public int PatrolRight { get; set; }

    /// <inheritdoc/>
    public bool CanBeLatched => Values.Latchable && !IsDead;

    /// <inheritdoc/>
    public PixelPosition LatchPoint => Position;

    /// <summary>Whether the grapple's line holds it.</summary>
    private bool _latched;

    /// <inheritdoc/>
    public void Latched(PixelPosition at) => _latched = true;

    /// <inheritdoc/>
    public void Unlatched() => _latched = false;

    /// <inheritdoc/>
    protected override void OnEnterRoom() => ShowHeading();

    /// <inheritdoc/>
    protected override void Behave()
    {
        // Held by the grapple's line it neither flies nor turns, and flashes for as long as it is held: the cartridge's
        // held enemy runs only its grapple reaction in place of its own, and that starts its hurt flash again on every
        // update (#3754).
        if (_latched)
        {
            FlashFor(HurtFlashUpdates);
            return;
        }

        bool turns = Room.Mover.MoveAcross(MovingBody(), Facing.Toward(Pixels.FromNumber(Speed)), MovesAcross).Blocked;
        // A patrol bound, unlike a wall, does not put it back flush: it keeps what it overshot by.
        if (!turns && (PatrolLeft != 0 || PatrolRight != 0))
            turns = Facing == Facing.Left ? Position.X.Whole < PatrolLeft : Position.X.Whole >= PatrolRight;
        if (!turns)
            return;
        Facing = Facing.Opposite();
        ShowHeading();
    }

    /// <summary>Where its flight was when a frozen picture took its place; none while it shows its flight.</summary>
    private TimelineMark? _beforeFrozen;

    /// <inheritdoc/>
    protected override void OnStatusBegan(string status)
    {
        string frozen = Facing == Facing.Left ? "frozen_left" : "frozen_right";
        if (status != Frozen || !Timelines.Has(frozen) || Playing == frozen)
            return;
        _beforeFrozen = MarkTimeline();
        Play(frozen);
    }

    /// <inheritdoc/>
    protected override void OnStatusEnded(string status)
    {
        // Thawed, its flight goes on from where it was; one with no frozen picture never left it.
        if (_beforeFrozen is not { } mark)
            return;
        _beforeFrozen = null;
        ResumeTimeline(mark);
    }

    /// <summary>Shows the timeline of the way it is flying.</summary>
    private void ShowHeading() => Play(Facing == Facing.Left ? "left" : "right", restart: true);

    /// <summary>
    /// How its flight across is tried, as the cartridge moves an enemy across: only where it would end, and sloped
    /// ground that holds things up by their middle no part of it.
    /// </summary>
    private static readonly MoveOptions MovesAcross =
        MoveOptions.AmongBlocks with { Tries = WayTried.WhereItEnds, Slopes = SlopeTreatment.IgnoreMiddleHeld };

    /// <summary>The collider it moves by.</summary>
    private Collider MovingBody() => Body ?? throw new InvalidOperationException($"The Ripper \"{Name}\" has no body collider.");
}
