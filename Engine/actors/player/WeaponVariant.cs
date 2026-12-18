using Engine.Content;
using Engine.Shared;

namespace Engine.Actors;

/// <summary>
/// The shot a weapon fires while a particular set of equipment is switched on, in place of its own: its damage, its
/// kinds, its cooldown and the projectiles it launches, plain and charged.
/// </summary>
/// <remarks>
/// Beyond what the weapon's own example shows, a variant may give "sound" and "charged_sound" where its shots sound
/// their own way, "held_cooldown" where holding repeats it at its own pace, and "charges": false where the weapon
/// does not charge while the variant applies, "charged_damage" where its charged shot's damage is its own rather
/// than its damage times the weapon's, and "speed" and "diagonal_speed" where its shots fly at their own speed, each
/// the weapon's where not given. A shot of a variant may give "scene" where its projectile is one of a class of
/// its own (<see cref="WeaponShot.Scene"/>).
/// </remarks>
/// <param name="Name">Its name among the weapon's variants, by which a mod changes it.</param>
/// <param name="When">The equipment that must all be switched on for this variant to apply.</param>
/// <param name="Damage">The damage of its hit.</param>
/// <param name="Kinds">The kinds its hit carries.</param>
/// <param name="Cooldown">How many updates must pass after a shot; null for the weapon's own.</param>
/// <param name="Shots">The projectiles a plain shot launches.</param>
/// <param name="ChargedShots">The projectiles a charged shot launches.</param>
/// <param name="HeldCooldown">How many updates must pass after a shot fired by holding the attack; null for the weapon's own.</param>
/// <param name="Sound">The sound of a shot, by name; empty for the weapon's own.</param>
/// <param name="ChargedSound">The sound of a charged shot, by name; empty for the weapon's own.</param>
/// <param name="Charges">Whether the weapon can charge while this variant applies.</param>
/// <param name="ChargedDamage">The damage of its charged hit, where it is its own; null for its damage times the weapon's.</param>
/// <param name="Speed">How fast its shots are launched straight; null for the weapon's own.</param>
/// <param name="DiagonalSpeed">How fast its shots are launched along each axis diagonally; null for the weapon's own.</param>
public sealed record WeaponVariant(
    string Name,
    IReadOnlyList<string> When,
    int Damage,
    IReadOnlyList<HitKind> Kinds,
    int? Cooldown,
    IReadOnlyList<WeaponShot> Shots,
    IReadOnlyList<WeaponShot> ChargedShots,
    int? HeldCooldown = null,
    string Sound = "",
    string ChargedSound = "",
    bool Charges = true,
    int? ChargedDamage = null,
    Pixels? Speed = null,
    Pixels? DiagonalSpeed = null)
{
    /// <summary>
    /// Reads the variant named <paramref name="name"/> from a weapon's data file. A shot that gives no projectile uses
    /// <paramref name="weaponProjectile"/>.
    /// </summary>
    public static WeaponVariant From(string name, WeaponVariantData data, ProjectileSettings weaponProjectile)
    {
        ArgumentNullException.ThrowIfNull(data);
        IReadOnlyList<WeaponShot> shots = data.Shots is { } plain ? WeaponShot.ListFrom(plain, weaponProjectile) : [new WeaponShot(0, weaponProjectile)];
        var variant = new WeaponVariant(
            name,
            data.When,
            data.Damage,
            data.Kinds.Select(kind => new HitKind(kind)).ToList(),
            data.Cooldown,
            shots,
            data.ChargedShots is { } charged ? WeaponShot.ListFrom(charged, weaponProjectile) : shots,
            data.HeldCooldown,
            data.Sound ?? "",
            data.ChargedSound ?? "",
            data.Charges ?? true,
            data.ChargedDamage,
            data.Speed,
            data.DiagonalSpeed);
        if (variant.When.Count == 0)
            throw new InvalidDataException($"The weapon's variant \"{name}\" names no equipment it applies with: a mod that changes a variant names one the weapon has.");
        if (variant.Damage < 0 || variant.ChargedDamage < 0 || variant.Speed < Pixels.Zero || variant.DiagonalSpeed < Pixels.Zero || variant.Kinds.Count == 0 || variant.Shots.Count == 0 || variant.ChargedShots.Count == 0)
            throw new InvalidDataException($"The weapon's variant \"{name}\" gives a negative damage or speed, a hit that carries no kind, or no projectile to launch.");
        return variant;
    }
}
