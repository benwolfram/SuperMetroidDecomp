namespace SuperMetroid.Core.Bosses.Kraid;

/// <summary>Fixed launch definitions for Fake Kraid's spit and body-spike projectiles.</summary>
internal static partial class FakeKraidProjectileDefinitions
{
    /// <summary>How far Fake Kraid steps each walk cue, in pixels, toward the side he walks.</summary>
    internal const int StepPixels = 4;

    /// <summary>The pickups Fake Kraid's death scatters about where he stood.</summary>
    internal const int DeathDropCount = 4;

    /// <summary>The gravity Fake Kraid's spit gains each update.</summary>
    internal static readonly SignedEightEight SpitGravity = SignedEightEight.FromPixelFraction(1, 4);

    /// <summary>The fastest Fake Kraid's spit falls.</summary>
    internal static readonly SignedEightEight SpitMaximumFallSpeed = SignedEightEight.FromPixels(4);

    /// <summary>The speed a body spike travels horizontally, toward the side Fake Kraid faces.</summary>
    internal static readonly SignedEightEight SpikeSpeed = SignedEightEight.FromPixels(2);
}
