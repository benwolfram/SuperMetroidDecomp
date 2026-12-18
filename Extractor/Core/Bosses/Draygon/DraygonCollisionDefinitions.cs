using System.Collections.Immutable;
using SuperMetroid.Core.Enemies.Artwork;
using SuperMetroid.Core.Enemies;

namespace SuperMetroid.Core.Bosses.Draygon;

/// <summary>
/// Owned collision for Draygon's body-layer and ordinary sprite frames. The
/// pictures these frames show are independently replaceable;
/// editing their artwork cannot move a hitbox or change a reaction.
/// </summary>
internal static partial class DraygonCollisionDefinitions
{
    /// <summary>Left-facing body rectangles: one shootable eye and three touch-only regions.</summary>
    internal static readonly EnemyCollisionHitbox[] FacingLeftBodyHitboxes =
    [
        new(-17, -16, 18, 30, EnemyReaction.Ignore, DraygonReactions.Shot),
        new(-59, -66, 3, -30, DraygonReactions.Touch, EnemyReaction.DudShot),
        new(16, 1, 60, 53, DraygonReactions.Touch, EnemyReaction.DudShot),
        new(-28, -37, 61, -10, DraygonReactions.Touch, EnemyReaction.DudShot),
    ];

    /// <summary>Mirrored right-facing body rectangles with the same shootable-eye rule.</summary>
    internal static readonly EnemyCollisionHitbox[] FacingRightBodyHitboxes =
    [
        new(-18, -7, 18, 30, EnemyReaction.Ignore, DraygonReactions.Shot),
        new(-10, -63, 62, -26, DraygonReactions.Touch, EnemyReaction.DudShot),
        new(-55, 0, -21, 57, DraygonReactions.Touch, EnemyReaction.DudShot),
        new(-62, -33, 15, -5, DraygonReactions.Touch, EnemyReaction.DudShot),
    ];
}
