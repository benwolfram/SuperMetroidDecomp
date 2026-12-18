using SuperMetroid.Core.Enemies.Projectiles;

namespace SuperMetroid.AssetExtraction.Enemies;

/// <summary>One extracted program frame of the enemy-projectile artwork file, by the name the file keys it under.</summary>
internal readonly partial record struct EnemyProjectilePresentationFrameDefinition(string Name)
{
    /// <summary>The projectile frame the extracted program frame shows.</summary>
    internal EnemyProjectileFrameId Frame => EnemyProjectileFrames.Identity(Name);
}
