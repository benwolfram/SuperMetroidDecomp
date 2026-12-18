using SuperMetroid.Core.Rooms.LevelData;

namespace SuperMetroid.Core.Rooms.Doors;

/// <summary>The sounds and terrain an eye door's components install.</summary>
internal static partial class EyeDoorDefinitions
{
    /// <summary>The sound the eye's shot makes.</summary>
    public static readonly SoundEffectId ProjectileSound = EnemySound.AcidSpit;

    /// <summary>The sound of a shot the eye shrugs off.</summary>
    public static readonly SoundEffectId RejectedShotSound = EnemySound.DudShot;

    /// <summary>The collision of the live eye: a shootable block.</summary>
    public const RoomCollisionType EyeCollision = RoomCollisionType.ShootableBlock;

    /// <summary>Vertical extension rows the live eye installs below itself, each resolving to the eye.</summary>
    public const int EyeExtensionRows = 1;
}
