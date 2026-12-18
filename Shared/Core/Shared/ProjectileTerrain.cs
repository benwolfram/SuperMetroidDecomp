namespace Rebirth.Shared;

/// <summary>What a projectile does on meeting terrain or a solid.</summary>
public enum ProjectileTerrain
{
    /// <summary>It ends.</summary>
    Ends,

    /// <summary>It ends and delivers its hit to the terrain it met.</summary>
    EndsAndHits,

    /// <summary>It passes through.</summary>
    PassesThrough,

    /// <summary>It passes through and still delivers its hit to the terrain it crosses.</summary>
    PassesThroughAndHits,

    /// <summary>It bounces off.</summary>
    Bounces,
}
