namespace Engine.Actors;

/// <summary>
/// One projectile of a shot: how it behaves, how far to the side of the shot's line it is launched, and the scene it is
/// made from where it is one of a class of its own.
/// </summary>
/// <param name="Side">How far from the shot's line it starts, in pixels: below or to the right of it when positive.</param>
/// <param name="Projectile">How it behaves.</param>
/// <param name="Scene">The scene its projectile is made from, its root a projectile; empty for the weapon's own.</param>
public sealed record WeaponShot(int Side, ProjectileSettings Projectile, string Scene = "")
{
    /// <summary>The shots <paramref name="given"/> writes; a shot that gives no projectile launches <paramref name="weaponProjectile"/>.</summary>
    public static IReadOnlyList<WeaponShot> ListFrom(IEnumerable<WeaponShotData> given, ProjectileSettings weaponProjectile) =>
        given.Select(shot => new WeaponShot(
            shot.Side ?? 0,
            shot.Projectile is { } projectile ? ProjectileSettings.From(projectile) : weaponProjectile,
            shot.Scene ?? "")).ToList();
}
