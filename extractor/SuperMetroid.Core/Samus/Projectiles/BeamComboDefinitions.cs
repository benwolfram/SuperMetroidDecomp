namespace SuperMetroid.Core.Samus.Projectiles;

/// <summary>The special beam attacks' sizes, speeds, turns, lifetimes and sounds.</summary>
public static partial class BeamComboDefinitions
{
    /// <summary>The sound each special beam attack starts with.</summary>
    internal static readonly IdentityTable<SamusComboKind, SoundEffectId> ActivationSounds = new(new Dictionary<SamusComboKind, SoundEffectId>
    {
        [SamusComboKind.Wave] = SamusSound.WaveSpecialAttack,
        [SamusComboKind.Ice] = SamusSound.IceSpecialAttack,
        [SamusComboKind.Spazer] = SamusSound.SpazerSpecialAttack,
        [SamusComboKind.Plasma] = SamusSound.PlasmaSpecialAttack,
    });

    /// <summary>How far from Samus, in pixels, the ice attack's lights circle her ($90:CF33).</summary>
    public const int IceCircleRadius = 0x20;

    /// <summary>The cooldown the ice attack's circling lights set on Samus each frame ($90:CF70).</summary>
    public const int IceCircleCooldown = 2;
}
