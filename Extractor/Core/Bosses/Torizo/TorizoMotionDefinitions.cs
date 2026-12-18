namespace SuperMetroid.Core.Bosses.Torizo;

/// <summary>The fixed speeds, offsets and turns Torizo's body and projectile motions use.</summary>
internal static partial class TorizoMotionDefinitions
{
    /// <summary>A sonic boom's launch speed, about two and a half pixels an update, the way Torizo faces.</summary>
    internal static readonly SignedEightEight SonicBoomLaunchSpeed = SignedEightEight.FromPixelFraction(39, 16);

    /// <summary>The drag a falling drool's sideways speed loses each update.</summary>
    internal static readonly SignedEightEight DroolDrag = SignedEightEight.FromPixelFraction(1, 64);

    /// <summary>The sideways speed a drool keeps when its drag would carry it past rest, rightward.</summary>
    internal static readonly SignedEightEight DroolPastRestDrift = SignedEightEight.FromPixelFraction(3, 256);

    /// <summary>
    /// The gravity on Bomb Torizo's Chozo orb, each update. A falling orb that reaches
    /// <c>RunawaySpeed</c> is removed, so its speed never grows past that.
    /// </summary>
    internal static readonly SignedEightEight BombOrbGravity = SignedEightEight.FromPixelFraction(9, 128);

    /// <summary>
    /// The gravity on Golden Torizo's Chozo orb, each update. Each floor bounce halves and reverses its fall; the orb
    /// is removed when its terrain probe leaves the room.
    /// </summary>
    internal static readonly SignedEightEight GoldenOrbGravity = SignedEightEight.FromPixelFraction(3, 32);

    /// <summary>The gravity on the drool and the thrown Super Missile; at <c>RunawaySpeed</c> either is removed.</summary>
    internal static readonly SignedEightEight DroolAndMissileGravity = SignedEightEight.FromPixelFraction(1, 16);

    /// <summary>
    /// The sonic boom's acceleration along its flight, each update. Flying right, it is removed at
    /// <c>RunawaySpeed</c>; flying left, it is removed when its terrain probe leaves the room.
    /// </summary>
    internal static readonly SignedEightEight SonicBoomAcceleration = SignedEightEight.FromPixelFraction(1, 16);

    /// <summary>
    /// Golden Torizo's egg's gravity while it bounces and falls, and its acceleration once it hatches and charges: a
    /// bouncing egg is removed at <c>RunawaySpeed</c>, and a charging or falling egg when its terrain probe
    /// leaves the room.
    /// </summary>
    internal static readonly SignedEightEight EggAcceleration = SignedEightEight.FromPixelFraction(3, 16);

    /// <summary>The horizontal speed Golden Torizo's orb loses on each floor bounce.</summary>
    internal static readonly SignedEightEight GoldenOrbBounceDrag = SignedEightEight.FromPixelFraction(1, 4);

    /// <summary>The horizontal speed Golden Torizo's egg loses on each floor bounce.</summary>
    internal static readonly SignedEightEight EggBounceDrag = SignedEightEight.FromPixelFraction(1, 8);

    /// <summary>The eye beam's speed, eight pixels an update along its heading.</summary>
    internal static readonly SignedEightEight EyeBeamSpeed = SignedEightEight.FromPixels(8);

    /// <summary>A thrown Super Missile's speed, four pixels an update toward or away from Samus.</summary>
    internal static readonly SignedEightEight ThrownSuperMissileSpeed = SignedEightEight.FromPixels(4);

    /// <summary>
    /// The updates every Golden Torizo egg lasts before it hatches, hatching on the last: every egg waits the same
    /// (#1945).
    /// </summary>
    internal const int EggHatchUpdates = 67;
}
