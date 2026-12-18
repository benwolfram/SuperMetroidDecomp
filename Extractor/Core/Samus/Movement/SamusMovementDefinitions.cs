namespace SuperMetroid.Core.Samus.Movement;

/// <summary>The definitions Samus's movement reads: landing and fall speeds, animation waits, wall-jump reach and speed echoes.</summary>
/// <remarks>
/// Definitions are grouped by the part of Samus's movement they define. Her live velocity, timers and the selected
/// movement do not belong in this catalog.
/// </remarks>
public static partial class SamusMovementDefinitions
{
    /// <summary>Ball landing: the least whole pixels an update of falling speed that make the first automatic bounce.</summary>
    public const int FirstBallBounceMinimumSpeed = 3;

    /// <summary>Falling movement's least falling speed, in whole pixels an update, that selects fast-fall art.</summary>
    public const int FastFallAnimationSpeed = 5;

    /// <summary>
    /// The least downward speed at which Samus's landing is a hard landing, with its own sound: five pixels an update,
    /// compared in whole pixels; a slower landing with any fraction of speed is a soft one.
    /// </summary>
    public static UnsignedSixteenSixteen HardLandingSpeed { get; } = UnsignedSixteenSixteen.FromWholePixels(5);

    /// <summary>
    /// How far behind a spinning Samus a wall may lie for a wall jump, in pixels: the probe looks this far, and only a
    /// wall it finds closer launches her.
    /// </summary>
    public const int WallJumpReachPixels = 8;

    /// <summary>Samus's horizontal acceleration: how fast her extra run speed builds.</summary>
    public static partial class HorizontalMotion
    {
        /// <summary>Per-frame extra-run acceleration while charging the Speed Booster: a sixteenth of a pixel.</summary>
        public static readonly UnsignedSixteenSixteen ExtraRunAcceleration = UnsignedSixteenSixteen.FromPixelFraction(1, 16);
    }
}
