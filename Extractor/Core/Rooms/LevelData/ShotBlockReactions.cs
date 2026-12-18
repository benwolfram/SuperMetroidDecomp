using static SuperMetroid.Core.Rooms.LevelData.ShotBlockReactionDefinitions;

namespace SuperMetroid.Core.Rooms.LevelData;

/// <summary>Reads what the shot-block response does with a shootable block's reaction.</summary>
public static partial class ShotBlockReactions
{
    /// <summary>
    /// The shot-block response's reaction for <paramref name="reaction"/>, or null for no reaction or a reaction the response does
    /// not handle (the door, collectible, gate and animal-escape reactions run before it).
    /// </summary>
    public static ShotBlockReaction? Of(ShootableReaction? reaction) =>
        TryOf(reaction, out ShotBlockReaction handled) ? handled : null;

    /// <summary>
    /// Whether the shot-block response handles <paramref name="reaction"/>, and then its reaction in
    /// <paramref name="handled"/>: none for no reaction or a reaction the response does not handle.
    /// </summary>
    public static bool TryOf(ShootableReaction? reaction, out ShotBlockReaction handled)
    {
        if (reaction is { } read && Handled.TryGetValue(read, out handled))
            return true;
        handled = default;
        return false;
    }
}
