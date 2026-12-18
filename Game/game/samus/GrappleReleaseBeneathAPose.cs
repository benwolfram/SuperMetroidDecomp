using Engine.Actors;

namespace Game;

/// <summary>
/// The flight off a swing let go of in a pose other than her swinging one, as in the grapple speed keep: the
/// cartridge gives her the release's movement in place of her pose's own (<c>$90:946E</c>) and leaves her the pose, so
/// her input goes on changing it, a turn to the aim or into the ball among them. It moves her in her state's place
/// (<see cref="Player.MovedInsteadBy"/>), whatever state her input puts her in, as the flight out of a swing does
/// (<see cref="GrappleReleasedState.Fly"/>), until that flight is over or she fires her grapple's line again: from then
/// her pose's own movement moves her on with the speeds the flight left her.
/// </summary>
public sealed class GrappleReleaseBeneathAPose : IMovesInStead
{
    /// <inheritdoc/>
    public PlayerState? Move(Player owner, PlayerState state)
    {
        ArgumentNullException.ThrowIfNull(owner);
        if (GrappleReleasedState.Fly(owner))
            owner.MovedInsteadBy = null;
        return null;
    }
}
