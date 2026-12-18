namespace Rebirth.Values;

/// <summary>One shot a weapon's variant fires.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class WeaponShotData
{
    /// <summary>The side it leaves from.</summary>
    public int? Side { get; set; }

    /// <summary>Its projectile; the weapon's when not given.</summary>
    public ProjectileData? Projectile { get; set; }

    /// <summary>Its scene.</summary>
    public string? Scene { get; set; }
}
