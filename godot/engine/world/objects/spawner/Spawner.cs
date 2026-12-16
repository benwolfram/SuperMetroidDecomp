using Engine.Actors;
using Engine.Shared;
using Godot;

namespace Engine.World.Objects;

/// <summary>
/// Something that produces enemies at its place by a rule: one every so often, up to so many alive at once, while its
/// condition holds. Its first is there as the room is set up, among the room's enemies from its first update, as
/// enemies placed in the room are.
/// </summary>
public partial class Spawner : RoomObject
{
    /// <summary>The definition of the enemy it produces, a data file of the assets.</summary>
    [Export]
    public string Spawns { get; set; } = "";

    /// <summary>How many updates pass between one enemy and the next.</summary>
    [Export]
    public int IntervalUpdates { get; set; } = 120;

    /// <summary>How many of its enemies may be alive at once.</summary>
    [Export]
    public int MaxAlive { get; set; } = 1;

    private readonly List<Enemy> _alive = [];
    private Countdown _wait = Countdown.Over;

    /// <summary>How many of its enemies are alive.</summary>
    public int AliveCount => _alive.Count;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        base.OnEnterRoom();
        if (MaxAlive > 0)
            Produce();
    }

    /// <inheritdoc/>
    protected override void OnStep()
    {
        _alive.RemoveAll(enemy => enemy.IsDead || Room.IsLeaving(enemy));
        _wait = _wait.Stepped();
        if (_wait.IsRunning || _alive.Count >= MaxAlive)
            return;
        Produce();
    }

    /// <summary>Produces one of its enemies at its place, and waits its interval before the next.</summary>
    private void Produce()
    {
        Enemy enemy = CreateEnemy();
        enemy.Position = Position;
        Room.Spawn(enemy);
        _alive.Add(enemy);
        _wait = Countdown.Of(IntervalUpdates);
    }

    /// <summary>Makes one of its enemies.</summary>
    protected virtual Enemy CreateEnemy()
    {
        return Room.Content.MakeEnemy(Spawns);
    }
}
