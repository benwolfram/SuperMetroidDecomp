namespace Rebirth.Values;

/// <summary>A form a weapon takes with some equipment.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class WeaponVariantData
{
    /// <summary>The equipment that makes it.</summary>
    public List<string> When { get; set; } = [];

    /// <summary>Its damage.</summary>
    public int Damage { get; set; }

    /// <summary>Its kinds of hit.</summary>
    public List<string> Kinds { get; set; } = [];

    /// <summary>Its cooldown; the weapon's when not given.</summary>
    public int? Cooldown { get; set; }

    /// <summary>The shots it fires; one of the weapon's projectile when not given.</summary>
    public List<WeaponShotData>? Shots { get; set; }

    /// <summary>The shots it fires charged; its plain shots when not given.</summary>
    public List<WeaponShotData>? ChargedShots { get; set; }

    /// <summary>Its cooldown held; the weapon's when not given.</summary>
    public int? HeldCooldown { get; set; }

    /// <summary>Its sound.</summary>
    public string? Sound { get; set; }

    /// <summary>Its sound charged.</summary>
    public string? ChargedSound { get; set; }

    /// <summary>Whether it charges; it does when not given.</summary>
    public bool? Charges { get; set; }

    /// <summary>Its damage charged.</summary>
    public int? ChargedDamage { get; set; }

    /// <summary>The speed of its shots straight; the weapon's when not given.</summary>
    public Pixels? Speed { get; set; }

    /// <summary>The speed of its shots diagonally, along each axis; the weapon's when not given.</summary>
    public Pixels? DiagonalSpeed { get; set; }
}
