using SuperMetroid.Core.Progression;

namespace SuperMetroid.Core.Samus.Projectiles;

/// <summary>
/// Which projectile kind each shot, bomb, special attack and echo is, by what fires it: a beam combination and
/// whether the shot was charged, a projectile family, or an echo.
/// </summary>
internal static partial class SamusProjectileSelectionDefinitions
{
    /// <summary>The kind of each beam combination's uncharged shot.</summary>
    internal static readonly IReadOnlyDictionary<SamusBeamCombination, SamusProjectileKind> UnchargedBeamShots =
        new Dictionary<SamusBeamCombination, SamusProjectileKind>
        {
            [SamusBeamCombination.Power] = SamusProjectileKind.UnchargedPower,
            [SamusBeamCombination.Wave] = SamusProjectileKind.UnchargedWave,
            [SamusBeamCombination.Ice] = SamusProjectileKind.UnchargedIce,
            [SamusBeamCombination.IceWave] = SamusProjectileKind.UnchargedIceWave,
            [SamusBeamCombination.Spazer] = SamusProjectileKind.UnchargedSpazer,
            [SamusBeamCombination.SpazerWave] = SamusProjectileKind.UnchargedSpazerWave,
            [SamusBeamCombination.SpazerIce] = SamusProjectileKind.UnchargedSpazerIce,
            [SamusBeamCombination.SpazerIceWave] = SamusProjectileKind.UnchargedSpazerIceWave,
            [SamusBeamCombination.Plasma] = SamusProjectileKind.UnchargedPlasma,
            [SamusBeamCombination.PlasmaWave] = SamusProjectileKind.UnchargedPlasmaWave,
            [SamusBeamCombination.PlasmaIce] = SamusProjectileKind.UnchargedPlasmaIce,
            [SamusBeamCombination.PlasmaIceWave] = SamusProjectileKind.UnchargedPlasmaIceWave,
        };

    /// <summary>The kind of each beam combination's charged shot.</summary>
    internal static readonly IReadOnlyDictionary<SamusBeamCombination, SamusProjectileKind> ChargedBeamShots =
        new Dictionary<SamusBeamCombination, SamusProjectileKind>
        {
            [SamusBeamCombination.Power] = SamusProjectileKind.ChargedPower,
            [SamusBeamCombination.Wave] = SamusProjectileKind.ChargedWave,
            [SamusBeamCombination.Ice] = SamusProjectileKind.ChargedIce,
            [SamusBeamCombination.IceWave] = SamusProjectileKind.ChargedIceWave,
            [SamusBeamCombination.Spazer] = SamusProjectileKind.ChargedSpazer,
            [SamusBeamCombination.SpazerWave] = SamusProjectileKind.ChargedSpazerWave,
            [SamusBeamCombination.SpazerIce] = SamusProjectileKind.ChargedSpazerIce,
            [SamusBeamCombination.SpazerIceWave] = SamusProjectileKind.ChargedSpazerIceWave,
            [SamusBeamCombination.Plasma] = SamusProjectileKind.ChargedPlasma,
            [SamusBeamCombination.PlasmaWave] = SamusProjectileKind.ChargedPlasmaWave,
            [SamusBeamCombination.PlasmaIce] = SamusProjectileKind.ChargedPlasmaIce,
            [SamusBeamCombination.PlasmaIceWave] = SamusProjectileKind.ChargedPlasmaIceWave,
        };

    /// <summary>
    /// What each Spazer and Plasma combination fires: its uncharged shot is the charged shot of the combination without
    /// Spazer and Plasma, and its charged shot a missile, a Super Missile or a Power Bomb.
    /// </summary>
    internal static readonly UnauthoredBeamShots<SamusBeamCombination, SamusProjectileKind> UnauthoredShots = new(
        new Dictionary<SamusBeamCombination, SamusProjectileKind>
        {
            [SamusBeamCombination.SpazerPlasma] = SamusProjectileKind.ChargedPower,
            [SamusBeamCombination.SpazerPlasmaWave] = SamusProjectileKind.ChargedWave,
            [SamusBeamCombination.SpazerPlasmaIce] = SamusProjectileKind.ChargedIce,
            [SamusBeamCombination.SpazerPlasmaIceWave] = SamusProjectileKind.ChargedIceWave,
        },
        new Dictionary<SamusBeamCombination, SamusProjectileKind>
        {
            [SamusBeamCombination.SpazerPlasma] = SamusProjectileKind.Missile,
            [SamusBeamCombination.SpazerPlasmaWave] = SamusProjectileKind.Missile,
            [SamusBeamCombination.SpazerPlasmaIce] = SamusProjectileKind.SuperMissile,
            [SamusBeamCombination.SpazerPlasmaIceWave] = SamusProjectileKind.PowerBomb,
        });

    /// <summary>
    /// The animation the Murder Beam's shot shows in each direction that shows one; fired left it shows none, and the
    /// four directions left out are the compatibility rule's (MurderBeamDirectionAnimations).
    /// </summary>
    internal static readonly IReadOnlyDictionary<SamusProjectileDirection, SamusProjectileSegment?> MurderBeamDirectionAnimations =
        new Dictionary<SamusProjectileDirection, SamusProjectileSegment?>
        {
            [SamusProjectileDirection.UpFacingRight] = SamusProjectileSegment.PowerBomb,
            [SamusProjectileDirection.Right] = SamusProjectileSegment.Bomb,
            [SamusProjectileDirection.DownFacingRight] = SamusProjectileSegment.BeamExplosion,
            [SamusProjectileDirection.DownLeft] = SamusProjectileSegment.MissileExplosion,
            [SamusProjectileDirection.Left] = null,
            [SamusProjectileDirection.UpLeft] = SamusProjectileSegment.BombExplosion,
        };

    /// <summary>The kind of each placed bomb.</summary>
    internal static readonly IdentityTable<SamusBombKind, SamusProjectileKind> Bombs = new(
        new Dictionary<SamusBombKind, SamusProjectileKind>
        {
            [SamusBombKind.PowerBomb] = SamusProjectileKind.PowerBomb,
            [SamusBombKind.Bomb] = SamusProjectileKind.Bomb,
        });

    /// <summary>
    /// The kind of each special attack's particles, by the beam combination that fires it: Wave, Spazer and Plasma alone.
    /// The Ice attack's particles are charged Ice shots instead, and no other combination fires a special attack
    /// (<c>SamusComboMechanics.ComboKind</c>).
    /// </summary>
    internal static readonly IReadOnlyDictionary<SamusBeamCombination, SamusProjectileKind> SpecialAttacks =
        new Dictionary<SamusBeamCombination, SamusProjectileKind>
        {
            [SamusBeamCombination.Wave] = SamusProjectileKind.WaveSpecialAttack,
            [SamusBeamCombination.Spazer] = SamusProjectileKind.SpazerSpecialAttack,
            [SamusBeamCombination.Plasma] = SamusProjectileKind.PlasmaSpecialAttack,
        };

    /// <summary>The kind of each echo.</summary>
    internal static readonly IdentityTable<SamusBeamEcho, SamusProjectileKind> Echoes = new(
        new Dictionary<SamusBeamEcho, SamusProjectileKind>
        {
            [SamusBeamEcho.SpazerComboTrail] = SamusProjectileKind.SpazerSpecialAttackTrail,
            [SamusBeamEcho.ShinesparkEcho] = SamusProjectileKind.ShinesparkEcho,
        });
}
