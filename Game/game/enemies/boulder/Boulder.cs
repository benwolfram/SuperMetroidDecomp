using Engine.Actors;
using Engine.Actors.Movement;
using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Boulder: it hangs out of sight until Samus passes below and ahead of it, then drops, bounces a few times, each
/// lower than the last, and rolls on, gathering speed, until it breaks against a wall. Some break on their first
/// landing, and some roll from the start.
/// </summary>
/// <remarks>Its timelines are "left" and "right". Its speeds, down and across, come from the speed curve its data names.</remarks>
public partial class Boulder : Enemy
{
    /// <inheritdoc/>
    public override BoulderValues Values => (BoulderValues)base.Values;

    /// <inheritdoc/>
    protected override BoulderValues NewValues() => new();

    /// <summary>How far below it Samus may be, in pixels, and still set it off.</summary>
    [Export]
    public int TriggerHeight { get; set; } = 256;

    /// <summary>How far ahead of it across Samus may be, in pixels, and still set it off.</summary>
    [Export]
    public int TriggerReach { get; set; } = 64;

    /// <summary>How far above where it is placed it hangs, in pixels, before it drops. None, and it rolls from the start.</summary>
    [Export]
    public int DropHeight { get; set; }

    /// <summary>The way it rolls.</summary>
    [Export]
    public Facing Rolls { get; set; } = Facing.Left;

    /// <summary>Whether it breaks the first time it lands rather than bouncing on.</summary>
    [Export]
    public bool BreaksOnLanding { get; set; }

    private enum Doing
    {
        Waiting,
        FirstDrop,
        Rebounding,
        Falling,
        Rolling,
    }

    private readonly List<int> _reboundMarks = [];
    private SpeedCurve? _curve;
    private Doing _doing;
    private int _restsAt;
    private Pixels _lastY;
    private int _bouncePlace;
    private int _travelPlace;
    private int _landings;
    private int _reach;

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        // The mark each later rebound starts at, one for each landing; after the last it rolls.
        _reboundMarks.Clear();
        _reboundMarks.AddRange(Values.ReboundMarks);
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _curve = SpeedCurve.Read(Room.Content, Values.SpeedCurveFile);
        _restsAt = Position.Y.Whole;
        _lastY = Position.Y;
        // One that rolls from the start still begins a pixel above where it is placed.
        Position -= PixelOffset.FromWhole(0, DropHeight > 0 ? DropHeight : 1);
        _reach = Values.GroundReach;
        Play(Rolls == Facing.Right ? "right" : "left");
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        SpeedCurve curve = _curve ?? throw new InvalidOperationException($"The Boulder \"{Name}\" is not in a room.");
        int fastestBouncing = Values.FastestBouncingMark * SpeedCurve.PartsPerMark;
        switch (_doing)
        {
            case Doing.Waiting:
                int below = Target.Y.Whole - Position.Y.Whole;
                if (below < 0 || below >= TriggerHeight)
                    return;
                int across = Target.X.Whole - Position.X.Whole;
                bool ahead = Rolls == Facing.Left ? across < 0 && -across <= TriggerReach : across >= 0 && across < TriggerReach;
                if (ahead)
                    _doing = DropHeight > 0 ? Doing.FirstDrop : Doing.Rolling;
                return;

            case Doing.FirstDrop:
                // Its first drop passes through everything, down to where it was placed.
                Position += new PixelOffset(Pixels.Zero, curve.SpeedAt(_bouncePlace));
                if (Position.Y.Whole < _restsAt)
                {
                    _bouncePlace = Math.Min(_bouncePlace + SpeedCurve.PartsPerMark, fastestBouncing);
                    return;
                }

                Position = new PixelPosition(Position.X, Position.Y.WithWhole(_restsAt));
                _doing = Doing.Rebounding;
                _bouncePlace = Values.FirstReboundMark * SpeedCurve.PartsPerMark;
                return;

            case Doing.Rebounding:
                Position -= new PixelOffset(Pixels.Zero, curve.SpeedAt(_bouncePlace));
                if (_bouncePlace < SpeedCurve.PartsPerMark)
                {
                    _bouncePlace = 0;
                    _doing = Doing.Falling;
                    return;
                }

                _bouncePlace -= SpeedCurve.PartsPerMark;
                Position += new PixelOffset(Rolls.Toward(curve.SpeedAt(_travelPlace)), Pixels.Zero);
                _travelPlace = Math.Min(_travelPlace + Values.BouncingTravelStep, fastestBouncing);
                return;

            case Doing.Falling:
                if (Room.Mover.MoveDown(MovingBody(), curve.SpeedAt(_bouncePlace), Moves).Blocked)
                {
                    Sound(Values.ImpactSound);
                    if (BreaksOnLanding)
                    {
                        Break();
                        return;
                    }

                    if (_landings >= _reboundMarks.Count)
                        throw new InvalidOperationException($"The Boulder \"{Name}\" has landed more often than its data lists rebounds for.");
                    _doing = Doing.Rebounding;
                    _bouncePlace = _reboundMarks[_landings] * SpeedCurve.PartsPerMark;
                    if (++_landings == _reboundMarks.Count)
                    {
                        _lastY = Position.Y;
                        _doing = Doing.Rolling;
                    }

                    return;
                }

                _bouncePlace += SpeedCurve.PartsPerMark;
                Position += new PixelOffset(Rolls.Toward(curve.SpeedAt(_travelPlace)), Pixels.Zero);
                _travelPlace = Math.Min(_travelPlace + Values.BouncingTravelStep, fastestBouncing);
                return;

            case Doing.Rolling:
                // It presses down to stay on the ground, reaching a little further until the ground runs level.
                Room.Mover.MoveDown(MovingBody(), curve.SpeedAt(_travelPlace) + Pixels.FromWhole(_reach), Moves);
                Position -= PixelOffset.FromWhole(0, _reach);
                if (Room.Mover.MoveAcross(MovingBody(), Rolls.Toward(curve.SpeedAt(_travelPlace)), MovesAcross).Blocked)
                {
                    Sound(Values.ImpactSound);
                    Break();
                    return;
                }

                _travelPlace = Math.Min(_travelPlace + Values.RollingTravelStep, Values.FastestRollingMark * SpeedCurve.PartsPerMark);
                if (Position.Y == _lastY)
                    _reach = 0;
                _lastY = Position.Y;
                return;

            default:
                throw new InvalidOperationException($"Undefined Boulder stage {_doing}.");
        }
    }

    /// <summary>
    /// How its moves are tried, as the cartridge moves an enemy: only where each would end, and sloped ground that holds
    /// things up by their middle met under its middle alone.
    /// </summary>
    private static readonly MoveOptions Moves =
        MoveOptions.AmongBlocks with { Tries = WayTried.WhereItEnds, Slopes = SlopeTreatment.ClimbUnderMiddle, RestsAgainstSlopes = true };

    /// <summary>How a move across is tried: as its other moves, and such sloped ground is no part of it.</summary>
    private static readonly MoveOptions MovesAcross = Moves with { Slopes = SlopeTreatment.IgnoreMiddleHeld };

    /// <summary>The collider it moves by.</summary>
    private Collider MovingBody() => Body ?? throw new InvalidOperationException($"The Boulder \"{Name}\" has no body collider.");

    /// <summary>
    /// Breaks the boulder up: it is gone, leaving its dust, one of the enemies' shots on the cartridge, which holds one
    /// of the room's places while it plays and is not made with none free.
    /// </summary>
    private void Break()
    {
        if (Values.BreakEffect.Length > 0)
            Room.Spawn(Effect.Of(FrameTimeline.Read(Room.Content, Values.BreakEffect), Position, holdsPlace: true, staysWithin: Compatibility.EnemyView.Extent));
        Sound(Values.BreakSound);
        Vanish();
    }
}
