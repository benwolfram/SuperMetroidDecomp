using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Godot;

namespace Game.Enemies;

/// <summary>
/// One of Phantoon's flames. Phantoon tells each what to do: ring it at the start of the fight and close in; fall
/// from its mouth, bounce and burn out; spiral or fan out from it; or hang in a row and rain down. Its settings say
/// whether shots put it out and what it may leave.
/// </summary>
/// <remarks>
/// Its data names the timelines it changes to: "falling_timeline", "landing_timeline", "burning_timeline",
/// "resting_timeline" and "rain_impact_timeline". Its settings let it through terrain, which it meets itself.
/// </remarks>
public partial class PhantoonFlame : Projectile
{
    private PhantoonFlameValues? _values;

    /// <summary>The values its data file gives it.</summary>
    public PhantoonFlameValues Values => _values ?? throw new InvalidOperationException($"{Name} has not read its data file.");

    /// <inheritdoc/>
    [Export(PropertyHint.File)]
    public string DataFile { get; set; } = "";

    private enum Doing
    {
        Nothing,
        RingWaiting,
        RingClosing,
        Falling,
        Landed,
        Bouncing,
        Raging,
        Spiralling,
        Hanging,
        Raining,
        Still,
    }

    private Doing _doing;
    private Phantoon? _phantoon;
    private int _angle;
    private int _turn;
    private int _radius;
    private int _wait;
    private int _bounces;

    /// <summary>Sets it in the ring about Phantoon at the start of the fight, at an angle round it.</summary>
    public void OrbitAtStart(Phantoon phantoon, int angle)
    {
        (_phantoon, _angle, _radius, _doing) = (phantoon, angle, Values.RingRadius, Doing.RingWaiting);
        PlaceOnRing();
    }

    /// <summary>Sets it spiralling out from Phantoon, starting at an angle round it.</summary>
    public void Spiral(Phantoon phantoon, int angle) => (_phantoon, _angle, _turn, _radius, _doing) = (phantoon, angle, 2, 0, Doing.Spiralling);

    /// <summary>Sets it flying out from Phantoon in its rage, starting at an angle and turning as it goes.</summary>
    public void Rage(Phantoon phantoon, int angle, int turn) => (_phantoon, _angle, _turn, _radius, _doing) = (phantoon, angle, turn, 0, Doing.Raging);

    /// <summary>Lets it fall from Phantoon's mouth; it cannot hurt until it has landed.</summary>
    public void Fall()
    {
        _doing = Doing.Falling;
        PlayTimeline(Values.FallingTimeline);
    }

    /// <summary>Hangs it in the air for some updates, and then lets it fall.</summary>
    public void Rain(int hangUpdates) => (_wait, _doing) = (hangUpdates, Doing.Hanging);

    /// <inheritdoc/>
    public override bool IsHitBy(HitSide side) => _doing != Doing.Falling && base.IsHitBy(side);

    /// <inheritdoc/>
    protected override bool DeliversHitNow => _doing != Doing.Falling && base.DeliversHitNow;

    /// <summary>
    /// Falling, bouncing and raining it moves itself against the room, as the cartridge's flame is moved and tried
    /// against the blocks in one: stopped, it rests on what stopped it.
    /// </summary>
    protected override bool MovesItself => _doing is Doing.Falling or Doing.Bouncing or Doing.Raining;

    /// <summary>
    /// Shot down, it does nothing more of its own: it dies down where it was shot, whatever it was doing, as the
    /// cartridge takes a flame's routine away with the shot that puts it out.
    /// </summary>
    public override HitResult TakeHit(Hit hit, Collider part)
    {
        HitResult result = base.TakeHit(hit, part);
        if (result == HitResult.Destroyed)
            _doing = Doing.Nothing;
        return result;
    }

    /// <inheritdoc/>
    protected override void OnLaunched(Room room) => LoadValues(room.Content);

    /// <inheritdoc/>
    protected override void OnCue(Room room, string cue)
    {
        if (cue == "end")
            Leave(room);
    }

    /// <inheritdoc/>
    protected override void BeforeTravel(Room room)
    {
        Pixels gravity = Pixels.FromNumber(Values.Gravity);
        switch (_doing)
        {
            case Doing.RingWaiting:
                if (_phantoon is { StartingFlamesClose: true })
                {
                    _doing = Doing.RingClosing;
                    _wait = Values.RingHoldUpdates;
                }

                break;

            case Doing.RingClosing:
                // Once its hold is over the ring draws in a pixel every other update, and at nothing the flame is gone.
                if (_wait > 0)
                    _wait--;
                if (_wait == 0 && room.Session.Clock.Updates % 2 == 1 && --_radius <= 0)
                {
                    Leave(room);
                    return;
                }

                _angle++;
                PlaceOnRing();
                break;

            case Doing.Spiralling or Doing.Raging:
                _radius += _doing == Doing.Raging ? 4 : 2;
                _angle += _turn;
                PlaceOnRing();
                if (Position.X.Whole is < 0 or >= 256 || Position.Y.Whole is < 0 or >= 256)
                    Leave(room);
                break;

            case Doing.Falling:
                Velocity = Velocity.WithY(Velocity.Y + gravity);
                if (!MoveAgainstTerrain(room, Velocity.Y, across: false))
                    break;
                _doing = Doing.Landed;
                _wait = Values.LandingPause;
                Velocity = PixelVelocity.Zero;
                Position += PixelOffset.FromWhole(0, Values.LandingDrop);
                PlayTimeline(Values.LandingTimeline);
                break;

            case Doing.Landed:
                if (--_wait > 0)
                    break;
                _doing = Doing.Bouncing;
                PlayTimeline(Values.BurningTimeline);
                Position -= PixelOffset.FromWhole(0, Values.LandingDrop);
                Pixels drift = Pixels.FromNumber(Values.DriftSpeed);
                Velocity = new PixelVelocity(room.Session.Clock.Updates % 2 == 1 ? -drift : drift, Pixels.FromWhole(-Values.LeapSpeed));
                break;

            case Doing.Bouncing:
                Velocity = Velocity.WithY(Velocity.Y + gravity);
                if (MoveAgainstTerrain(room, Velocity.Y, across: false))
                {
                    // Whatever stops it up or down is a bounce, and it goes no way across on that update. Each
                    // bounce is lower than the last, and after the third it burns out where it lies.
                    if (++_bounces < 3)
                        Velocity = Velocity.WithY(Pixels.FromWhole(-(Values.LeapSpeed - _bounces)));
                    else
                        Rest();
                }
                else if (MoveAgainstTerrain(room, Velocity.X, across: true))
                {
                    Rest();
                }

                break;

            case Doing.Hanging:
                if (--_wait > 0)
                    break;

                // Its hang over, it is heard and takes the first step of its fall on this same update.
                _doing = Doing.Raining;
                room.Session.Sounds.Request(Values.RainSound, channel: "enemies", from: this);
                goto case Doing.Raining;

            case Doing.Raining:
                Velocity = Velocity.WithY(Velocity.Y + gravity);
                if (!MoveAgainstTerrain(room, Velocity.Y, across: false))
                    break;
                _doing = Doing.Still;
                Velocity = PixelVelocity.Zero;
                Position += PixelOffset.FromWhole(0, Values.LandingDrop);
                PlayTimeline(Values.RainImpactTimeline);
                room.Session.Sounds.Request(Values.RainSound, channel: "enemies", from: this);
                break;
        }
    }

    /// <summary>Leaves it burning out where it lies.</summary>
    private void Rest()
    {
        _doing = Doing.Still;
        Velocity = PixelVelocity.Zero;
        PlayTimeline(Values.RestingTimeline);
    }

    /// <summary>
    /// Puts it on its circle about Phantoon: straight up at nothing, turning clockwise. As on the cartridge, each way is
    /// the radius counted within 256 times the sine in 256ths, cut off toward nothing.
    /// </summary>
    private void PlaceOnRing()
    {
        if (_phantoon is not { } phantoon || !IsInstanceValid(phantoon))
            return;
        Position = phantoon.FlameCentre + PixelOffset.FromWhole(ReachAlong(_angle), ReachAlong(_angle + 3 * Turns.PerTurn / 4));
    }

    /// <summary>How far along an angle's sine its radius reaches, in whole pixels.</summary>
    private int ReachAlong(int angle) => CartridgeAngles.SignedSine(angle) * (_radius % 256) / 256;

    /// <summary>Reads its values from its data file.</summary>
    private void LoadValues(ContentLibrary content)
    {
        var values = new PhantoonFlameValues();
        content.ReadData(DataFile, values.Deserialize);
        _values = values;
    }
}
