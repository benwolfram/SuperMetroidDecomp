using SuperMetroid.Core.Progression;

namespace SuperMetroid.Core.Enemies;

/// <summary>How an enemy takes every weapon's hits.</summary>
/// <param name="Power">The Power Beam family's beams.</param>
/// <param name="Spazer">The Spazer family's beams.</param>
/// <param name="Plasma">The Plasma family's beams.</param>
/// <param name="ChargedBeam">
/// A charged beam's multiplier, which replaces the plain beam's when the beam does not freeze the enemy.
/// </param>
/// <param name="Ordnance">Missiles and bombs.</param>
/// <param name="Contact">Samus's attacking contact.</param>
public sealed partial record EnemyVulnerabilities(
    EnemyBeamFamilyVulnerability Power,
    EnemyBeamFamilyVulnerability Spazer,
    EnemyBeamFamilyVulnerability Plasma,
    EnemyWeaponVulnerability ChargedBeam,
    EnemyOrdnanceVulnerability Ordnance,
    EnemyContactVulnerability Contact)
{
}
