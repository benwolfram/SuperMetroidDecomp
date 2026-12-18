using SuperMetroid.Core.Earthquakes;

namespace SuperMetroid.Core.Samus.Projectiles;

/// <summary>When Samus can fire a Super Missile, and the quakes its impacts start.</summary>
public static partial class SuperMissileDefinitions
{
    /// <summary>Super Missile admission: reject at this many live projectiles, reserving the last place for the collision link.</summary>
    public const int AdmissionLimit = 4;
    /// <summary>The Super Missile's light diagonal impact quake on a block, shaking both layers and the enemies.</summary>
    public static readonly EarthquakeShake WallImpactEarthquake =
        new EarthquakeShake(EarthquakeStrength.Light, EarthquakeDirection.Diagonal, EarthquakeReach.RoomBlocksSceneryAndEnemies);
    /// <summary>The room-shaking updates after Super Missile impact.</summary>
    public const int EarthquakeDuration = 30;
    /// <summary>
    /// Enemy/projectile collision: a Super Missile touching an enemy starts this light side-to-side quake, shaking both
    /// layers and the enemies, for the same <see cref="EarthquakeDuration"/>. Crawlers fall only for the impact on a block, so an enemy hit
    /// leaves them crawling.
    /// </summary>
    public static readonly EarthquakeShake EnemyHitEarthquake =
        new EarthquakeShake(EarthquakeStrength.Light, EarthquakeDirection.Horizontal, EarthquakeReach.RoomBlocksSceneryAndEnemies);
}
