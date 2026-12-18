using Engine.Core;
using Game.Tests.Movies;

namespace Game.Settings;

/// <summary>In the checks, a game is played as a movie where it says it is (<see cref="IPlaysMovie"/>).</summary>
public static partial class CartridgePlay
{
    public static partial bool PlaysMovie(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        return session.Definition is IPlaysMovie { PlaysMovie: true };
    }
}
