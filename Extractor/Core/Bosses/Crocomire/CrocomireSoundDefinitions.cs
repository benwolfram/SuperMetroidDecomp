namespace SuperMetroid.Core.Bosses.Crocomire;

/// <summary>Crocomire's sound effects, queued at normal priority.</summary>
internal static partial class CrocomireSoundDefinitions
{
    /// <summary>The sound queued as each fight projectile leaves the mouth.</summary>
    internal static readonly SoundEffectId ProjectileSpit = RoomSound.CrocomireSpit;

    /// <summary>The acid burn, repeated at <see cref="CrocomireBridgeCollapseDefinitions.AcidSoundInterval"/> while the body sinks.</summary>
    internal static readonly SoundEffectId AcidBurn = RoomSound.CrocomireAcidDamage;

    /// <summary>The big explosion of the body and skeleton animations and the spike-wall pieces.</summary>
    internal static readonly SoundEffectId BigExplosion = EnemySound.BigExplosion;

    /// <summary>The crumble of the bridge and the hidden wall.</summary>
    internal static readonly SoundEffectId Crumble = EnemySound.HeavyRumble;

    /// <summary>The hidden wall's rumble.</summary>
    internal static readonly SoundEffectId WallRumble = EnemySound.RollingRumble;

    /// <summary>The sound that starts the second melt dissolve.</summary>
    internal static readonly SoundEffectId SecondMeltDissolve = EnemySound.Roar;

    /// <summary>The spike wall breaking apart.</summary>
    internal static readonly SoundEffectId SpikeWallBreak = EnemySound.SteppedSqueal;

    /// <summary>The sound queued as the collapsing bridge drops the body into the acid.</summary>
    internal static readonly SoundEffectId BridgeCollapse = EnemySound.Shinespark;

    /// <summary>Crocomire's cry.</summary>
    internal static readonly SoundEffectId Cry = EnemySound.CrocomireCry;

    /// <summary>The skeleton collapsing.</summary>
    internal static readonly SoundEffectId SkeletonCollapse = EnemySound.CrocomireSkeletonCollapse;

    /// <summary>The quake queued with each screen shake of a heavy step.</summary>
    internal static readonly SoundEffectId ScreenShake = EnemySound.BigExplosion;

    /// <summary>The melting cry, which starts the first melt dissolve.</summary>
    internal static readonly SoundEffectId FirstMeltDissolve = EnemySound.CrocomireMeltingCry;
}
