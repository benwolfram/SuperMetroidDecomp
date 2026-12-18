using System.Collections.Immutable;

namespace SuperMetroid.Core.Bosses.Crocomire;

/// <summary>The shape of Crocomire's mouth volley: each shot's gradient and the speed its angle is scaled to.</summary>
public static partial class CrocomireProjectileDefinitions
{
    /// <summary>A shot's speed along its angle, in whole pixels an update.</summary>
    public const int VolleySpeed = 4;

    /// <summary>
    /// The gradients the volley's shots are fired along, in firing order, every shot but the last (#2303); the last shot is
    /// fired along the extracted <see cref="CrocomireLastShotGradient"/> (#1500).
    /// </summary>
    public static ImmutableArray<int> AuthoredGradients { get; } = [0, 32, -16, 0, 32, -16, 0, 32];

    /// <summary>The shots the projectile attack spits before Crocomire steps forward: the authored ones and the last.</summary>
    public const int VolleyShotCount = 9;

    /// <summary>How far to the left a shot's aim reaches, in pixels, its gradient giving the aim's vertical reach.</summary>
    public const int AimReachLeft = 64;
}
