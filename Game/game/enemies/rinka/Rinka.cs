using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Game.Compatibility;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Rinka: a ring of fire that swells out of its source, hangs a moment, and then flies straight at where Samus was,
/// until it has left the view. Its source makes another.
/// </summary>
/// <remarks>
/// It plays "life", whose cue "hide" keeps it unseen and harmless while it forms and "fire" brings it out to take aim.
/// </remarks>
public partial class Rinka : Enemy, IReachedByBlast
{
    /// <inheritdoc/>
    public override RinkaValues Values => (RinkaValues)base.Values;

    /// <inheritdoc/>
    protected override RinkaValues NewValues() => new();

    private const int QuarterTurn = 64, HalfTurn = 128;

    /// <summary>The source that made it, as those in Mother Brain's room are made; none for one placed in its room.</summary>
    public RinkaSpawner? Source { get; set; }

    /// <summary>
    /// Whether it is one of Mother Brain's, which a source made: killed, it leaves only a puff, and forms again in its
    /// place in a little while rather than going (<see cref="DiesAtOnce"/>).
    /// </summary>
    private bool Quiet => Source is not null;

    /// <summary>
    /// The updates one of Mother Brain's, killed, waits once its hurt is over before it forms again, as the cartridge's
    /// waits out its death's respawn delay.
    /// </summary>
    private const int RespawnUpdates = 2;

    /// <summary>What is left of its wait to form again, killed.</summary>
    private int _respawnIn;

    private enum Doing
    {
        Forming,
        Aiming,
        Flying,
        Respawning,
    }

    private Doing _doing;
    private int _aim;
    private bool _hidden = true;

    /// <inheritdoc/>
    public override bool IsHitBy(HitSide side) => !_hidden && base.IsHitBy(side);

    /// <summary>
    /// Whether its life's cue "hide" has hidden it, until it fires: the cartridge's hidden Rinka, which a power bomb's
    /// blast passes over, where one only forming, taking no shot and no touch, is reached.
    /// </summary>
    private bool _inHiding;

    /// <summary>Forming it takes no shot and no touch, and a power bomb's blast reaches it all the same, but not once its life has hidden it.</summary>
    public bool IsReachedByBlast => !IsDead && !_inHiding;

    /// <inheritdoc/>
    /// <remarks>
    /// As on the cartridge, whose Rinka dies by a death of its own that leaves the room's count of kills alone: killing
    /// Rinkas opens no door that opens on kills.
    /// </remarks>
    protected override bool CountsAmongKilled => false;

    /// <summary>
    /// Ends it, as Mother Brain's end of her first form ends her Rinkas: on its next turn of its own, frozen or not,
    /// it dies as a killed one does, leaving its death's effect and its drop, as the cartridge's special Rinka runs
    /// its death on its next main step once she has asked for it.
    /// </summary>
    public void End() => _ending = true;

    /// <summary>Whether it has been ended (<see cref="End"/>), to die on its next turn of its own.</summary>
    private bool _ending;

    /// <summary>
    /// Dies now if it has been ended, and says whether it did: in the death its data gives when no hit decides it, as
    /// the cartridge's ending gives it the small death explosion whatever killed it last.
    /// </summary>
    private bool DiesForEnding()
    {
        if (!_ending)
            return false;
        DieUnstruck();
        return true;
    }

    /// <summary>
    /// Leaves its puff where it is, unless it is hidden. The puff is one of the enemies' shots on the cartridge: it
    /// holds one of the room's places while it plays, and is not made with none free.
    /// </summary>
    private void LeavePuff()
    {
        if (!_hidden && Values.PuffEffect.Length > 0)
            Room.Spawn(Effect.Of(FrameTimeline.Read(Room.Content, Values.PuffEffect), Position, holdsPlace: true, staysWithin: Compatibility.EnemyView.Extent));
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _home = Position;

        // One of Mother Brain's takes its turns however far from the view it is from the first, as the cartridge sets
        // them up, so that one formed outside its window goes at once; an ordinary one only once it flies.
        if (Quiet)
            AlwaysActive = true;
        BeginForming();
    }

    /// <summary>Starts its life over where it stands: hidden, forming.</summary>
    private void BeginForming()
    {
        _doing = Doing.Forming;
        Hide(true);
        _inHiding = false;
        Play("life", restart: true);
    }

    /// <inheritdoc/>
    /// <remarks>
    /// One of Mother Brain's does not die: as the cartridge's, it hides where it is with its puff and gives up the place
    /// its source holds, and its hurt holds it still as any enemy's does; then it waits <see cref="RespawnUpdates"/>
    /// and forms again at that same place, its health whole. Killed frozen, it stays frozen until the freeze runs out,
    /// which its wait waits on, but hidden it is no longer something Samus can stand on, as the cartridge's hidden
    /// Rinka meets her no more (#4705).
    /// </remarks>
    protected override bool DiesAtOnce(Hit hit)
    {
        if (!Quiet)
            return true;
        LeavePuff();
        Hide(true);
        DropFrozenSolid();
        _inHiding = true;
        (_doing, _respawnIn) = (Doing.Respawning, RespawnUpdates);
        Source!.GiveUpPlace();
        return false;
    }

    /// <inheritdoc/>
    protected override void Touch(Collider part)
    {
        if (!_hidden)
            base.Touch(part);
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        switch (cue)
        {
            case "hide":
                Hide(true);
                _inHiding = true;
                break;
            case "fire":
                Hide(false);
                _inHiding = false;
                (_doing, _aim) = (Doing.Aiming, Values.AimUpdates);
                break;
            default:
                throw new InvalidOperationException($"A Rinka's timeline gives it the cue \"{cue}\", which it does not know.");
        }
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        if (DiesForEnding())
            return;
        switch (_doing)
        {
            case Doing.Forming:
                break;

            case Doing.Aiming:
                if (--_aim > 0)
                    return;
                // As the cartridge aims: between whole pixels, the angle counting up from right, and the speed in
                // 256ths of a pixel split along it with what is finer dropped.
                int aim = CartridgeAngles.AimAngle(
                    Room.Player.Position.X.Whole - Position.X.Whole, Room.Player.Position.Y.Whole - Position.Y.Whole);
                Pixels speed = Pixels.FromNumber(Values.Speed);
                int speedIn256ths = speed.Whole * 256 + speed.Fraction / 256;
                Velocity = new PixelVelocity(
                    FromTwoFiftySixths(CartridgeAngles.SpeedAlong(speedIn256ths, aim + QuarterTurn)),
                    FromTwoFiftySixths(CartridgeAngles.SpeedAlong(speedIn256ths, aim + HalfTurn)));
                _doing = Doing.Flying;

                // Flying, it takes its turns however far from the view it is, as it goes on doing through its returns
                // home until it is made afresh.
                AlwaysActive = true;
                return;

            case Doing.Flying:
                Position += Velocity.OverOneUpdate;
                break;

            case Doing.Respawning:
                if (--_respawnIn > 0)
                    return;
                Health.Restore(Health.Maximum);
                Vector2I spot = Source!.HoldPlaceAgain();
                Position = new PixelPosition(Position.X.WithWhole(spot.X), Position.Y.WithWhole(spot.Y));
                BeginForming();
                return;

            default:
                throw new InvalidOperationException($"A Rinka has nothing to do called {_doing}.");
        }

        if (!IsInFlightWindow())
            LeaveFlight();
    }

    /// <summary>Where it forms: where it was placed in the room.</summary>
    private PixelPosition _home;

    /// <summary>
    /// Out of the window it flies or forms in, it forms again, as the cartridge recycles it: an ordinary one where it
    /// was placed, one of Mother Brain's where its source places it anew by the view then. It goes there by the whole
    /// pixels, keeping the fractions it flew to.
    /// </summary>
    private void LeaveFlight()
    {
        Vector2I spot = Source is { } source ? source.PlaceAnew() : new Vector2I(_home.X.Whole, _home.Y.Whole);
        Position = new PixelPosition(Position.X.WithWhole(spot.X), Position.Y.WithWhole(spot.Y));
        Velocity = PixelVelocity.Zero;
        BeginForming();
    }

    /// <inheritdoc/>
    /// <remarks>One frozen outside the window it flies in thaws at once, to fly on and be gone.</remarks>
    protected override void WhileFrozen()
    {
        if (!IsInFlightWindow())
            EndFreeze();
        DiesForEnding();
    }

    /// <summary>
    /// Whether it is inside the window it flies in: the screen widened by its margin on every side, the far edges
    /// outside, and nothing above or left of the room. The screen is the part of the room play goes by: the cartridge's,
    /// and the display too without TAS SYNC (#4564).
    /// </summary>
    private bool IsInFlightWindow()
    {
        PixelRect screen = Room.Session.PlayView;
        int x = Position.X.Whole, y = Position.Y.Whole;
        return x >= 0 && y >= 0 &&
            x >= screen.Left - Values.ViewMargin && x < screen.Right + Values.ViewMargin &&
            y >= screen.Top - Values.ViewMargin && y < screen.Bottom + Values.ViewMargin;
    }

    private void Hide(bool hidden)
    {
        _hidden = hidden;
        Visual?.SetShown(!hidden);
    }

    /// <summary>A distance given in 256ths of a pixel.</summary>
    private static Pixels FromTwoFiftySixths(int twoFiftySixths) => Pixels.FromParts(twoFiftySixths >> 8, (twoFiftySixths & 0xFF) << 8);
}
