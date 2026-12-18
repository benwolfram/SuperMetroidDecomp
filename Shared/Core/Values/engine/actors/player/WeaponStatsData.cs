namespace Rebirth.Values;

/// <summary>A weapon: what it fires, what that does, and what it costs.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class WeaponStatsData
{
    /// <summary>Its name.</summary>
    public string Name { get; set; } = "";

    /// <summary>Its damage.</summary>
    public int Damage { get; set; }

    /// <summary>Its kinds of hit.</summary>
    public List<string> Kinds { get; set; } = [];

    /// <summary>The speed of its shots.</summary>
    public Pixels Speed { get; set; }

    /// <summary>The speed of its shots diagonally.</summary>
    public Pixels? DiagonalSpeed { get; set; }

    /// <summary>Whether its shots take the speed of the one firing.</summary>
    public bool? InheritsSpeed { get; set; }

    /// <summary>Its cooldown.</summary>
    public int? Cooldown { get; set; }

    /// <summary>Its cooldown charged; its plain one when not given.</summary>
    public int? ChargedCooldown { get; set; }

    /// <summary>How often it repeats held.</summary>
    public int? RepeatsEvery { get; set; }

    /// <summary>Its cooldown held.</summary>
    public int? HeldCooldown { get; set; }

    /// <summary>Whether a part charge fires.</summary>
    public bool? PartChargeFires { get; set; }

    /// <summary>Whether a press carries over.</summary>
    public bool? PressCarriesOver { get; set; }

    /// <summary>Whether it holds its place unpaid.</summary>
    public bool? HoldsPlaceUnpaid { get; set; }

    /// <summary>The pools it does not wait on with none out.</summary>
    public List<string>? UnwaitedWithNoneOut { get; set; }

    /// <summary>The most of its shots live at once.</summary>
    public int? MaxLive { get; set; }

    /// <summary>Its pool; its name when not given.</summary>
    public string? Pool { get; set; }

    /// <summary>The most of its pool out at once.</summary>
    public int? MostOut { get; set; }

    /// <summary>The places each shot takes.</summary>
    public int? Places { get; set; }

    /// <summary>The places left held; its places when not given.</summary>
    public int? PlacesLeftHeld { get; set; }

    /// <summary>The amount it costs.</summary>
    public string? Costs { get; set; }

    /// <summary>How much it costs.</summary>
    public int? Cost { get; set; }

    /// <summary>What it requires.</summary>
    public string? Requires { get; set; }

    /// <summary>How many updates it takes to charge.</summary>
    public int? ChargeUpdates { get; set; }

    /// <summary>What its charge needs.</summary>
    public string? ChargeNeeds { get; set; }

    /// <summary>What its damage is multiplied by charged; 1 when not given.</summary>
    public int? ChargedDamageTimes { get; set; }

    /// <summary>Its kind of hit charged.</summary>
    public string? ChargedKind { get; set; }

    /// <summary>Its sound.</summary>
    public string? Sound { get; set; }

    /// <summary>Its sound charged.</summary>
    public string? ChargedSound { get; set; }

    /// <summary>Its scene.</summary>
    public string? Scene { get; set; }

    /// <summary>What equipment adds to it.</summary>
    public List<WeaponPropertyData>? Properties { get; set; }

    /// <summary>The forms it takes with equipment, each by a name of its own, so that a mod may change one by its name.</summary>
    public Dictionary<string, WeaponVariantData>? Variants { get; set; }

    /// <summary>Its projectile.</summary>
    public ProjectileData? Projectile { get; set; }

    /// <summary>The shots it fires charged where no variant applies; one of its projectile when not given.</summary>
    public List<WeaponShotData>? ChargedShots { get; set; }
}
