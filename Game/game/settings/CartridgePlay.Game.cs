using Engine.Core;

namespace Game.Settings;

/// <summary>The game is never played as a movie: the movies are the checks' (Tests).</summary>
public static partial class CartridgePlay
{
    public static partial bool PlaysMovie(GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        return false;
    }
}
