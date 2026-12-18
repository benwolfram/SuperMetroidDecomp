using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Godot;

namespace Game.Enemies;

/// <summary>
/// One of the turrets in the ceiling of Mother Brain's room. While it is in view it turns, a step at a time, to and
/// fro between the two ways it is allowed to point, and every so often fires the way it points. Nothing harms it;
/// when Mother Brain's tank breaks she has them all put out.
/// </summary>
/// <remarks>
/// The ways it can point are numbered round from left: 0 left, 1 down and left, 2 down, 3 down and right, 4 right,
/// 5 up and right, 6 up, 7 up and left. It plays "pointing_0" to "pointing_7". Its shots are "bullet_0" to
/// "bullet_7", each with the speed and look of a bullet going that way; its data gives "muzzles", where a bullet
/// leaves it for each way, in the same order.
/// </remarks>
public partial class MotherBrainTurret : Enemy
{
    /// <inheritdoc/>
    public override MotherBrainTurretValues Values => (MotherBrainTurretValues)base.Values;

    /// <inheritdoc/>
    protected override MotherBrainTurretValues NewValues() => new();

    /// <summary>The way it points to begin with.</summary>
    [Export]
    public int StartsPointing { get; set; } = 2;

    /// <summary>The first and last of the ways it may point; it turns between them through the ways from the first round to the last.</summary>
    [Export]
    public Vector2I Sweep { get; set; } = new(1, 3);

    private readonly List<PixelOffset> _muzzles = [];
    private int _pointing;
    private int _turning = 1;
    private int _turnWait;
    private int _fireWait;

    /// <summary>
    /// What holds its place among the room's places for what enemies launch: on the cartridge a turret is one of the
    /// enemies' shots, and one the room has no place for is not there.
    /// </summary>
    private Effect? _place;

    /// <inheritdoc/>
    public override bool IsHitBy(HitSide side) => false;

    /// <summary>
    /// Puts it out: it does nothing more, and goes on its place's next turn among what the enemies launch, after the
    /// enemies have had theirs, as the cartridge's turret, one of the enemies' shots, goes on its own turn once Mother
    /// Brain has asked. What else goes on the same update, her Rinkas, finds its place still held.
    /// </summary>
    public void PutOut() => _puttingOut = true;

    /// <summary>Whether it has been put out (<see cref="PutOut"/>), to go on its place's next turn.</summary>
    private bool _puttingOut;

    /// <summary>Its place's turn: put out, it goes then, with smoke if it is in view and silently if not.</summary>
    private void OnPlaceTurn()
    {
        if (!_puttingOut || IsDead)
            return;
        GoOut(withSmoke: IsWatched());
    }

    /// <summary>
    /// Goes, giving its place back first; with smoke, one of the enemies' shots as well, which then takes the highest
    /// place free. Silently, as one out of view goes, and as play begun long after it went finds it gone.
    /// </summary>
    internal void GoOut(bool withSmoke)
    {
        if (_place is { } place)
            Room.Remove(place);
        _place = null;
        if (withSmoke && Values.SmokeEffect.Length > 0)
            Room.Spawn(Effect.Of(FrameTimeline.Read(Room.Content, Values.SmokeEffect), Position, holdsPlace: true, staysWithin: Compatibility.EnemyView.Extent));
        Vanish();
    }

    /// <inheritdoc/>
    protected override void ReadValues(ContentLibrary content)
    {
        base.ReadValues(content);
        _muzzles.Clear();
        _muzzles.AddRange(Values.Muzzles.Select(muzzle => PixelOffset.FromWhole(muzzle.X, muzzle.Y)));
        if (_muzzles.Count != 8)
            throw new InvalidDataException("A turret of Mother Brain's must be given a muzzle for each of the eight ways it can point.");
    }

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        // It takes its place as it is set up; with none free it is not there at all, and draws nothing.
        Effect place = Effect.HoldingPlace(Position, OnPlaceTurn);
        if (!Room.Spawn(place))
        {
            Vanish();
            return;
        }

        _place = place;
        AlwaysActive = true;
        _pointing = StartsPointing;
        _turnWait = Math.Max(Random.Draw().Part(0, 8), Values.LeastTurnWait);
        _fireWait = Math.Max(Random.Draw().Part(0, 8), Values.LeastFireWait);
        Play($"pointing_{_pointing}", restart: true);
    }

    /// <inheritdoc/>
    protected override void Touch(Collider part)
    {
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        if (_puttingOut || !IsWatched())
            return;
        if (--_turnWait <= 0)
        {
            _turnWait = Math.Max(Random.Draw().Part(0, 8), Values.LeastTurnWait);
            // It turns on round; at the end of its sweep it turns back.
            int next = (_pointing + _turning + 8) % 8;
            if (!IsAllowed(next))
            {
                _turning = -_turning;
                next = (_pointing + _turning + 8) % 8;
            }

            _pointing = next;
            Play($"pointing_{_pointing}", restart: true);
        }

        if (--_fireWait > 0)
            return;
        _fireWait = Math.Max(Random.Draw().Part(0, 8), Values.LeastFireWait);
        string shot = $"bullet_{_pointing}";
        Pixels speed = Shot(shot).Speed;
        (int across, int down) = _pointing switch
        {
            0 => (-1, 0),
            1 => (-1, 1),
            2 => (0, 1),
            3 => (1, 1),
            4 => (1, 0),
            5 => (1, -1),
            6 => (0, -1),
            _ => (-1, -1),
        };
        Fire(shot, Position + _muzzles[_pointing], new PixelVelocity(Scaled(speed, across), Scaled(speed, down)));
    }

    /// <summary>
    /// Whether the point a little right of and below it is in view: only then does it turn, fire, or smoke as it is put
    /// out. The cartridge's window, the display's too without TAS SYNC (<see cref="Compatibility.EnemyView.AboutPlay"/>).
    /// </summary>
    private bool IsWatched()
    {
        PixelRect view = Room.Session.Camera.View;
        PixelRect window = Compatibility.EnemyView.AboutPlay(Room, new PixelRect(view.Left - Values.ViewAcross, view.Top - Values.ViewDown, Values.ViewWidth, Values.ViewHeight));
        int x = Position.X.Whole, y = Position.Y.Whole;
        return x >= window.Left && x < window.Right && y >= window.Top && y < window.Bottom;
    }

    /// <summary>Whether a way lies within its sweep, going round from the first way to the last.</summary>
    private bool IsAllowed(int way)
    {
        int length = (Sweep.Y - Sweep.X + 8) % 8;
        return (way - Sweep.X + 8) % 8 <= length;
    }

    private static Pixels Scaled(Pixels speed, int way) => way == 0 ? Pixels.Zero : way > 0 ? speed : -speed;
}
