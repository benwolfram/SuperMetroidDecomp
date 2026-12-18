using Engine.Actors;
using Engine.Shared;

namespace Game;

/// <summary>
/// What is left of a spark's windup that a suit's light was laid over, going on beneath the poses she is let go in: it
/// moves her in their place (<see cref="Player.MovedInsteadBy"/>), which is not at all, while her input turns her,
/// stands her and runs her where she stands, as the cartridge's windup keeps her movement while her input changes her
/// pose. On the update it runs out it launches her straight up (<see cref="ShinesparkState.LaunchedOutOfAWindupBeneathAPose"/>).
/// </summary>
/// <param name="left">What is left of the windup.</param>
public sealed class WindupBeneathAPose(Countdown left) : IMovesInStead
{
    private Countdown _left = left;

    /// <inheritdoc/>
    public PlayerState? Move(Player owner, PlayerState state)
    {
        _left = _left.Stepped();
        if (!_left.IsOver)
            return null;
        owner.MovedInsteadBy = null;
        return ShinesparkState.LaunchedOutOfAWindupBeneathAPose();
    }
}
