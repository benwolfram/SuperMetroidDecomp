namespace SuperMetroid.Core.Bosses.Phantoon;

/// <summary>
/// Where Phantoon's fight plays and how long its phases wait (#2254): his one-screen room, where his flames leave and
/// circle him, how his casual flames bounce, his intro's waits, his rounds' waits, where he rises for his rage, how his
/// swoop and gaze measure Samus, his rain's flames, and his death's band, fades, explosions, drops and power delay.
/// </summary>
internal static partial class PhantoonArenaDefinitions
{
    /// <summary>How far a casual or rain flame's landing pose sits below where it struck the floor.</summary>
    internal const int FlameLandingDrop = 8;

    /// <summary>The upward speed a casual flame rises from its landing with: three pixels an update.</summary>
    internal static readonly SignedEightEight CasualRiseSpeed = SignedEightEight.FromPixels(-3);

    /// <summary>The sideways speed a rising casual flame drifts at, left or right: half a pixel an update.</summary>
    internal static readonly SignedEightEight CasualDriftSpeed = SignedEightEight.FromPixelFraction(1, 2);

    /// <summary>The upward speed a casual flame's first bounce restarts it at: two pixels an update.</summary>
    internal static readonly SignedEightEight CasualFirstBounceSpeed = SignedEightEight.FromPixels(-2);

    /// <summary>The upward speed a casual flame's later bounce restarts it at: a pixel an update.</summary>
    internal static readonly SignedEightEight CasualLaterBounceSpeed = SignedEightEight.FromPixels(-1);

    /// <summary>The drops his death scatters over the arena.</summary>
    internal const int DeathDropCount = 16;

    /// <summary>The corner of the band his death's drops scatter over.</summary>
    internal static readonly Position16<RoomPixels> DeathDropOrigin = new(64, 96);
}
