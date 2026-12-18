namespace SuperMetroid.Core.Enemies.Rios;

/// <summary>
/// Fixed launch magnitudes for the three Rio families, each with its own behaviour, how near Samus brings each to dive
/// and how its dive slows (#2156).
/// </summary>
internal static partial class RioLaunchDefinitions
{
    /// <summary>Rio initial downward velocity, five and a half pixels per update.</summary>
    internal static SignedEightEight RioYVelocity { get; } = SignedEightEight.FromPixelFraction(11, 2);
    /// <summary>Rio initial horizontal speed, one and a half pixels per update, toward the side its launch chooses.</summary>
    internal static SignedEightEight RioXVelocity { get; } = SignedEightEight.FromPixelFraction(3, 2);
    /// <summary>Norfair Rio horizontal speed, one pixel per update.</summary>
    internal static SignedEightEight NorfairXVelocity { get; } = SignedEightEight.FromPixels(1);
    /// <summary>Lower Norfair Rio initial downward velocity, seven pixels per update.</summary>
    internal static SignedEightEight LowerNorfairYVelocity { get; } = SignedEightEight.FromPixels(7);
    /// <summary>How far below a live Lower Norfair Rio its flames follow, in pixels.</summary>
    internal const int LowerNorfairFlameDrop = 12;

    /// <summary>Lower Norfair Rio horizontal speed, one pixel per update.</summary>
    internal static SignedEightEight LowerNorfairXVelocity { get; } = SignedEightEight.FromPixels(1);

    /// <summary>The faster of the Norfair Rio's two downward launch velocities, seven pixels per update, chosen when <c>SlowLaunch</c> is not taken.</summary>
    internal static SignedEightEight NorfairFastYVelocity { get; } = SignedEightEight.FromPixels(7);
    /// <summary>The slower Norfair Rio downward launch velocity, five and three quarter pixels per update, chosen when <c>SlowLaunch</c> is taken.</summary>
    internal static SignedEightEight NorfairSlowYVelocity { get; } = SignedEightEight.FromPixelFraction(23, 4);

    /// <summary>How close horizontally Samus comes, in pixels and exclusive, before a Rio dives.</summary>
    internal const int RioTriggerDistance = 160;

    /// <summary>How much a Rio's vertical speed falls each update of its dive and rebound.</summary>
    internal static SignedEightEight RioGravity { get; } = SignedEightEight.FromPixelFraction(3, 32);

    /// <summary>How close horizontally Samus comes, in pixels and exclusive, before a Norfair Rio may dive.</summary>
    internal const int NorfairTriggerDistance = 192;

    /// <summary>How much a Norfair Rio's vertical speed falls each update of its dive and return, an eighth of a pixel.</summary>
    internal static SignedEightEight NorfairGravity { get; } = SignedEightEight.FromPixelFraction(1, 8);

    /// <summary>How close horizontally Samus comes, in pixels and exclusive, before a Lower Norfair Rio may swoop.</summary>
    internal const int LowerNorfairTriggerDistance = 112;

    /// <summary>How much a Lower Norfair Rio's vertical speed falls each update of its flight, an eighth of a pixel.</summary>
    internal static SignedEightEight LowerNorfairGravity { get; } = SignedEightEight.FromPixelFraction(1, 8);

    /// <summary>
    /// The vertical speed every Rio family starts back up to its perch at, the slowest rise there is: a Rio as it
    /// stops homing on Samus, a Norfair or Lower Norfair Rio as its dive ends.
    /// </summary>
    internal static SignedEightEight ReturnYVelocity { get; } = -SignedEightEight.FromPixelFraction(1, 256);
}
