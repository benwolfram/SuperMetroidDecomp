using System.Collections.Immutable;
using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Artwork;
using static SuperMetroid.Core.Bosses.Kraid.KraidArmCollisionDefinitions;

namespace SuperMetroid.Core.Bosses.Kraid;

/// <summary>The collision of Kraid's arm: each rectangle's reactions, and the components of the frame shown.</summary>
internal static partial class KraidArmCollision
{
    /// <summary>
    /// The rectangles of one of Kraid's arm hitbox lists, in collision order; the first overlapping rectangle wins.
    /// Each reacts to touch as its list does, and to a shot as the arm.
    /// </summary>
    internal static ImmutableArray<EnemyCollisionHitbox> HitboxesAt(KraidArmHitboxList list) => HitboxLists[list];

    /// <summary>Each arm hitbox list's rectangles in collision order, with their touch and shot reactions.</summary>
    private static readonly IdentityTable<KraidArmHitboxList, ImmutableArray<EnemyCollisionHitbox>> HitboxLists = new(
        list => HitboxListShapes[list].Rectangles
            .Select(shape => new EnemyCollisionHitbox(shape.Left, shape.Top, shape.Right, shape.Bottom, HitboxListShapes[list].Touch, KraidReactions.ArmShot))
            .ToImmutableArray());
}
