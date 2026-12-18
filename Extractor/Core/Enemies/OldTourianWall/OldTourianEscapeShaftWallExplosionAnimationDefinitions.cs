using SuperMetroid.Core.Enemies.Projectiles;

namespace SuperMetroid.Core.Enemies.OldTourianWall;

/// <summary>
/// Where the old Tourian escape shaft's fake wall explodes, whose animation
/// <see cref="OldTourianWallExplosionAnimations"/> plays its six small-explosion pictures.
/// </summary>
internal static partial class OldTourianEscapeShaftWallExplosionAnimationDefinitions
{
    /// <summary>
    /// The random scatter, zero to seven pixels across and zero to fifteen down, each centred on zero.
    /// </summary>
    internal static EnemyProjectileScatter Scatter => new(Span: new(8, 16), Center: new(0, 0));

    /// <summary>The sound each burst's explosion makes.</summary>
    internal static SoundEffectId ExplosionSound => EnemySound.SmallExplosion;
    /// <summary>The priority of each burst's explosion sound.</summary>
    internal static readonly SoundRequestPriority ExplosionSoundPriority = SoundRequestPriority.Normal;

    /// <summary>The six small-explosion frames the burst shows, in order (#1817), each with how long it holds (#2044).</summary>
    internal static IReadOnlyList<OldTourianWallExplosionBeat> Beats { get; } =
    [
        new(EnemyProjectileFrameId.OldTourianWallExplosionSpark, 4),
        new(EnemyProjectileFrameId.OldTourianWallExplosionFireballSmall, 6),
        new(EnemyProjectileFrameId.OldTourianWallExplosionFireballLarge, 5),
        new(EnemyProjectileFrameId.OldTourianWallExplosionFlamingRing, 5),
        new(EnemyProjectileFrameId.OldTourianWallExplosionStarburst, 5),
        new(EnemyProjectileFrameId.OldTourianWallExplosionEmbers, 6),
    ];
}
