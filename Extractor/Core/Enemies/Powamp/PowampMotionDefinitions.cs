namespace SuperMetroid.Core.Enemies.Powamp;

/// <summary>Powamp balloon motion and clockwise spike acceleration.</summary>
internal static partial class PowampMotionDefinitions
{
    /// <summary>
    /// The wiggle's twelve sideways offsets in the order the Powamp takes them (<c>PowampWiggle</c>), a signed
    /// three-pixel triangle wave centred at the first and the seventh.
    /// </summary>
    internal static readonly int[] WiggleOffsets = [0, 1, 2, 3, 2, 1, 0, -1, -2, -3, -2, -1];

    /// <summary>How far above the body the balloon sits in each pose: four pixels higher per pose it inflates.</summary>
    internal static readonly IdentityTable<PowampBalloonPose, int> BalloonHeights = new(new Dictionary<PowampBalloonPose, int>
    {
        [PowampBalloonPose.Deflated] = -12,
        [PowampBalloonPose.Halfway] = -16,
        [PowampBalloonPose.Full] = -20,
    });

    /// <summary>
    /// The acceleration of a spike flying in each direction: an eighth of a pixel an update, each update, along each axis
    /// the direction leans along.
    /// </summary>
    internal static readonly IdentityTable<CompassDirection, PixelVelocity<RoomPixels>> SpikeAccelerations = new(new Dictionary<CompassDirection, PixelVelocity<RoomPixels>>
        {
            [CompassDirection.Up] = Leaning(new(0, -1)),
            [CompassDirection.UpRight] = Leaning(new(1, -1)),
            [CompassDirection.Right] = Leaning(new(1, 0)),
            [CompassDirection.DownRight] = Leaning(new(1, 1)),
            [CompassDirection.Down] = Leaning(new(0, 1)),
            [CompassDirection.DownLeft] = Leaning(new(-1, 1)),
            [CompassDirection.Left] = Leaning(new(-1, 0)),
            [CompassDirection.UpLeft] = Leaning(new(-1, -1)),
        });

    /// <summary>How far an ungrappled Powamp's body rises from its balloon's spawn height, in pixels.</summary>
    internal const int UngrappledRise = 64;

    /// <summary>How long the body rests underground before its balloon inflates again, in updates.</summary>
    internal const int RestDuration = 60;

    /// <summary>How long the balloon takes to inflate or deflate, in updates.</summary>
    internal const int InflationDuration = 10;

    /// <summary>How long after its fatal hit the balloon bursts into spikes and is deleted, in updates.</summary>
    internal const int DeathDelay = 32;

    /// <summary>How long the body and balloon hold each sideways wiggle offset, in updates.</summary>
    internal const int WiggleStepDuration = 5;

    /// <summary>The speed the body rises at once its balloon has inflated: half a pixel an update, upward.</summary>
    internal static SignedSixteenSixteen RiseVelocity { get; } = SignedSixteenSixteen.FromPixelFraction(-1, 2);

    /// <summary>The speed the body sinks back to its spawn height at once its balloon has deflated: a pixel an update.</summary>
    internal static SignedSixteenSixteen SinkVelocity { get; } = SignedSixteenSixteen.FromWholePixels(1);

    /// <summary>
    /// A spike's acceleration leaning <paramref name="lean"/>, each axis -1, 0 or 1: an eighth of a pixel an update, each
    /// update, along each axis it leans along.
    /// </summary>
    private static PixelVelocity<RoomPixels> Leaning(Offset16<RoomPixels> lean) =>
        new(SignedEightEight.FromPixelFraction(lean.X, 8), SignedEightEight.FromPixelFraction(lean.Y, 8));
}
