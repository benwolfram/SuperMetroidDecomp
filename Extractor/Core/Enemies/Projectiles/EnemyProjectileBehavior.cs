namespace SuperMetroid.Core.Enemies.Projectiles;

/// <summary>
/// What a kind of enemy projectile does (#1760): how it moves itself under each motion it reaches, the animation
/// a shot that destroys it starts and the one touching Samus starts. Its spawner binds it to the projectile at spawn and
/// starts the animation it chooses; the projectile engine then runs the projectile through it without naming any kind.
/// <para>
/// A behaviour handles the cues its kinds' animations publish by implementing <c>IEnemyProjectileCues&lt;TCue&gt;</c>
/// for each cue type they publish, or <see cref="IEnemyProjectileBranchingCues{TSegment, TCue}"/> where a cue continues
/// the animation elsewhere; the engine handles the shared <see cref="EnemyProjectileCommonCue"/> for every kind.
/// </para>
/// <para>
/// A behaviour of this class itself is a kind that never moves itself and whose animations publish only shared cues;
/// families that move their projectiles derive from <see cref="EnemyProjectileMotionBehavior{TMotion}"/>, which owns their
/// typed motions (#1843).
/// </para>
/// </summary>
internal partial class EnemyProjectileBehavior
{
}
