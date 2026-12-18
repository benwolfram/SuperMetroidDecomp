namespace SuperMetroid.Core.Enemies.Projectiles;

/// <summary>
/// A kind of enemy projectile that moves itself (#1843): it owns the motions <typeparamref name="TMotion"/> names, starts
/// each projectile it is bound to in its kind's motion, and moves it each pass by the motion the projectile holds. Its own
/// cues and code change the motion by calling its methods; a shot that destroys the projectile, or its deletion, stops it.
/// </summary>
/// <typeparam name="TMotion">The family's motions.</typeparam>
internal abstract partial class EnemyProjectileMotionBehavior<TMotion> : EnemyProjectileBehavior
    where TMotion : struct, Enum
{
}
