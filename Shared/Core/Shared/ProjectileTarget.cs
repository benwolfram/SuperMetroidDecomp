namespace Rebirth.Shared;

/// <summary>What a projectile does on hurting a target.</summary>
public enum ProjectileTarget
{
    /// <summary>It ends.</summary>
    Ends,

    /// <summary>It passes through and can hurt others, but not the same one again.</summary>
    PassesThrough,

    /// <summary>It passes through and can hurt the same one again once that one can be hit again.</summary>
    PassesThroughAndRehits,

    /// <summary>
    /// It passes through and meets the same one again on every update, and nothing a target answers its hit with
    /// ends it: not a dud, which the target shows each time, nor a hit taken in, nor a target that stops what
    /// passes through others. Only a target that turns it back does anything to it.
    /// </summary>
    StaysThroughAll,
}
