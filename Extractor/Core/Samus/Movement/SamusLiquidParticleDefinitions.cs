using SuperMetroid.Core.Samus.Drawing;

namespace SuperMetroid.Core.Samus.Movement;

/// <summary>
/// Where Samus's liquid and landing particles start relative to her: landing dust and splashes, the splashes of a shallow
/// entry into water, a diving splash's first step, breath bubbles, the lava spray and running footsteps (#2118).
/// </summary>
internal static partial class SamusLiquidParticleDefinitions
{
    /// <summary>The pixels above Samus's top whose height is tested against the water's surface before a breath bubble forms.</summary>
    internal const int BreathTestAboveTop = 24;

    /// <summary>The pixels below Samus's top at which a breath bubble forms.</summary>
    internal const int BubbleBelowTop = 6;

    /// <summary>Splashes, bubbles, spray and dust otherwise show their first step for three updates.</summary>
    internal static SamusParticleStart AtOnce { get; } = SamusParticleStart.Shown(3);
}
