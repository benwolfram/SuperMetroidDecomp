using Engine.Actors;
using Engine.Actors.Movement;
using Engine.Content;
using Engine.Shared;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A hopper: it crouches on a floor or hangs from a ceiling, then hops toward Samus, a small hop or a big one by
/// chance, and settles before the next. The Sidehoppers and the Dessgeegas, large and small, are all this scene with
/// their own data files.
/// </summary>
/// <remarks>
/// Its timelines are "landed", whose cue "ready" lets the next hop begin, and "jumping"; one placed on a ceiling uses
/// "landed_ceiling" and "jumping_ceiling".
/// </remarks>
public partial class Hopper : Enemy
{
    /// <inheritdoc/>
    public override HopperValues Values => (HopperValues)base.Values;

    /// <inheritdoc/>
    protected override HopperValues NewValues() => new();

    /// <summary>Whether it hangs from a ceiling and hops downward.</summary>
    [Export]
    public bool OnCeiling { get; set; }

    private enum Doing
    {
        ChoosingHop,
        Preparing,
        ChoosingDirection,
        Starting,
        Hopping,
        Landed,
        Waiting,
    }

    private readonly Hop _hop = new() { WaitUpdates = 0 };
    private Doing _doing;
    private bool _big;
    private bool _ready;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        // Each hopper placed starts the random sequence again from the same number and draws one it does not use, as
        // the original's does.
        Random.Restart(37);
        Random.Next();
        _hop.Curve = SpeedCurve.Read(Room.Content, Values.SpeedCurveFile);
        _hop.AcrossSpeed = Pixels.FromWhole(Values.AcrossSpeed);
        _hop.FastestPlace = Values.FastestMark * SpeedCurve.PartsPerMark;
        _hop.FromCeiling = OnCeiling;
        Play(OnCeiling ? "landed_ceiling" : "landed");
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        if (cue == "ready")
            _ready = true;
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        // Each step of settling on a hop takes an update of its own.
        switch (_doing)
        {
            case Doing.ChoosingHop:
                _big = Random.Draw().Part(0, 1) == 1;
                _doing = Doing.Preparing;
                return;
            case Doing.Preparing:
                _hop.CurveStep = _big ? Values.BigHopStep : Values.SmallHopStep;
                _doing = Doing.ChoosingDirection;
                return;
            case Doing.ChoosingDirection:
                Facing = TowardPlayer;
                _doing = Doing.Starting;
                return;
            case Doing.Starting:
                Play(OnCeiling ? "jumping_ceiling" : "jumping", restart: true);
                _hop.Launch(this, Pixels.FromWhole(_big ? Values.BigHopHeight : Values.SmallHopHeight));
                _doing = Doing.Hopping;
                return;
            case Doing.Hopping:
                if (_hop.Step(this).Finished)
                    _doing = Doing.Landed;
                return;
            case Doing.Landed:
                _ready = false;
                Play(OnCeiling ? "landed_ceiling" : "landed", restart: true);
                _doing = Doing.Waiting;
                return;
            case Doing.Waiting:
                if (!_ready)
                    return;
                _ready = false;
                _doing = Doing.ChoosingHop;
                return;
            default:
                throw new InvalidOperationException($"Undefined hopper stage {_doing}.");
        }
    }
}
