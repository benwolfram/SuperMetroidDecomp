namespace Rebirth.Shared;

/// <summary>How a projectile moves.</summary>
public enum ProjectileMoves
{
    /// <summary>In a straight line at its launch speed.</summary>
    Straight,

    /// <summary>In a straight line, gaining speed each update, once it has moved that update.</summary>
    Accelerating,

    /// <summary>Steering toward its target.</summary>
    Homing,

    /// <summary>Not at all.</summary>
    Still,

    /// <summary>Under gravity, which changes its speed each update once it has moved that update.</summary>
    Falling,
}
