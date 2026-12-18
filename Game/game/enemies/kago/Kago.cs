using Engine.World;
using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Game.Data;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Kago: a hive that sits where it is. Every shot or bomb that lands on it shakes the room and brings out a bug;
/// after enough of them the hive is gone. A power bomb's blast only hurts it, and enough of them destroy it. The
/// bugs are its shots (<see cref="KagoBug"/>), fired by the name "bug". It is solid to Samus, who is stopped
/// by it and can stand on it. Its touch takes no energy and is a touch all the same: a Samus who has sunk into it,
/// as by curling up just above it, is left safe for a while and knocked back if her state lets her be.
/// </summary>
/// <remarks>Its timelines are "slow" and, once it has been hit, "fast".</remarks>
public partial class Kago : Enemy
{
    /// <inheritdoc/>
    public override KagoValues Values => (KagoValues)base.Values;

    /// <inheritdoc/>
    protected override KagoValues NewValues() => new();

    /// <summary>How many hits it survives; the one after that removes it.</summary>
    [Export]
    public int HitCount { get; set; } = 4;

    private int _hits;

    /// <summary>The cartridge's hive touches as any enemy does, with a damage of nothing.</summary>
    protected override bool TouchesWithoutDamage => true;

    /// <inheritdoc/>
    protected override void OnEnterRoom() => Play("slow");

    /// <inheritdoc/>
    protected override void Behave()
    {
    }

    /// <inheritdoc/>
    protected override void OnHurt(Hit hit, Collider part)
    {
        if (Answers(hit))
            Struck(dying: false);
    }

    /// <inheritdoc/>
    protected override void OnAbsorbed(Hit hit, Collider part)
    {
        if (Answers(hit))
            Struck(dying: false);
    }

    /// <inheritdoc/>
    protected override bool DiesAtOnce(Hit hit)
    {
        // A shot that empties its health still shakes the room and lets out a bug, as the cartridge's does.
        if (Answers(hit))
            Struck(dying: true);
        return true;
    }

    /// <summary>
    /// Whether the hive answers <paramref name="hit"/> by shaking the room and letting out a bug. Shots and bombs it
    /// answers; a power bomb's blast only hurts it, as it hurts any enemy, and is not counted among its hits.
    /// </summary>
    private static bool Answers(Hit hit) => !hit.Carries(new HitKind(HitKinds.PowerBomb));

    /// <summary>
    /// Answers a hit: the room shakes, a bug comes out, and the hive goes once it has taken enough, counted among the
    /// room's killed. One the hit is killing already dies of it instead.
    /// </summary>
    private void Struck(bool dying)
    {
        Room.Shake(Values.ShakeStrength, Values.ShakeUpdates, Values.ShakeWay, Values.ShakeReach);
        if (_hits == 0)
            Play("fast");
        _hits++;
        if (_hits > HitCount && !dying)
        {
            Room.MarkGone(Name);
            CountAsKilled();
            Vanish();
        }

        LetOutBug();
    }

    /// <summary>
    /// Lets out a bug, the last hit's as well: one of its shots, which holds one of the room's places while it
    /// lives. With none free no bug comes out.
    /// </summary>
    private void LetOutBug()
    {
        if (!Room.HasFreePlace)
            return;
        Projectile bug = Fire("bug", Position, PixelVelocity.Zero);

        // A bug sets no speed of its own as it comes out: it has the speed its place's last holder left there, in
        // this room or the one before, until its first jump gives it one. It does not move by it; it is what the
        // bug leaves in its turn if it goes before it jumps.
        bug.Velocity = Room.FoundInPlace(bug).Speed;
    }
}
