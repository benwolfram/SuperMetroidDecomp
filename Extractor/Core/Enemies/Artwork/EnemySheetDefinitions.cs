namespace SuperMetroid.Core.Enemies.Artwork;

/// <summary>
/// The extracted pre-coloured enemy sheets (#1392, #1599): one sheet per variant of an enemy, with the frames its
/// behaviour shows, coloured in the variant's colours. Identical sheets are extracted once; the manifest names each
/// variant's sheet and the variant each population places each of its enemies in.
/// </summary>
public static partial class EnemySheetDefinitions
{
    /// <summary>The spawned-object sheet frame showing a frame an encounter draws itself (#1392).</summary>
    public static string EncounterFrameName(EnemyFrameId frame) => $"Encounter.{EnemyFrameSheetKeys.Of(frame)}";

    /// <summary>The sheet frame showing an enemy frame whole: its written key (<see cref="EnemyFrameSheetKeys"/>), never its identity's name.</summary>
    public static string FrameName(EnemyFrameId frame) => EnemyFrameSheetKeys.Of(frame);

    /// <summary>The spawned-object sheet frame showing an enemy projectile frame: its written key (<see cref="Projectiles.EnemyProjectileFrameSheetKeys"/>), never its identity's name.</summary>
    internal static string ProjectileFrameName(Projectiles.EnemyProjectileFrameId frame) => $"Projectile.{Projectiles.EnemyProjectileFrameSheetKeys.Of(frame)}";

    /// <summary>The spawned-object sheet frame showing a room effect-actor frame by the enemy frame it shows (#2004).</summary>
    internal static string EffectActorFrameName(EnemyFrameId frame) => $"EffectActor.{EnemyFrameSheetKeys.Of(frame)}";
}
