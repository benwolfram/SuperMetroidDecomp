using SuperMetroid.Core.Enemies;
using SuperMetroid.Core.Enemies.Projectiles;

namespace SuperMetroid.Core.Areas.Ceres.Artwork;

/// <summary>The Ceres falling tiles' extracted frames and their projectile definitions' animation identities.</summary>
internal static partial class CeresFallingDebrisVisualDefinitions
{
    /// <summary>The projectile frame each piece's look shows.</summary>
    internal static IReadOnlyDictionary<CeresFallingDebrisLook, EnemyProjectileFrameId> ShownProjectileFrames { get; } =
        new Dictionary<CeresFallingDebrisLook, EnemyProjectileFrameId>
        {
            [CeresFallingDebrisLook.Light] = EnemyProjectileFrameId.CeresFallingDebrisLight,
            [CeresFallingDebrisLook.Dark] = EnemyProjectileFrameId.CeresFallingDebrisDark,
        };
}
