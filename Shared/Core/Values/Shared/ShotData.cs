namespace Rebirth.Values;

/// <summary>A kind of shot something fires: the hit it delivers and the projectile that carries it.</summary>
[Rebirth.Json.JsonSerializable]
public sealed partial class ShotData
{
    /// <summary>The file of code that behaves for its projectile, by its path in the mod, in place of a scene (#4979); none for one the game's own behaves for.</summary>
    public string? Code { get; set; }

    /// <summary>The damage it does.</summary>
    public int Damage { get; set; }

    /// <summary>The kinds of hit it carries; contact alone when not given.</summary>
    public List<string>? Kinds { get; set; }

    /// <summary>How fast it is launched.</summary>
    public Pixels? Speed { get; set; }

    /// <summary>The sound of it being fired.</summary>
    public string? Sound { get; set; }

    /// <summary>The scene of its projectile; the plain projectile when not given.</summary>
    public string? Scene { get; set; }

    /// <summary>How its projectile behaves.</summary>
    public ProjectileData? Projectile { get; set; }
}
