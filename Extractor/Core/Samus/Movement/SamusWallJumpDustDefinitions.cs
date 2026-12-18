using SuperMetroid.Core.Samus.Drawing;

namespace SuperMetroid.Core.Samus.Movement;

/// <summary>The dust a wall jump kicks up as it starts.</summary>
internal static partial class SamusWallJumpDustDefinitions
{
    /// <summary>The wall jump kicks up the dust a landing raises.</summary>
    internal static readonly SamusSteadyParticle Particle = SamusParticleKindDefinitions.Dust;
    /// <summary>Places dust six pixels behind the new pose's facing direction.</summary>
    public const int HorizontalOffset = 6;
}
