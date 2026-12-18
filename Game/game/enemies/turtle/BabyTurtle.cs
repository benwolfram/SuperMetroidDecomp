using Engine.Actors;
using Engine.Collision;
using Engine.Content;
using Engine.Shared;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Baby Turtle: it crawls back and forth near where it was placed, over its mother's shell while she sleeps. Samus
/// can stand on it; stood on, it hides in its shell, and stood on again while hiding it spins away across the room.
/// Bumped from the side it turns round, and its mother wakes.
/// </summary>
/// <remarks>
/// Its timelines are "crawling_left" and "crawling_right", whose cue "crawl" takes one step and "loop" ends a stretch
/// of crawling; "hiding_left" and "hiding_right", whose cue "come_out" brings it out if Samus is still on it;
/// "leave_shell", whose cue "out" sets it crawling; and "spinning", whose cue "stoppable" lets Samus stop it by
/// standing on it. Its hurtbox reaches a pixel past its solid collider on either side, so that a bump is felt.
/// </remarks>
public partial class BabyTurtle : Enemy
{
    /// <inheritdoc/>
    public override BabyTurtleValues Values => (BabyTurtleValues)base.Values;

    /// <inheritdoc/>
    protected override BabyTurtleValues NewValues() => new();

    /// <summary>Its mother.</summary>
    [Export]
    public NodePath Mother { get; set; } = new();

    private enum Doing
    {
        Crawling,
        HidingRidden,
        Hiding,
        SpinningFree,
        SpinningStoppable,
        CrawlingRidden,
    }

    private Doing _doing;
    private Countdown _wait;
    private Countdown _riderGone;
    private PixelPosition _placedTop;
    private int _speed;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        int halfHeight = Body is { } body ? body.Size.Y / 2 : 0;
        _placedTop = PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole - halfHeight);
        _speed = Values.CrawlSpeed;
        Play(Crawl);
    }

    /// <inheritdoc/>
    protected override void OnCue(string cue)
    {
        switch (cue)
        {
            case "crawl":
                CrawlStep();
                break;
            case "loop":
                int toPlace = _placedTop.X.Whole - Position.X.Whole;
                if (Math.Abs(toPlace) >= Values.TravelDistance)
                {
                    Facing = toPlace < 0 ? Facing.Left : Facing.Right;
                    _speed = Values.CrawlSpeed;
                }

                Play(Crawl, restart: true);
                break;
            case "come_out":
                if (IsRiddenByPlayer(Riding.FeetAbove))
                    Play("leave_shell", restart: true);
                break;
            case "out":
                _doing = IsRiddenByPlayer(Riding.FeetAbove) ? Doing.CrawlingRidden : Doing.Crawling;
                Play(Crawl, restart: true);
                break;
            case "stoppable":
                _doing = Doing.SpinningStoppable;
                break;
        }
    }

    /// <inheritdoc/>
    protected override void Touch(Collider part)
    {
        // A bump turns it round, puts it clear of Samus, and wakes its mother: whatever else it is doing, and though
        // she stands higher than it, as the cartridge's touch looks only at whether it crawls with her riding it.
        if (_doing == Doing.CrawlingRidden)
            return;
        Facing = Facing.Opposite();
        _speed = Values.CrawlSpeed;
        Play(Crawl, restart: true);
        PixelRect samus = Room.Player.BodyRect;
        int halfWidth = Body is { } body ? body.Size.X / 2 : 0;
        int x = Position.X.Whole >= Room.Player.Position.X.Whole ? samus.Right + halfWidth : samus.Left - halfWidth;
        Position = new PixelPosition(Position.X.WithWhole(x), Position.Y);
        _doing = Doing.Crawling;
        Stride(Facing.Toward(Pixels.FromWhole(_speed)));
        if (!Mother.IsEmpty && GetNodeOrNull<MamaTurtle>(Mother) is { } mother)
            mother.Rouse();
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        bool ridden = IsRiddenByPlayer(Riding.FeetAbove);
        switch (_doing)
        {
            case Doing.Crawling:
                if (!ridden)
                    return;
                _doing = Doing.HidingRidden;
                _riderGone = Countdown.Of(Values.RiderLeftDelay);
                Play(Facing == Facing.Left ? "hiding_left" : "hiding_right", restart: true);
                return;

            case Doing.HidingRidden:
                if (ridden)
                {
                    _riderGone = Countdown.Of(Values.RiderLeftDelay);
                    return;
                }

                _riderGone = _riderGone.Stepped();
                if (_riderGone.IsRunning)
                    return;
                _doing = Doing.Hiding;
                _wait = Countdown.Of(Values.HideUpdates);
                return;

            case Doing.Hiding:
                if (ridden)
                {
                    // Stood on again in its shell, it spins off the way Samus's pose faces, as the cartridge reads it: a
                    // moonwalk's is the side she walks to.
                    _doing = Doing.SpinningFree;
                    Play("spinning", restart: true);
                    Facing = Room.Player.PoseFacing;
                    _speed = Values.SpinSpeed;
                    return;
                }

                _wait = _wait.Stepped();
                if (_wait.IsRunning)
                    return;
                Play(Crawl, restart: true);
                _doing = Doing.Crawling;
                return;

            case Doing.SpinningFree:
                Spin();
                return;

            case Doing.SpinningStoppable:
                if (ridden)
                {
                    Play(Crawl, restart: true);
                    _doing = Doing.Crawling;
                    return;
                }

                Spin();
                return;

            case Doing.CrawlingRidden:
                if (!ridden)
                    _doing = Doing.Crawling;
                return;

            default:
                throw new InvalidOperationException($"Undefined Baby Turtle stage {_doing}.");
        }
    }

    /// <summary>The name of its crawling timeline for the way it faces.</summary>
    private string Crawl => Facing == Facing.Left ? "crawling_left" : "crawling_right";

    /// <summary>Spins one update across the room, turning at walls and sinking as it goes.</summary>
    private void Spin()
    {
        if (Stride(Facing.Toward(Pixels.FromWhole(_speed))))
        {
            Facing = Facing.Opposite();
            return;
        }

        Drop(Pixels.FromWhole(Values.SpinFallSpeed));
    }

    /// <summary>
    /// Takes one crawling step, over its mother's shell if she lies in it. Samus standing on it is taken along as far
    /// across as the step asks, wall or not, and up or down as it went only while it walks the shell.
    /// </summary>
    private void CrawlStep()
    {
        bool ridden = IsRiddenByPlayer(Riding.FeetAbove);
        Pixels step = Facing.Toward(Pixels.FromWhole(_speed));
        if (ridden)
            ShiftPlayer(new PixelOffset(step, Pixels.Zero));
        int beforeY = Position.Y.Whole;
        Position = new PixelPosition(Position.X, Position.Y.WithWhole(_placedTop.Y.Whole));
        Stride(step);
        if (Mother.IsEmpty || GetNodeOrNull<MamaTurtle>(Mother) is not { LiesInShell: true } mother)
            return;
        Drop(Pixels.FromWhole(mother.ShellSurface(Position.X.Whole - mother.Position.X.Whole) ?? 1));
        if (ridden)
            ShiftPlayer(PixelOffset.FromWhole(0, Position.Y.Whole - beforeY));
    }

    /// <summary>
    /// How its moves are tried, as the cartridge moves an enemy: only where each would end, and sloped ground that holds
    /// things up by their middle met under its middle alone.
    /// </summary>
    private static readonly MoveOptions Moves =
        MoveOptions.AmongBlocks with { Tries = WayTried.WhereItEnds, Slopes = SlopeTreatment.ClimbUnderMiddle, RestsAgainstSlopes = true };

    /// <summary>How a move across is tried: as its other moves, and such sloped ground is no part of it.</summary>
    private static readonly MoveOptions MovesAcross = Moves with { Slopes = SlopeTreatment.IgnoreMiddleHeld };

    /// <summary>Moves it across by <paramref name="distance"/>; returns whether something stopped it.</summary>
    private bool Stride(Pixels distance) => Room.Mover.MoveAcross(MovingBody(), distance, MovesAcross).Blocked;

    /// <summary>Moves it down by <paramref name="distance"/>, upward when less than nothing; returns whether something stopped it.</summary>
    private bool Drop(Pixels distance) => Room.Mover.MoveDown(MovingBody(), distance, Moves).Blocked;

    /// <summary>The collider it moves by.</summary>
    private Collider MovingBody() => Body ?? throw new InvalidOperationException($"The Baby Turtle \"{Name}\" has no body collider.");
}
