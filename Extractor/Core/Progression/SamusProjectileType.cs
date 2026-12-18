
namespace SuperMetroid.Core.Progression;

/// <summary>
/// What a Samus projectile is: its family, the beams it carries, whether it was charged and, for an echo, which echo.
/// Everything that reacts to a projectile (enemies, blocks, doors, bosses) reads this. Only a projectile has one: an empty
/// place in Samus's projectiles holds no projectile and so no type (#2558), and the grapple beam's touch is its own
/// strike (<see cref="BlockStrike"/>).
/// </summary>
public readonly partial record struct SamusProjectileType
{
    /// <summary>Creates a projectile identity.</summary>
    private SamusProjectileType(SamusProjectileFamily family, SamusBeamCombination beams, bool charged, SamusBeamEcho? echo)
    {
        Family = family;
        BeamCombination = beams;
        IsChargedBeam = charged;
        Echo = echo;
    }

    /// <summary>The projectile's family.</summary>
    public SamusProjectileFamily Family { get; }

    /// <summary>
    /// The beams the projectile carries. A missile or bomb carries none (<see cref="SamusBeamCombination.Power"/>); an
    /// explosion keeps the beams of the shot that made it, and an echo carries the beams its damage is read as.
    /// </summary>
    public SamusBeamCombination BeamCombination { get; }

    /// <summary>Whether the projectile is a charged beam or a special-attack particle fired from a full charge.</summary>
    public bool IsChargedBeam { get; }

    /// <summary>The echo this beam projectile is, or null for a fired shot or special-attack particle.</summary>
    public SamusBeamEcho? Echo { get; }

    /// <summary>An echo beam projectile; it carries the beams its damage and reactions are read as.</summary>
    internal static SamusProjectileType EchoOf(SamusBeamEcho echo) => new(
        SamusProjectileFamily.Beam,
        echo switch
        {
            SamusBeamEcho.SpazerComboTrail => SamusBeamCombination.Spazer,
            SamusBeamEcho.ShinesparkEcho => SamusBeamCombination.PlasmaWave,
            _ => throw new ArgumentOutOfRangeException(nameof(echo), echo, "Undefined beam echo."),
        },
        charged: false,
        echo);
}
