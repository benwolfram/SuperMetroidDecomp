namespace SuperMetroid.Core.Enemies.Kago;

/// <summary>Kago's quake and its bugs' random jump selection, waits and motion.</summary>
internal static partial class KagoDefinitions
{
    /// <summary>The upward jump speed every bug's jump starts from, in whole pixels per update.</summary>
    internal const int BaseJumpSpeedPixels = 8;

    /// <summary>The upward jump speed one jump height step adds, in whole pixels per update.</summary>
    internal const int JumpHeightStepPixels = 1;

    /// <summary>How long the quake lasts when a shot strikes a Kago, in updates.</summary>
    internal const int ShotQuakeDuration = 16;

    /// <summary>The light diagonal foreground shake a shot striking a Kago starts.</summary>
    internal static readonly SuperMetroid.Core.Earthquakes.EarthquakeShake ShotQuake = new(
        SuperMetroid.Core.Earthquakes.EarthquakeStrength.Light,
        SuperMetroid.Core.Earthquakes.EarthquakeDirection.Diagonal,
        SuperMetroid.Core.Earthquakes.EarthquakeReach.RoomBlocks);

    /// <summary>How many updates after its first hop a new Kago bug first sounds.</summary>
    internal const int FirstSoundPastFirstHop = 3;

    /// <summary>
    /// The shortest wait of a Kago bug on the ground, in updates, the one it hops on included: two, to which a random field
    /// adds more.
    /// </summary>
    internal const int ShortestGroundWait = 2;

    /// <summary>How much faster a bug falls each unobstructed airborne update (#2339).</summary>
    internal static SignedEightEight BugGravity { get; } = SignedEightEight.FromPixelFraction(7, 8);

    /// <summary>How fast a bug jumps sideways, two pixels an update, toward the way it jumps (#2339).</summary>
    internal static SignedEightEight BugHorizontalSpeed { get; } = SignedEightEight.FromPixels(2);

    /// <summary>The downward speed a rising bug starts falling at when it strikes a wall or the room above: a pixel an update (#2339).</summary>
    internal static SignedEightEight BugFallStartSpeed { get; } = SignedEightEight.FromPixels(1);

    /// <summary>How far, in pixels, a bug must be from its shell sideways before it blocks Samus's shots (#2339).</summary>
    internal const int BugBlocksShotsDistance = 23;

    /// <summary>How far, in pixels, a bug may stray from its shell sideways before its next jump heads back toward it (#2339).</summary>
    internal const int BugHomingDistance = 48;
}
