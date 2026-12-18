using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A shutter: a solid slab that slides up or down a set way and stops, and Samus can ride. What sets it off is a
/// setting: time passing, Samus coming near, nothing at all, or being struck, once or every time. It may rest at
/// each end and go back. The shootable shutter, the Kamer and the shutter that can be destroyed are all this, with
/// their own settings and data; the one that can be destroyed has health like any enemy. A power bomb's blast
/// strikes any of them and harms none.
/// </summary>
/// <remarks>Its timeline is "idle".</remarks>
public partial class Shutter : Enemy
{
    /// <inheritdoc/>
    public override ShutterValues Values => (ShutterValues)base.Values;

    /// <inheritdoc/>
    protected override ShutterValues NewValues() => new();

    /// <summary>What sets a shutter moving.</summary>
    public enum Triggers
    {
        /// <summary>A set time passing.</summary>
        Timer,

        /// <summary>Samus coming within a set distance across.</summary>
        SamusNear,

        /// <summary>Nothing: it moves at once.</summary>
        AtOnce,

        /// <summary>Being struck, the first time only.</summary>
        StruckOnce,

        /// <summary>Being struck, every time; each time it goes the other way.</summary>
        StruckEachTime,
    }

    /// <summary>What sets it moving.</summary>
    [Export]
    public Triggers Trigger { get; set; }

    /// <summary>For one on a timer, how many updates pass; for one that waits for Samus, how near she must come, in pixels across.</summary>
    [Export]
    public int TriggerAmount { get; set; }

    /// <summary>Whether it first moves up, not down.</summary>
    [Export]
    public bool MovesUpFirst { get; set; }

    /// <summary>How fast it moves, in pixels an update.</summary>
    [Export]
    public double Speed { get; set; } = 1;

    /// <summary>How far it travels, in pixels.</summary>
    [Export]
    public int Travel { get; set; } = 32;

    /// <summary>How many updates it rests after moving up before going back; negative to stay.</summary>
    [Export]
    public int RestAfterUp { get; set; } = -1;

    /// <summary>How many updates it rests after moving down before going back; negative to stay.</summary>
    [Export]
    public int RestAfterDown { get; set; } = -1;

    private enum Doing
    {
        WaitForTimer,
        WaitForSamus,
        Activate,
        Still,
        MovingUp,
        MovingDown,
        StoppedAfterUp,
        StoppedAfterDown,
    }

    /// <summary>How many updates a timer's count goes round in.</summary>
    private const int TimerTurn = 0x10000;

    private Doing _doing;
    private int _timer;
    private int _rest;
    private int _top;
    private int _bottom;
    private bool _struckOnce;
    private bool _nextStrikeUp;

    /// <inheritdoc/>
    public override HitResult TakeHit(Hit hit, Collider part)
    {
        // A power bomb's blast only strikes a shutter, the one that can be destroyed too: the cartridge's shutters
        // answer the blast with their own reaction (`$A2:F0B6`) in place of the harm other enemies take of it. It
        // strikes on every update it reaches them, and, as everything it reaches, they act from then on wherever
        // the view is.
        if (hit.Carries(new HitKind(HitKinds.PowerBomb)))
        {
            AlwaysActive = true;
            React();
            return HitResult.Ignored;
        }

        // One with health is hurt like any enemy; either way a strike may set it off.
        HitResult result = base.TakeHit(hit, part);
        if (!IsDead)
            React();
        return result;
    }

    /// <summary>
    /// Its touch does Samus no harm, as the cartridge's does none: to touch it is to strike it, and may set it off.
    /// </summary>
    protected override void Touch(Collider part) => React();

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        Play("idle");
        int home = Position.Y.Whole;
        (_top, _bottom) = MovesUpFirst ? (home - Travel, home) : (home, home + Travel);
        (_struckOnce, _nextStrikeUp, _timer) = (false, MovesUpFirst, TriggerAmount);
        _doing = Trigger switch
        {
            Triggers.Timer => Doing.WaitForTimer,
            Triggers.SamusNear => Doing.WaitForSamus,
            Triggers.AtOnce => Doing.Activate,
            Triggers.StruckOnce or Triggers.StruckEachTime => Doing.Still,
            _ => throw new InvalidOperationException($"A shutter has no trigger {Trigger}."),
        };
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        switch (_doing)
        {
            case Doing.WaitForTimer:
                // The count is taken down before it is looked at and goes round below nought, as the cartridge's
                // does (`$A2:EF15`): a wait of nought is the longest there is, not none.
                _timer = (_timer - 1 + TimerTurn) % TimerTurn;
                if (_timer != 0)
                    break;
                _timer = TriggerAmount;
                SetOff();
                break;

            case Doing.WaitForSamus:
                if (Math.Abs(Room.Player.Position.X.Whole - Position.X.Whole) < TriggerAmount)
                    SetOff();
                break;

            case Doing.Activate:
                SetOff();
                break;

            case Doing.Still:
                break;

            case Doing.MovingUp:
                Move(up: true);
                break;

            case Doing.MovingDown:
                Move(up: false);
                break;

            case Doing.StoppedAfterUp:
            case Doing.StoppedAfterDown:
                if (_rest > 0 && --_rest > 0)
                    break;
                bool wasUp = _doing == Doing.StoppedAfterUp;
                // One that waits for Samus waits again before each move in its first direction.
                _doing = Trigger == Triggers.SamusNear && MovesUpFirst != wasUp
                    ? Doing.WaitForSamus
                    : wasUp ? Doing.MovingDown : Doing.MovingUp;
                SoundIfInView();
                break;

            default:
                throw new InvalidOperationException($"A shutter has no step {_doing}.");
        }

        // One not moving is struck by her body while that is an attack and rests against it, as the screw attack's does.
        if (_doing is not (Doing.MovingUp or Doing.MovingDown) && PlayerRestsAgainstIt() && Room.Player.BodyPowers.Any(power => power.IsActive))
            React();
    }

    private void SetOff()
    {
        _doing = MovesUpFirst ? Doing.MovingUp : Doing.MovingDown;
        SoundIfInView();
    }

    /// <summary>
    /// Slides it one update's way and stops it at the end of its travel. Whoever stood on it before it moved goes
    /// with it by the whole pixels it moved; it pushes no one out of its way.
    /// </summary>
    private void Move(bool up)
    {
        int before = Position.Y.Whole;
        bool ridden = IsRiddenByPlayer(Riding.FeetAbove);
        Position += new PixelOffset(Pixels.Zero, Pixels.FromNumber(up ? -Speed : Speed));
        if (ridden)
            ShiftPlayer(PixelOffset.FromWhole(0, Position.Y.Whole - before));
        bool arrived = up ? Position.Y.Whole <= _top : Position.Y.Whole >= _bottom;
        if (!arrived)
            return;
        int rest = up ? RestAfterUp : RestAfterDown;
        if (rest < 0)
        {
            _doing = Doing.Still;
            return;
        }

        _rest = rest + 1;
        _doing = up ? Doing.StoppedAfterUp : Doing.StoppedAfterDown;
    }

    /// <summary>What being struck does to it.</summary>
    private void React()
    {
        if (Trigger is not (Triggers.StruckOnce or Triggers.StruckEachTime))
        {
            SoundIfInView();
            return;
        }

        if (Trigger == Triggers.StruckOnce)
        {
            if (_struckOnce)
                return;
            _struckOnce = true;
        }

        if (_doing is Doing.MovingUp or Doing.MovingDown)
            return;
        _doing = _nextStrikeUp ? Doing.MovingUp : Doing.MovingDown;
        _nextStrikeUp = !_nextStrikeUp;
        SoundIfInView();
    }

    /// <summary>Sounds its start only while its middle is in the enemies' view.</summary>
    private void SoundIfInView()
    {
        if (EnemyView.Contains(Room, Position.X.Whole, Position.Y.Whole))
            Sound(Values.ActivationSound);
    }
}
