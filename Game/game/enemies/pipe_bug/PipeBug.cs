using Engine.Actors;
using Engine.Content;
using Engine.Shared;
using Game.Compatibility;
using Godot;

namespace Game.Enemies;

/// <summary>
/// A Zeb or a Zebbo: a bug that lives in a pipe. When Samus stands near and above its pipe it rises out, up to her
/// height, and shoots off across the room at her. Once it has flown out of view it is back in its pipe, and after a
/// pause is ready again.
/// </summary>
/// <remarks>Its timelines are "rising_left", "rising_right", "shooting_left" and "shooting_right".</remarks>
public partial class PipeBug : Enemy
{
    /// <inheritdoc/>
    public override PipeBugValues Values => (PipeBugValues)base.Values;

    /// <inheritdoc/>
    protected override PipeBugValues NewValues() => new();

    /// <summary>What it is doing.</summary>
    internal enum Doing
    {
        WaitingToBeSeen,
        WaitingForSamus,
        Emerging,
        Flying,
        Resting,
    }

    /// <summary>What it is doing: waiting to be seen as it is placed in a room, and from then as it goes.</summary>
    internal Doing Now { get; set; }
    private PixelPosition _pipe;
    private Countdown _rest;

    /// <inheritdoc/>
    protected override void OnEnterRoom()
    {
        _pipe = PixelPosition.FromWhole(Position.X.Whole, Position.Y.Whole);
        _rest = Countdown.Of(Values.RespawnWait);
        Play("rising_left");
        Visual?.SetShown(false);
    }

    /// <inheritdoc/>
    protected override void Behave()
    {
        switch (Now)
        {
            case Doing.WaitingToBeSeen:
                // It starts watching for Samus once its pipe is inside the window in which enemies take turns.
                if (IsWithinTurnReach)
                    Now = Doing.WaitingForSamus;
                return;

            case Doing.WaitingForSamus:
                int below = Target.Y.Whole - Position.Y.Whole;
                if (below >= 0 || below < -Values.TriggerTop)
                    return;
                Facing = Target.X.Whole - Position.X.Whole < 0 ? Facing.Left : Facing.Right;
                if (Math.Abs(Position.X.Whole - Target.X.Whole) >= Values.TriggerWidth)
                    return;
                Now = Doing.Emerging;
                Visual?.SetShown(true);
                Play(Facing == Facing.Left ? "rising_left" : "rising_right");
                return;

            case Doing.Emerging:
                // It rises a pixel an update, and two on the update the fine part of its height is nothing; that fine
                // part is counted down by one each update, apart from the rise.
                Pixels y = Position.Y;
                int fine = y.Fraction;
                Position = new PixelPosition(Position.X, Pixels.FromParts(y.Whole - (fine == 0 ? 2 : 1), (fine + Pixels.FractionsPerPixel - 1) % Pixels.FractionsPerPixel));
                if (_pipe.Y.Whole - Values.EmergenceHeight < Position.Y.Whole || Position.Y.Whole >= Target.Y.Whole)
                    return;
                Play(Facing == Facing.Left ? "shooting_left" : "shooting_right");
                Now = Doing.Flying;
                return;

            case Doing.Flying:
                Position += PixelOffset.FromWhole(Facing == Facing.Left ? -Values.FlightStep : Values.FlightStep, 0);
                // It flies on until its middle has passed the right edge of the enemies' view, or its body has wholly
                // passed the left, or the room's: the cartridge's square, and the display too without TAS SYNC (#4564).
                PixelRect view = EnemyView.Of(Room);
                int x = Position.X.Whole;
                if (x >= 0 && x + BodyHalfWidth >= view.Left && x < view.Right)
                    return;
                // Back in its pipe, the fine part of its height takes the number of its height in pixels.
                Position = new PixelPosition(_pipe.X, Pixels.FromParts(_pipe.Y.Whole, _pipe.Y.Whole % Pixels.FractionsPerPixel));
                Play("rising_left");
                Visual?.SetShown(false);
                _rest = Countdown.Of(Values.RespawnWait);
                Now = Doing.Resting;
                return;

            case Doing.Resting:
                if (_rest.IsOver)
                    return;
                _rest = _rest.Stepped();
                if (_rest.IsOver)
                    Now = Doing.WaitingForSamus;
                return;

            default:
                throw new InvalidOperationException($"Undefined pipe bug stage {Now}.");
        }
    }
}
