namespace SuperMetroid.Core.Enemies.MamaTurtles;

/// <summary>How the Mama Turtle and her babies move, wait and touch Samus (#2043).</summary>
internal static partial class MamaTurtleMotionDefinitions
{
    /// <summary>Half the Mama Turtle's height once she has left her shell, in pixels.</summary>
    internal const int AwakeHalfHeight = 16;

    /// <summary>How long the quake lasts when the hovering Mama Turtle strikes a wall, in updates.</summary>
    internal const int WallQuakeDuration = 16;

    /// <summary>The light horizontal foreground shake the hovering Mama Turtle starts as she strikes a wall.</summary>
    internal static readonly SuperMetroid.Core.Earthquakes.EarthquakeShake WallQuake = new(
        SuperMetroid.Core.Earthquakes.EarthquakeStrength.Light,
        SuperMetroid.Core.Earthquakes.EarthquakeDirection.Horizontal,
        SuperMetroid.Core.Earthquakes.EarthquakeReach.RoomBlocks);

    /// <summary>How long the Mama Turtle rises before she hovers, in updates.</summary>
    internal const int RiseToHoverDuration = 16;

    /// <summary>How long a hiding baby waits after Samus steps off it before it starts its wait to crawl again, in updates.</summary>
    internal const int BabyRiderLeftDelay = 4;

    /// <summary>How long a hiding baby Samus has left waits before it crawls again, in updates.</summary>
    internal const int BabyHideDuration = 60;

    /// <summary>The velocity a hiding baby Samus lands on spins off at, for Samus facing right; facing left mirrors it.</summary>
    internal static Offset16<RoomPixels> BabySpinVelocity { get; } = new(3, 1);

    /// <summary>How fast a baby crawls along its heading, in whole pixels an update (#2338).</summary>
    internal const int BabyCrawlSpeed = 1;

    /// <summary>How far a baby crawls from where it spawned before it turns back, in pixels.</summary>
    internal const int BabyTravelDistance = 48;

    /// <summary>How much the hovering Mama Turtle's sideways speed changes each update, toward Samus's side: a sixteenth of a pixel.</summary>
    internal static SignedSixteenSixteen HoverAcceleration { get; } = SignedSixteenSixteen.FromPixelFraction(1, 16);

    /// <summary>The fastest the hovering Mama Turtle moves sideways: three pixels an update.</summary>
    internal static readonly SignedSixteenSixteen FastestHover = SignedSixteenSixteen.FromWholePixels(3);

    /// <summary>The room height a Mama Turtle carrying Samus rises to before she pauses, in room pixels.</summary>
    internal const int RiddenAscentPeak = 488;

    /// <summary>How fast a Mama Turtle carrying Samus rises toward the peak, carrying her, in whole pixels an update.</summary>
    internal const int RiddenAscentSpeed = 7;

    /// <summary>How long the Mama Turtle holds at the peak before she falls, in updates.</summary>
    internal const int PeakPause = 30;

    /// <summary>How much the falling Mama Turtle's speed grows each update, an eighth of a pixel.</summary>
    internal static SignedSixteenSixteen FallAcceleration { get; } = SignedSixteenSixteen.FromPixelFraction(1, 8);

    /// <summary>The fall speed from which the Mama Turtle stops accelerating: four pixels an update.</summary>
    internal static readonly SignedSixteenSixteen FastestFall = SignedSixteenSixteen.FromWholePixels(4);
}
