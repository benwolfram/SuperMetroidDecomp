using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Game.Compatibility;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Bull: a floating bag of gas that waits a moment, takes aim at Samus, and drifts toward where she was, gathering
/// speed; once she is well off its line it slows to a stop and starts again. A shot that cannot hurt it knocks it
/// away the way the shot was going. Nothing in the room stops it.
/// </summary>
/// <remarks>Its timelines are "idle" and "shot".</remarks>
public partial class Bull : Enemy
{
    /// <inheritdoc/>
    public override BullValues Values => (BullValues)base.Values;

    /// <inheritdoc/>
    protected override BullValues NewValues() => new();

    /// <summary>How many updates pass between one gain of speed and the next.</summary>
    [Export]
    public int AccelerationInterval { get; set; } = 1;

    /// <summary>How many updates pass between one loss of speed and the next.</summary>
    [Export]
    public int DecelerationInterval { get; set; } = 1;

    /// <summary>The speed at which it stops gathering more, as a number of pixels.</summary>
    [Export]
    public double MaximumSpeed { get; set; } = 2;

    private enum Doing
    {
        Waiting,
        Aiming,
        Gathering,
        Slowing,
    }

    private Doing _doing;
    private Countdown _wait;
    private Countdown _interval;
    private Countdown _guard = Countdown.Over;
    private int _angle;
    private Pixels _speed;
    private Pixels _gain;

    /// <summary>
    /// How much its gain of speed itself changes each time: its acceleration step from when it takes aim, and nothing
    /// once it has stopped. A knock leaves it as it stands, so one knocked while waiting slows by its whole loss each time.
    /// </summary>
    private Pixels _gainStep;

    /// <summary>Whether the hit being taken has frozen it.</summary>
    private bool _frozenByHit;

    /// <summary>
    /// The Bull that takes its place has what is left of its guard against a knock: the cartridge's setup does not
    /// write the guard, so a new Bull whose predecessor's was still running cannot be knocked until it runs out.
    /// </summary>
    protected override void OnReplacedBy(Enemy replacement) => ((Bull)replacement)._guard = _guard;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        Play("idle");
        _wait = Countdown.Of(Values.WaitUpdates);
        _interval = Countdown.Of(AccelerationInterval);
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        _guard = _guard.Stepped();
        Pixels step = Pixels.FromNumber(Values.AccelerationStep);
        switch (_doing)
        {
            case Doing.Waiting:
                _wait = _wait.Stepped();
                if (_wait.IsRunning)
                    return;
                _wait = Countdown.Of(Values.WaitUpdates);
                _doing = Doing.Aiming;
                return;

            case Doing.Aiming:
                _angle = AngleToSamus();
                _doing = Doing.Gathering;
                _gainStep = step;
                return;

            case Doing.Gathering:
                if (_speed < Pixels.FromNumber(MaximumSpeed) && Tick(AccelerationInterval))
                {
                    _gain += _gainStep;
                    _speed += _gain;
                }

                Drift();
                // The cartridge counts the turn the short way round only when Samus's bearing is a half turn or more on
                // from its heading; one behind its heading it counts as it stands, which may be the long way round.
                int turn = AngleToSamus() - _angle;
                int off = turn >= Turns.PerTurn / 2 ? Turns.PerTurn - turn : Math.Abs(turn);
                if (off >= Values.OffTargetTurn)
                {
                    _doing = Doing.Slowing;
                    _gainStep = step;
                }

                return;

            case Doing.Slowing:
                if (_speed.IsZero || _speed.IsNegative || _gain.IsZero || _gain.IsNegative)
                {
                    _doing = Doing.Waiting;
                    _gain = Pixels.Zero;
                    _gainStep = Pixels.Zero;
                    _speed = Pixels.Zero;
                    return;
                }

                Drift();
                if (Tick(DecelerationInterval))
                {
                    _gain -= _gainStep;
                    _speed -= _gain;
                }

                return;

            default:
                throw new InvalidOperationException($"Undefined Bull stage {_doing}.");
        }
    }

    /// <inheritdoc/>
    public override HitResult TakeHit(Hit hit, Collider part)
    {
        // A shot that freezes it knocks it as one that cannot hurt it does, whatever else the shot did.
        _frozenByHit = false;
        HitResult result = base.TakeHit(hit, part);
        if (_frozenByHit && !IsDead)
            Knock(hit);
        _frozenByHit = false;
        return result;
    }

    /// <inheritdoc/>
    protected override void OnStatusBegan(string status)
    {
        if (status == Frozen)
            _frozenByHit = true;
    }

    /// <inheritdoc/>
    protected override void OnAbsorbed(Hit hit, Collider part) => Knock(hit);

    /// <summary>Knocks it away along <paramref name="hit"/>, unless a knock not long before still guards it.</summary>
    private void Knock(Hit hit)
    {
        if (_guard.IsRunning)
            return;
        // A shot knocks it the way the shot was going, as the cartridge takes it: one of the eight ways, straight or
        // diagonal, by which ways across and down the shot was going. Anything with no direction, such as a bomb, knocks
        // it upward.
        PixelOffset way = hit.Direction;
        int across = way.X.IsZero ? 0 : way.X.IsNegative ? -1 : 1, down = way.Y.IsZero ? 0 : way.Y.IsNegative ? -1 : 1;
        _angle = (across, down) switch
        {
            (1, 0) => 0,
            (1, 1) => Turns.PerTurn / 8,
            (0, 1) => Turns.PerTurn / 4,
            (-1, 1) => Turns.PerTurn * 3 / 8,
            (-1, 0) => Turns.PerTurn / 2,
            (-1, -1) => Turns.PerTurn * 5 / 8,
            (1, -1) => Turns.PerTurn * 7 / 8,
            _ => Turns.PerTurn * 3 / 4,
        };
        // The count between changes of speed runs on from where it stood.
        _gain = Pixels.FromNumber(Values.KickAcceleration);
        _speed = Pixels.FromNumber(Values.KickSpeed);
        _doing = Doing.Slowing;
        _guard = Countdown.Of(Values.KickGuardUpdates);
        Play("shot", restart: true);
    }

    /// <summary>Counts down the interval between changes of speed, and says when one is due.</summary>
    private bool Tick(int interval)
    {
        _interval = _interval.Stepped();
        if (_interval.IsRunning)
            return false;
        _interval = Countdown.Of(interval);
        return true;
    }

    /// <summary>
    /// The angle from it to Samus, 0 straight right and a quarter turn straight down: the cartridge's aim between whole
    /// pixels, which counts up from right, taken backward.
    /// </summary>
    private int AngleToSamus() =>
        Turns.Wrap(-CartridgeAngles.AimAngle(Target.X.Whole - Position.X.Whole, Target.Y.Whole - Position.Y.Whole));

    /// <summary>Drifts one update along its line, at half its speed.</summary>
    private void Drift()
    {
        int speedIn256ths = _speed.Whole * 256 + _speed.Fraction / 256;
        Position += new PixelOffset(Step(_angle + Turns.PerTurn / 4, speedIn256ths), Step(_angle, speedIn256ths));
    }

    /// <summary>
    /// Its step along the axis whose angle is given, as the cartridge reckons it: the fine sine read coarsely in 128ths
    /// times the speed in 256ths of a pixel, halved, which is the size in 65536ths of a pixel; then reversed up or left
    /// in the turn's second half.
    /// </summary>
    private static Pixels Step(int axisAngle, int speedIn256ths)
    {
        int size = CartridgeAngles.CoarseSizeOfFineSine(axisAngle) * 2 * speedIn256ths / 2;
        Pixels forward = Pixels.FromParts(size / Pixels.FractionsPerPixel, size % Pixels.FractionsPerPixel);
        return Turns.Wrap(axisAngle) >= Turns.PerTurn / 2 ? Reversed(-forward) : forward;
    }

    /// <summary>
    /// A step up or left as the cartridge reverses it: one whose size is whole pixels with no fraction goes one 65536th
    /// of a pixel further.
    /// </summary>
    private static Pixels Reversed(Pixels step) => step.IsNegative && step.Fraction == 0 ? step - Pixels.FromParts(0, 1) : step;
}
