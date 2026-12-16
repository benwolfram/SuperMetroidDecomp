using Engine.Actors;
using Engine.Actors.Movement;
using Engine.Content;
using Engine.Shared;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Polyp: a vent in the floor of a lava cave that lobs glowing rocks up into the air while Samus is near, each a
/// random height and drift, with a random wait between. The vent is the room's own; nothing of the Polyp is drawn, as
/// the cartridge places it hidden (#3709).
/// </summary>
/// <remarks>
/// Its shot is "rock". Its data lists the sixteen speeds across a rock may leave with
/// under "rock_drifts", and the eight waits between rocks under "cooldowns".
/// </remarks>
public partial class Polyp : Enemy
{
    /// <inheritdoc/>
    public override PolypValues Values => (PolypValues)base.Values;

    /// <inheritdoc/>
    protected override PolypValues NewValues() => new();

    private enum Doing
    {
        WaitingForSamus,
        AboutToLob,
        Cooling,
    }

    private readonly List<Pixels> _drifts = [];
    private readonly List<int> _cooldowns = [];
    private Countdown _cooldown;
    private Doing _doing;

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _drifts.Clear();
        _drifts.AddRange(Values.RockDrifts);
        _cooldowns.Clear();
        _cooldowns.AddRange(Values.Cooldowns);
        if (_drifts.Count != 16 || _cooldowns.Count != 8)
            throw new InvalidDataException("A Polyp must be given sixteen rock drifts and eight cooldowns.");
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        Random.Restart(17);
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        switch (_doing)
        {
            case Doing.WaitingForSamus:
                // Samus near sets it to lob on its next update, wherever she is then.
                if (Math.Abs(Target.X.Whole - Position.X.Whole) < Values.Reach && Math.Abs(Target.Y.Whole - Position.Y.Whole) < Values.Reach)
                    _doing = Doing.AboutToLob;
                return;

            case Doing.AboutToLob:
                // Three fresh numbers: the drift, the height, and the wait before the next rock.
                Pixels drift = _drifts[Random.Draw().Part(1, 4)];
                int launchMark = Values.FirstLaunchMark + Random.Draw().Part(1, 4);
                var rock = (PolypRock)Fire("rock", Position, new PixelVelocity(drift, Pixels.Zero));
                rock.StartAt(launchMark);
                _cooldown = Countdown.Of(_cooldowns[Random.Draw().Part(1, 3)]);
                _doing = Doing.Cooling;
                return;

            case Doing.Cooling:
                if (_cooldown.IsOver)
                    return;
                _cooldown = _cooldown.Stepped();
                if (_cooldown.IsOver)
                    _doing = Doing.WaitingForSamus;
                return;

            default:
                throw new InvalidOperationException($"Undefined Polyp stage {_doing}.");
        }
    }
}
