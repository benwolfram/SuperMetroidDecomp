namespace Rebirth.Shared;

/// <summary>What happens to a projectile met by the other side's shot.</summary>
public enum ProjectileMetBy
{
    /// <summary>Nothing: the shot passes it.</summary>
    Ignored,

    /// <summary>It is destroyed.</summary>
    Destroyed,

    /// <summary>It stops the shot, which is spent on it, and stays as it was, taking nothing from it.</summary>
    Stops,
}
