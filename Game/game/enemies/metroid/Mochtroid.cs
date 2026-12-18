using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Engine.World;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Mochtroid: a failed copy of a Metroid. It homes in on Samus and, while it touches her, creeps along with her and
/// takes a bite of her energy every so often. It never clamps on, and shots hurt it as they would anything.
/// </summary>
/// <remarks>Its timelines are "free" and "attached".</remarks>
public partial class Mochtroid : Enemy
{
    /// <inheritdoc/>
    public override MochtroidValues Values => (MochtroidValues)base.Values;

    /// <inheritdoc/>
    protected override MochtroidValues NewValues() => new();

    private bool _touching;
    private int _biteIn;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _biteIn = Values.BiteEvery;
        Standing = Standing.InFront;
        Play("free");
    }

    /// <inheritdoc/>
    protected override void Touch(Collider part)
    {
        _touching = true;
        Play("attached");
        if (_biteIn > 0)
            _biteIn--;
        Player samus = Room.Player;
        if (samus.BodyPowers.Any(power => power.IsActive))
        {
            base.Touch(part);
            samus.BeInvincibleFor(0);
            return;
        }

        if (Room.Session.EnemyPasses % Values.FeedingSoundEvery == Values.FeedingSoundEvery - 1
            && samus.Inventory.Amount(Inventory.Energy) >= Values.FeedingSoundLeastEnergy)
            Sound(Values.FeedingSound);
        if (_biteIn > 0)
            return;
        _biteIn = Values.BiteEvery;
        samus.Sap(new Hit(Values.ContactDamage, HitSide.Enemies, HitKind.Contact) { Source = this });
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        // Whether it touches Samus is found afresh each update, by its touch.
        bool touching = _touching;
        _touching = false;
        if (!touching)
        {
            Pixels fastest = Pixels.FromWhole(Values.FastestFlight);
            Pixels down = Metroid.Limited(Velocity.Y - Metroid.Pull(Position.Y.Whole - Target.Y.Whole), fastest);
            Velocity = Velocity.WithY(Drop(down) ? Pixels.Zero : down);
            Pixels across = Metroid.Limited(Velocity.X - Metroid.Pull(Position.X.Whole - Target.X.Whole), fastest);
            Velocity = Velocity.WithX(Stride(across) ? Pixels.Zero : across);
            Play("free");
            return;
        }

        int toX = Target.X.Whole - Position.X.Whole;
        Pixels creepAcross = Pixels.FromWhole(Math.Sign(toX) * Values.AttachedSpeed);
        Velocity = Velocity.WithX(creepAcross);
        Stride(creepAcross);
        int toY = Target.Y.Whole - Position.Y.Whole;
        Pixels creepDown = Pixels.FromWhole(Math.Sign(toY) * Values.AttachedSpeed);
        Velocity = Velocity.WithY(creepDown);
        Drop(creepDown);
    }

    /// <summary>
    /// How its moves are tried, as the cartridge moves an enemy: only where each would end, and sloped ground that holds
    /// things up by their middle met under its middle alone.
    /// </summary>
    private static readonly MoveOptions Moves =
        MoveOptions.AmongBlocks with { Tries = WayTried.WhereItEnds, Slopes = SlopeTreatment.ClimbUnderMiddle, RestsAgainstSlopes = true };

    /// <summary>How a move across is tried: as its other moves, and such sloped ground is no part of it.</summary>
    private static readonly MoveOptions MovesAcross = Moves with { Slopes = SlopeTreatment.IgnoreMiddleHeld };

    /// <summary>Moves it down by <paramref name="distance"/>, upward when less than nothing; returns whether something stopped it.</summary>
    private bool Drop(Pixels distance) => Room.Mover.MoveDown(MovingBody(), distance, Moves).Blocked;

    /// <summary>Moves it across by <paramref name="distance"/>, sloped ground no part of the move; returns whether a wall stopped it.</summary>
    private bool Stride(Pixels distance) => Room.Mover.MoveAcross(MovingBody(), distance, MovesAcross).Blocked;

    /// <summary>The collider it moves by.</summary>
    private Collider MovingBody() => Body ?? throw new InvalidOperationException($"The Mochtroid \"{Name}\" has no body collider.");
}
