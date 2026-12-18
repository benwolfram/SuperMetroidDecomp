namespace SuperMetroid.Core.Bosses.Torizo;

/// <summary>
/// Fixed randomized launch definitions shared by Bomb and Golden Torizo, each written for a launch to the right and mirrored
/// for one to the left (#2411).
/// </summary>
internal static partial class TorizoRandomizedProjectileDefinitions
{
    /// <summary>Bomb Torizo's Chozo-orb launch, the way it faces.</summary>
    internal static TorizoLaunch BombChozoOrb { get; } = new(TorizoProjectileSegment.ChozoOrbMovingLeft, TorizoProjectileSegment.ChozoOrbMovingRight,
        new(27, -40), new PixelVelocity<RoomPixels>(SignedEightEight.FromPixelFraction(25, 16), SignedEightEight.FromPixelFraction(-13, 8)));

    /// <summary>Golden Torizo's Chozo-orb launch, the way it faces.</summary>
    internal static TorizoLaunch GoldenChozoOrb { get; } = new(TorizoProjectileSegment.ChozoOrbMovingLeft, TorizoProjectileSegment.ChozoOrbMovingRight,
        new(27, -40), new PixelVelocity<RoomPixels>(SignedEightEight.FromPixels(1), SignedEightEight.FromPixelFraction(-7, 4)));
}
